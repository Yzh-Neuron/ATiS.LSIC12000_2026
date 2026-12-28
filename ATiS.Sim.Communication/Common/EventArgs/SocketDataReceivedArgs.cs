
using System.Net;

namespace ATiS.Sim.Communication
{
    public class SocketDataReceivedArgs : SocketArgs
    {
        public byte[] Data { get; }

        public SocketDataReceivedArgs(EndPoint local, EndPoint remote, byte[] data) : base(local, remote)
        {
            Data = data;
        }
    }
}
