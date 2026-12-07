using System;

namespace UNANIMATED.Gameplay
{
    [Flags]
    public enum NoteColourType
    {
        None = 0,
        Normal = 1,
        Double = 2,
        Spike = 4,
        Pink = 8,
        All = 15,
    }
}