using System;
using System.Collections.Generic;

namespace Magaz.Models;

public partial class AudioDevice
{
    public int IdAudioDevice { get; set; }

    public string AudioType { get; set; } = null!;

    public int Power { get; set; }

    public string Connectivity { get; set; } = null!;

    public int ProductId { get; set; }

    public virtual Product Product { get; set; } = null!;
}
