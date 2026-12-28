using System;
using System.IO;
using System.Text;

namespace ATiS.Sim.Communication
{
    internal class CreateLinkCall : ICallBody
    {
        private const string DefaultDeviceName = "inst0";

        public CreateLinkCall(bool lockDevice = false, int lockTimeOut = 0, string deviceName = DefaultDeviceName)
        {
            LockDevice = lockDevice;
            LockTimeOut = lockTimeOut;
            DeviceName = deviceName;
        }

        public CommonCallBody CommonCall { get; } = new CommonCallBody(CallProgram.Vxi11Core, ProcedureType.CreateLink);

        public int ClientId { get; set; }

        public bool LockDevice { get; }

        public int LockTimeOut { get; }

        public string DeviceName { get; }

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();
            stream.Position = 4;

            byte[] buffer = CommonCall.ToBytes();
            stream.Write(buffer, 0, buffer.Length);

            buffer = ClientId.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Convert.ToInt32(LockDevice).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = LockTimeOut.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = DeviceName.Length.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            buffer = Encoding.UTF8.GetBytes(DeviceName);
            stream.Write(buffer, 0, buffer.Length);

            if (DeviceName.Length % 4 != 0)
            {
                buffer = new byte[4 - DeviceName.Length % 4];
                stream.Write(buffer, 0, buffer.Length);
            }

            stream.Position = 0;
            buffer = ((ushort)0x8000).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);
            buffer = ((ushort)(stream.Length - 4)).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            return stream.ToArray();
        }
    }

    internal class CreateLinkReply : IReplyBody
    {
        public CommonReplyBody CommonReply { get; } = new CommonReplyBody();

        public int ErrorCode { get; private set; }

        public int LinkId { get; private set; }

        public int AbortPort { get; private set; }

        public uint MaximumSize { get; private set; }

        public void FillFromStream(Stream stream)
        {
            CommonReply.FillFromStream(stream);

            byte[] buffer = new byte[4];

            stream.Read(buffer, 0, buffer.Length);
            ErrorCode = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            LinkId = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            AbortPort = buffer.ToInt32(0, Endianness.Big);

            stream.Read(buffer, 0, buffer.Length);
            MaximumSize = buffer.ToUInt32(0, Endianness.Big);
        }
    }
}

