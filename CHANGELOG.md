# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Initial standalone Provider SDK repository extracted from SmartHopper.
- SDK build, test, release asset, and NuGet trusted-publishing workflows adapted from ghjson-dotnet, using a dedicated SDK strong-name key and a stable major-only assembly version for binary provider compatibility.
- Sample community-provider scaffold validated against the locally packed NuGet package in CI.
- Complete multi-file OpenAI-compatible and custom non-OpenAI sample providers covering settings, models, encoding, decoding, streaming, and batch lifecycle.
