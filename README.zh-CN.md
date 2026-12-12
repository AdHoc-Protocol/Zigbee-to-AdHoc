[English](README.md) | 简体中文 | [日本語](README.ja-JP.md) | [한국어](README.ko-KR.md)

<a id="zigbee-in-adhoc"></a>
# AdHoc 中的 Zigbee

**Zigbee 4.0 协议栈和完整的 Zigbee Cluster Library，写成一个 AdHoc 描述。AdHoc 根据这个描述，以你选择的语言（C、C++、Rust、Java、C#、TypeScript、Go、Swift、Dart、Python）生成设备、网关和应用的代码。**

本项目展示两件事。第一，AdHoc 能构建通用协议，这里的通用协议就是 Zigbee，一个集群接一个集群地构建。第二，产品往往不需要通用协议，AdHoc 会为任务制作一个更小的协议。

- **101 个集群**：完整的 Zigbee Cluster Library，修订版 8，第 3 至 15 章。每个集群都是一个独立的项目。
- Zigbee Core R23.2 的**完整协议栈**：NWK、APS、ZDP 以及 Annex I 的 TLV。
- **约 31 000 行 C#**。每个 pack、字段、枚举成员和常量都有一条注释，注明它在规范中的节。
- **一个描述，十种语言**：裸微控制器上的 C、C++ 和 Rust，以及计算机上的 Java、C#、TypeScript、Go、Swift、Dart 和 Python。
- **没有错误，也没有警告**。AdHocAgent 接受每个项目：核心、单独的每个集群、设备、示例，以及合在一起的所有集群。

**目录：** [两种理念](#two-ideologies-of-a-protocol) · [一个温度计](#one-thermometer-two-protocols) · [两种情况](#adhoc-covers-both-cases) · [两个世界](#two-worlds-one-description) · [不用 MQTT](#no-mqtt-your-own-broker-in-half-an-hour) · [何种协议](#which-protocol-for-which-case) · [组织方式](#how-the-description-is-organized) · [描述一个设备](#describe-a-device) · [映射](#how-zigbee-maps-onto-adhoc) · [来源](#sources-and-copyright)

<a id="two-ideologies-of-a-protocol"></a>
## 协议的两种理念

Zigbee 是**一个通用协议**。它是一种设计，适用于每个厂商的每种设备。AdHoc 是**一个制作协议的通用工具**，它涵盖两种情况：

- **泛化协议**，当这是你的目标时。本项目展示了做法：它在 AdHoc 中表达 Zigbee 的每个概念。
- **专用协议**，用于一个具体项目，不含该项目不用的任何东西。AdHoc 这个名字就来自这种情况。对具体产品而言，这种情况给出更好的结果。

**Zigbee：一个协议应对每种情况**。Zigbee 是为开放市场编写的。设备不知道它会遇到谁的网关、开关或应用。因此，协议携带陌生方理解该设备所需的一切：

- 每份报告中的属性标识符和数据类型标签
- 每个帧中的应用配置文件、端点和集群标识符
- 运行时的发现：Discover Attributes、Discover Commands、Simple Descriptor
- 每个产品都必须实现的必选集群（Basic、Identify）和设备类型
- 一种通用方式，用于读取、写入、配置和报告任何集群的任何属性

每个设备都携带这套机制，即使是最小的传感器。

**AdHoc：为一个项目制作的协议**。*Ad hoc* 的意思是“为此目的”。协议是一个具体项目的构建的一部分。AdHoc 从一个描述生成所有参与方，因此每一方在编译时就知道另一方的 pack。协议只携带项目所做的事。它没有说明值是什么的标识符，没有类型标签，没有发现，也没有无人发送的 pack。设备只运行它发送和接收的 pack 的代码。

区别在于**对端变为已知的时间**。Zigbee 把这一知识移入帧和运行时。AdHoc 把它移入描述和编译时。

<a id="one-thermometer-two-protocols"></a>
## 一个温度计，两种协议

![两条横条比较一次温度报告。上方的横条是 Zigbee：空中 53 个八位组。按顺序，前几部分是 MAC 头部（9）、NWK 头部（8）、辅助安全头（14）和 APS 头部（8）。接下来的部分是 ZCL 头部（3）、属性 ID 和数据类型（3）、值（2）、MIC（4）和 CRC（2）。除了值是蓝色，所有部分都是红色。下方的横条是 AdHoc：3 字节，即线路 ID（1）和值（2），再加上你的链路的帧。一条说明文字说：在 Zigbee 中，53 个八位组中只有 2 个是温度。](docs/img/readme-thermometer.zh-CN.svg)

<a id="the-thermometer-in-zigbee"></a>
### Zigbee 中的温度计

温度传感器在通用命令 Report Attributes（ZCL 2.5.11）中发送一个 16 位的值。在空中，一份报告有 53 个八位组，其中只有 2 个是温度。PHY 还会再加一个表示长度的八位组。

<details>
<summary>53 个八位组从何而来</summary>

| 部分 | 八位组 | 来源 |
|:--|--:|:--|
| ZCL 载荷：属性 ID 2，数据类型 1，值 2 | 5 | ZCL 2.5.11.1 |
| ZCL 头部：帧控制、事务序号、命令 ID | 3 | ZCL Figure 2-2 |
| APS 头部：帧控制、端点、集群 ID、应用配置文件 ID、计数器 | 8 | Core Figure 2-3 |
| NWK 头部：帧控制、地址、半径、序列号 | 8 | Core Figure 3-4 |
| NWK 辅助安全头 | 14 | Core Figure 4-24, Table 4-40 |
| NWK MIC（安全级别 5，ENC-MIC-32） | 4 | Core 4.5.1.1.1, Table 4-40 |
| IEEE 802.15.4 MAC 头部（9）和 CRC（2） | 11 | Core Table 4-40 |
| **合计** | **53** | |

</details>

在网络层之上，ZCL 头部、APS 头部和载荷共有 16 个八位组。这 16 个八位组中只有 2 个是值。其余 14 个八位组告诉陌生方应用配置文件、端点、集群、属性和数据类型。

该设备还实现 Basic 和 Identify 这两个集群。它应答 Read Attributes、Configure Reporting、Discover Attributes 和 Default Response，并完成 Base Device Behavior 的调试入网。这些工作大多是因为对端未知才存在的。

<a id="the-thermometer-in-adhoc"></a>
### AdHoc 中的温度计

`examples/Thermometer.cs` 用 AdHoc 的方式描述同一个产品：

```csharp
/**
<see cref='InC'/>+-
*/
struct Sensor : Host {              // 温度计：C 语言固件
    public class Reading { [MinMax(-4_000, 12_500)] short centi_celsius; }
}
/**
<see cref='InCS'/>+-
<see cref='InJAVA'/>+-
<see cref='InTS'/>+-
*/
struct Hub : Host {                 // 中枢：C#、Java 和 TypeScript
    public class Interval { [MinMax(10, 3_600)] ushort seconds; }
}
interface Link : Connects<Sensor, Hub> {
    [l____________<Sensor.Reading>]
    [____________r<Hub.Interval>]
    struct Live { }
}
```

主机文档注释中的语言标记选择该主机的语言。这里，生成器用 C 生成 `Sensor`，用 C#、Java 和 TypeScript 生成 `Hub`。一个主机可以有一种语言，也可以有多种。要把中枢换成另一种语言，修改它的语言标记，然后重新生成。

**所有主机在线路上都能互相理解。** 描述决定每个 pack 的字节，语言不会改变它们。C 固件发送的 `Reading`，与 Java 或 TypeScript 的中枢读取的字节完全相同。你不需要编写适配器，也不需要第二次定义 pack。中枢更换语言时，传感器的固件保持不变。

一份报告就是 pack 的线路 ID（1 字节）和值（2 字节）。你使用的链路会加上它自己的帧。固件只有恰好两个 pack 的代码。

编译器在两侧检查：该值是以百分之一度为单位的有符号 16 位温度。没有任何数据类型标签在运行时做这项检查。如果产品以后需要湿度，就在描述中加一个字段或一个 pack，然后重新生成两侧。编号表保留旧 pack 的线路 ID。

<a id="the-thermometer-in-this-project"></a>
### 本项目中的温度计

`devices/TemperatureSensor.cs` 在 AdHoc 中写出 Zigbee 的方式。温度仍然在 `ZclFoundation.ReportAttributes` 中传送：

- 该 pack 有一个 `AttributeReport` 数组。每个条目有一个属性 ID 和一个通用的 `AttributeValue`：一个数据类型标签，以及七种表示形式中的一种，对数组和结构递归。
- 头部 `ApsDelivery`（端点、组、应用配置文件）和 `ZclHeader`（事务序号）随它一起传送。
- 每条集群链路都携带全部 23 个通用命令。因此，每个集群主机都有所有这些命令的代码。

这种转换保留了 Zigbee 的通用性，也随之保留了它的代价。

<a id="adhoc-covers-both-cases"></a>
## AdHoc 涵盖两种情况

**泛化协议，当这是目标时**。本项目就是这样一个协议：一个像 Zigbee 那样的通用协议，在 AdHoc 中依据 Zigbee 规范构建。与真实 Zigbee 设备的线上兼容不是目标。要点在于，通用的方法向每个人开放。

设想一家制造控制器、传感器和开关的厂商，它想为自己的设备建立一个类似 Zigbee 的世界。这个世界有公共核心、集群、客户端侧和服务器侧、属性和发现。借助 AdHoc，这家厂商一个晚上就能建好它：

- 描述就是标准。
- AdHocAgent 检查描述，生成器以十种语言生成代码。
- 新的设备类型就是一个新项目，它扩展该设备的集群。

**专用协议，当没有这样的目标时**。这时 AdHoc 从另一个方向提供帮助：它为任务制作协议，如 `examples/Thermometer.cs`。对具体产品而言，这是更好的结果。泛化协议在你自己的世界中的代价与在 Zigbee 中相同：

- 标识符和类型标签随每个值上线。
- 值经过通用容器，检查发生在运行时，而不是编译时。
- 每条链路都携带通用命令及其代码，不管设备是否需要它们。
- 含义由注释和枚举值保存，而不是由 pack 的类型保存。
- 协议为产品永远不会遇到的对端付出代价。

**选择在你，而两种情况的工具是同一个**。

这个演示给你带来什么：

- **它表明概念可以映射**。集群是项目，它的两侧是主机。命令是发送它的主机中的一个 pack。属性和值集是枚举。设备是扩展它所拥有集群的项目。
- **它展示如何在 AdHoc 中组织你自己的通用世界**：一个核心项目，每个功能一个项目。每个设备仍然只生成它使用的内容。
- **它是 Zigbee 语义的目录**：标识符、范围、单位和行为。当你为同一领域的产品设计窄协议时，使用它。
- **它是一个桥接的起点**，这个桥接通往真实的 Zigbee 网络。这样的桥接需要这些数字。

<a id="two-worlds-one-description"></a>
## 两个世界，一个描述

AdHoc 连接两个世界：**微控制器**和**大型计算机**。AdHoc 从一个描述为两个世界生成同样好的代码。连接的两端来自同一个文件，因此它们总是一致。

**微控制器**。C、C++ 和 Rust 的主机在没有操作系统的裸芯片上运行（Cortex-M，`no_std`）。

- 运行时库把序列化核心与网络部分分开。小型主机只取核心。
- 生成的代码只经由 `External` 到达链路。因此，对话的全部逻辑可以在任何链路上运行：UART、RS-485、无线或你自己的协议栈。这些逻辑包括按线路 ID 的分发、Actor、状态和角色。
- 没有操作系统时，代码在一个线程中运行，不用锁。有 RTOS 时，代码使用 RTOS 的锁。
- 设备只为它使用的内容付出代价。只有当某个 pack 有字符串字段时，设备才得到字符串代码。只有当描述声明了定时器、隧道、保证送达和 Actor 实例时，设备才得到它们。

**大型计算机**。同一个描述给出 Java、C#、TypeScript、Go、Swift、Dart 和 Python，也给出 C、C++ 和 Rust。这些主机是服务器、网关、桌面和移动应用、浏览器和工具。运行时库有自己的传输层：TCP、UDP、WebSocket、中继，以及跨主机的虚拟连接。

`examples/Thermometer.cs` 用十几行展示了两个世界。生成器为温度计的固件生成 C 的 `Sensor`，为网关、服务或应用生成 C#、Java 和 TypeScript 的 `Hub`。在这个 Zigbee 描述中，每个主机都有全部十种语言。`Node` 和集群主机作为固件运行在灯或开关上，也作为网关、云服务或应用运行。

**在 Zigbee 中，人们把两个世界分开构建**。Connectivity Standards Alliance 发布的是规范，而不是代码。协议栈来自芯片厂商，用 C 编写，用于它们自己的无线芯片。计算机经由协调器 USB 适配器和该适配器的串口协议接入网络。面向计算机语言的库是各自独立的社区项目，每个库都手工编写 Cluster Library：

- TypeScript 的 zigbee-herdsman，位于 Zigbee2MQTT 之下
- Python 的 zigpy，位于 Home Assistant 的 ZHA 之下
- Java 的 com.zsmartsystems.zigbee，位于 openHAB 的 Zigbee binding 之下
- C# 的 ZigbeeNet，几乎是 Java 库的移植

每个库涵盖其作者所需的集群和 USB 适配器。每个库有自己的 API，而且没有一个能在设备上运行。借助 AdHoc，计算机和微控制器是同一个描述的主机。它们之间的 pack 在两侧是相同的 pack。新增一种语言或一个集群，只是再运行一次生成器，而不是写一个新库。

<a id="no-mqtt-your-own-broker-in-half-an-hour"></a>
## 不用 MQTT：半小时做出你自己的代理

![两行比较一个读数从传感器到应用的路径。上面一行是典型的 Zigbee 家庭安装，有六个方框。前三个是带有芯片厂商 C 协议栈的传感器、一个协调器 USB 适配器，以及 TypeScript 的 zigbee-herdsman。后三个是桥接 Zigbee2MQTT、一个 MQTT 代理和应用。方框之间的箭头带有标签：Zigbee 无线、USB 适配器的串口协议、一个 API、MQTT 加 JSON，以及又一次 MQTT 加 JSON。一条红色说明文字说：五种协议，每一步都要转换。下面一行是使用 AdHoc，有三个方框：C 的设备、C# 的代理，以及 TypeScript 和 Java 的应用。两个箭头都带有标签：同样的类型化 pack。下面一行上方有一个方框：PubSub.cs，一个描述。标签为“生成”的黄色虚线从这个方框通向全部三个方框。](docs/img/readme-chain.zh-CN.svg)

AdHoc 生成两个世界通信所需的一切，或者运行时库已经具备这些。这包括 pack 及其序列化、分发、状态机，还包括人们通常为之添加消息代理的那些服务：

| 你需要 | AdHoc 提供 |
|:--|:--|
| 在链路丢失后继续、并保留其订阅的会话 | `[Resumable(seconds)]`：会话连同其 Actor 和状态一起挂起，对端认领它（[手册](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.zh-CN.md#keeping-a-session-across-a-lost-connection)） |
| 跨越链路丢失，只送达一次且按序送达 | `Resumable<HOST, PACKS>`：发送方保存日志，并从链路断开处的那个字节起，重新发送接收方没有收到的内容。pack 不增加额外字节（[手册](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.zh-CN.md#guaranteed-delivery)） |
| 在 UDP 上做到同样的事 | `[UDP(seconds)]`：每个 pack 在两个方向上都保证送达，`[UDP<…>]` 则把快照排除在外（[手册](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.zh-CN.md#udp-connections)） |
| 每个主题的订阅者 | `[Grouped]` Actor：主机把所有连接的实例保存在分组中（[手册](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.zh-CN.md#actors-of-many-connections-grouped)） |
| 收到的消息的扇出 | `Broadcaster`：主机把收到的字节捕获一次，并放入每个订阅者的队列，不做第二次序列化（[手册](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.zh-CN.md#broadcast-of-a-received-pack-the-bytes-captured-once)） |
| 控制谁发布、谁订阅 | 角色与权限（[手册](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.zh-CN.md#roles-and-rights)） |
| 网关后面的设备 | 虚拟连接和中继（[手册](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.zh-CN.md#virtual-connections-and-relays)） |

因此，你不需要单独的代理协议。典型的 Zigbee 家庭安装有许多步骤。一个读数从设备的无线部分出发，经过协调器 USB 适配器、主机端的库和 Zigbee2MQTT 这样的桥接。然后它到达使用字符串主题和 JSON 载荷的 MQTT 代理，再到达应用。每一步都有自己的协议和一次转换。借助 AdHoc，设备、代理和应用是同一个描述的主机，同样的类型化 pack 一路传到底。

**半小时做出你自己的 MQTT**。`examples/PubSub.cs` 是一个约 120 行的发布/订阅代理，其中大部分是注释：

- C 的设备发布读数。
- C# 的代理保存每个主题的订阅，并把每个读数发送给它的订阅者。
- TypeScript 和 Java 的应用订阅。
- 会话在链路丢失后继续，Subscribe 和 Unsubscribe 这两个 pack 保证送达。

代理的核心是一个连接：

```csharp
[Resumable(60 * 60)]                         // 应用的会话为该应用等待一小时
interface AppToBroker : Connects<App, Broker> {
    // Subscribe 和 Unsubscribe 只到达一次且按序到达，即使链路丢失
    interface Subscriptions : Resumable<App, (App.Subscribe, App.Unsubscribe)> {
        int resumable_megabytes => 1;
    }

    [Grouped]                                // 代理把所有应用的订阅保存在分组中
    interface Subscription : Actor {
        int Actor.MaxActiveInstances => 64;  // 每个应用最多 64 个主题

        [L____________<Live, App.Subscribe>]
        struct Start { }

        [____________r<Device.Reading>]      // 代理发送该主题的读数
        [L____________<End, App.Unsubscribe>]
        struct Live { }
    }
}
```

与 MQTT 不同，载荷不是一组不透明的字节。读数是一个类型化 pack，编译器在每种语言中检查它。

> [!NOTE]
> 向订阅者的扇出是尽力而为的。队列已满的订阅者会错过一条消息。如果丢失很重要，描述可以让进入代理的那一段保证送达。保证送达段在发送方保存至少 1 MB 的日志。因此，小芯片发送普通 pack，下一个读数会替代丢失的读数。

<a id="strengths-and-weaknesses"></a>
## 优势与不足

| | Zigbee：一个通用协议 | 用 AdHoc 制作的专用协议 |
|:--|:--|:--|
| 对端是谁 | 任何人，任何厂商，直到运行时才知道 | 一个描述的主机，构建时就已知 |
| 互操作性 | 跨厂商，通过认证 | 一个描述的所有主机之间：一个产品，或一个厂商的整个设备家族 |
| 帧携带什么 | 数据，以及陌生方读取数据所需的内容：ID、类型、应用配置文件、端点 | 数据和线路 ID |
| 设备上的代码 | 协议栈、必选集群、通用的属性处理、调试入网 | 只有设备发送和接收的 pack |
| 类型检查 | 在运行时，靠数据类型标签 | 在编译时，在两侧 |
| 发现与协商 | 内置，必不可少 | 不必要：描述就是约定 |
| 协议的变更 | 经由标准组织，带来新属性、集群修订版和向后兼容的规则 | 编辑描述并重新生成，编号表保留线路 ID |
| 传输层 | 自己的无线协议栈：IEEE 802.15.4、网状路由、网络安全 | 项目的任何传输层：套接字、UART、无线，以及用于多跳的中继和虚拟连接 |
| 语言与平台 | 无线芯片上的协议栈，计算机则经由协调器和厂商的 SDK | 一个描述，十种语言：裸微控制器上的 C、C++ 和 Rust，以及计算机上的 Java、C#、TypeScript、Go、Swift、Dart 和 Python |
| 生态 | 庞大：认证产品、网关、工具 | 你自己的：描述就是你的标准 |
| 设计工作 | 从库中选择集群和设备类型 | 自己设计 pack，以某个标准的库为参考 |

<a id="which-protocol-for-which-case"></a>
## 何种情况用何种协议

- **Zigbee**，即真正的 Zigbee：当产品必须与你无法控制的设备、网关和应用协同工作时。例如，一盏必须能加入任何经过认证的中枢的灯，或一个面向现有生态的传感器。
- **AdHoc，专用**：当你控制每一端时，例如你的传感器和你的中枢、你的设备和你的应用、你的产线上你的机器。这时通用性只是一种代价。为任务制作的协议更小、更容易修改，而且由编译器检查。
- **AdHoc，在你自己的世界中通用**：当一个厂商希望它的设备家族协同工作，成为它自己的“Zigbee”时。像本描述一样，使用一个公共核心，每个功能一个项目。你一个晚上就能建好它，每个设备仍然只生成它使用的内容。即使如此，也要让每个功能在其任务允许的范围内尽量窄。
- **桥接**：当两个世界相遇时，即产品内部用专用的 AdHoc 协议，网关对外讲 Zigbee。本项目的 Zigbee 语义在这里有帮助。

<a id="how-the-description-is-organized"></a>
## 描述的组织方式

![描述分为三层。顶层是项目 ZigbeeCore。它的主机 Node 有 NWK、APS、ZDP 和 TLV。该项目还有连接 Link 和 Mesh，以及 ZCL 基础。中间层显示 ZclBasic、ZclIdentify、ZclOnOff 和 ZclLevel 等集群项目，以及一个表示总共 101 个集群的方框。每个集群方框有两个主机：Server 和 Client。标签为“扩展”的箭头从各集群向上指向 ZigbeeCore。底层显示设备项目：DimmableLight、DimmerSwitch 和 TemperatureSensor，以及用于网关、含全部 101 个集群的 ZigbeeAll。来自各设备的线汇成一条线，箭头从这条线向上指向各集群，标签为：每个设备扩展它拥有的集群。底部的一条黄色注释说：每个主机只得到它使用的 pack、枚举和常量。](docs/img/readme-layers.zh-CN.svg)

描述的结构与 Zigbee 设备相同：一个每个设备都有的核心，每个集群一个项目。设备描述扩展该设备的集群项目。然后，AdHoc 只给每个主机该主机使用的 pack、枚举和常量。

| 文件 | 项目 | 内容 |
|:--|:--|:--|
| `ZigbeeCore.cs` | `ZigbeeCore` | 带协议栈的主机 `Node`（NWK、APS、ZDP 以及 Annex I 的 TLV 都在它的主体中），以及连接 `Link` 和 `Mesh`。在项目级别：每个主机都需要的类型（地址、密钥、`ZclStatus`、ZCL 数据类型）和 ZCL 基础（第 2 章：通用命令、头部） |
| `clusters/<NN-Chapter>/<Cluster>.cs` | `Zcl<Cluster> : ZigbeeCore` | 一个 ZCL 集群：主机 `<Cluster>Server` 和 `<Cluster>Client`，以及连接 `<Cluster>Link`。共有 101 个集群，即 ZCL 第 3 至 15 章 |
| `clusters/<NN-Chapter>/<Name>.lib.cs` | `Zcl<Name> : ZigbeeCore` | 一些集群共用的值集，没有主机，也没有连接。使用这些值集的集群扩展它们：`BasicIo`、`LightSensor`、`SmartEnergyUnits` |
| `clusters/<NN-Chapter>/README.md` | | 该章：它的集群有什么用途，以及转换如何映射它们 |
| `devices/*.cs` | 例如 `DimmableLight : ZclBasic, ZclIdentify, …` | 示例设备：一个产品取用它拥有的集群 |
| `examples/Thermometer.cs` | `Thermometer` | AdHoc 的方式，用于对比：一个温度计及其中枢，两个 pack，什么也不扩展 |
| `examples/PubSub.cs` | `PubSub` | 你自己的发布/订阅代理：C 的设备、C# 的代理、TypeScript 和 Java 的应用，带会话、保证送达的订阅和扇出 |
| `ZigbeeAll.cs` | `ZigbeeAll : Zcl…`（全部 101 个） | 合在一起的所有集群：用于网关，也用于在一次运行中检查完整的描述 |

描述约有 31 000 行：核心 4 700 行，集群 26 500 行。

<a id="describe-a-device"></a>
## 描述一个设备

设备描述是一个项目，它扩展该设备的集群项目：

```csharp
public interface DimmableLight : ZclBasic, ZclIdentify, ZclGroups, ZclScenes, ZclOnOff, ZclLevel { }
```

灯的固件来自灯所运行的主机：`Node`、`BasicServer`、`IdentifyServer`、`GroupsServer`、`ScenesServer`、`OnOffServer` 和 `LevelServer`。

控制这盏灯的开关是 `devices/DimmerSwitch.cs`。它运行 `Node`、它自己的实用集群（Basic、Identify、Power Configuration）的服务器，以及 `OnOffClient` 和 `LevelClient`。

每个主机只得到它发送和接收的内容。规范中的其他集群根本不在该设备的描述中。

使用另一个集群的类型的集群，扩展那个集群的项目：

- Pulse Width Modulation 扩展 Level Control，因为它的命令就是 Level Control 的命令。
- IAS ACE 扩展 IAS Zone，以使用区域类型和区域状态。

<a id="check-the-description"></a>
## 检查描述

AdHocAgent 每次根据描述生成代码时都会检查描述。本描述的每个项目都通过这项检查，没有错误也没有警告：核心、单独检查的 101 个集群、设备、示例和 `ZigbeeAll`。

AdHocAgent 写入编号表，即每个文件顶部的 `/** packs … */` 注释。这些表是描述的一部分。它们让线路 ID 保持稳定，因此由这些项目构建的每个设备都给一个 pack 相同的 ID。AdHocAgent 每次在描述文件上运行时都会更新这些表。

> [!WARNING]
> 把编号表置于版本控制之下。如果某个表丢失，AdHocAgent 会给出新的线路 ID，新设备将无法理解旧设备。

<a id="how-zigbee-maps-onto-adhoc"></a>
## Zigbee 如何映射到 AdHoc

| Zigbee | AdHoc |
|:--|:--|
| 任何设备的协议栈：协调器和信任中心、路由器、终端设备 | 主机 `Node`，全部十种语言。角色是值 `LogicalType`，与 Zigbee 协议栈中一样。NWK、APS、ZDP 和 TLV 位于 `Node` 的主体中，因此只有 `Node` 拥有它们 |
| 邻居之间的一跳 IEEE 802.15.4 | `Link : Connects<Node, Node>`：NWK 命令 |
| 跨路由器的端到端送达 | `Mesh : VirtuallyConnects<Node, Node, Node>`，带 65 536 条隧道，16 位的隧道 ID 与网络地址同宽。它携带 APS 安全命令（Actor `ApsSecurity`）和 ZDP（Actor `DeviceProfile`） |
| ZCL 集群 | 扩展 `ZigbeeCore` 的项目 `Zcl<Cluster>` |
| 集群的服务器侧和客户端侧 | 主机 `<Cluster>Server` 和 `<Cluster>Client`，二者之间是 `<Cluster>Link : Connects<<Cluster>Client, <Cluster>Server>` |
| 集群的命令 | 发送它的主机中的一个 pack：从客户端到服务器的命令在 `<Cluster>Client` 中，从服务器到客户端的命令在 `<Cluster>Server` 中。链路的状态让每一侧发送自己的命令 |
| 通用命令（ZCL 第 2 章） | 项目级别的 `ZclFoundation` 的 pack，位于 Named Pack Set `ZclGeneralCommands` 中，在每条集群链路上双向发送 |
| ZCL 帧控制中的方向位 | 没有字段：发送通用命令的主机给出它的方向 |
| 集群标识符和属性标识符 | `<Cluster>Server` 中的 `Cluster.ID` 和 `enum Attribute : ushort`。客户端主机通过 `_<@<Cluster>Server>` 得到它们。客户端属性（`ClientAttribute`）在 `<Cluster>Client` 中 |
| 命令标识符 | pack 中的常量 `COMMAND_ID`。线路 ID 是 AdHoc 自己的 ID |
| 存在位、计数、长度、帧控制 | 不上线。可能缺失的字段是可为空的，计数的列表是带上限的数组 |
| TLV（Annex I） | `Node.Tlvs` 和 `Node.GlobalTlvs` 的可选字段，以及携带它们的 pack 的可选字段 |
| 事务序号（ZDP、ZCL） | 头部字段 `zdp_transaction` 和 `zcl_transaction`。在 127 个八位组的帧中，一个八位组的代价小于一个 RPC Actor 的地址 |
| ZCL 帧的 APS 寻址：端点、组、应用配置文件 | 头部 `ApsDelivery`。每个集群用 `Modify<ApsDelivery>`（`<Cluster>ApsDelivery`）把自己的命令加入其中，并以同样方式加入 `ZclHeader` |
| 64 位 IEEE 地址、16 位网络地址、128 位密钥 | TYPEDEF `IeeeAddress`（ulong）、`NwkAddress`（ushort）和 `Key128`（UInt128） |

<a id="decisions-taken-in-the-conversion"></a>
### 转换中做出的决定

<details>
<summary>十项决定及其理由</summary>

- **多个项目，而不是一个文件**。Zigbee 设备实现协议栈和一些集群。核心是一个项目，每个集群是一个扩展核心的项目。设备扩展它拥有的集群。命名空间是 `org.unirail.Zigbee`。
- **一个集群就是两个主机**。ZCL 给每个集群一个客户端侧和一个服务器侧，设备可以有其中一侧或两侧。例如，灯是 On/Off 服务器，开关是 On/Off 客户端。每一侧都是一个主机，因此设备只生成它拥有的那些侧。
- **每个 pack 位于发送它的主机中**。每个枚举和常量集位于拥有它的主机中。协议栈位于 `Node` 的主体中，因此集群主机不携带协议栈的任何部分。集群的值集位于它的服务器主机中，并通过 `_<@<Cluster>Server>` 到达客户端。核心的项目级别只有每个主机都需要的内容。
- **共享的值集位于库中**。一些集群共用的值集是库项目（`*.lib.cs`）。使用这些值集的集群扩展它们。只有一个集群使用的条目，例如 OTA 文件格式，位于该集群的服务器主机中。
- **集群链路是客户端和服务器之间的直接连接**。在真实网络中，ZCL 帧经过协议栈的 APS 数据服务。这里的传输层是应用交给生成的连接的那个传输层（`External`）。头部 `ApsDelivery` 携带 APS 帧的寻址。
- **带持久状态的功能组 Actor，而不是 RPC**。Zigbee 用一条单独的命令应答请求，并用事务序号把二者配对。这个序号是一个头部字段。
- **`Mesh` 隧道的线路 ID 是 127**，位于核心的编号表中。核心不给通用命令 ID，因为核心从不发送它们，每个集群项目自己为它们编号。隧道在 17 时，一个扩展集群项目的项目遇到隧道和 `DefaultResponse` 共用一个 ID。值 127 高于集群链路的每个 ID（最多 82），且低于 128。
- **来自规范的数值保持显式**：命令、集群和属性 ID，状态码。
- **属性相同的集群用一个项目**。Concentration Measurement 和 Water Content 在许多 ID 下有同一种属性布局。它们各自是一个带 `enum ClusterId` 的项目。
- **已弃用的条目保留**，它们的注释中带有 deprecated 一词。桥接会在真实网络上遇到它们。同名的两个 pack，每个方向一个（Iso7816 Tunnel `TransferApdu`），是两个主机中的两个 pack。

</details>

<a id="departures-from-the-specification"></a>
### 与规范的偏离

- **线上不兼容，这是有意的设计**。兼容不是目标。Zigbee 的线上格式包括 IEEE 802.15.4 PHY 和 MAC、NWK 和 APS 帧头部以及帧计数器。它还包括 CCM* 辅助安全头和 MIC。AdHoc 生成它自己的线上格式，因此这些条目都不上线。这些数字作为常量和枚举保留，供参考，也供通往真实 Zigbee 协议栈的桥接使用。
- **安全**。描述不对 NWK 帧和 APS 帧的 CCM* 加密建模。它不附加 AdHoc 变换链中的加密阶段，因为这些阶段需要操作系统，而大多数 Zigbee 设备的固件没有操作系统。密钥和密钥交换的命令（Transport Key、密钥协商、Verify Key、Confirm Key）在描述中是数据。
- **路由**。路由发现、路由记录和源路由是 `Link` 上的 NWK 命令。路由器用它们为 `Mesh` 隧道选择下一跳。
- **分片、APS 确认和重复帧剔除**是 AdHoc 传输层的工作。

<a id="what-is-covered"></a>
### 涵盖的内容

<details>
<summary>协议栈和库的各个部分</summary>

| 部分 | 内容 |
|:--|:--|
| NWK（`Node.Nwk`） | Core 3.4 的 15 个命令，它们的 Annex K TLV 作为字段：路由请求与回复、网络状态、离开、路由记录、重新加入、链路状态、网络报告与更新、终端设备超时、链路功率增量、网络调试入网。还有帧常量、`Nwk.Constants`、NIB 属性 ID、NWK 状态码与网络状态码、安全级别与密钥标识符（4.5）、信标请求和带 R23 附录的信标载荷、头部 `NwkHeader`，以及 `Link` 的状态 `Neighbours` |
| APS（`Node.Aps`） | APS 帧常量、状态、AIB 和信任中心策略 ID、密钥类型。Table 4-31 的 12 个 APS 安全命令：每种密钥类型的 Transport Key、Request Key、Switch Key、Update Device、Remove Device、Tunnel、Verify Key、Confirm Key、上行和下行的 Relay Message。还有 Annex G 常量以及 `Mesh` 的 Actor `ApsSecurity` |
| ZDP（`Node.Zdp`） | 节点描述符、电源描述符和简单描述符。R23.2 的 60 个 ZDP 请求、响应和通告，包括 `Security_*` 命令和 R23 本地 TLV。还有 ZDO 状态、头部 `ZdpHeader` 以及 `Mesh` 的 Actor `DeviceProfile` |
| ZCL 基础 | 23 个通用命令、数据类型、用于任何 ZCL 值的 `AttributeValue`（数组、集合和结构，递归）、全局属性 |
| ZCL 集群 | ZCL 修订版 8 第 3 至 15 章的每个集群：集群 ID、每个属性 ID（注释中带类型、访问权限和默认值）、每个命令及其字段、值枚举和位图 |

</details>

<a id="known-gaps-and-contradictions-in-the-specification"></a>
### 规范中已知的缺漏与矛盾

<details>
<summary>缺漏，以及规范自相矛盾之处</summary>

相关条目的注释记录了这些地方。主要的有：

- 在 PDF 文本中，ZCL 修订版 8 的一些属性表已损坏。一些默认值对不上任何一行，因此描述省略了它们：Thermostat 0x0003 至 0x0009，Door Lock 0x0020 至 0x002B，Pump 0x0013 至 0x0017。
- Core：`trustCenterPolicies` 和 `allowJoins` 有相同的 AIB ID 0xAD。密钥协商状态“complete”在 Table 4-36 中是 0x02，在 4.4.9.2.2 中是 0x03。NWK `UNSUPPORTED_FEATURE` 在 3.4.11.3.2 中是 0x01，在 Table 3-61 中是 0x02，描述采用该表的值。Mgmt_NWK_Unsolicited_Enhanced_Update_notify 在 Table 2-100 中是 0x803B，在它自己的节中是 0x003B，描述采用 0x803B。
- 描述不对以下条目建模：
  - NIB 表的内容（邻居表、路由表、地址映射表）
  - Analog、Binary 和 Multistate 集群的应用用途表
  - 厂商专用的范围
  - 一些 Smart Energy 状态位图的位布局（它们的属性 ID 存在）
  - Zigbee Direct 的密钥描述符（只有密钥类型值存在）
- 已弃用的 ZDP 命令只有它们的集群 ID（`Node.Zdp.DeprecatedClusterIds`），因为 R23.2 只保留了它们的标题。
- AdHoc 不接受只有一个成员的枚举。因此，只有一个已定义位的位图是一个常量或一个 `bool` 字段。

</details>

<a id="sources-and-copyright"></a>
## 来源与版权

| 文档 | 版本 |
|:--|:--|
| Zigbee Specification (Core)，CSA 文档 05-3474-23 | 修订版 23.2，2025 年 11 月 10 日（Zigbee 4.0） |
| Zigbee Cluster Library Specification，文档 07-5123 | 修订版 8，2019 年 12 月（最新的公开 ZCL） |

Connectivity Standards Alliance 于 2025 年 11 月宣布了 Zigbee 4.0。Zigbee 4.0 即 Core R23.2，加上 Base Device Behavior 3.1、Device Type Library 1.0 和 Zigbee Direct 1.1。Base Device Behavior 是一组过程，例如调试入网的步骤和超时，而不是帧。Device Type Library 说明一种设备类型必须有哪些集群。这两份文档不增加帧，因此转换不包含它们。

这两份文档的官方来源是 CSA 的下载表单：<https://csa-iot.org/developer-resource/specifications-download-request/>。

**版权**。规范的版权归 Connectivity Standards Alliance 所有。注释是用自己的话写成的简短说明，并引用章节。它们不是规范文本的副本。标识符、数字和表格数据与规范中一致。请结合规范阅读注释。
