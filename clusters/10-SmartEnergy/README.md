# ZCL 10-SmartEnergy

ZCL chapter 10: the Smart Energy clusters (identifiers 0x0700..0x070B, 0x0800 and 0x0B01). They carry prices,
load control, metering, messages, tunnels, prepayment, calendars, device management, event logs, sub-GHz
duty cycle control and meter identification between an energy service interface (ESI, the server of most of
these clusters) and the devices of the premises.

How the chapter is mapped:
- Each cluster is a project of its own with two hosts: `<Cluster>Server` holds `Cluster.ID` and the server
attributes in `Attribute`; `<Cluster>Client` holds the client attributes in `ClientAttribute` when the
cluster has any. Attribute members carry the row of the
specification's table: data type, range, access (R read, W write, P reportable), default, M mandatory or
O optional.
- Attribute sets that repeat a pattern (one attribute per tier, per block, per tier and block, per month) are
listed as far as the specification's tables list them; where a table elides a run of ids, the member before
the gap says so, and the elided ids follow the numbering of the listed ones.
- The commands a client sends are packs of `<Cluster>Client`, the commands a server sends are packs of
`<Cluster>Server` (in the source they are the ToServer and ToClient groups); `COMMAND_ID` holds the
cluster-specific command identifier.
- A field the specification marks optional (absent at the end of the payload, or present with an "ignore"
value) is a nullable field: null stands for the field being absent or holding its ignore value.
- ZCL data types: UTC is `UtcTime`, uint24 and uint48 are `uint`/`ulong` narrowed by [MinMax], map8/map16 are
`byte`/`ushort` or a [Flags] enum, enum8 is `byte` or an enum, octstr is a string (when the specification
says it holds text) or bytes.

Clusters: `Price`, `DemandResponseLoadControl`, `Metering`, `Messaging`, `Tunneling`, `KeyEstablishment`, `Prepayment`, `Calendar`, `DeviceManagement`, `Events`, `SubGhz`, `MeterIdentification`

Libraries (projects with no host, extended by the clusters that use them): `ZclSmartEnergyUnits` (SmartEnergyUnits.lib.cs)
