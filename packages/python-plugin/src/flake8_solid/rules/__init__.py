"""The rule registry, in catalog order. Codes never change meaning and are never reused."""

from __future__ import annotations

from ..rule import Rule
from . import (
    class_cohesion,
    class_size,
    consistent_override_signature,
    constructor_dependencies,
    depend_on_abstractions,
    max_interface_members,
    no_empty_implementation,
    no_magic_numbers,
    no_magic_strings,
    no_type_switch,
    no_unsupported_override,
)

RULES: tuple[Rule, ...] = (
    class_size.RULE,
    class_cohesion.RULE,
    constructor_dependencies.RULE,
    no_type_switch.RULE,
    no_unsupported_override.RULE,
    consistent_override_signature.RULE,
    max_interface_members.RULE,
    no_empty_implementation.RULE,
    depend_on_abstractions.RULE,
    no_magic_numbers.RULE,
    no_magic_strings.RULE,
)

CONFIG_ERROR_CODE = "SOL000"
"""Reported at the top of a file when `[tool.solid]` or `solid.config.json` cannot be used."""

__all__ = ["CONFIG_ERROR_CODE", "RULES"]
