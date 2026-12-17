using System;

namespace Aseprite2Unity.Editor
{
    [Flags]
    public enum HeaderFlags : uint
    {
        HasLayerOpacity = 1,
        HasGroupOpacity = 2,
        LayersHaveUuid = 4,
    }
}
