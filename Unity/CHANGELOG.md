# Changelog

All notable changes to the Miris SDK Core package are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this package
follows [Semantic Versioning](https://semver.org/spec/v2.0.0.html). While the version is below
1.0.0, a minor version can contain breaking changes; the README's **Upgrading** section explains
how to update your project for each one.

The Package Manager shows a build number, such as `2026.11.44159228274`, rather than the version
below. Builds are numbered in release order, so each version lists the first build that includes
it: your build has every version whose first build is the same or lower. A version keeps gaining
changes until the next one starts, so an early build of a version may not have all of its entries.

## [0.3.0]

First build: `2026.11.44159228274`

### Added

- **GameObject > Miris > Stream** and **Add Component > Miris > Stream** add a Miris Stream, the
  same way dragging an asset from the Asset Browser does.
- `MirisStream.m_viewerKey` sets a viewer key for one stream. When set, it is used instead of the
  controller's, scene's or project's key.
- The `MirisStream` component shows the Miris icon, and its Inspector help button opens the docs.
- The SDK sends usage and performance telemetry to Miris: session lifecycle, timings, errors, and
  camera and stream vitals.
- The README has a Support section.

### Changed

- A GameObject can hold at most one `MirisStream`.
- The package depends only on `com.unity.mathematics`. It no longer pulls in
  `com.unity.nuget.newtonsoft-json` or `com.unity.test-framework`.
- The package manifest has a description, keywords, a documentation link and author details.

### Removed

- **Breaking:** the classes that wrap the native library (`Client`, `Context`, `Scene`,
  `SceneObject` and `SceneChangeTracker`) and some members of `MirisStreamController`,
  `MirisStream` and `AssetManager` are no longer public. See the README's 0.3.0 upgrade notes.
- `UiUtils.InitializeEnumDropdown`, and with it the package's reference to TextMeshPro.

## [0.2.0]

First build: `2026.10.40061261670`

### Changed

- **Breaking:** `MirisStreamController` is no longer a component, and the
  `Miris Stream Controller` prefab is gone. The SDK creates one controller for the application
  the first time a Miris Stream is enabled, and it lasts across scene loads.
- **Breaking:** the viewer key moved from the controller's Inspector to **Miris > Settings**,
  with a project key and an optional per-scene key.
- The **Tools > Miris** menu moved to a top-level **Miris** menu.

See the README's 0.2.0 upgrade notes.

## [0.1.0]

First build: `2026.10.37944980057`

### Changed

- **Breaking:** `MirisStream.Status` is replaced by `MirisStream.GetStatus()`, which returns
  `StreamStatus` (`Unknown`, `Resolving`, `Loading`, `Ready`, `Failed`) from the native stream.
  `IsRendered()` reports whether the stream is drawing.

See the README's 0.1.0 upgrade notes.
