using System.Net;

namespace ATiS.Sim.Communication
{
    public class DualUdpDataReceivedArgs : SocketDataReceivedArgs
    {
        public DualUdpDataReceivedArgs(EndPoint local, EndPoint remote, byte code, byte[] data) : base(local, remote, data)
        {
            Code = code;
        }

        public byte Code { get; }
    }
}
