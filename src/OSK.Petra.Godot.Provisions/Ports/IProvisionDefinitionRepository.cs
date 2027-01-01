using OSK.Petra.Godot.Provisions.Data;
using System;

namespace OSK.Petra.Godot.Provisions.Ports;

/// <summary>
/// A repository capable of handling Provision definitions
/// </summary>
public interface IProvisionDefinitionRepository
{
    /// <summary>
    /// Gets a provision definition by id
    /// </summary>
    /// <param name="id">The id of the definition</param>
    /// <returns>The definition, if found</returns>
    ProvisionDefinition? GetDefinition(Guid id);
}
