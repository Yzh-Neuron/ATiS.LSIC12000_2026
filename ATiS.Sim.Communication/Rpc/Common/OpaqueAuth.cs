using System;
using System.IO;

namespace ATiS.Sim.Communication
{
    internal enum AuthFlavor
    {
        Null,
        Unix,
        Short,
        Des
    }

    internal class OpaqueAuth
    {
        public static OpaqueAuth Empty { get; } = new OpaqueAuth
        {
            Flavor = AuthFlavor.Null,
            Body = null
        };

        public AuthFlavor Flavor { get; set; }

        public byte[] Body { get; set; }

        public void FillFromStream(Stream stream)
        {
            byte[] buffer = new byte[4];
            stream.Read(buffer, 0, buffer.Length);
            Flavor = (AuthFlavor)buffer.ToInt32(0, Endianness.Big);
            stream.Read(buffer, 0, buffer.Length);
            int length = buffer.ToInt32(0, Endianness.Big);
            if (length > 0)
            {
                Body = new byte[length];
                stream.Read(Body, 0, Body.Length);
            }
            else
            {
                Body = null;
            }
        }

        public byte[] ToBytes()
        {
            using MemoryStream stream = new MemoryStream();

            byte[] buffer = ((int)Flavor).ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            int length = Body?.Length ?? 0;
            buffer = length.ToBytes(Endianness.Big);
            stream.Write(buffer, 0, buffer.Length);

            if (Body != null)
            {
                stream.Write(Body, 0, Body.Length);
            }
            return stream.ToArray();
        }
    }
}
