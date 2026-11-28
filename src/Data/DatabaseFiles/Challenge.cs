using System.Runtime.InteropServices;

namespace Nep3ArchipelagoClient.src.Data.DatabaseFiles
{

    [StructLayout(LayoutKind.Sequential)]
    public unsafe class ChallengeReward
    {
        public unsafe short Type;
        public unsafe short Amount;
    }

    [StructLayout(LayoutKind.Sequential)]
    public unsafe class Challenge
    {
        public unsafe short U1;
        public unsafe short U2;
        public unsafe byte* Name; 
        public unsafe byte* Description;
        public unsafe int Milestone1;
        public unsafe int Milestone2;
        public unsafe int Milestone3;
        public unsafe int Milestone4;
        public unsafe int Milestone5;
        public unsafe int Milestone6;
        public unsafe int Milestone7;
        public unsafe int Milestone8;
        public unsafe ChallengeReward Reward1;
        public unsafe ChallengeReward Reward2;
        public unsafe ChallengeReward Reward3;
        public unsafe ChallengeReward Reward4;
        public unsafe ChallengeReward Reward5;
        public unsafe ChallengeReward Reward6;
        public unsafe ChallengeReward Reward7;
        public unsafe ChallengeReward Reward8;
    }
}
