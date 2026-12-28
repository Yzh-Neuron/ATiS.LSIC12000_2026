using System;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace ATiS.Sim.Communication
{
    public class RpcSerialClient : SerialPort, IRpcClient
    {
        private const string Termination = "\n";
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private readonly object _openLock = new object();

        public RpcSerialClient(string portName, int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
            : base(portName, baudRate, parity, dataBits, stopBits)
        {
            Encoding = System.Text.Encoding.UTF8;
            NewLine = Termination;
            SendTimeout = 3000;
            ReceiveTimeout = 3000;
        }

        public int SendTimeout
        {
            get => WriteTimeout;
            set => WriteTimeout = value;
        }

        public int ReceiveTimeout
        {
            get => ReadTimeout;
            set => ReadTimeout = value;
        }

        public void Start()
        {
            lock (_openLock)
            {
                if (!IsOpen)
                {
                    Open();
                }
            }
        }

        public new bool Write(string command)
        {
            if (!IsOpen || command == null)
            {
                return false;
            }
            _semaphore.Wait();
            try
            {
                WriteCore(command);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<bool> WriteAsync(string command)
        {
            if (!IsOpen || command == null)
            {
                return false;
            }
            await _semaphore.WaitAsync().ConfigureAwait(false);
            try
            {
                await WriteCoreAsync(command).ConfigureAwait(false);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public string Read(string command)
        {
            if (!IsOpen || command == null)
            {
                return null;
            }
            _semaphore.Wait();
            try
            {
                WriteCore(command);
                return ReadLine()?.Trim();
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<string> ReadAsync(string command)
        {
            if (!IsOpen || command == null)
            {
                return null;
            }
            await _semaphore.WaitAsync().ConfigureAwait(false);
            try
            {
                await WriteCoreAsync(command).ConfigureAwait(false);
                byte[] data = await ReadUntilTerminationAsync(false).ConfigureAwait(false);
                return Encoding.GetString(data).Trim();
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public byte[] ReadBytes(string command)
        {
            if (!IsOpen || command == null)
            {
                return null;
            }
            _semaphore.Wait();
            try
            {
                WriteCore(command);
                using MemoryStream ms = new MemoryStream();
                int value;
                while ((value = ReadByte()) >= 0)
                {
                    ms.WriteByte((byte)value);
                    if (value == Termination[0])
                    {
                        break;
                    }
                }
                return ms.ToArray();
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<byte[]> ReadBytesAsync(string command)
        {
            if (!IsOpen || command == null)
            {
                return null;
            }
            await _semaphore.WaitAsync().ConfigureAwait(false);
            try
            {
                await WriteCoreAsync(command).ConfigureAwait(false);
                return await ReadUntilTerminationAsync(true).ConfigureAwait(false);
            }
            catch (Exception)
            {
                return null;
            }
            finally
            {
                _semaphore.Release();
            }
        }

        private void WriteCore(string command)
        {
            DiscardInBuffer();
            base.Write(command + Termination);
        }

        private async Task WriteCoreAsync(string command)
        {
            DiscardInBuffer();
            byte[] buffer = Encoding.GetBytes(command + Termination);
            using CancellationTokenSource cts = new CancellationTokenSource(SendTimeout);
            await BaseStream.WriteAsync(buffer.AsMemory(), cts.Token).ConfigureAwait(false);
        }

        private async Task<byte[]> ReadUntilTerminationAsync(bool includeTermination)
        {
            using MemoryStream ms = new MemoryStream();
            byte[] one = new byte[1];
            using CancellationTokenSource cts = new CancellationTokenSource(ReceiveTimeout);
            while (true)
            {
                int read = await BaseStream.ReadAsync(one.AsMemory(), cts.Token).ConfigureAwait(false);
                if (read == 0)
                {
                    throw new EndOfStreamException();
                }
                ms.WriteByte(one[0]);
                if (one[0] == Termination[0])
                {
                    if (!includeTermination)
                    {
                        ms.SetLength(ms.Length - 1);
                    }
                    break;
                }
            }
            return ms.ToArray();
        }
    }
}
