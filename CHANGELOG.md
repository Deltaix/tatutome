# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- Added a utils class to hold constants, enums and widely used functions.
- Added a `Weekday` enum and helper methods to read its name and get the next day.
- Added a new `StartClip` method in `AudioMixerController` to start playing a clip.
- Added a `StatsManager` to track personality, skills and attraction stats, also setting guards for upper and lower bounds.
- Added flags to check game events e.g. Has the player met X? Has the player gifted Y to Z?
- Added a `YarnCommands` script to hold all the commands needed.
- Added a notification system to be able to track more than one notification at a time and more data like sender or notification title.
- Added a new controller for animations so `UIManager` is less crowded, aiming to deprecate `AnimatedUIController`.
- Added tags managing to differentiate nodes.
- Added a `MapController` to handle which locations should be shown in map and what the buttons do.
- Added a `FlagsController` to keep track of events.

### Changed

- Replaced `currentTime` from a boolean to a enum with values `Day` and `Night` to improve readability.
- First yarn node of the day is now loading searching the code `DayStartXX` for simplicity and standardization.
- Major `UIManager` overhaul, made simpler and more modular to avoid coupling and unnecessary variables.
- Reworked first day start up to a more legible and simpler version.
- All singleton controllers have been cleaned up to follow the same pattern and deleted `static` methods.
- Simplified yarn scripts with the new commands and moved them to `YarnCommands` instead of `DialogueManager`.
- Moved background change responsibility from `BedroomController` to `UIManager`.

### Removed

### Fixed

- Fixed a visual bug where UI was appearing sooner than expected.
- Fixed a minor bug where the "Day/Time" corner was taking more time to appear than expected.
- Now the minigame sprites properly render when passing through another one, instead of passing just "over" or "under".
- Fixed a breaking bug that stopped the minigame if you went up to an empty table.

## Previous Releases

- [v0.4.0](Releases/v0.4.0.md)
- [v0.3.0](Releases/v0.3.0.md)
- [v0.2.0](Releases/v0.2.0.md)
- [v0.1.0](Releases/v0.1.0.md)
