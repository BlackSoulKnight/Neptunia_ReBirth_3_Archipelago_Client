using System.Runtime.InteropServices;

namespace Nep3ArchipelagoClient.Neptunia_2_Data
{
    [StructLayout(LayoutKind.Sequential)]
    public struct PassiveEffekt
    {
        public unsafe int Passive;
        public unsafe int IsActive;
    }
}
