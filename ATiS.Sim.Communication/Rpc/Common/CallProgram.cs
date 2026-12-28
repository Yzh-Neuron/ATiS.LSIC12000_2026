using System;

namespace ATiS.Sim.Communication
{
    internal enum CallProgram
    {
        Portmap = 100000,
        Vxi11Core = 395183,
    }

    internal static class CallProgramExtension
    {
        private static readonly int[] Versions = { 2, 1 };

        public static int GetVersion(this CallProgram callProgram)
        {
            return callProgram switch
            {
                CallProgram.Portmap => 2,
                CallProgram.Vxi11Core => 1,
                _ => throw new ArgumentOutOfRangeException(nameof(callProgram), callProgram, null)
            };
        }
    }
}
