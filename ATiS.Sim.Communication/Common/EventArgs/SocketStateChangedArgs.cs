using System.Net;

namespace ATiS.Sim.Communication
{
    public class SocketStateChangedArgs : SocketArgs
    {
        public SocketStateChangedArgs(EndPoint local, EndPoint remote, bool connected) : base(local, remote)
        {
            Connected = connected;
        }

        public bool Connected { get; }
    }
}
