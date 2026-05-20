using System;
using System.Windows.Forms;

namespace DemoBroadcast
{
    public partial class MainForm : Form
    {
        private MulticastService _multicastService;
        private MulticastConfig _config;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                _config = MulticastConfig.Load();
                _multicastService = new MulticastService(_config);
                _multicastService.MessageReceived += MulticastService_MessageReceived;
                _multicastService.StatusChanged += MulticastService_StatusChanged;
                _multicastService.Start();

                lblGroup.Text = string.Format("多播组：{0}:{1}", _config.MulticastGroup, _config.Port);
                lblLocalIp.Text = "本机绑定IP：" + _multicastService.LocalAddressText;

                AppendMessage("系统", "程序已启动，开始监听多播消息。");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "启动失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSend.Enabled = false;
            }
        }

        private void MulticastService_StatusChanged(string status)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(MulticastService_StatusChanged), status);
                return;
            }

            AppendRawLine(string.Format("[{0}] {1}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), status));
        }

        private void MulticastService_MessageReceived(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(MulticastService_MessageReceived), message);
                return;
            }

            AppendMessage("接收", message);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            try
            {
                var text = txtSend.Text.Trim();
                if (string.IsNullOrWhiteSpace(text))
                {
                    MessageBox.Show(this, "请输入要发送的消息。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSend.Focus();
                    return;
                }

                _multicastService.Send(text);
                AppendMessage("发送", text);
                txtSend.Clear();
                txtSend.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "发送失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSend_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSend.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void AppendMessage(string prefix, string message)
        {
            AppendRawLine(string.Format(
                "[{0}] {1}：{2}",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                prefix,
                message));
        }

        private void AppendRawLine(string text)
        {
            txtReceive.AppendText(text + Environment.NewLine);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_multicastService != null)
            {
                _multicastService.Dispose();
                _multicastService = null;
            }
        }
    }
}