using System;
using System.Net;

namespace ATiS.Sim.Communication
{
    public class SocketArgs : EventArgs
    {
        public EndPoint LocalEndPoint { get; }

        public EndPoint RemoteEndPoint { get; }

        public SocketArgs(EndPoint local, EndPoint remote)
        {
            LocalEndPoint = local;
            RemoteEndPoint = remote;
        }
    }
}
