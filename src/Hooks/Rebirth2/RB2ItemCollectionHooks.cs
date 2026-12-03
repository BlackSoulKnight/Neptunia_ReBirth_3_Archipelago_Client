using Nep3ArchipelagoClient.Archipelago;
using Nep3ArchipelagoClient.MemoryInterface;
using Nep3ArchipelagoClient.Neptunia_2_Data;
using Reloaded.Hooks.Definitions;
using Reloaded.Hooks.Definitions.Enums;
using Reloaded.Hooks.Definitions.X86;
using Reloaded.Memory;
using System.Text;

namespace Nep3ArchipelagoClient.Hooks.Rebirth2
{
    public class RB2ItemCollectionHooks
    {
        public static List<IAsmHook> _asmHooks = new();
        static bool allowOrignalLoot => ItemCollectionHooks.allowOrignalLoot;

        public static IReverseWrapper<CollectGatherSpot> _onCollectionGatherSpot;
        public static IReverseWrapper<OnSkipEnemyLoot> _onSkipEnemyLoot;
        public static IFunction<ItemCollectionHooks.AddItemToInventory> _addItemFunction => ItemCollectionHooks._addItemFunction;


        public static void SetupHooks(IReloadedHooks hooks)
        {
            if (hooks == null) return;
            // Game functions
            nuint offset = 0;
            string[] collectGatherSpot = {
                "use32",
                "pushad",
                "pushfd",
                "mov eax,[esp+0x24]",
                "mov ebx,[esp+0x28]",
                $"{hooks.Utilities.GetAbsoluteCallMnemonics(OnCollectGatherSpot, out _onCollectionGatherSpot)}",
                "popfd",
                "popad",
                "mov esi,[ebp-0x240]"
            };
            if (FunctionScanner.FindFunction("Collect Gather", "E8 ?? ?? ?? ?? 8B B5 ?? ?? ?? ?? 83 C4 10 46", out offset))
                _asmHooks.Add(hooks.CreateAsmHook(collectGatherSpot, (int)(Mod.ModuleBase + offset), AsmHookBehaviour.DoNotExecuteOriginal).Activate());


            if (FunctionScanner.FindFunction("Enemy Loot", "83 78 ?? 00 0F 84 ?? ?? ?? ?? E8", out offset))
            {
                string[] enemySkipLoot = {
                "use32",
                "pushad",
                "pushfd",
                $"{hooks.Utilities.GetAbsoluteCallMnemonics(SkipEnemyLoot, out _onSkipEnemyLoot)}",
                "popfd",
                "popad",
            };
                _asmHooks.Add(hooks.CreateAsmHook(enemySkipLoot, (int)(Mod.ModuleBase + offset), AsmHookBehaviour.DoNotExecuteOriginal).Activate());
            }


            string[] removeDungeonCreation = {
                "use32",
                "ret",
            };
            if (FunctionScanner.FindFunction("Create Dungeon", "55 8B EC 53 8B 5D ?? 85 DB 75 ?? 32 C0 5B 5D C3 A1", out offset))
                _asmHooks.Add(hooks.CreateAsmHook(removeDungeonCreation, (int)(Mod.ModuleBase + offset), AsmHookBehaviour.DoNotExecuteOriginal).Activate());

        }

        //determines if an item need to be set in the players inventory
        [Function(new FunctionAttribute.Register[] { FunctionAttribute.Register.eax, FunctionAttribute.Register.ebx }, FunctionAttribute.Register.eax, FunctionAttribute.StackCleanup.Caller)]
        public delegate int CollectGatherSpot(uint item, uint quantity);
        public static unsafe int OnCollectGatherSpot(uint eax, uint ebx)
        {
            Console.WriteLine($"item id:{eax} quantity:{ebx}");
            //non randomized item
            if (allowOrignalLoot)
                _addItemFunction.GetWrapper()(eax, ebx, (char)1);

            return (int)eax;
        }

        //determines if an item need to be set in the players inventory
        [Function(new FunctionAttribute.Register[] { FunctionAttribute.Register.eax}, FunctionAttribute.Register.eax, FunctionAttribute.StackCleanup.Callee)]
        public delegate uint OnSkipEnemyLoot(uint item);
        public static unsafe uint SkipEnemyLoot(uint eax)
        {
            var itemID = Memory.Instance.Read<int>(eax);
            //non randomized item
            Console.WriteLine($"item id:{itemID}");
            if( itemID > (int)ItemIdRanges.Material && itemID < (int)ItemIdRanges.Weapons)
                Memory.Instance.Write<int>(eax-0xC, 0);


            return eax;
        }


    }
}
