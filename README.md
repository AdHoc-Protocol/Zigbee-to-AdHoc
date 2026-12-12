English | [简体中文](README.zh-CN.md) | [日本語](README.ja-JP.md) | [한국어](README.ko-KR.md)

# Zigbee in AdHoc

**The Zigbee 4.0 stack and the full Zigbee Cluster Library, written as an AdHoc description. AdHoc generates the code of devices, gateways and apps in the languages that you select: C, C++, Rust, Java, C#, TypeScript, Go, Swift, Dart or Python.**

This project shows two things. First, AdHoc can build a universal protocol, and here this protocol is Zigbee, cluster by cluster. Second, a product often does not need a universal protocol, and AdHoc makes a smaller protocol for the task.

- **101 clusters**: the full Zigbee Cluster Library, revision 8, chapters 3 to 15. Each cluster is a project of its own.
- **The full stack** of Zigbee Core R23.2: NWK, APS, ZDP and the TLVs of Annex I.
- **About 31 000 lines of C#.** Each pack, field, enum member and constant has a comment that names its section in the specification.
- **Ten languages from one description**: C, C++ and Rust on a bare microcontroller, and also Java, C#, TypeScript, Go, Swift, Dart and Python on computers.
- **No errors and no warnings.** AdHocAgent accepts every project: the core, each cluster alone, the devices, the examples, and all clusters together.

**Contents:** [Two ideologies](#two-ideologies-of-a-protocol) · [One thermometer](#one-thermometer-two-protocols) · [Both cases](#adhoc-covers-both-cases) · [Two worlds](#two-worlds-one-description) · [No MQTT](#no-mqtt-your-own-broker-in-half-an-hour) · [Which protocol](#which-protocol-for-which-case) · [Organization](#how-the-description-is-organized) · [Describe a device](#describe-a-device) · [Mapping](#how-zigbee-maps-onto-adhoc) · [Sources](#sources-and-copyright)

## Two ideologies of a protocol

Zigbee is **one universal protocol**. It is one design for every device of every vendor. AdHoc is **a universal tool that makes protocols**, and it covers both cases:

- **A generalized protocol**, when this is your goal. This project shows how: it expresses every concept of Zigbee in AdHoc.
- **A specialized protocol** for one concrete project, with nothing that the project does not use. The name AdHoc comes from this case. For a concrete product, this case gives the better result.

**Zigbee: one protocol for every case.** Zigbee is written for an open market. A device does not know whose gateway, switch or app it will meet. For this reason, the protocol carries everything that a stranger needs to understand the device:

- attribute identifiers and data type tags in every report
- profiles, endpoints and cluster identifiers in every frame
- discovery at run time: Discover Attributes, Discover Commands, Simple Descriptor
- mandatory clusters (Basic, Identify) and device types that every product must implement
- one generic way to read, write, configure and report any attribute of any cluster

Every device carries this machinery, even the smallest sensor.

**AdHoc: a protocol for one project.** *Ad hoc* means "for this purpose". The protocol is a part of the build of a concrete project. AdHoc generates all participants from one description, so each side knows the packs of the other side at compile time. The protocol carries only what the project does. It has no identifiers that tell what a value is, no type tags, no discovery and no packs that nobody sends. A device runs only the code for the packs that it sends and receives.

The difference is **the time when a peer becomes known**. Zigbee moves this knowledge into the frames and into the run time. AdHoc moves it into the description and into the compile time.

## One thermometer, two protocols

![Two horizontal bars compare one temperature report. The upper bar is Zigbee: 53 octets on the air. In order, the first parts are the MAC header (9), the NWK header (8), the auxiliary security header (14) and the APS header (8). The next parts are the ZCL header (3), the attribute id and data type (3), the value (2), the MIC (4) and the CRC (2). All parts are red, except the value, which is blue. The lower bar is AdHoc: 3 bytes, the wire id (1) and the value (2), plus the frame of the link that you use. A caption says that in Zigbee only 2 of the 53 octets are the temperature.](docs/img/readme-thermometer.svg)

### The thermometer in Zigbee

A temperature sensor sends a 16-bit value in the general command Report Attributes (ZCL 2.5.11). On the air, one report has 53 octets, and only 2 of them are the temperature. The PHY adds one more octet for the length.

<details>
<summary>Where the 53 octets come from</summary>

| Part | Octets | Source |
|:--|--:|:--|
| ZCL payload: attribute id 2, data type 1, value 2 | 5 | ZCL 2.5.11.1 |
| ZCL header: frame control, transaction number, command id | 3 | ZCL Figure 2-2 |
| APS header: frame control, endpoints, cluster id, profile id, counter | 8 | Core Figure 2-3 |
| NWK header: frame control, addresses, radius, sequence number | 8 | Core Figure 3-4 |
| NWK auxiliary security header | 14 | Core Figure 4-24, Table 4-40 |
| NWK MIC (security level 5, ENC-MIC-32) | 4 | Core 4.5.1.1.1, Table 4-40 |
| IEEE 802.15.4 MAC header (9) and CRC (2) | 11 | Core Table 4-40 |
| **Total** | **53** | |

</details>

Above the network layer, the ZCL and APS headers and the payload have 16 octets. Only 2 octets of the 16 are the value. The other 14 octets tell a stranger the profile, the endpoint, the cluster, the attribute and the data type.

The device also implements the clusters Basic and Identify. It answers Read Attributes, Configure Reporting, Discover Attributes and Default Response, and it goes through the commissioning of Base Device Behavior. Most of this work exists because the peer is unknown.

### The thermometer in AdHoc

`examples/Thermometer.cs` describes the same product in the AdHoc way:

```csharp
/**
<see cref='InC'/>+-
*/
struct Sensor : Host {              // the thermometer: firmware in C
    public class Reading { [MinMax(-4_000, 12_500)] short centi_celsius; }
}
/**
<see cref='InCS'/>+-
<see cref='InJAVA'/>+-
<see cref='InTS'/>+-
*/
struct Hub : Host {                 // the hub: C#, Java and TypeScript
    public class Interval { [MinMax(10, 3_600)] ushort seconds; }
}
interface Link : Connects<Sensor, Hub> {
    [l____________<Sensor.Reading>]
    [____________r<Hub.Interval>]
    struct Live { }
}
```

The language markers in the doc comment of a host select the languages of that host. Here, the generator makes `Sensor` in C, and `Hub` in C#, Java and TypeScript. A host can have one language or many. To move the hub to another language, change its markers and generate again.

**All hosts understand each other on the wire.** The description sets the bytes of each pack, and the language does not change them. A `Reading` from the C firmware has the same bytes that the hub in Java or TypeScript reads. You write no adapter and no second definition of the pack. When the hub changes its language, the firmware of the sensor stays the same.

A report is the wire id of the pack (1 byte) and the value (2 bytes). The link that you use adds its own frame. The firmware has code for exactly two packs.

The compiler checks on both sides that the value is a signed 16-bit temperature in hundredths of a degree. No data type tag does this check at run time. If the product needs humidity later, add a field or a pack to the description and generate both sides again. The numbers tables keep the wire ids of the old packs.

### The thermometer in this project

`devices/TemperatureSensor.cs` writes the Zigbee way in AdHoc. The temperature still travels in `ZclFoundation.ReportAttributes`:

- The pack has an array of `AttributeReport`. Each item has an attribute id and a generic `AttributeValue`: a data type tag and a choice of seven representations, recursive for arrays and structures.
- The headers `ApsDelivery` (endpoints, group, profile) and `ZclHeader` (transaction number) go with it.
- Every cluster link carries all 23 general commands. As a result, every cluster host has code for all of them.

The translation keeps the universality of Zigbee, and with it the cost.

## AdHoc covers both cases

**A generalized protocol, when this is the goal.** This project is such a protocol: a universal protocol like Zigbee, built in AdHoc from the Zigbee specification. Wire compatibility with real Zigbee devices is not a goal. The point is that the universal approach is open to everyone.

Think of a maker of controllers, sensors and switches who wants a Zigbee-like world for its own devices. This world has a common core, clusters, client and server sides, attributes and discovery. With AdHoc, the maker builds it in an evening:

- The description is the standard.
- AdHocAgent checks the description, and the generator makes the code in ten languages.
- A new device type is a new project that extends the clusters of the device.

**A specialized protocol, when there is no such goal.** Then AdHoc helps the other way: it makes the protocol for the task, as in `examples/Thermometer.cs`. For a concrete product, this is the better result. A generalized protocol has the same costs in your own world as in Zigbee:

- Identifiers and type tags go on the wire with every value.
- Values go through generic containers, and the checks occur at run time, not at compile time.
- Every link carries the general commands and their code, whether the device needs them or not.
- Comments and enum values keep the meaning, not the types of the packs.
- The protocol pays for peers that the product never meets.

**The choice is yours, and the tool is the same for both cases.**

What this demonstration gives you:

- **It shows that the concepts map.** A cluster is a project, and its two sides are hosts. A command is a pack in the host that sends it. Attributes and value sets are enums. A device is a project that extends the clusters that it has.
- **It shows how to organize a universal world of your own** in AdHoc: a core project and one project for each function. Each device still generates only what it uses.
- **It is a catalog of Zigbee semantics**: identifiers, ranges, units and behavior. Use it when you design a narrow protocol for a product in the same domain.
- **It is a start for a bridge** to a real Zigbee network. Such a bridge needs these numbers.

## Two worlds, one description

AdHoc connects two worlds: **microcontrollers** and **big computers**. From one description, AdHoc generates code for both worlds equally well. Both ends of a connection come from the same file, so they always agree.

**Microcontrollers.** Hosts in C, C++ and Rust run on a bare chip without an operating system (Cortex-M, `no_std`).

- The runtime library keeps the serialization core apart from the network part. A small host takes only the core.
- The generated code gets to the link only through `External`. For this reason, all logic of the conversation runs over any link: UART, RS-485, radio or your own stack. This logic includes the dispatch by wire id, actors, states and roles.
- Without an operating system, the code runs in one thread without locks. With an RTOS, it uses the locks of the RTOS.
- A device pays only for what it uses. It gets string code only if a pack has a string field. It gets timers, tunnels, guaranteed delivery and actor instances only if the description declares them.

**Big computers.** The same description gives Java, C#, TypeScript, Go, Swift, Dart and Python, and also C, C++ and Rust. These hosts are servers, gateways, desktop and mobile apps, browsers and tools. The runtime library has its own transports: TCP, UDP, WebSocket, relays and virtual connections across hosts.

`examples/Thermometer.cs` shows both worlds in a dozen lines. The generator makes `Sensor` in C for the firmware of the thermometer. It makes `Hub` in C#, Java and TypeScript for a gateway, a service or an app. In this Zigbee description, every host has all ten languages. `Node` and the cluster hosts run as firmware on a light or a switch, and also as a gateway, a cloud service or an app.

**With Zigbee, people build the two worlds apart.** The Connectivity Standards Alliance publishes specifications, not code. The stacks come from chip vendors, in C, for their own radio chips. A computer gets to the network through a coordinator dongle and the serial protocol of that dongle. The libraries for computer languages are separate community projects, and each of them writes the Cluster Library by hand:

- zigbee-herdsman in TypeScript, under Zigbee2MQTT
- zigpy in Python, under ZHA in Home Assistant
- com.zsmartsystems.zigbee in Java, under the Zigbee binding of openHAB
- ZigbeeNet in C#, almost a port of the Java library

Each library covers the clusters and dongles that its authors needed. Each library has its own API, and none of them runs on the device. With AdHoc, the computer and the microcontroller are hosts of one description. The packs between them are the same packs on both sides. A new language or a new cluster is one more run of the generator, not a new library.

## No MQTT: your own broker in half an hour

![Two rows compare the path of one reading from a sensor to an app. The upper row is a typical Zigbee installation at home, with six boxes. The first three are the sensor with the stack of the chip vendor in C, a coordinator dongle, and zigbee-herdsman in TypeScript. The last three are the bridge Zigbee2MQTT, an MQTT broker, and the app. The arrows between the boxes have labels: Zigbee radio, the serial protocol of the dongle, an API, MQTT with JSON, and MQTT with JSON again. A red caption says: five protocols and a translation at each step. The lower row is AdHoc, with three boxes: the device in C, the broker in C#, and the apps in TypeScript and Java. Both arrows have the label: the same typed packs. Above the lower row is a box: PubSub.cs, one description. Dashed yellow lines with the label generated go from this box to all three boxes.](docs/img/readme-chain.svg)

AdHoc generates everything that the two worlds need to talk, or the runtime library has it. This includes the packs and their serialization, the dispatch, the state machines, and also the services that people usually add a message broker for:

| You need | AdHoc gives |
|:--|:--|
| A session that continues after a lost link, with its subscriptions | `[Resumable(seconds)]`: the session parks with its actors and states, and the peer reclaims it ([Manual](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md#keeping-a-session-across-a-lost-connection)) |
| Delivery once and in order, across lost links | `Resumable<HOST, PACKS>`: the sender keeps a journal and sends again what the receiver did not get, from the byte where the link broke. The packs get no extra bytes ([Manual](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md#guaranteed-delivery)) |
| The same over UDP | `[UDP(seconds)]`: every pack is guaranteed in both directions, and `[UDP<…>]` leaves out the snapshots ([Manual](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md#udp-connections)) |
| Subscribers for each topic | `[Grouped]` actors: the host keeps the instances of all connections in groups ([Manual](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md#actors-of-many-connections-grouped)) |
| Fan-out of a received message | `Broadcaster`: the host captures the received bytes one time and puts them in the queue of each subscriber, with no second serialization ([Manual](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md#broadcast-of-a-received-pack-the-bytes-captured-once)) |
| Control of who publishes and who subscribes | roles and rights ([Manual](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md#roles-and-rights)) |
| A device behind a gateway | virtual connections and relays ([Manual](https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md#virtual-connections-and-relays)) |

For this reason, you do not need a separate broker protocol. A typical Zigbee installation at home has many steps. A reading goes from the radio of the device to a coordinator dongle, a host library and a bridge such as Zigbee2MQTT. Then it goes to an MQTT broker with string topics and JSON payloads, and then to the app. Each step has its own protocol and a translation. With AdHoc, the device, the broker and the app are hosts of one description, and the same typed packs go all the way.

**Your own MQTT in half an hour.** `examples/PubSub.cs` is a publish/subscribe broker in about 120 lines, and most of them are comments:

- Devices in C publish readings.
- A broker in C# keeps the subscriptions for each topic and sends each reading to its subscribers.
- Apps in TypeScript and Java subscribe.
- Sessions continue after a lost link, and the packs Subscribe and Unsubscribe are guaranteed.

The center of the broker is one connection:

```csharp
[Resumable(60 * 60)]                         // the session of an app waits one hour for the app
interface AppToBroker : Connects<App, Broker> {
    // Subscribe and Unsubscribe arrive once and in order, across lost links
    interface Subscriptions : Resumable<App, (App.Subscribe, App.Unsubscribe)> {
        int resumable_megabytes => 1;
    }

    [Grouped]                                // the broker keeps the subscriptions of all apps in groups
    interface Subscription : Actor {
        int Actor.MaxActiveInstances => 64;  // up to 64 topics for each app

        [L____________<Live, App.Subscribe>]
        struct Start { }

        [____________r<Device.Reading>]      // the broker sends the readings of the topic
        [L____________<End, App.Unsubscribe>]
        struct Live { }
    }
}
```

Unlike MQTT, the payload is not a set of opaque bytes. The reading is a typed pack, and the compiler checks it in every language.

> [!NOTE]
> The fan-out to subscribers is best effort. A subscriber with a full queue misses a message. If a loss is important, the description can make the leg into the broker guaranteed. A guaranteed leg keeps a journal of at least 1 MB on the side that sends. For this reason, a small chip sends ordinary packs, and the next reading replaces a lost one.

## Strengths and weaknesses

| | Zigbee: one universal protocol | A specialized protocol, made with AdHoc |
|:--|:--|:--|
| Who the peers are | anyone, of any vendor, unknown until run time | the hosts of one description, known at build time |
| Interoperability | across vendors, through certification | between all hosts of one description: one product, or the full family of devices of one vendor |
| What a frame carries | the data, and what a stranger needs to read it: ids, types, profile, endpoints | the data and a wire id |
| Code on a device | the stack, the mandatory clusters, generic attribute handling, commissioning | only the packs that the device sends and receives |
| Type checks | at run time, with data type tags | at compile time, on both sides |
| Discovery and negotiation | built in, necessary | not necessary: the description is the agreement |
| A change of the protocol | through the standards body, with new attributes, cluster revisions and rules of backward compatibility | edit the description and generate again, and the numbers tables keep the wire ids |
| Transport | its own radio stack: IEEE 802.15.4, mesh routing, network security | any transport of the project: sockets, UART, radio, and relays and virtual connections for many hops |
| Languages and platforms | the stack on the radio chip, and computers through a coordinator and the SDK of the vendor | ten languages from one description: C, C++ and Rust on bare microcontrollers, and also Java, C#, TypeScript, Go, Swift, Dart and Python on computers |
| Ecosystem | large: certified products, gateways, tools | your own: the description is your standard |
| Design work | select clusters and device types from the library | design the packs yourself, with the library of a standard as a reference |

## Which protocol for which case

- **Zigbee**, the real one, when the product must work with devices, gateways and apps that you do not control. Examples are a light that must join any certified hub, or a sensor for an existing ecosystem.
- **AdHoc, specialized**, when you control every end: your sensors and your hub, your device and your app, your machines on your production line. Then universality is only a cost. A protocol for the task is smaller, easier to change, and the compiler checks it.
- **AdHoc, universal in your own world**, when a vendor wants a family of its devices to work together, as its own "Zigbee". Use a common core and one project for each function, as in this description. You can build it in an evening, and each device still generates only what it uses. Even then, keep each function as narrow as its task permits.
- **A bridge**, when both worlds meet: a specialized AdHoc protocol inside the product, and a gateway that speaks Zigbee to the outside. The Zigbee semantics of this project help there.

## How the description is organized

![The description in three levels. At the top is the project ZigbeeCore. Its host Node has NWK, APS, ZDP and the TLVs. The project also has the connections Link and Mesh and the ZCL foundation. The middle level shows cluster projects such as ZclBasic, ZclIdentify, ZclOnOff and ZclLevel, and a box for the 101 clusters in total. Each cluster box has two hosts, Server and Client. Arrows with the label extends go up from the clusters to ZigbeeCore. The bottom level shows device projects: DimmableLight, DimmerSwitch and TemperatureSensor, and ZigbeeAll for a gateway with all 101 clusters. Lines from the devices meet in one line. Arrows go up from this line to the clusters, with the label: each device extends the clusters that it has. A yellow note at the bottom says: each host gets only the packs, enums and constants that it uses.](docs/img/readme-layers.svg)

The description has the same structure as a Zigbee device: one core that every device has, and one project for each cluster. A device description extends the cluster projects of the device. Then AdHoc gives each host only the packs, enums and constants that the host uses.

| File | Project | Content |
|:--|:--|:--|
| `ZigbeeCore.cs` | `ZigbeeCore` | the host `Node` with the stack (NWK, APS, ZDP and the TLVs of Annex I in its body), and the connections `Link` and `Mesh`. At project level: the types that every host needs (addresses, keys, `ZclStatus`, ZCL data types) and the ZCL foundation (chapter 2: general commands, headers) |
| `clusters/<NN-Chapter>/<Cluster>.cs` | `Zcl<Cluster> : ZigbeeCore` | one ZCL cluster: the hosts `<Cluster>Server` and `<Cluster>Client`, and the connection `<Cluster>Link`. There are 101 clusters, ZCL chapters 3 to 15 |
| `clusters/<NN-Chapter>/<Name>.lib.cs` | `Zcl<Name> : ZigbeeCore` | value sets that some clusters share, with no host and no connection. The clusters that use them extend them: `BasicIo`, `LightSensor`, `SmartEnergyUnits` |
| `clusters/<NN-Chapter>/README.md` | | the chapter: what its clusters are for, and how the conversion maps them |
| `devices/*.cs` | for example `DimmableLight : ZclBasic, ZclIdentify, …` | example devices: a product takes the clusters that it has |
| `examples/Thermometer.cs` | `Thermometer` | the AdHoc way, for comparison: a thermometer and its hub, two packs, extends nothing |
| `examples/PubSub.cs` | `PubSub` | a publish/subscribe broker of your own: devices in C, a broker in C#, apps in TypeScript and Java, with sessions, guaranteed subscriptions and fan-out |
| `ZigbeeAll.cs` | `ZigbeeAll : Zcl…` (all 101) | all clusters together: for a gateway, and to check the full description in one run |

The description has about 31 000 lines: 4 700 in the core and 26 500 in the clusters.

## Describe a device

A device description is a project that extends the cluster projects of the device:

```csharp
public interface DimmableLight : ZclBasic, ZclIdentify, ZclGroups, ZclScenes, ZclOnOff, ZclLevel { }
```

The firmware of the light comes from the hosts that the light runs: `Node`, `BasicServer`, `IdentifyServer`, `GroupsServer`, `ScenesServer`, `OnOffServer` and `LevelServer`.

A switch that controls the light is `devices/DimmerSwitch.cs`. It runs `Node`, the servers of its own utility clusters (Basic, Identify, Power Configuration), and `OnOffClient` and `LevelClient`.

Each host gets only what it sends and receives. The other clusters of the specification are not in the description of the device at all.

A cluster that uses the types of another cluster extends the project of that cluster:

- Pulse Width Modulation extends Level Control, because its commands are the commands of Level Control.
- IAS ACE extends IAS Zone for the zone types and the zone status.

## Check the description

AdHocAgent checks a description each time it generates code from it. Every project of this description passes this check without errors or warnings. This includes the core, each of the 101 clusters alone, the devices, the examples and `ZigbeeAll`.

AdHocAgent writes the numbers tables: the `/** packs … */` comments at the top of each file. These tables are a part of the description. They keep the wire ids stable, so every device built from these projects gives a pack the same id. AdHocAgent updates the tables each time it runs on the files of the description.

> [!WARNING]
> Keep the numbers tables under version control. If a table is lost, AdHocAgent gives new wire ids, and the new devices do not understand the old devices.

## How Zigbee maps onto AdHoc

| Zigbee | AdHoc |
|:--|:--|
| the stack of any device: coordinator and Trust Center, router, end device | the host `Node`, in all ten languages. The role is the value `LogicalType`, as in a Zigbee stack. NWK, APS, ZDP and the TLVs are in the body of `Node`, so only `Node` has them |
| one IEEE 802.15.4 hop between neighbors | `Link : Connects<Node, Node>`: the NWK commands |
| delivery from end to end across routers | `Mesh : VirtuallyConnects<Node, Node, Node>` with 65 536 tunnels, a 16-bit tunnel id as wide as a network address. It carries the APS security commands (actor `ApsSecurity`) and ZDP (actor `DeviceProfile`) |
| a ZCL cluster | a project `Zcl<Cluster>` that extends `ZigbeeCore` |
| the server side and the client side of a cluster | the hosts `<Cluster>Server` and `<Cluster>Client`, with `<Cluster>Link : Connects<<Cluster>Client, <Cluster>Server>` between them |
| a command of a cluster | a pack in the host that sends it: commands from client to server in `<Cluster>Client`, from server to client in `<Cluster>Server`. The state of the link lets each side send its own commands |
| the general commands (ZCL chapter 2) | packs of `ZclFoundation` at project level, in the Named Pack Set `ZclGeneralCommands`, sent in both directions on every cluster link |
| the direction bit of the ZCL frame control | no field: the host that sends a general command gives its direction |
| the cluster identifier and the attribute identifiers | `Cluster.ID` and `enum Attribute : ushort` in `<Cluster>Server`. The client host gets them with `_<@<Cluster>Server>`. Client attributes (`ClientAttribute`) are in `<Cluster>Client` |
| a command identifier | the constant `COMMAND_ID` in the pack. The wire id is the own id of AdHoc |
| presence bits, counts, lengths, frame control | not on the wire. A field that can be absent is nullable, and a counted list is an array with its limit |
| TLVs (Annex I) | optional fields of `Node.Tlvs` and `Node.GlobalTlvs`, and of the packs that carry them |
| transaction sequence numbers (ZDP, ZCL) | header fields `zdp_transaction` and `zcl_transaction`. In a frame of 127 octets, one octet costs less than the address of an RPC actor |
| APS addressing of a ZCL frame: endpoints, group, profile | the header `ApsDelivery`. Each cluster adds its commands to it with `Modify<ApsDelivery>` (`<Cluster>ApsDelivery`), and to `ZclHeader` in the same way |
| 64-bit IEEE address, 16-bit network address, 128-bit keys | the TYPEDEFs `IeeeAddress` (ulong), `NwkAddress` (ushort) and `Key128` (UInt128) |

### Decisions taken in the conversion

<details>
<summary>Ten decisions and their reasons</summary>

- **Projects, not one file.** A Zigbee device implements the stack and some clusters. The core is one project, and each cluster is a project that extends the core. A device extends the clusters that it has. The namespace is `org.unirail.Zigbee`.
- **A cluster is two hosts.** ZCL gives every cluster a client side and a server side, and a device can have one side or both. For example, a light is the On/Off server, and a switch is the On/Off client. Each side is a host, so a device generates only the sides that it has.
- **Each pack is in the host that sends it.** Each enum and constants set is in the host that owns it. The stack is in the body of `Node`, so cluster hosts carry none of it. The value sets of a cluster are in its server host, and they get to the client through `_<@<Cluster>Server>`. The project level of the core has only what every host needs.
- **Shared value sets are in libraries.** Value sets that some clusters share are library projects (`*.lib.cs`). The clusters that use them extend them. Items that only one cluster uses, such as the OTA file format, are in the server host of that cluster.
- **The cluster link is a direct connection** between client and server. In a real network, the ZCL frame goes through the APS data service of the stack. Here, the transport is the one that the application gives to the generated connection (`External`). The header `ApsDelivery` carries the addressing of the APS frame.
- **Function-group actors with states that stay, not RPC.** Zigbee answers a request with a separate command and matches them with a transaction number. This number is a header field.
- **The wire id of the `Mesh` tunnel is 127** in the numbers table of the core. The core gives the general commands no id, because the core never sends them, and each cluster project numbers them itself. With the tunnel at 17, a project that extends a cluster project met the tunnel and `DefaultResponse` under one id. The value 127 is above every id of a cluster link (82 at most) and below 128.
- **Numeric values from the specification stay explicit**: command, cluster and attribute ids, status codes.
- **One project for clusters with the same attributes.** Concentration Measurement and Water Content have one attribute layout under many ids. Each of them is one project with an `enum ClusterId`.
- **Deprecated items stay**, with the word deprecated in their comments. A bridge meets them on real networks. Two packs with the same name, one in each direction (Iso7816 Tunnel `TransferApdu`), are two packs in two hosts.

</details>

### Departures from the specification

- **Not compatible on the wire, by design.** Compatibility is not a goal. The wire format of Zigbee includes the IEEE 802.15.4 PHY and MAC, the NWK and APS frame headers and the frame counters. It also includes the CCM* auxiliary security header and the MICs. AdHoc generates its own wire format, so none of these items goes on the wire. The numbers stay as constants and enums, for reference and for a bridge to a real Zigbee stack.
- **Security.** The description does not model the CCM* encryption of NWK and APS frames. It does not attach the encryption stages of the AdHoc transform chain. These stages need an operating system, and the firmware of most Zigbee devices has none. The keys and the commands of the key exchange (Transport Key, key negotiation, Verify Key, Confirm Key) are data in the description.
- **Routing.** Route discovery, route record and source routing are NWK commands on `Link`. A router uses them to select the next hop of a `Mesh` tunnel.
- **Fragmentation, APS acknowledgments and duplicate rejection** are the work of the AdHoc transport.

### What is covered

<details>
<summary>The parts of the stack and the library</summary>

| Part | Content |
|:--|:--|
| NWK (`Node.Nwk`) | the 15 commands of Core 3.4 with their Annex K TLVs as fields: route request and reply, network status, leave, route record, rejoin, link status, network report and update, end device timeout, link power delta, network commissioning. Also frame constants, `Nwk.Constants`, NIB attribute ids, NWK and network status codes, security levels and key identifiers (4.5), the beacon request and the beacon payload with the R23 appendix, the header `NwkHeader`, and the `Link` state `Neighbours` |
| APS (`Node.Aps`) | APS frame constants, status, AIB and Trust Center policy ids, key types. The 12 APS security commands of Table 4-31: Transport Key for each key type, Request Key, Switch Key, Update Device, Remove Device, Tunnel, Verify Key, Confirm Key, Relay Message up and down. Also the Annex G constants and the `Mesh` actor `ApsSecurity` |
| ZDP (`Node.Zdp`) | the node, power and simple descriptors. The 60 ZDP requests, responses and announcements of R23.2, with the `Security_*` commands and the R23 local TLVs. Also the ZDO status, the header `ZdpHeader` and the `Mesh` actor `DeviceProfile` |
| ZCL foundation | the 23 general commands, the data types, `AttributeValue` for any ZCL value (arrays, sets and structures, recursively), the global attributes |
| ZCL clusters | every cluster of ZCL revision 8, chapters 3 to 15: the cluster id, every attribute id (with type, access and default in the comment), every command with its fields, the value enums and bitmaps |

</details>

### Known gaps and contradictions in the specification

<details>
<summary>The gaps, and the places where the specification contradicts itself</summary>

The comments of the related items record these places. The main ones:

- In the PDF text, some attribute tables of ZCL revision 8 are damaged. Some defaults do not match a row, so the description leaves them out: Thermostat 0x0003 to 0x0009, Door Lock 0x0020 to 0x002B, Pump 0x0013 to 0x0017.
- Core: `trustCenterPolicies` and `allowJoins` have the same AIB id 0xAD. The key negotiation state "complete" is 0x02 in Table 4-36 and 0x03 in 4.4.9.2.2. NWK `UNSUPPORTED_FEATURE` is 0x01 in 3.4.11.3.2 and 0x02 in Table 3-61, and the description uses the table. Mgmt_NWK_Unsolicited_Enhanced_Update_notify is 0x803B in Table 2-100 and 0x003B in its own section, and the description uses 0x803B.
- The description does not model these items:
  - the contents of the NIB tables (neighbor, routing, address map)
  - the application usage tables of the Analog, Binary and Multistate clusters
  - the ranges for vendors
  - the bit layouts of some Smart Energy status bitmaps (their attribute ids are present)
  - the key descriptors of Zigbee Direct (only the key type values are present)
- Deprecated ZDP commands have only their cluster ids (`Node.Zdp.DeprecatedClusterIds`), because R23.2 keeps only their headings.
- AdHoc does not accept an enum with one member. For this reason, a bitmap with only one defined bit is a constant or a `bool` field.

</details>

## Sources and copyright

| Document | Version |
|:--|:--|
| Zigbee Specification (Core), CSA document 05-3474-23 | Revision 23.2, 10 November 2025 (Zigbee 4.0) |
| Zigbee Cluster Library Specification, document 07-5123 | Revision 8, December 2019 (the latest public ZCL) |

The Connectivity Standards Alliance announced Zigbee 4.0 in November 2025. Zigbee 4.0 is Core R23.2, together with Base Device Behavior 3.1, the Device Type Library 1.0 and Zigbee Direct 1.1. Base Device Behavior is a set of procedures, such as commissioning steps and timeouts, not frames. The Device Type Library tells which clusters a device type must have. These two documents add no frames, so the conversion does not include them.

The official source of both documents is the download form of the CSA: https://csa-iot.org/developer-resource/specifications-download-request/.

**Copyright.** The specifications are copyrighted by the Connectivity Standards Alliance. The comments are short descriptions in their own words, with references to sections. They are not copies of the text of the specification. Identifiers, numbers and table data are as in the specification. Read the comments together with the specifications.
