using System.Runtime.InteropServices;

namespace Nep3ArchipelagoClient.Neptunia_2_Data
{
    [StructLayout(LayoutKind.Sequential)]
    public struct SpecialEffekt

    {
        public unsafe ushort Effekt;
        public unsafe short Value;
    }
}
