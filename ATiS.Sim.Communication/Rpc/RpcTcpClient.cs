using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;


namespace ATiS.Sim.Communication
{
    public class RpcTcpClient : TcpBase, IRpcClient
    {
        public RpcTcpClient(string ip, ushort port = 111) : base(1024)
        {
            RemoteAddress = new IPEndPoint(IPAddress.Parse(ip), port);
        }

        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        private int _xid;
        private int _linkId;
        private Task _connectTask;
        private bool _isReportedDisconnect;

        public IPEndPoint RemoteAddress { get; }

        public IPEndPoint GotAddress { get; private set; }

        private CancellationTokenSource _connectLife;
        private CancellationTokenSource ConnectLife
        {
            get => Volatile.Read(ref _connectLife);
            set
            {
                CancellationTokenSource old = Volatile.Read(ref _connectLife);
                if (!ReferenceEquals(old, value))
                {
                    Volatile.Write(ref _connectLife, value);
                    Connected = value != null;
                }
            }
        }

        private volatile bool _connected;
        public bool Connected
        {
            get => _connected;
            private set
            {
                if (_connected != value)
                {
                    _connected = value;
                    OnStateChanged(GetLocalEndPoint(), RemoteAddress, value);
                }
            }
        }

        protected override void InternalStart()
        {
            _connectTask = ConnectJob();
        }

        public bool Write(string command)
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife;
            if (connectLife == null || connectLife.IsCancellationRequested)
            {
                return false;
            }
            DeviceWriteCall call = new DeviceWriteCall(_linkId, command);
            DeviceWriteReply reply = Call<DeviceWriteReply>(call);
            return reply is { ErrorCode: 0 } && call.HasWritten(reply.WroteSize);
        }

        public async Task<bool> WriteAsync(string command)
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife;
            if (connectLife == null || connectLife.IsCancellationRequested)
            {
                return false;
            }
            DeviceWriteCall call = new DeviceWriteCall(_linkId, command);
            DeviceWriteReply reply = await CallAsync<DeviceWriteReply>(call);
            return reply is { ErrorCode: 0 } && call.HasWritten(reply.WroteSize);
        }

        public string Read(string command)
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife;
            if (connectLife == null || connectLife.IsCancellationRequested)
            {
                return null;
            }
            if (!Write(command))
            {
                return null;
            }
            DeviceReadCall call = new DeviceReadCall(_linkId);
            DeviceReadReply reply = Call<DeviceReadReply>(call);
            return reply is not { ErrorCode: 0 } ? null : reply.Result.TrimEnd('\n').Trim();
        }

        public async Task<string> ReadAsync(string command)
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife;
            if (connectLife == null || connectLife.IsCancellationRequested)
            {
                return null;
            }
            if (!await WriteAsync(command))
            {
                return null;
            }
            DeviceReadCall call = new DeviceReadCall(_linkId);
            DeviceReadReply reply = await CallAsync<DeviceReadReply>(call);
            return reply is not { ErrorCode: 0 } ? null : reply.Result.TrimEnd('\n').Trim();
        }

        public byte[] ReadBytes(string command)
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife;
            if (connectLife == null || connectLife.IsCancellationRequested)
            {
                return null;
            }
            if (!Write(command))
            {
                return null;
            }
            DeviceReadCall call = new DeviceReadCall(_linkId) { Size = int.MaxValue };
            DeviceReadBytesReply reply = Call<DeviceReadBytesReply>(call);
            return reply is not { ErrorCode: 0 } ? null : reply.Result;
        }

        public async Task<byte[]> ReadBytesAsync(string command)
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife;
            if (connectLife == null || connectLife.IsCancellationRequested)
            {
                return null;
            }
            if (!await WriteAsync(command))
            {
                return null;
            }
            DeviceReadCall call = new DeviceReadCall(_linkId) { Size = int.MaxValue };
            DeviceReadBytesReply reply = await CallAsync<DeviceReadBytesReply>(call);
            return reply is not { ErrorCode: 0 } ? null : reply.Result;
        }

        private async Task ConnectJob()
        {
            while (!LifeToken.IsCancellationRequested)
            {
                try
                {
                    CancellationTokenSource connectLife = ConnectLife;
                    if (connectLife is { IsCancellationRequested: false } && GotAddress != null && await GotAddress.PingAsync().ConfigureAwait(false))
                    {
                        continue;
                    }
                    if (connectLife != null)
                    {
                        connectLife.Cancel();
                        bool semaphoreHeld = false;
                        try
                        {
                            await _semaphore.WaitAsync(LifeToken).ConfigureAwait(false);
                            semaphoreHeld = true;
                        }
                        finally
                        {
                            if (semaphoreHeld)
                            {
                                _semaphore.Release();
                            }
                            connectLife.Dispose();
                            ConnectLife = null;
                        }
                        await Socket.DisconnectAsync(false, LifeToken).ConfigureAwait(false);
                        ResetSocket();
                        continue;
                    }

                    // 1. 连接到 RPC 端口映射服务
                    await Socket.ConnectAsync(RemoteAddress, LifeToken).ConfigureAwait(false);
                    // 2. 获取 VXI-11 服务端口
                    GetPortReply getPortReply = await CallAsync<GetPortReply>(new GetPortCall());
                    GotAddress = new IPEndPoint(RemoteAddress.Address, getPortReply.Port);
                    // 3. 断开端口映射服务连接
                    await Socket.DisconnectAsync(false, LifeToken).ConfigureAwait(false);
                    ResetSocket();
                    // 4. 连接到 VXI-11 服务端口
                    await Socket.ConnectAsync(GotAddress, LifeToken).ConfigureAwait(false);
                    CreateLinkReply createLinkReply = await CallAsync<CreateLinkReply>(new CreateLinkCall());
                    _linkId = createLinkReply.LinkId;

                    ConnectLife = CancellationTokenSource.CreateLinkedTokenSource(LifeToken);
                    _isReportedDisconnect = false;
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception e)
                {
                    if (!_isReportedDisconnect)
                    {
                        OnException(GetLocalEndPoint(), RemoteAddress, e);
                        _isReportedDisconnect = true;
                    }
                }
                finally
                {
                    try
                    {
                        await Task.Delay(CheckInterval, LifeToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        // ignore
                    }
                }
            }
        }

        private T Call<T>(ICallBody callBody) where T : IReplyBody, new()
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife ?? CancellationTokenSource.CreateLinkedTokenSource(LifeToken);
            bool semaphoreHeld = false;
            try
            {
                _semaphore.Wait(connectLife.Token);
                semaphoreHeld = true;
                ClearReceiveBuffer();

                callBody.CommonCall.Xid = _xid++;
                byte[] data = callBody.ToBytes();
                Socket.Send(data, SocketFlags.None);

                using (MemoryStream ms = new MemoryStream())
                {
                    bool isLastFragment = false;

                    do
                    {
                        byte[] buffer = new byte[4];
                        int offset = 0;
                        while (offset < buffer.Length)
                        {
                            int received = Socket.Receive(buffer, offset, buffer.Length - offset, SocketFlags.None);
                            if (received == 0)
                            {
                                throw new SocketException((int)SocketError.Shutdown);
                            }
                            offset += received;
                        }

                        // 1. 判断Bit31是否最后一片分片
                        isLastFragment = (buffer[0] & 0x80) != 0;
                        int dataLength = ((buffer[0] & 0x7F) << 24) | (buffer[1] << 16) | (buffer[2] << 8) | buffer[3];

                        buffer = new byte[dataLength];
                        offset = 0;
                        while (offset < buffer.Length)
                        {
                            int received = Socket.Receive(buffer, offset, buffer.Length - offset, SocketFlags.None);
                            if (received == 0)
                            {
                                throw new SocketException((int)SocketError.Shutdown);
                            }
                            offset += received;
                        }

                        ms.Write(buffer, 0, dataLength);
                    }
                    while (!isLastFragment);

                    ms.Position = 0;
                    T reply = new T();
                    reply.FillFromStream(ms);
                    return reply;
                }
            }
            catch (Exception e)
            {
                connectLife.Cancel();
                Connected = false;
                OnException(GetLocalEndPoint(), RemoteAddress, e);
                return default;
            }
            finally
            {
                if (semaphoreHeld)
                {
                    _semaphore.Release();
                }
            }
        }

        private async ValueTask<T> CallAsync<T>(ICallBody callBody) where T : IReplyBody, new()
        {
            ThrowIfDisposed();
            CancellationTokenSource connectLife = ConnectLife ?? CancellationTokenSource.CreateLinkedTokenSource(LifeToken);
            bool semaphoreHeld = false;
            try
            {
                await _semaphore.WaitAsync(connectLife.Token).ConfigureAwait(false);
                semaphoreHeld = true;
                await ClearReceiveBufferAsync(connectLife.Token).ConfigureAwait(false);

                callBody.CommonCall.Xid = _xid++;
                byte[] data = callBody.ToBytes();
                using (CancellationTokenSource cancellationToken = new CancellationTokenSource(TimeSpan.FromMilliseconds(SendTimeout)))
                {
                    await Socket.SendAsync(data, SocketFlags.None, cancellationToken.Token).ConfigureAwait(false);
                }

                using (CancellationTokenSource cancellationToken = new CancellationTokenSource(TimeSpan.FromMilliseconds(ReceiveTimeout)))
                using (MemoryStream ms = new MemoryStream())
                {
                    bool isLastFragment = false;

                    do
                    {
                        byte[] buffer = new byte[4];
                        int offset = 0;
                        while (offset < buffer.Length)
                        {
                            ArraySegment<byte> segment = new ArraySegment<byte>(buffer, offset, buffer.Length - offset);
                            int received = await Socket.ReceiveAsync(segment, SocketFlags.None, cancellationToken.Token).ConfigureAwait(false);
                            if (received == 0)
                            {
                                throw new SocketException((int)SocketError.Shutdown);
                            }
                            offset += received;
                        }

                        // 1. 判断Bit31是否最后一片分片
                        isLastFragment = (buffer[0] & 0x80) != 0;
                        int dataLength = ((buffer[0] & 0x7F) << 24) | (buffer[1] << 16) | (buffer[2] << 8) | buffer[3];
                        buffer = new byte[dataLength];
                        offset = 0;
                        while (offset < buffer.Length)
                        {
                            ArraySegment<byte> seg = new ArraySegment<byte>(buffer, offset, buffer.Length - offset);
                            int received = await Socket.ReceiveAsync(seg, SocketFlags.None, cancellationToken.Token).ConfigureAwait(false);
                            if (received == 0)
                            {
                                throw new SocketException((int)SocketError.Shutdown);
                            }
                            offset += received;
                        }
                        ms.Write(buffer, 0, dataLength);
                    }
                    while (!isLastFragment);

                    ms.Position = 0;
                    T reply = new T();
                    reply.FillFromStream(ms);
                    return reply;
                }

            }
            catch (Exception e)
            {
                connectLife.Cancel();
                Connected = false;
                OnException(GetLocalEndPoint(), RemoteAddress, e);
                return default;
            }
            finally
            {
                if (semaphoreHeld)
                {
                    _semaphore.Release();
                }
            }
        }

        private void ClearReceiveBuffer()
        {
            Socket.SendTimeout = SendTimeout;
            Socket.ReceiveTimeout = ReceiveTimeout;
            int available = Socket.Available;
            if (available == 0)
            {
                return;
            }
            byte[] buffer = new byte[ReceiveBufferSize];
            while (available > 0)
            {
                int received = Socket.Receive(buffer, SocketFlags.None);
                available -= received;
            }
        }

        private async ValueTask ClearReceiveBufferAsync(CancellationToken cancellationToken)
        {
            int available = Socket.Available;
            if (available == 0)
            {
                return;
            }
            byte[] buffer = new byte[ReceiveBufferSize];
            while (available > 0)
            {
                int received = await Socket.ReceiveAsync(buffer, SocketFlags.None, cancellationToken).ConfigureAwait(false);
                available -= received;
            }
        }

        protected override async ValueTask InternalDisposeAsync()
        {
            await _connectTask.ConfigureAwait(false);
            if (_connectLife != null)
            {
                _connectLife.Cancel();
                try
                {
                    await _semaphore.WaitAsync().ConfigureAwait(false);
                    _semaphore.Dispose();
                }
                finally
                {
                    _connectLife.Dispose();
                    _connectLife = null;
                }
            }
        }
    }
}
