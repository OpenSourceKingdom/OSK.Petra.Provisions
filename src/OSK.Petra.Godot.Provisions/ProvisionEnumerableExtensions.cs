using OSK.Petra.Godot.Provisions.Data;
using OSK.Petra.Provisions;
using OSK.Petra.Provisions.Models;
using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Godot.Provisions;

public static class ProvisionEnumerableExtensions
{
    /// <summary>
    /// Convert an enumeration of <see cref="ProvisionResource"/> into an enumerable of <see cref="Provision"/>
    /// </summary>
    /// <param name="resources">The provisions to convert</param>
    /// <returns>The converted enumerable</returns>
    public static IEnumerable<Provision> ToProvisions(this IEnumerable<ProvisionResource> resources)
        => resources.Select(p => p.ToProvision());

    /// <summary>
    /// Convert an enumeration of <see cref="ProvisionResource"/> into a <see cref="ProvisionSet"/>
    /// </summary>
    /// <param name="resources">The provisions to include in the set</param>
    /// <returns>The converted provision set</returns>
    public static ProvisionSet ToProvisionSet(this IEnumerable<ProvisionResource> resources)
        => [.. resources.ToProvisions()];
}
