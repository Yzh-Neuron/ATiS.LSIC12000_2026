using System;
using System.IO;
using System.Text;

namespace ATiS.Sim.Communication
{
    internal class DeviceWriteCall : ICallBody
    {
        public DeviceWriteCall(int linkId, string cmd)
        {
            LinkId = linkId;
            Command = cmd + (char)0x0A;
        }

        public CommonCallBody CommonCall { get; } = new CommonCallBody(CallProgram.Vxi11Core, ProcedureType.DeviceWrite);

        public int LinkId { get; }

        public int Timeout { get; set; } = 2000;

        public int LockTimeout { get; set; }

        public int Flags { get; set; } = 0x8;

        public string Command { get; }

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            stream.Position = 4;

            byte[] buffer = CommonCall.ToBytes();
            stream.Write(buffer, 0, buffer.Length);

            buffer = LinkId.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Timeout.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = LockTimeout.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Flags.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Command.Length.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Encoding.UTF8.GetBytes(Command);
            stream.Write(buffer, 0, buffer.Length);

            if (Command.Length % 4 != 0)
            {
                buffer = new byte[4 - Command.Length % 4];
                stream.Write(buffer, 0, buffer.Length);
            }

            stream.Position = 0;
            buffer = ((ushort)0x8000).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);
            buffer = ((ushort)(stream.Length - 4)).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            return stream.ToArray();
        }

        public bool HasWritten(int wroteSize)
        {
            return Command.Length == wroteSize;
        }
    }

    internal class DeviceWriteReply : IReplyBody
    {
        public CommonReplyBody CommonReply { get; } = new CommonReplyBody();

        public int ErrorCode { get; private set; }

        public int WroteSize { get; private set; }

        public void FillFromStream(Stream stream)
        {
            CommonReply.FillFromStream(stream);

            byte[] buffer = new byte[4];
            stream.Read(buffer, 0, buffer.Length);
            ErrorCode = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            WroteSize = buffer.ToInt32(0, Endianness.Big);
        }
    }
}
