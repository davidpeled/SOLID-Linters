"""flake8 plugin and CLI that enforce the SOLID design principles."""

from importlib.metadata import PackageNotFoundError, version

try:
    __version__ = version("flake8-solid-principles")
except PackageNotFoundError:  # pragma: no cover - running from a source tree without install
    __version__ = "0.0.0"

__all__ = ["__version__"]
