using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Nep3ArchipelagoClient.Neptunia_Data;

namespace Nep3ArchipelagoClient.Neptunia_2_Data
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

    [StructLayout(LayoutKind.Explicit)]
    public unsafe struct Character
    {
        [FieldOffset(0x0)] public unsafe short Form; //0x8120 for Fake purple heart
        [FieldOffset(0x2)] public unsafe short Form2;
        [FieldOffset(0x4)] public unsafe short CharacterID;
        [FieldOffset(0x6)] public unsafe short Type; //1byte
        [FieldOffset(0x8)]  public fixed byte Name[32];
        [FieldOffset(0x28)] public unsafe short CurrentEXP; 
        [FieldOffset(0x2C)] public unsafe byte LevelProgressionID; //1byte
        [FieldOffset(0x2D)] public unsafe byte ShareAlignment; //1byte
        [FieldOffset(0x2E)] public unsafe short Level;
        [FieldOffset(0x30)] public unsafe short MenuIcon;
        [FieldOffset(0x32)] public unsafe short ModelID;
        [FieldOffset(0x34)] public unsafe short VariantID;
        [FieldOffset(0x36)] public unsafe short ViralChangeIntoIDLily1;
        [FieldOffset(0x36)] public unsafe short Lily1;
        [FieldOffset(0x38)] public unsafe short Lily2;
        //[FieldOffset(0x3A)] public unsafe short;
        [FieldOffset(0x3C)] public unsafe short PartnerID; //NEVER be same as one of the other party members
        [FieldOffset(0x3E)] public unsafe short ViralChance; //1byte Help; 2byte Self
        [FieldOffset(0x40)] public unsafe CurrentStats CurrentStats; //only used in battle
        [FieldOffset(0x50)] public unsafe StatSheet Stats; 
        //[FieldOffset(0xA8)] public unsafe int;
        [FieldOffset(0xAC)] public unsafe int WeaponID;
        [FieldOffset(0xB0)] public unsafe int ArmorID;
        [FieldOffset(0xB4)] public unsafe int OrnamentID;
        [FieldOffset(0xB8)] public unsafe int ClothingBodyID;
        [FieldOffset(0xBC)] public unsafe int ClothingHeadID;
        [FieldOffset(0xC0)] public unsafe int CpuCoreID;
        [FieldOffset(0xC4)] public unsafe int CpuHeadID;
        [FieldOffset(0xC8)] public unsafe int CpuBodyID;
        [FieldOffset(0xCC)] public unsafe int CpuShoulderID;
        [FieldOffset(0xD0)] public unsafe int CpuWingID;
        [FieldOffset(0xD4)] public unsafe int CpuLegID;
        [FieldOffset(0xD8)] public unsafe StatusEffekt Poison;
        [FieldOffset(0xE0)] public unsafe StatusEffekt Paralyze;
        [FieldOffset(0xE8)] public unsafe StatusEffekt SkillSeal;
        [FieldOffset(0xF0)] public unsafe StatusEffekt Regen;
        [FieldOffset(0xF8)] public unsafe StatusEffekt Virus;
        [FieldOffset(0x100)] public unsafe StatusEffekt BuffSTR; //Negative value is a debuff
        [FieldOffset(0x108)] public unsafe StatusEffekt BuffVit;
        [FieldOffset(0x110)] public unsafe StatusEffekt BuffINT; 
        [FieldOffset(0x118)] public unsafe StatusEffekt BuffMEN;
        [FieldOffset(0x120)] public unsafe StatusEffekt BuffAGI;
        [FieldOffset(0x128)] public unsafe StatusEffekt BuffTEC;
        [FieldOffset(0x130)] public unsafe StatusEffekt BuffCRIT;
        [FieldOffset(0x138)] public unsafe StatusEffekt BuffLUK;
        [FieldOffset(0x140)] public unsafe StatusEffekt BuffMOV;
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
        [FieldOffset(0x184)] public unsafe CharacterPassiveEffect PassiveEffekt1;
        [FieldOffset(0x190)] public unsafe CharacterPassiveEffect PassiveEffekt2; //0x3f2 == hp regen 4%   0x3f5 sp regen
        [FieldOffset(0x19C)] public unsafe CharacterPassiveEffect PassiveEffekt3;
        [FieldOffset(0x1A8)] public unsafe CharacterPassiveEffect PassiveEffekt4;
        [FieldOffset(0x1B4)] public unsafe CharacterPassiveEffect PassiveEffekt5;
        [FieldOffset(0x1C0)] public unsafe MonsterAttack MobAttack1;
        [FieldOffset(0x1C8)] public unsafe MonsterAttack MobAttack2;
        [FieldOffset(0x1D0)] public unsafe MonsterAttack MobAttack3;
        [FieldOffset(0x1D8)] public unsafe MonsterAttack MobAttack4;
        [FieldOffset(0x1E0)] public unsafe MonsterAttack MobAttack5;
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
        [FieldOffset(0x490)] public unsafe ComboAttackRow ComboRow1;
        [FieldOffset(0x49C)] public unsafe ComboAttackRow ComboRow2;
        [FieldOffset(0x4A8)] public unsafe ComboAttackRow ComboRow3;
        [FieldOffset(0x4B4)] public unsafe ComboAttackRow ComboRow4;
        [FieldOffset(0x4C0)] public unsafe ComboAttackRow ComboRow5; //?
        //[FieldOffset(0x4C0)] public unsafe short;
        //[FieldOffset(0x4C2)] public unsafe short;
        //[FieldOffset(0x4C4)] public unsafe int; //3byte
        //[FieldOffset(0x4C8)] public unsafe int; //3byte
        //[FieldOffset(0x4CC)] public unsafe int;
        //[FieldOffset(0x4D0)] public unsafe int;
        //[FieldOffset(0x4D4)] public unsafe int;
        //[FieldOffset(0x4D8)] public unsafe int;
        [FieldOffset(0x4DC)] public unsafe int GuardPoints;
        [FieldOffset(0x4E0)] public unsafe int ExpReward;
        [FieldOffset(0x4E4)] public unsafe int MoneyReward;
        [FieldOffset(0x4E8)] public unsafe int OverallDropRate;
        [FieldOffset(0x4EC)] public unsafe int DropRate1;
        [FieldOffset(0x4F0)] public unsafe int DropRate2;
        [FieldOffset(0x4F4)] public unsafe int DropRate3;
        [FieldOffset(0x4F8)] public unsafe int EnemyDrop1;
        [FieldOffset(0x4FC)] public unsafe int EnemyDrop2;
        [FieldOffset(0x500)] public unsafe int EnemyDrop3;
        [FieldOffset(0x504)] public unsafe byte* DescriptionPointer;
    }
    
}

