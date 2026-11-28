using Nep3ArchipelagoClient.Archipelago;
using Nep3ArchipelagoClient.Hooks;
using Nep3ArchipelagoClient.Hooks.Rebirth3;
using Nep3ArchipelagoClient.MemoryInterface;
using Nep3ArchipelagoClient.Neptunia_3_Data;
using Reloaded.Memory;
namespace Nep3ArchipelagoClient
{
    internal class RB3SaveGame:SaveGame
    {
        static Memory memory = Memory.Instance;
        Inventory Inventory;
        nuint StellaDungeonBestOffset = 0xBEA3C;
        nuint StellaDungeonCurrentRunBestOffset = 0xD765C;
        public RB3SaveGame()
        {
            Inventory = new RB3Inventory(this);
            APSaveLocation = 0x103B0;
            PlanOffset = 0x1e1fc;
            EventFlagOffset = 0x91C;
            base.Options = new RB3Options();
            Events = new Events();
        }
        public int CurrentItemCount()
        {
            return memory.Read<int>(SaveGamePointer + 0xC7CC);
        }
        public override int CurrentDungeon()
        {
            return memory.Read<int>(SaveGamePointer - 0x1EA8FA);
        }
        public override bool WorldStateInDungeon()
        {
            return Memory.Instance.Read<byte>(WorldStatePointer + 0x150) == 7;
        }

        public override void SetWorldState(byte state)
        {
            Memory.Instance.Write<byte>(WorldStatePointer + 0x150, state);
        }

        protected override void DoSetupSaveFile()
        {
            if (!IsInit && (memory.Read<byte>(SaveGamePointer + 0x91C) & 1 << 4) > 0)
            {
                memory.Write<byte>(SaveGamePointer + APSaveLocation - 17, 1);
                SetupAllNations();
                InitGear();
                UnlockStuff();
                var startchar = Mod.APClient.GetStartingCharacter();
                AddPartyMember(startchar);
                if(startchar != (int)CharacterId.nepgear)
                    RemovePartyMember((int)CharacterId.nepgear);
                RemovePartyMember((int)CharacterId.neptune);
                //StellaDungeon();
                //DeleteChap0Flags();
                //debug stuff
                Test_Quest();
#if DEBUG
                Test_Characters();
                Test_Unlocks();
                Test_CharacterStruct();
                Test_End();
#endif
            }
        }

        private void Test_Quest()
        {
            nuint questPointer = SaveGamePointer + 0xb1674;
            short numberOfQuest = 200;
            for(short i = 2; i< numberOfQuest; i++)
            {
                RB3QuestHooks._addNewQuest.GetWrapper()(i);
            }
        }

        public void SetupAllNations()
        {
            var worldMapThing = memory.Read<byte>(SaveGamePointer + 0xE04);
            worldMapThing |= 1 << 4;
            memory.Write<byte>(SaveGamePointer + 0xE04, worldMapThing);
            memory.Write<byte>(SaveGamePointer + 0xfe44, 9);
            memory.Write<byte>(SaveGamePointer + 0x6DC, 1);

            var firstItemAt = SaveGamePointer + 0xfe48 + 6;
            var target = SaveGamePointer + 0xfe48 + 6 * 9;
            byte nationIdx = 1;
            for (var item = SaveGamePointer + 0xfe48+6; item < target; item += 6)
            {
                memory.Write<byte>(item, 0x0A);
                memory.Write<byte>(item + 1, 0x01);
                memory.Write<byte>(item + 2, nationIdx);
                nationIdx++;
            }
            AddDungeon(1);
            
        }

        public override void AddDungeon(short dungeonId)
        {
            if (dungeonId == 66) return;
            var dungeonListLength = memory.Read<byte>(SaveGamePointer + 0x103b0);
            var writeInto = SaveGamePointer + (nuint)(0x103b4 + 0x203c * dungeonListLength);
            memory.Write<byte>(writeInto, 0x0F);
            memory.Write<short>(writeInto + 2, dungeonId);
            var nation = ObjectToNation.GetDungeonNation(dungeonId);
            memory.Write<byte>(writeInto + 4, (byte) nation); // 1 needs to replaced soonish for the nation id
            memory.Write<byte>(SaveGamePointer + 0x103b0, ++dungeonListLength);

        }
        public void test()
        {
            Memory memory = Memory.Instance;
            UIntPtr jmpCounter = SaveGamePointer + 0xE88;
            Console.WriteLine($"Base:{Mod.ModuleBase} Inventory:{SaveGamePointer} JumpCounter:{0xE88} Result:{jmpCounter}");
            Console.WriteLine(Memory.Instance.Read<uint>(Mod.ModuleBase + 0x4F6ED8));

            Console.WriteLine($"Inventory size = {memory.Read<int>(SaveGamePointer+0xC7CC)}");
            Console.WriteLine($"Jump Count = {memory.Read<int>(jmpCounter)}");

        }
        public void SetTrueEndFlag()
        {
            Events.AddEvent(1013);
        }
        public unsafe override void AddPartyMember(int characterID)
        {
            CharacterHooks._addNewCharacter.GetWrapper()((uint)characterID);
            var character = (Character*)CharacterHooks.GetCharacter(characterID);
            if (character == null) return;
            character->ArmorID = 1632;
        }

        public override void RemovePartyMember(int characterId) => CharacterHooks._removePartyMember.GetWrapper()(characterId);

        public override void ShowCharacter(int characterId)
        {
            var characterPoint = CharacterHooks._findCharacter.GetWrapper()(characterId);
            if (characterPoint == 0) return;
            var currentVal = memory.Read<byte>(characterPoint);
            currentVal &= 0xff - 0x80;
            memory.Write<byte>(characterPoint, currentVal);
        }
        public void UnlockStuff()
        {
            var flagPionter = CharacterHooks._findCharacter.GetWrapper()(1); // getNeptune save pointer
            flagPionter -= 305; // move to the flags
            for (nuint i = 0; i < 6; i++)
            {
                memory.Write<byte>(flagPionter + i, 0xFF);
                memory.Write<byte>(flagPionter + i + 17, 0xFF);
            }
            for (short i = 1; i < 10; i++)
                if (i == 6) continue;
                else UnlockCity(i);
            if (PlanHooks.ReadPlan(53) == 1)
                PlanHooks.FrocePlan(53, PlanFlags.Build);
            PlanHooks.FrocePlan(9, PlanFlags.Active);
            PlanHooks.FrocePlan(14, PlanFlags.Active);
            PlanHooks.FrocePlan(2032,PlanFlags.Found);
            PlanHooks.EnablePlan(2032);
            AddDungeon(302);
            Inventory.AddItem(241, 1);
            Inventory.AddItem(244, 1);
            Inventory.AddItem(701, 99);
            Inventory.AddItem(729, 99);
        }
        public void DeleteChap0Flags()
        {
            memory.Write<byte>(SaveGamePointer + 0x91C, 0);
            memory.Write<byte>(SaveGamePointer + 0x91D, 0);
            memory.Write<byte>(SaveGamePointer + 0x91E, 0);
        }

        public void Test_Characters()
        {
            for(int i = 1;i < 25; i++)
            {
                AddPartyMember(i);
            }
        }
        public void Test_Unlocks()
        {
            foreach(int character in Enum.GetValues(typeof(CharacterId)))
            {
                for(int i  = 0; i<10;i ++)
                    Neptunia_Data.ProgressiveGear.ProgressiveGears[character].IncreaseGearTier();
                if (character == 11)
                    continue;
                AddPartyMember(character);
            }
            foreach(var dungeon in ObjectToNation.DungeonLink.Keys)
                AddDungeon(dungeon);
        }
        public unsafe void Test_CharacterStruct()
        {
            var character = (Character*)CharacterHooks.GetCharacter((int)CharacterId.blanc);
            if (character == null)
                Console.WriteLine("No Character data");
            else
                Console.WriteLine(character->Stats.MaxHP);
        }
        public void Test_End()
        {
            SetTrueEndFlag();
        }


        public void StellaDungeon()
        {
            PlanHooks.FrocePlan(21, PlanFlags.Active);
            PlanHooks.FrocePlan(51, PlanFlags.Active);
            PlanHooks.FrocePlan(52, PlanFlags.Active);

            Inventory.AddItem(797, 99);
            Inventory.AddItem(803, 99);
            Inventory.AddItem(825, 99);
            Inventory.AddItem(791, 99);
            Inventory.AddItem(865, 99);
            Inventory.AddItem(761, 99);
            Inventory.AddItem(761, 99);
            Inventory.AddItem(801, 99);
            Inventory.AddItem(801, 99);
            Inventory.AddItem(754, 99);
            Inventory.AddItem(893, 99);
            Inventory.AddItem(750, 99);
            Inventory.AddItem(829, 99);
            Inventory.AddItem(901, 99);
            Inventory.AddItem(914, 99);
            Inventory.AddItem(756, 99);
            Inventory.AddItem(795, 99);
            Inventory.AddItem(871, 99);
            Inventory.AddItem(874, 99);
            Inventory.AddItem(935, 99);
            Inventory.AddItem(1058, 99);
            Inventory.AddItem(762, 99);
            Inventory.AddItem(915, 99);
            Inventory.AddItem(861, 99);
        }

        protected override void _CheckUnlockGoalCondition()
        {
            bool pudding = Inventory.FindItem(203, out int _);
            bool syringe = Inventory.FindItem(204, out int _);
            bool notebook = Inventory.FindItem(205, out int _);
            bool doll = Inventory.FindItem(206, out int _);
            bool drawing = Inventory.FindItem(210, out int _);
            if (pudding && syringe && notebook && doll && drawing)
            {
                SetTrueEndFlag();
            }
        }
        public override bool GoalAchieved(long APLocation) => APLocation == APClient.EnemyBaseID + 1042;

        public override void UnlockCity(short cityId)
        {
            nuint CitySlotsOffset = 0xFEA8;
            var cityLength = memory.Read<byte>(SaveGamePointer + CitySlotsOffset);
            var writeInto = SaveGamePointer + CitySlotsOffset + 0x04 + (nuint)(0x8 * cityLength);
            memory.Write<byte>(writeInto, 0x0F);
            memory.Write<short>(writeInto + 2, cityId);
            memory.Write<byte>(writeInto + 4, (byte)ObjectToNation.GetCityNation(cityId));
            memory.Write<byte>(SaveGamePointer + CitySlotsOffset, ++cityLength);
        }
    }
}
