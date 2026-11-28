using System.Runtime.InteropServices;


namespace Nep3ArchipelagoClient.src.Data.DatabaseFiles
{
    [StructLayout(LayoutKind.Sequential)]
    public struct PassiveEffekt
    {
        public unsafe int PassiveEffekt1;
        public unsafe int IsActive1;
        public unsafe int Effekt1Unknown;
        public unsafe int PassiveEffekt2; //0x3f2 == hp regen 4%   0x3f5 sp regen
        public unsafe int IsActive2;
        public unsafe int Effekt2Unknown;
        public unsafe int PassiveEffekt3;
        public unsafe int IsActive3;
        public unsafe int Effekt3Unknown;
        public unsafe int PassiveEffekt4;
        public unsafe int IsActive4;
        public unsafe int Effekt4Unknown;
        public unsafe int PassiveEffekt5;
        public unsafe int IsActive5;
        public unsafe int Effekt5Unknown;
    }
}
