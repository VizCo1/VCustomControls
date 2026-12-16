# Changelog

## [2.0.0]

### Added

- `UserInterfaceGenerator`: a source generator that creates data bags exposing the elements marked with `_` in a UXML file. Works for both Editor and Runtime UI.
- `UserInterfaceGenerator` EditorWindow to regenerate the `.additionalfile` files the source generator needs.
- `VRegion`: a custom control that divides a menu into different regions.
- `VRegionManager`: manages `VRegion` instances.
- `VRegionInitializeEvent`: initializes a region's view with data from its parent view.

### Changed

- `UIManager` now supports pushing and popping views in different cases.
- `UIManager` now works with `VRegion`.
- Samples updated to use the new features.

### Fixed

- Infinite scrolling in `VScrollViewInfinite` no longer breaks when repopulating it after removing all its children.

### Removed

- `VAspectRatio`, since UI Toolkit now supports aspect ratio natively.

## [1.0.0]

### Added

- Initial release with 16 custom components for UI Toolkit.