using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Nep3ArchipelagoClient.Neptunia_2_Data
{
    [StructLayout(LayoutKind.Sequential)]
    public unsafe struct ComboRow
    {
        public unsafe ComboAttack Rush;
        public unsafe ComboAttack Break;
        public unsafe ComboAttack Power;
    }
}
