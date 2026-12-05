using Nep3ArchipelagoClient.src.Data.DatabaseFiles;
using System.Runtime.InteropServices;
using Nep3ArchipelagoClient.Neptunia_Data;

namespace Nep3ArchipelagoClient.Neptunia_3_Data
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ComboAttack
    {
        public short CharacterID;
        public short AttackID;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ComboAttackRow
    {
        public ComboAttack Rush;
        public ComboAttack Break;
        public ComboAttack Power;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct CharacterPassiveEffect
    {
        public int PassiveEffektID;
        public int IsActive;
        public int Unkown;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct MonsterAttack
    {
        public int AttackID;
        public int UsedAmount;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct Character
    {

        public unsafe short Form; //[0x0]   0x8120 for Fake purple heart
        public unsafe short un1; //[0x2]
        public unsafe short CharacterID; //[0x4]
        public unsafe short CharacterIcon; //[0x6]//1byte
        public fixed byte Name[32]; //[0x8]

        public fixed short un2[3]; //[0x28]
        //[FieldOffset(0x28)] public unsafe short; //1byte required for HDD form to show the model
        //[FieldOffset(0x2C)] public unsafe short; //1byte
        //[FieldOffset(0x2D)] public unsafe short; //1byte

        public unsafe short RecommendedLevel; //[0x2E]
        
        public fixed short un3[3]; //[0x30]
        //[FieldOffset(0x30)] public unsafe short;
        //[FieldOffset(0x32)] public unsafe short;
        //[FieldOffset(0x34)] public unsafe short;
        
        public unsafe short ViralChangeIntoID; //[0x36]

        public fixed short un4[3]; //[0x38]
        //[FieldOffset(0x38)] public unsafe short;
        //[FieldOffset(0x3A)] public unsafe short;
        //[FieldOffset(0x3C)] public unsafe short;

        public unsafe short ViralChance; //[0x3E] //first 2 bytes assist chance, last 2 bytes self chance
        // Viral chance =  All Enemy viral assist + self 
        public unsafe CurrentStats CurrentStats; //[0x40]
        public unsafe StatSheet Stats; //[0x40]

        public unsafe int un5;
        public unsafe int un612;
        //[FieldOffset(0xA8)] public unsafe int;
        public unsafe int WeaponID;
        public unsafe int ArmorID;
        public unsafe int OrnamentID;
        public unsafe int ClothingBodyID;
        public unsafe int ClothingHeadID;
        public unsafe int CpuCoreID;
        public unsafe int CpuHeadID;
        public unsafe int CpuBodyID;
        public unsafe int CpuSoulID;
        public unsafe int CpuWingID;
        public unsafe int CpuLegID;

        public unsafe StatusEffekt Poison;
        public unsafe StatusEffekt Paralyze;
        public unsafe StatusEffekt SkillSeal;
        public unsafe StatusEffekt Regen;
        public unsafe StatusEffekt Virus;
        public unsafe StatusEffekt BuffSTR; //Negative value is a debuff
        public unsafe StatusEffekt BuffVit;
        public unsafe StatusEffekt BuffINT;
        public unsafe StatusEffekt BuffMEN;
        public unsafe StatusEffekt BuffAGI;
        public unsafe StatusEffekt BuffTEC;
        public unsafe StatusEffekt BuffCRIT;
        public unsafe StatusEffekt BuffLUK;
        public unsafe StatusEffekt BuffMOV;

        public fixed int un6[10];
        //[FieldOffset(0x148)] public unsafe int;
        //[FieldOffset(0x14C)] public unsafe int;
        //[FieldOffset(0x150)] public unsafe int;
        //[FieldOffset(0x154)] public unsafe int;
        //[FieldOffset(0x158)] public unsafe int;
        //[FieldOffset(0x15C)] public unsafe int;
        //[FieldOffset(0x160)] public unsafe int;
        //[FieldOffset(0x164)] public unsafe int;
        //[FieldOffset(0x168)] public unsafe int;
        //[FieldOffset(0x16C)] public unsafe int;
        //[FieldOffset(0x170)] public unsafe short;
        //[FieldOffset(0x172)] public unsafe short;
        //[FieldOffset(0x174)] public unsafe short;
        //[FieldOffset(0x176)] public unsafe short;
        //[FieldOffset(0x178)] public unsafe short;
        //[FieldOffset(0x17A)] public unsafe short;
        //[FieldOffset(0x17C)] public unsafe short;
        //[FieldOffset(0x17E)] public unsafe short;
        //[FieldOffset(0x180)] public unsafe short;
        //[FieldOffset(0x182)] public unsafe short;

        public unsafe CharacterPassiveEffect PassiveEffekt1;
        public unsafe CharacterPassiveEffect PassiveEffekt2; //0x3f2 == hp regen 4%   0x3f5 sp regen
        public unsafe CharacterPassiveEffect PassiveEffekt3;
        public unsafe CharacterPassiveEffect PassiveEffekt4;
        public unsafe CharacterPassiveEffect PassiveEffekt5;
        public unsafe MonsterAttack MobAttack1;
        public unsafe MonsterAttack MobAttack2;
        public unsafe MonsterAttack MobAttack3;
        public unsafe MonsterAttack MobAttack4;
        public unsafe MonsterAttack MobAttack5;
        public fixed int un7[170];
        //[FieldOffset(0x1E8)] public unsafe int;
        //[FieldOffset(0x1EC)] public unsafe int;
        //[FieldOffset(0x1F0)] public unsafe int;
        //[FieldOffset(0x1F4)] public unsafe int;
        //[FieldOffset(0x1F8)] public unsafe int;
        //[FieldOffset(0x1FC)] public unsafe int;
        //[FieldOffset(0x200)] public unsafe int;
        //[FieldOffset(0x204)] public unsafe int;
        //[FieldOffset(0x208)] public unsafe int;
        //[FieldOffset(0x20C)] public unsafe int;
        //[FieldOffset(0x210)] public unsafe int;
        //[FieldOffset(0x214)] public unsafe int;
        //[FieldOffset(0x218)] public unsafe int;
        //[FieldOffset(0x21C)] public unsafe int;
        //[FieldOffset(0x220)] public unsafe int;
        //[FieldOffset(0x224)] public unsafe int;
        //[FieldOffset(0x228)] public unsafe int;
        //[FieldOffset(0x22C)] public unsafe int;
        //[FieldOffset(0x230)] public unsafe int;
        //[FieldOffset(0x234)] public unsafe int;
        //[FieldOffset(0x238)] public unsafe int;
        //[FieldOffset(0x23C)] public unsafe int;
        //[FieldOffset(0x240)] public unsafe int;
        //[FieldOffset(0x244)] public unsafe int;
        //[FieldOffset(0x248)] public unsafe int;
        //[FieldOffset(0x24C)] public unsafe int;
        //[FieldOffset(0x250)] public unsafe int;
        //[FieldOffset(0x254)] public unsafe int;
        //[FieldOffset(0x258)] public unsafe int;
        //[FieldOffset(0x25C)] public unsafe int;
        //[FieldOffset(0x260)] public unsafe int;
        //[FieldOffset(0x264)] public unsafe int;
        //[FieldOffset(0x268)] public unsafe int;
        //[FieldOffset(0x26C)] public unsafe int;
        //[FieldOffset(0x270)] public unsafe int;
        //[FieldOffset(0x274)] public unsafe int;
        //[FieldOffset(0x278)] public unsafe int;
        //[FieldOffset(0x27C)] public unsafe int;
        //[FieldOffset(0x280)] public unsafe int;
        //[FieldOffset(0x284)] public unsafe int;
        //[FieldOffset(0x288)] public unsafe int;
        //[FieldOffset(0x28C)] public unsafe int;
        //[FieldOffset(0x290)] public unsafe int;
        //[FieldOffset(0x294)] public unsafe int;
        //[FieldOffset(0x298)] public unsafe int;
        //[FieldOffset(0x29C)] public unsafe int;
        //[FieldOffset(0x2A0)] public unsafe int;
        //[FieldOffset(0x2A4)] public unsafe int;
        //[FieldOffset(0x2A8)] public unsafe int;
        //[FieldOffset(0x2AC)] public unsafe int;
        //[FieldOffset(0x2B0)] public unsafe int;
        //[FieldOffset(0x2B4)] public unsafe int;
        //[FieldOffset(0x2B8)] public unsafe int;
        //[FieldOffset(0x2BC)] public unsafe int;
        //[FieldOffset(0x2C0)] public unsafe int;
        //[FieldOffset(0x2C4)] public unsafe int;
        //[FieldOffset(0x2C8)] public unsafe int;
        //[FieldOffset(0x2CC)] public unsafe int;
        //[FieldOffset(0x2D0)] public unsafe int;
        //[FieldOffset(0x2D4)] public unsafe int;
        //[FieldOffset(0x2D8)] public unsafe int;
        //[FieldOffset(0x2DC)] public unsafe int;
        //[FieldOffset(0x2E0)] public unsafe int;
        //[FieldOffset(0x2E4)] public unsafe int;
        //[FieldOffset(0x2E8)] public unsafe int;
        //[FieldOffset(0x2EC)] public unsafe int;
        //[FieldOffset(0x2F0)] public unsafe int;
        //[FieldOffset(0x2F4)] public unsafe int;
        //[FieldOffset(0x2F8)] public unsafe int;
        //[FieldOffset(0x2FC)] public unsafe int;
        //[FieldOffset(0x300)] public unsafe int;
        //[FieldOffset(0x304)] public unsafe int;
        //[FieldOffset(0x308)] public unsafe int;
        //[FieldOffset(0x30C)] public unsafe int;
        //[FieldOffset(0x310)] public unsafe int;
        //[FieldOffset(0x314)] public unsafe int;
        //[FieldOffset(0x318)] public unsafe int;
        //[FieldOffset(0x31C)] public unsafe int;
        //[FieldOffset(0x320)] public unsafe int;
        //[FieldOffset(0x324)] public unsafe int;
        //[FieldOffset(0x328)] public unsafe int;
        //[FieldOffset(0x32C)] public unsafe int;
        //[FieldOffset(0x330)] public unsafe int;
        //[FieldOffset(0x334)] public unsafe int;
        //[FieldOffset(0x338)] public unsafe int;
        //[FieldOffset(0x33C)] public unsafe int;
        //[FieldOffset(0x340)] public unsafe int;
        //[FieldOffset(0x344)] public unsafe int;
        //[FieldOffset(0x348)] public unsafe int;
        //[FieldOffset(0x34C)] public unsafe int;
        //[FieldOffset(0x350)] public unsafe int;
        //[FieldOffset(0x354)] public unsafe int;
        //[FieldOffset(0x358)] public unsafe int;
        //[FieldOffset(0x35C)] public unsafe int;
        //[FieldOffset(0x360)] public unsafe int;
        //[FieldOffset(0x364)] public unsafe int;
        //[FieldOffset(0x368)] public unsafe int;
        //[FieldOffset(0x36C)] public unsafe int;
        //[FieldOffset(0x370)] public unsafe int;
        //[FieldOffset(0x374)] public unsafe int;
        //[FieldOffset(0x378)] public unsafe int;
        //[FieldOffset(0x37C)] public unsafe int;
        //[FieldOffset(0x380)] public unsafe int;
        //[FieldOffset(0x384)] public unsafe int;
        //[FieldOffset(0x388)] public unsafe int;
        //[FieldOffset(0x38C)] public unsafe int;
        //[FieldOffset(0x390)] public unsafe int;
        //[FieldOffset(0x394)] public unsafe int;
        //[FieldOffset(0x398)] public unsafe int;
        //[FieldOffset(0x39C)] public unsafe int;
        //[FieldOffset(0x3A0)] public unsafe int;
        //[FieldOffset(0x3A4)] public unsafe int;
        //[FieldOffset(0x3A8)] public unsafe int;
        //[FieldOffset(0x3AC)] public unsafe int;
        //[FieldOffset(0x3B0)] public unsafe int;
        //[FieldOffset(0x3B4)] public unsafe int;
        //[FieldOffset(0x3B8)] public unsafe int;
        //[FieldOffset(0x3BC)] public unsafe int;
        //[FieldOffset(0x3C0)] public unsafe int;
        //[FieldOffset(0x3C4)] public unsafe int;
        //[FieldOffset(0x3C8)] public unsafe int;
        //[FieldOffset(0x3CC)] public unsafe int;
        //[FieldOffset(0x3D0)] public unsafe int;
        //[FieldOffset(0x3D4)] public unsafe int;
        //[FieldOffset(0x3D8)] public unsafe int;
        //[FieldOffset(0x3DC)] public unsafe int;
        //[FieldOffset(0x3E0)] public unsafe int;
        //[FieldOffset(0x3E4)] public unsafe int;
        //[FieldOffset(0x3E8)] public unsafe int;
        //[FieldOffset(0x3EC)] public unsafe int;
        //[FieldOffset(0x3F0)] public unsafe int;
        //[FieldOffset(0x3F4)] public unsafe int;
        //[FieldOffset(0x3F8)] public unsafe int;
        //[FieldOffset(0x3FC)] public unsafe int;
        //[FieldOffset(0x400)] public unsafe int;
        //[FieldOffset(0x404)] public unsafe int;
        //[FieldOffset(0x408)] public unsafe int;
        //[FieldOffset(0x40C)] public unsafe int;
        //[FieldOffset(0x410)] public unsafe int;
        //[FieldOffset(0x414)] public unsafe int;
        //[FieldOffset(0x418)] public unsafe int;
        //[FieldOffset(0x41C)] public unsafe int;
        //[FieldOffset(0x420)] public unsafe int;
        //[FieldOffset(0x424)] public unsafe int;
        //[FieldOffset(0x428)] public unsafe int;
        //[FieldOffset(0x42C)] public unsafe int;
        //[FieldOffset(0x430)] public unsafe int;
        //[FieldOffset(0x434)] public unsafe int;
        //[FieldOffset(0x438)] public unsafe int;
        //[FieldOffset(0x43C)] public unsafe int;
        //[FieldOffset(0x440)] public unsafe int;
        //[FieldOffset(0x444)] public unsafe int;
        //[FieldOffset(0x448)] public unsafe int;
        //[FieldOffset(0x44C)] public unsafe int;
        //[FieldOffset(0x450)] public unsafe int;
        //[FieldOffset(0x454)] public unsafe int;
        //[FieldOffset(0x458)] public unsafe int;
        //[FieldOffset(0x45C)] public unsafe int;
        //[FieldOffset(0x460)] public unsafe int;
        //[FieldOffset(0x464)] public unsafe int;
        //[FieldOffset(0x468)] public unsafe int;
        //[FieldOffset(0x46C)] public unsafe int;
        //[FieldOffset(0x470)] public unsafe int;
        //[FieldOffset(0x474)] public unsafe int;
        //[FieldOffset(0x478)] public unsafe int;
        //[FieldOffset(0x47C)] public unsafe int;
        //[FieldOffset(0x480)] public unsafe int;
        //[FieldOffset(0x484)] public unsafe int;
        //[FieldOffset(0x488)] public unsafe int;
        //[FieldOffset(0x48C)] public unsafe int;

        public unsafe ComboAttackRow ComboRow1;
        public unsafe ComboAttackRow ComboRow2;
        public unsafe ComboAttackRow ComboRow3;
        public unsafe ComboAttackRow ComboRow4;

        public fixed short un8[2];
        //[FieldOffset(0x4C0)] public unsafe short;
        //[FieldOffset(0x4C2)] public unsafe short;

        public fixed int un9[6];
        //[FieldOffset(0x4C4)] public unsafe int; //3byte
        //[FieldOffset(0x4C8)] public unsafe int; //3byte

        //[FieldOffset(0x4CC)] public unsafe int;
        //[FieldOffset(0x4D0)] public unsafe int;
        //[FieldOffset(0x4D4)] public unsafe int;
        //[FieldOffset(0x4D8)] public unsafe int;

        public unsafe int GuardPoints;
        public unsafe int ExpReward;
        public unsafe int MoneyReward;
        public unsafe int OverallDropRate;
        public unsafe int DropRate1;
        public unsafe int DropRate2;
        public unsafe int DropRate3;
        public unsafe int EnemyDrop1;
        public unsafe int EnemyDrop2;
        public unsafe int EnemyDrop3;

        public unsafe int un11;
        //[FieldOffset(0x514)] public unsafe int;
        
        public unsafe int* EndOfDatabase;

    }

}

