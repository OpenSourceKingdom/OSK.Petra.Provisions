using Godot;
using OSK.Petra.Provisions;
using OSK.Petra.Provisions.Models;
using System;

namespace OSK.Petra.Godot.Provisions.Data;

/// <summary>
/// A provision based data object that is usable via the godot inspector and can be created using a <see cref="ProvisionDefinition"/>
/// </summary>
[Tool]
[GlobalClass]
public partial class ProvisionResource: Resource
{
    #region Variables

    [Export]
    private ProvisionDefinition? _definition;

    [Export]
    private float _amount;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a provision resource. 
    /// </summary>
    /// <remarks>
    /// 💡Notes:
    /// <list type="bullet">
    /// <item>This constructor exists to work with the godot editor. Using this constructor without initializing the <see cref="Definition"/> property will cause errors! When constructing this resource outside the inspector, ensure to set a value to this property.</item>
    /// </list>
    /// </remarks>
    public ProvisionResource()
    {

    }

    #endregion

    #region Api

    /// <summary>
    /// Gets the unique id for the provision
    /// </summary>
    public Guid Id
        => Definition.Id;

    /// <summary>
    /// The definition the provision references
    /// </summary>
    public ProvisionDefinition Definition
    {
        get => _definition ?? throw new InvalidOperationException("The provision has no definition.");
        init => _definition = value;
    }

    /// <summary>
    /// The amount of the provision
    /// </summary>
    public float Amount
    {
        get => _amount;
        init => _amount = value;
    }

    #endregion

    #region Helpers

    /// <summary>
    /// Creates a provision that can be used with the <see cref="ProvisionCalculator"/>
    /// </summary>
    /// <returns></returns>
    public Provision ToProvision()
        => new(Definition.Id, _amount);

    #endregion
}
