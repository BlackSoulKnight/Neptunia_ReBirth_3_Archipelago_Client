using System.Runtime.InteropServices;

namespace Nep3ArchipelagoClient.Neptunia_2_Data
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct StatusEffekt
    {
        public unsafe int Effektiveness;
        public unsafe int ActiveTime;
    }
}
