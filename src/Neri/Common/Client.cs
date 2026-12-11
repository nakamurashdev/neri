using System.ComponentModel;
using Terraria.ModLoader.Config;

namespace Neri.Common;

public sealed class ClientSideConfiguration : ModConfig
{
    /// <inheritdoc/> 
    public override ConfigScope Mode => ConfigScope.ClientSide;

    /// <summary>
    ///     Gets or sets a value indicating whether the vanity hat is enabled.
    /// </summary>
    /// <value>
    ///     <see langword="true"/> if the vanity hat is enabled; otherwise, <see langword="false"/>.
    /// </value>
    [DefaultValue(true)]
    public bool EnableHat { get; set; } = true;
}