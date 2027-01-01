# OSK.Petra.Provisions

Provides a library that handles provision expense and usage calcuations and validations, as well as refund/recovery from previous provision calculations. This library is useful for a shared
foundation for economy or similar style application requirement.

## Packages

| Package | What it contains |
|---|---|
| `OSK.Petra.Provisions` | The engine-agnostic provision calculations and sets |
| `OSK.Petra.Godot.Provisions` | Resources and nodes to configure provisions in Godot |

## Usage

Developers can access the primary functions of the library by using:
* `ProvisionCalculator`: calculates an expenditure and recovery summary, given a set of provisions and adjustments. This is essential to handling economic related logic
* `IProvisionSet`: represents a fundamental set of provisions. Includes provision management related logic and extensions to hook into the calculator. This data structure can manage economy related math and data storage

## Godot

- `ProvisionDefinition`: a resource that describes a provision, with its id, name, description and icon.
- `ProvisionResource`: a resource with an amount of a provision, which converts to the core `Provision`.
- `ProvisionDefinitionRepository`: a node that holds the definitions of the game, so they can be looked up by id at runtime through
  `IProvisionDefinitionRepository`.

The package doesn't register the repository node with a dependency container. To do that, use the service modules of
[OSK.Petra.Modules](https://github.com/OpenSourceKingdom/OSK.Petra.Modules).

# Documentation
A [Docs Page](https://opensourcekingdom.github.io/OSK.Petra.Provisions/index.html) is available to help with code search

# Contributions and Issues
Any and all contributions are appreciated! Please be sure to follow the branch naming convention OSK-{issue number}-{deliminated}-{branch}-{name} as current workflows rely on it for automatic issue closure. Please submit issues for discussion and tracking using the github issue tracker.
