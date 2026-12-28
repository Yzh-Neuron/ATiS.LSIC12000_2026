namespace System
{
    /// <summary>
    /// 指示数据存储在此计算机体系结构中的字节顺序
    /// </summary>
    internal enum Endianness
    {
        Little,
        Big
    }

    internal static partial class BitExtension
    {
        public static byte[] ToBytes(this short value, Endianness endianness)
        {
            byte[] data = BitConverter.GetBytes(value);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(data);
            }
            return data;
        }

        public static byte[] ToBytes(this ushort value, Endianness endianness)
        {
            byte[] data = BitConverter.GetBytes(value);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(data);
            }
            return data;
        }

        public static byte[] ToBytes(this int value, Endianness endianness)
        {
            byte[] data = BitConverter.GetBytes(value);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(data);
            }
            return data;
        }

        public static byte[] ToBytes(this uint value, Endianness endianness)
        {
            byte[] data = BitConverter.GetBytes(value);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(data);
            }
            return data;
        }

        public static byte[] ToBytes(this long value, Endianness endianness)
        {
            byte[] data = BitConverter.GetBytes(value);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(data);
            }
            return data;
        }

        public static byte[] ToBytes(this ulong value, Endianness endianness)
        {
            byte[] data = BitConverter.GetBytes(value);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(data);
            }
            return data;
        }

        public static short ToInt16(this byte[] values, int startIndex, Endianness endianness)
        {
            byte[] dest = new byte[2];
            Array.Copy(values, startIndex, dest, 0, dest.Length);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(dest);
            }
            return BitConverter.ToInt16(dest, 0);
        }

        public static ushort ToUInt16(this byte[] values, int startIndex, Endianness endianness)
        {
            byte[] dest = new byte[2];
            Array.Copy(values, startIndex, dest, 0, dest.Length);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(dest);
            }
            return BitConverter.ToUInt16(dest, 0);
        }

        public static int ToInt32(this byte[] values, int startIndex, Endianness endianness)
        {
            byte[] dest = new byte[4];
            Array.Copy(values, startIndex, dest, 0, dest.Length);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(dest);
            }
            return BitConverter.ToInt32(dest, 0);
        }

        public static uint ToUInt32(this byte[] values, int startIndex, Endianness endianness)
        {
            byte[] dest = new byte[4];
            Array.Copy(values, startIndex, dest, 0, dest.Length);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(dest);
            }
            return BitConverter.ToUInt32(dest, 0);
        }

        public static long ToInt64(this byte[] values, int startIndex, Endianness endianness)
        {
            byte[] dest = new byte[8];
            Array.Copy(values, startIndex, dest, 0, dest.Length);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(dest);
            }
            return BitConverter.ToInt64(dest, 0);
        }

        public static ulong ToUInt64(this byte[] values, int startIndex, Endianness endianness)
        {
            byte[] dest = new byte[8];
            Array.Copy(values, startIndex, dest, 0, dest.Length);
            if ((endianness == Endianness.Little && !BitConverter.IsLittleEndian) ||
                (endianness != Endianness.Little && BitConverter.IsLittleEndian))
            {
                Array.Reverse(dest);
            }
            return BitConverter.ToUInt64(dest, 0);
        }
    }
}
