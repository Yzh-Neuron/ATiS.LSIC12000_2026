namespace ATiS.Sim.Communication
{
    internal enum ProcedureType
    {
        // Portmap
        GetPort = 3,
        // Vxi-11 Core
        CreateLink = 10,
        DeviceWrite = 11,
        DeviceRead = 12
    }
}
