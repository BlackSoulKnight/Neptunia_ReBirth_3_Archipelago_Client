using Nep3ArchipelagoClient.MemoryInterface;
using Nep3ArchipelagoClient.Neptunia_2_Data;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.X86;
using System.Runtime.InteropServices;


namespace Nep3ArchipelagoClient.src.Hooks.Rebirth2
{
    //55 8B EC 51 8B 15 ?? ?? ?? ?? 53 66 8B 5D
    internal unsafe class RB2DungeonHooks
    {
        public static List<IAsmHook> _asmHooks = new();

        public static IFunction<AddNewDungeon> _addNewDungeon;

        [Function(CallingConventions.Stdcall)]
        public delegate DungeonSave* AddNewDungeon(ushort dungeonID);

        public static void SetupHooks(IReloadedHooks hooks)
        {
            nuint offset = 0;
            if (FunctionScanner.FindFunction("Add New Dungeon Function", "55 8B EC 51 8B 15 ?? ?? ?? ?? 53 66 8B 5D", out offset))
                _addNewDungeon = hooks.CreateFunction<AddNewDungeon>((int)(Mod.ModuleBase + offset));

        }
    }
}
