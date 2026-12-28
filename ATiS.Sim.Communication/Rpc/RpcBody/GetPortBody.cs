using System;
using System.IO;

namespace ATiS.Sim.Communication
{
    internal enum GetPortProtocol
    {
        Tcp = 6,
    }

    internal class GetPortCall : ICallBody
    {
        public GetPortCall()
        {

        }

        public CommonCallBody CommonCall { get; } = new CommonCallBody(CallProgram.Portmap, ProcedureType.GetPort);

        public CallProgram Program { get; } = CallProgram.Vxi11Core;

        private int? _programVersion;
        public int ProgramVersion
        {
            get => _programVersion ?? Program.GetVersion();
            private set => _programVersion = value;
        }

        public GetPortProtocol Protocol { get; } = GetPortProtocol.Tcp;

        public int Port { get; private set; }

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            stream.Position = 4;

            byte[] buffer = CommonCall.ToBytes();
            stream.Write(buffer, 0, buffer.Length);

            buffer = ((int)Program).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = ProgramVersion.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = ((int)Protocol).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Port.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            stream.Position = 0;
            buffer = ((ushort)0x8000).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);
            buffer = ((ushort)(stream.Length - 4)).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            return stream.ToArray();
        }
    }

    internal class GetPortReply : IReplyBody
    {
        public CommonReplyBody CommonReply { get; } = new CommonReplyBody();

        public ushort Port { get; private set; }

        public void FillFromStream(Stream stream)
        {
            CommonReply.FillFromStream(stream);

            byte[] buffer = new byte[4];

            stream.Read(buffer, 0, buffer.Length);
            Port = (ushort)buffer.ToInt32(0, Endianness.Big);
        }
    }
}
