using System;

namespace UNANIMATED.Gameplay
{
    [Flags]
    public enum LaneOption
    {
        None = 0,
        LowLeft = 1,
        MidLeft = 2,
        TopLeft = 4,
        LowRight = 8,
        MidRight = 16,
        TopRight = 32,
        All = 63,
    }
}