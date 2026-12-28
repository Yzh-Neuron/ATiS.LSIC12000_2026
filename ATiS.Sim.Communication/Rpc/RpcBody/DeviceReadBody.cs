using System;
using System.IO;
using System.Text;

namespace ATiS.Sim.Communication
{
    internal class DeviceReadCall : ICallBody
    {
        public DeviceReadCall(int linkId)
        {
            LinkId = linkId;
        }

        public CommonCallBody CommonCall { get; } = new CommonCallBody(CallProgram.Vxi11Core, ProcedureType.DeviceRead);

        public int LinkId { get; }

        public int Size { get; set; } = 1000;

        public int Timeout { get; set; } = 2000;

        public int LockTimeout { get; set; }

        public int Flags { get; set; }

        public int TerminationCharacter { get; set; } = 0x0A;

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            stream.Position = 4;

            byte[] buffer = CommonCall.ToBytes();
            stream.Write(buffer, 0, buffer.Length);

            buffer = LinkId.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Size.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Timeout.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = LockTimeout.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Flags.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = TerminationCharacter.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            stream.Position = 0;
            buffer = ((ushort)0x8000).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);
            buffer = ((ushort)(stream.Length - 4)).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            return stream.ToArray();
        }
    }

    internal class DeviceReadReply : IReplyBody
    {
        public CommonReplyBody CommonReply { get; } = new CommonReplyBody();

        public int ErrorCode { get; set; }

        public int Reason { get; set; }

        public int Length { get; set; }

        public string Result { get; set; }

        public void FillFromStream(Stream stream)
        {
            CommonReply.FillFromStream(stream);

            byte[] buffer = new byte[4];
            stream.Read(buffer, 0, buffer.Length);
            ErrorCode = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            Reason = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            Length = buffer.ToInt32(0, Endianness.Big);

            byte[] data = new byte[Length];
            stream.Read(data, 0, data.Length);
            Result = Encoding.UTF8.GetString(data);
        }
    }

    internal class DeviceReadBytesReply : IReplyBody
    {
        public CommonReplyBody CommonReply { get; } = new CommonReplyBody();

        public int ErrorCode { get; set; }

        public int Reason { get; set; }

        public int Length { get; set; }

        public byte[] Result { get; set; }

        public void FillFromStream(Stream stream)
        {
            CommonReply.FillFromStream(stream);

            byte[] buffer = new byte[4];
            stream.Read(buffer, 0, buffer.Length);
            ErrorCode = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            Reason = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            Length = buffer.ToInt32(0, Endianness.Big);

            byte[] data = new byte[Length];
            stream.Read(data, 0, data.Length);
            Result = data;
        }
    }
    
}
