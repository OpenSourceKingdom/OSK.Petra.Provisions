using Godot;
using OSK.Petra.Godot.Provisions.Data;
using OSK.Petra.Godot.Provisions.Ports;
using System;
using System.Linq;

namespace OSK.Petra.Godot.Provisions.Scripts;

/// <summary>
/// An implementation of the definition repository for Godot
/// </summary>
[Tool]
[GlobalClass]
public partial class ProvisionDefinitionRepository : Node, IProvisionDefinitionRepository
{
    #region Variables

    [Export]
    private ProvisionDefinition[]? _provisions;

    #endregion

    #region Godot Overrides

    /// <inheritdoc/>
    public override string[] _GetConfigurationWarnings()
    {
        if (_provisions is null)
        {
            return ["A provision list must be assigned to this resource."];
        }
        if (_provisions.Any(p => p is null))
        {
            return ["A provision list should not be assigned a null resource."];
        }

        return [];
    }

    #endregion

    #region IProvisionDefinitionRepository

    /// <inheritdoc/>
    public ProvisionDefinition? GetDefinition(Guid id)
        => _provisions?.FirstOrDefault(definition => definition.Id == id);

    #endregion
}
