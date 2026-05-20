using System;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace DemoBroadcast
{
    public class MulticastService : IDisposable
    {
        private readonly MulticastConfig _config;
        private readonly IPAddress _groupAddress;
        private readonly IPAddress _localAddress;
        private UdpClient _receiver;
        private UdpClient _sender;
        private Thread _receiveThread;
        private volatile bool _running;

        public event Action<string> MessageReceived;
        public event Action<string> StatusChanged;

        public string LocalAddressText
        {
            get { return _localAddress.ToString(); }
        }

        public MulticastService(MulticastConfig config)
        {
            if (config == null) throw new ArgumentNullException("config");

            config.Validate();

            _config = config;
            _groupAddress = IPAddress.Parse(_config.MulticastGroup);
            _localAddress = ResolveLocalIPAddress(_config.BindIp);
        }

        public void Start()
        {
            if (_running) return;

            try
            {
                _receiver = new UdpClient();
                _receiver.ExclusiveAddressUse = false;
                _receiver.Client.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);
                _receiver.Client.Bind(new IPEndPoint(IPAddress.Any, _config.Port));
                _receiver.JoinMulticastGroup(_groupAddress, _localAddress);

                _sender = new UdpClient(new IPEndPoint(_localAddress, 0));
                _sender.MulticastLoopback = true;
                _sender.Ttl = 32;

                _running = true;
                _receiveThread = new Thread(ReceiveLoop);
                _receiveThread.IsBackground = true;
                _receiveThread.Start();

                OnStatusChanged(string.Format(
                    "已启动，监听多播组 {0}:{1}，本地绑定IP：{2}",
                    _config.MulticastGroup,
                    _config.Port,
                    _localAddress));
            }
            catch
            {
                Stop();
                throw;
            }
        }

        public void Send(string message)
        {
            if (!_running)
            {
                throw new InvalidOperationException("多播服务尚未启动。");
            }

            if (string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            var bytes = Encoding.UTF8.GetBytes(message);
            var endpoint = new IPEndPoint(_groupAddress, _config.Port);
            _sender.Send(bytes, bytes.Length, endpoint);
        }

        private void ReceiveLoop()
        {
            var remote = new IPEndPoint(IPAddress.Any, 0);

            while (_running)
            {
                try
                {
                    var data = _receiver.Receive(ref remote);
                    var message = Encoding.UTF8.GetString(data);
                    OnMessageReceived(message);
                }
                catch (SocketException)
                {
                    if (!_running)
                    {
                        break;
                    }
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    OnStatusChanged("接收消息异常：" + ex.Message);
                }
            }
        }

        private static IPAddress ResolveLocalIPAddress(string configuredIp)
        {
            if (!string.IsNullOrWhiteSpace(configuredIp))
            {
                IPAddress parsed;
                if (!IPAddress.TryParse(configuredIp, out parsed))
                {
                    throw new InvalidOperationException("配置的 BindIp 不是有效的 IPv4 地址。");
                }

                if (parsed.AddressFamily != AddressFamily.InterNetwork)
                {
                    throw new InvalidOperationException("配置的 BindIp 必须是 IPv4 地址。");
                }

                return parsed;
            }

            var wiredIp = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n =>
                    n.OperationalStatus == OperationalStatus.Up &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                    (n.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                     n.NetworkInterfaceType == NetworkInterfaceType.GigabitEthernet ||
                     n.NetworkInterfaceType.ToString().IndexOf("Ethernet", StringComparison.OrdinalIgnoreCase) >= 0))
                .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                .Select(a => a.Address)
                .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip));

            if (wiredIp != null)
            {
                return wiredIp;
            }

            var fallbackIp = NetworkInterface.GetAllNetworkInterfaces()
                .Where(n =>
                    n.OperationalStatus == OperationalStatus.Up &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    n.NetworkInterfaceType != NetworkInterfaceType.Tunnel)
                .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                .Select(a => a.Address)
                .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip));

            if (fallbackIp != null)
            {
                return fallbackIp;
            }

            throw new InvalidOperationException("未找到可用的本机 IPv4 地址。");
        }

        private void OnMessageReceived(string message)
        {
            var handler = MessageReceived;
            if (handler != null)
            {
                handler(message);
            }
        }

        private void OnStatusChanged(string status)
        {
            var handler = StatusChanged;
            if (handler != null)
            {
                handler(status);
            }
        }

        public void Stop()
        {
            _running = false;

            if (_receiver != null)
            {
                try
                {
                    _receiver.DropMulticastGroup(_groupAddress);
                }
                catch
                {
                }

                try
                {
                    _receiver.Close();
                }
                catch
                {
                }

                _receiver = null;
            }

            if (_sender != null)
            {
                try
                {
                    _sender.Close();
                }
                catch
                {
                }

                _sender = null;
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}