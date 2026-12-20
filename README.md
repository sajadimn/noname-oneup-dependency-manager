Dependency Manager Unity Package
===

## Description
Google's External Dependency Manager for Unity (EDM4U, `com.google.external-dependency-manager`) is deprecated; Unity's Package Manager shows it as deprecated. Unity ships its own External Dependency Manager (`com.unity.external-dependency-manager`). Most SDKs (Firebase, GameAnalytics, AppLovin MAX, Google Play, Google Mobile Ads) still depend on Google's package. This package makes Unity's manager the active one, so those SDKs keep resolving their Android and iOS dependencies with no deprecated package in the project.

## Unity versions
- Unity 2022.3 and newer: Unity's manager is used (it needs 2022.3).
- Older Unity: the package does nothing and Google's manager stays.

## How to use
Add this package to `Packages/manifest.json`. On the next Editor load it:
1. saves Unity's manager as the chosen one (`ProjectSettings/ExternalDependencyManagerSettings.json`) and turns off the deprecated "Patch AndroidManifest.xml" setting (`ProjectSettings/GvhProjectSettings.xml`), so no package edits a project's Android manifest;
2. adds `com.unity.external-dependency-manager` 2.2.0 to `Packages/manifest.json` (a version already there is kept);
3. once Unity's manager is installed, copies its stand-in package to `Packages/com.google.external-dependency-manager`. The stand-in takes the place of Google's package, so SDKs that depend on it resolve without Google's copy.

Run it again any time with `OneUp/Dependency Manager/Use Unity External Dependency Manager`.

To go back to Google's manager, use `Assets > External Dependency Manager > Change To Alternative EDM`. Unity saves that choice and this package keeps it.

## Changelog
- 1.0.0: first version.
