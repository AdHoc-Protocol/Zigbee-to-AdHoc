# ZCL 03-General

Zigbee Cluster Library, chapter 3: the general clusters, used by devices of every application domain
(Tables 3-1..3-6). Each cluster is a project of its own (one file here) with two hosts. `<Cluster>Server`
holds `Cluster.ID`, the identifiers of its attributes (`Attribute`; their values are read, written and
reported with the general commands of `ZclFoundation`), the value sets of those attributes and the commands
the server sends; `<Cluster>Client` holds the commands the client sends. Every command is a pack with its
`COMMAND_ID`. A command the client side sends and one the server side sends may share an identifier: they
are different packs, in different hosts.

Clusters: `Basic`, `PowerConfiguration`, `DeviceTemperatureConfiguration`, `Identify`, `Groups`, `Scenes`, `OnOff`, `OnOffSwitchConfiguration`, `Level`, `Alarms`, `Time`, `RssiLocation`, `AnalogInput`, `AnalogOutput`, `AnalogValue`, `BinaryInput`, `BinaryOutput`, `BinaryValue`, `MultistateInput`, `MultistateOutput`, `MultistateValue`, `Diagnostics`, `PollControl`, `PowerProfile`, `KeepAlive`, `PulseWidthModulation`

Libraries (projects with no host, extended by the clusters that use them): `ZclBasicIo` (BasicIo.lib.cs)
