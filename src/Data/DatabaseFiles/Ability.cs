using System.Runtime.InteropServices;


namespace Nep3ArchipelagoClient.Neptunia_Data
{
    [StructLayout(LayoutKind.Sequential)]
    public struct Ability
    {
        public unsafe int Eigth; //seems to be always the value 8;
        public unsafe int ID; //[0x4]
        public unsafe byte* Name; //[0x8]
        public unsafe byte* Name2; //[0x120] same as Name

    }
}
