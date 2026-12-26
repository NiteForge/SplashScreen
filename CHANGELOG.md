# Changelog

All notable changes to **SplashScreen Reforged** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- **Reforged Edition (`v2.42.0`)**: Extracted into a standalone NiteForge repository with modern SDK-style `net462` build, `build.ps1` local sync & `.pext` packager, GitHub Actions CI, and NiteForge Reforged branding.
### Fixed
- **Dual-Monitor Fix (#541)**: Positioned borderless splash windows on Playnite's active monitor before maximizing so splash screens no longer jump to Monitor 1 on multi-monitor setups.
- **Cross-Thread WPF `MediaElement` Crash**: Moved `MediaEnded`/`MediaFailed` event unsubscription from the `ActivateGlobalProgress` background thread back onto the UI thread.
- **Null-Safety, Deadlock Prevention & Cleanup**: Guarded `SkipSplash` and `SplashWindowClosed` against null references, added a 3-minute safety timeout on `videoWaitHandle.WaitOne()`, released mouse capture on close, and added `Dispose()` to stop timers and dispose `EventWaitHandle`.

### Removed
- Removed 12 unused/dead files (`SplashScreen.sln`, `app.xaml`, and unused `Shared/PluginsCommon` utilities & native P/Invokes).