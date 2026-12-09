using Archipelago.MultiClient.Net.Models;
using Iced.Intel;
using Nep3ArchipelagoClient.Neptunia_Data;
using Nep3ArchipelagoClient.src.Data.DatabaseFiles;
using Newtonsoft.Json.Linq;
using Reloaded.Memory.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Nep3ArchipelagoClient.Neptunia_2_Data
{
    internal class RB2Quests
    {
        public static readonly int[] QuestIDs = Enumerable.Range(1, 112).ToArray();
        public static readonly int[] Colosseum = Enumerable.Range(2000, 69).ToArray(); 
    }
}
