# demo-broadcast

一个基于 **.NET Framework 4.5.2** 和 **WinForms / C#** 的 UDP 多播通信演示程序。

## 功能说明

- 主界面包含：
  - 文本消息发送框
  - 发送按钮
  - 多行文本框用于接收消息
- 点击发送按钮后：
  - 将发送框中的文本通过 **UDP 多播** 发送到指定多播组
- 程序启动后：
  - 自动加入多播组并开始接收消息
- 接收消息显示：
  - 接收时间
  - 消息内容
- 配置文件支持：
  - 多播组地址
  - UDP 端口
  - 本地绑定 IP

## 运行环境

- Windows
- .NET Framework 4.5.2
- Visual Studio 2015 及以上版本均可打开和编译

## 项目结构

```text
demo-broadcast/
├─ README.md
├─ demo-broadcast.sln
└─ DemoBroadcast/
   ├─ App.config
   ├─ DemoBroadcast.csproj
   ├─ MainForm.cs
   ├─ MainForm.Designer.cs
   ├─ MainForm.resx
   ├─ MulticastConfig.cs
   ├─ MulticastService.cs
   └─ Program.cs
```

## 配置说明

配置文件位于：

`DemoBroadcast/App.config`

可配置项如下：

```xml
<appSettings>
  <add key="MulticastGroup" value="239.0.0.222" />
  <add key="Port" value="5000" />
  <add key="BindIp" value="" />
</appSettings>
```

### 参数说明

#### MulticastGroup
多播组地址，建议使用范围：

- `224.0.0.0` ~ `239.255.255.255`

示例：

- `239.0.0.222`

#### Port
UDP 监听和发送端口。

示例：

- `5000`

#### BindIp
本地绑定 IP。

- 如果配置为空，程序会自动选择本机可用 IPv4 地址
- 优先选择 **第一个有线网卡** 的 IPv4 地址
- 如果未找到有线网卡，则回退到第一个可用 IPv4 地址
- 也可以手动指定，例如：

```xml
<add key="BindIp" value="192.168.1.100" />
```

## 使用方法

1. 打开解决方案：

   `demo-broadcast.sln`

2. 编译并运行项目

3. 保证多个实例的配置一致：
   - `MulticastGroup`
   - `Port`

4. 在任意一个实例中输入消息并点击“发送”

5. 其他已加入同一多播组的实例即可接收到消息

## 界面说明

程序主界面包括：

- 多播组显示
- 本机绑定 IP 显示
- 消息发送输入框
- 发送按钮
- 多行消息接收框

接收和发送日志均以如下格式显示：

```text
[2026-05-20 10:00:00] 接收：你好
[2026-05-20 10:00:05] 发送：测试消息
```

## 测试建议

可以采用以下方式测试：

### 方式一：同一台电脑启动多个实例
- 使用相同配置启动多个程序实例
- 在其中一个实例发送消息
- 其他实例应能接收到消息

### 方式二：局域网多台电脑测试
- 确保各电脑网络互通
- 使用相同多播组地址和端口
- 启动程序并发送消息进行验证

## 注意事项

1. 某些网络环境或交换机可能限制多播流量
2. Windows 防火墙可能会影响 UDP 收发，请视情况放行程序
3. 如果自动获取本地 IP 不符合预期，可以手动在 `BindIp` 中指定
4. 建议使用局域网内私有环境进行测试

## 许可证

如有需要可自行补充。