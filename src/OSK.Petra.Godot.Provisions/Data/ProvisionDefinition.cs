using Godot;
using OSK.Petra.Godot.Primitives.Data;
using System;

namespace OSK.Petra.Godot.Provisions.Data;

/// <summary>
/// Provides a provision definition that describes and provides contextual information in an application
/// </summary>
[Tool]
[GlobalClass]
public partial class ProvisionDefinition : Resource
{
    #region Variables

    [Export]
    private GuidIdentifier? _identifier;

    [Export]
    private string _name = string.Empty;

    [Export]
    private string? _description;

    [Export]
    private Texture2D? _icon { get; set; }

    #endregion

    #region Api

    /// <summary>
    /// The unique provision id
    /// </summary>
    public Guid Id
    {
        get => _identifier ?? throw new InvalidOperationException("The definition has no identifier");
        init { _identifier = new GuidIdentifier(value); }
    }

    /// <summary>
    /// A name for the provision
    /// </summary>
    public string Name => _name;

    /// <summary>
    /// Descriptive information about the provision
    /// </summary>
    public string? Description => _description;

    /// <summary>
    /// An optional icon for the provision
    /// </summary>
    public Texture2D? Icon => _icon;

    #endregion

    #region Constructros

    /// <summary>
    /// Creates a provision definition resource. 
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This constructor exists to work with the godot editor. Using this constructor without initializing the <see cref="Guid"/> to a valid value could cause issues. When constructing this resource outside the inspector, ensure to set a value to this property.</item>
    /// </list>
    /// </remarks>
    public ProvisionDefinition()
    {
    }

    #endregion

    #region Api

    /// <summary>
    /// Creates a  provision that uses this definition
    /// </summary>
    /// <param name="amount">The amount to be given to the provision</param>
    /// <returns>The provision resource</returns>
    public ProvisionResource CreateProvision(float amount)
        => new()
        {
            Definition = this,
            Amount = amount,
        };

    #endregion
}
