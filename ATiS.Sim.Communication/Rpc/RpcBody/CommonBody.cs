using System;
using System.IO;

namespace ATiS.Sim.Communication
{
    internal abstract class CommonBody
    {
        public int Xid { get; set; }
    }

    internal class CommonCallBody : CommonBody
    {
        private const int RpcVersion = 2;

        public CommonCallBody()
        {
            Version = RpcVersion;
            Credentials = OpaqueAuth.Empty;
            Verififer = OpaqueAuth.Empty;
        }

        public CommonCallBody(CallProgram program, ProcedureType procedure) : this()
        {
            Program = program;
            Procedure = procedure;
        }

        public int Version { get; }

        public CallProgram Program { get; }

        private int? _programVersion;
        public int ProgramVersion
        {
            get => _programVersion ?? Program.GetVersion();
            private set => _programVersion = value;
        }

        public ProcedureType Procedure { get; }

        public OpaqueAuth Credentials { get; }

        public OpaqueAuth Verififer { get; }

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            byte[] buffer = Xid.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = ((int)MessageType.Call).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Version.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = ((int)Program).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = ProgramVersion.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = ((int)Procedure).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Credentials.ToBytes();
            stream.Write(buffer, 0, buffer.Length);

            buffer = Verififer.ToBytes();
            stream.Write(buffer, 0, buffer.Length);

            return stream.ToArray();
        }
    }

    internal class CommonReplyBody : CommonBody
    {
        public MessageType MessageType { get; set; }

        public ReplyState State { get; set; }

        public OpaqueAuth Verifier { get; set; }

        public int ConcretStateCode { get; set; }

        public void FillFromStream(Stream stream)
        {
            byte[] buffer = new byte[4];
            stream.Read(buffer, 0, buffer.Length);
            Xid = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            MessageType = (MessageType)buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            State = (ReplyState)buffer.ToInt32(0, Endianness.Big);

            Verifier = new OpaqueAuth();
            Verifier.FillFromStream(stream);

            stream.Read(buffer, 0, buffer.Length);
            ConcretStateCode = buffer.ToInt32(0, Endianness.Big);
        }
    }
}
