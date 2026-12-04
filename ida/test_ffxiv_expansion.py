from __future__ import annotations

import unittest
import json
import sys
from pathlib import Path
from types import ModuleType, SimpleNamespace
from unittest.mock import Mock, patch

from ffxiv_expansion_export import (
    Reader,
    generic_parts,
    merge_structs,
    native_name,
    substitute_type,
)
from ffxiv_expansion_ida import run as import_expansion


class ImportEntryTests(unittest.TestCase):
    def test_schema_is_loaded_from_selected_directory_before_import(self):
        directory = Path("selected-ffcs")
        selected = "expansion.generated.json"
        stale_schema = ModuleType("structs_schema")
        loaded_schema = ModuleType("structs_schema")
        loaded_schema.DefinedStructStaticMember = Mock()
        specs = []

        def create_spec(name, path):
            spec = SimpleNamespace(name=name, path=path, loader=Mock())
            specs.append(spec)
            return spec

        def create_module(spec):
            if spec.name == "structs_schema":
                return loaded_schema
            module = ModuleType(spec.name)

            def run(expansion_path):
                self.assertEqual(expansion_path, selected)
                from structs_schema import DefinedStructStaticMember

                DefinedStructStaticMember("Instance", "signature", [3], "Example", True)

            module.run = Mock(side_effect=run)
            return module

        with (
            patch.dict(
                sys.modules,
                {
                    "ida_kernwin": SimpleNamespace(ask_file=Mock(return_value=selected)),
                    "structs_schema": stale_schema,
                },
            ),
            patch.object(Path, "read_text", return_value=json.dumps({"ffcs_ida": str(directory)})),
            patch("ffxiv_expansion_ida.importlib.util.spec_from_file_location", side_effect=create_spec),
            patch("ffxiv_expansion_ida.importlib.util.module_from_spec", side_effect=create_module),
        ):
            import_expansion()
            self.assertIs(sys.modules["structs_schema"], loaded_schema)

        self.assertEqual(
            [spec.path for spec in specs],
            [directory / "structs_schema.py", directory / "ffxiv_crossclient_ida.py"],
        )
        specs[0].loader.exec_module.assert_called_once_with(loaded_schema)
        loaded_schema.DefinedStructStaticMember.assert_called_once_with(
            "Instance", "signature", [3], "Example", True
        )


class MetadataTests(unittest.TestCase):
    def test_compressed_integer_encodings(self):
        self.assertEqual(Reader(bytes([0x7F])).compressed(), 0x7F)
        self.assertEqual(Reader(bytes([0x80, 0x80])).compressed(), 0x80)
        self.assertEqual(Reader(bytes([0xC0, 0x01, 0x00, 0x00])).compressed(), 0x10000)

    def test_attribute_string_uses_utf8(self):
        value = "原生字段".encode()
        self.assertEqual(Reader(bytes([len(value)]) + value).string(), "原生字段")

    def test_nested_generic_arguments(self):
        self.assertEqual(
            generic_parts("StdMap<unsigned int, StdVector<Example*>>"),
            ("StdMap", ["unsigned int", "StdVector<Example*>"]),
        )

    def test_native_type_names_preserve_pointer_depth(self):
        self.assertEqual(
            native_name(
                "InteropGenerator.Runtime.Pointer`1<FFXIVClientStructs.Expansion.FFXIV.Client.Game.Example>"
            ),
            "Client::Game::Example*",
        )
        self.assertEqual(
            native_name("InteropGenerator.Runtime.CStringPointer"), "byte*"
        )
        self.assertEqual(native_name("System.Guid"), "GUID")
        self.assertEqual(native_name("System.Guid*"), "GUID*")
        self.assertEqual(native_name("StdPair<System.Guid, byte>"), "StdPair<GUID, byte>")
        self.assertEqual(native_name("System.Half"), "__int16")
        self.assertEqual(
            native_name("InteropGenerator.Runtime.Pointer`1<StdVector`1<int>>"),
            "StdVector<int>*",
        )
        self.assertEqual(
            native_name(
                "FFXIVClientStructs.Havok.Common.Base.Container.hkRefPtr`1<hkaSkeleton>"
            ),
            "Common::Base::Container::hkaSkeleton*",
        )

    def test_substitution_does_not_corrupt_primitive_substrings(self):
        replacements = {"int": "Example", "T": "unsigned int"}
        self.assertEqual(
            substitute_type("StdVector<int>", replacements), "StdVector<Example>"
        )
        self.assertEqual(substitute_type("__int64", replacements), "__int64")
        self.assertEqual(substitute_type("unsigned int", replacements), "unsigned int")
        self.assertEqual(
            substitute_type("StdMap<T, int*>", replacements),
            "StdMap<unsigned int, Example*>",
        )

    def test_generic_specialization_keeps_primitive_field_types(self):
        upstream = {
            "enums": [],
            "structs": [
                {
                    "type": "Node",
                    "name": "Node",
                    "size": 4,
                    "fields": [{"name": "Value", "type": "int", "offset": 0}],
                    "member_functions": [],
                },
                {
                    "type": "Container<int>",
                    "name": "Container",
                    "fields": [
                        {"name": "Value", "type": "int", "offset": 0},
                        {"name": "Count", "type": "__int64", "offset": 8},
                        {"name": "Flags", "type": "unsigned int", "offset": 16},
                    ],
                    "member_functions": [],
                },
            ],
        }
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 24,
                    "fields": [
                        {"name": "Values", "type": "Container<Node>", "offset": 0}
                    ],
                    "inherits": [],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                    "comment": "",
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        definitions = {item["type"]: item for item in result["structs"]}
        container = definitions["Container<Node>"]
        self.assertEqual(
            [field["type"] for field in container["fields"]],
            ["Node", "__int64", "unsigned int"],
        )

    def test_opaque_sheet_keeps_adjacent_fields_and_groups_real_overlap(self):
        upstream = {
            "enums": [],
            "structs": [
                {
                    "type": "Director",
                    "name": "Director",
                    "size": 192,
                    "fields": [
                        {
                            "name": "InstanceContentSheet",
                            "type": "Component::Exd::Sheets::InstanceContent",
                            "offset": 0,
                        },
                        {"name": "ManagedSharedGroups", "type": "int", "offset": 176},
                    ],
                    "member_functions": [],
                }
            ],
        }
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Director",
                    "name": "Director",
                    "size": 192,
                    "fields": [
                        {"name": "Known", "type": "int", "offset": 8},
                        {"name": "Count", "type": "byte", "offset": 188},
                    ],
                    "inherits": [{"type": "Director", "offset": 0}],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                    "comment": "",
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        definitions = {item["type"]: item for item in result["structs"]}
        director = definitions["Director"]
        self.assertEqual(
            [(field["name"], field["offset"]) for field in director["fields"]],
            [
                ("Layout0", 0),
                ("ManagedSharedGroups", 176),
                ("Count", 188),
            ],
        )
        union = definitions["Director::Layout0"]
        self.assertTrue(union["union"])
        self.assertEqual(union["size"], 176)
        self.assertEqual(
            [field["name"] for field in union["fields"]],
            ["InstanceContentSheet", "KnownView"],
        )

    def test_numeric_and_external_types_have_stable_layouts(self):
        upstream = {"enums": [], "structs": []}
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 720,
                    "fields": [
                        {"name": "Point", "type": "Vector2", "offset": 0},
                        {"name": "Color", "type": "Vector4", "offset": 8},
                        {"name": "Transform", "type": "Matrix4x4", "offset": 24},
                        {"name": "FeatureLevel", "type": "D3D_FEATURE_LEVEL", "offset": 88},
                        {"name": "Caps", "type": "DIDEVCAPS", "offset": 92},
                        {"name": "Device", "type": "LPDIRECTINPUTDEVICE8A", "offset": 136},
                    ],
                    "inherits": [],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                    "comment": "",
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        definitions = {item["type"]: item for item in result["structs"]}
        self.assertEqual(definitions["Vector2"]["size"], 8)
        self.assertEqual(definitions["Vector4"]["size"], 16)
        self.assertEqual(definitions["Matrix4x4"]["size"], 64)
        self.assertEqual(
            [field["name"] for field in definitions["Example"]["fields"]],
            ["Point", "Color", "Transform", "FeatureLevel", "Caps", "Device"],
        )

    def test_guid_size_and_alignment_in_generic_layout(self):
        upstream = {
            "enums": [],
            "structs": [
                {
                    "type": "StdPair<int, byte>",
                    "name": "StdPair",
                    "fields": [
                        {"name": "First", "type": "int", "offset": 0},
                        {"name": "Second", "type": "byte", "offset": 4},
                    ],
                    "member_functions": [],
                }
            ],
        }
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 56,
                    "fields": [
                        {"name": "Pair", "type": "StdPair<GUID, byte>", "offset": 0},
                        {"name": "Marker", "type": "int", "offset": 20},
                        {"name": "Ids", "type": "GUID", "offset": 24, "size": 2},
                    ],
                    "inherits": [],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        definitions = {item["type"]: item for item in result["structs"]}
        pair = definitions["StdPair<GUID, byte>"]
        self.assertEqual(pair["size"], 20)
        self.assertEqual([field["offset"] for field in pair["fields"]], [0, 16])
        self.assertEqual(
            [field["name"] for field in definitions["Example"]["fields"]],
            ["Pair", "Marker", "Ids"],
        )
        self.assertEqual(result["generated_types"], ["StdPair<GUID, byte>"])

    def test_overlay_keeps_base_fields_and_expands_to_effective_size(self):
        upstream = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 16,
                    "fields": [
                        {"name": "Base", "type": "int", "offset": 0},
                        {"name": "Unknown", "type": "int", "offset": 8},
                    ],
                    "member_functions": [],
                }
            ],
        }
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 12,
                    "fields": [{"name": "Known", "type": "int", "offset": 8}],
                    "inherits": [{"type": "Example", "offset": 0}],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                    "comment": "",
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        self.assertEqual(result["structs"][0]["size"], 16)
        self.assertEqual(
            [field["name"] for field in result["structs"][0]["fields"]],
            ["Base", "Known"],
        )
        self.assertEqual(upstream["structs"][0]["fields"][1]["name"], "Unknown")

    def test_vector_specialization_uses_existing_layout(self):
        upstream = {
            "enums": [],
            "structs": [
                {
                    "type": "StdVector<int>",
                    "name": "StdVector",
                    "fields": [
                        {"name": "First", "type": "int*", "offset": 0},
                        {"name": "Last", "type": "int*", "offset": 8},
                        {"name": "End", "type": "int*", "offset": 16},
                    ],
                    "member_functions": [],
                }
            ],
        }
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 24,
                    "fields": [
                        {
                            "name": "Values",
                            "type": "StdVector<unsigned int>",
                            "offset": 0,
                        }
                    ],
                    "inherits": [],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                    "comment": "",
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        vector = next(
            definition
            for definition in result["structs"]
            if definition["type"] == "StdVector<unsigned int>"
        )
        self.assertEqual(vector["size"], 24)
        self.assertEqual([field["offset"] for field in vector["fields"]], [0, 8, 16])
        self.assertEqual(vector["fields"][0]["type"], "unsigned int*")

    def test_overlapping_fields_become_union_views(self):
        upstream = {"enums": [], "structs": []}
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 4,
                    "fields": [
                        {"name": "Flags", "type": "unsigned int", "offset": 0},
                        {"name": "FlagByte", "type": "byte", "offset": 1},
                    ],
                    "inherits": [],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                    "comment": "",
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        definitions = {item["type"]: item for item in result["structs"]}
        union = definitions["Example::Layout0"]
        self.assertTrue(union["union"])
        self.assertEqual(union["size"], 4)
        self.assertEqual(
            definitions["Example::Layout0::View1"]["fields"][0]["offset"], 1
        )
        self.assertNotIn("virtual_functions", definitions["Example"])
        order = [item["type"] for item in result["structs"]]
        self.assertLess(
            order.index("Example::Layout0::View1"), order.index("Example::Layout0")
        )
        self.assertLess(order.index("Example::Layout0"), order.index("Example"))

    def test_base_layout_is_expanded_when_extension_uses_its_padding(self):
        upstream = {
            "enums": [],
            "structs": [
                {
                    "type": "Base",
                    "name": "Base",
                    "size": 16,
                    "fields": [
                        {"name": "First", "type": "int", "offset": 0},
                        {"name": "Last", "type": "int", "offset": 12},
                    ],
                    "member_functions": [],
                }
            ],
        }
        expansion = {
            "enums": [],
            "structs": [
                {
                    "type": "Example",
                    "name": "Example",
                    "size": 16,
                    "fields": [{"name": "New", "type": "int", "offset": 8}],
                    "inherits": [{"type": "Base", "offset": 0}],
                    "member_functions": [],
                    "static_member_functions": [],
                    "static_members": [],
                    "virtual_functions": [],
                    "comment": "",
                }
            ],
        }
        result = merge_structs(expansion, upstream)
        definition = next(
            item for item in result["structs"] if item["type"] == "Example"
        )
        self.assertEqual(
            [(field["name"], field["offset"]) for field in definition["fields"]],
            [("First", 0), ("New", 8), ("Last", 12)],
        )


if __name__ == "__main__":
    unittest.main()
