// Zigbee Cluster Library revision 8, 3.12 Time: the Time cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='TimeServer.Attribute'/>Ā
        <see cref='TimeServer.Cluster'/>ÿ
        <see cref='TimeServer.TimeStatus'/>ā

        imported packs, sent under an id of this project
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ConfigureReporting'/>12
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ConfigureReportingResponse'/>13
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DefaultResponse'/>17
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverAttributes'/>18
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverAttributesExtended'/>27
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverAttributesExtendedResponse'/>28
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverAttributesResponse'/>19
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverCommandsGenerated'/>25
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverCommandsGeneratedResponse'/>26
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverCommandsReceived'/>23
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.DiscoverCommandsReceivedResponse'/>24
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ReadAttributes'/>6
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ReadAttributesResponse'/>7
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ReadAttributesStructured'/>20
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ReadReportingConfiguration'/>14
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ReadReportingConfigurationResponse'/>15
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.ReportAttributes'/>16
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.WriteAttributes'/>8
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.WriteAttributesNoResponse'/>11
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.WriteAttributesResponse'/>10
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.WriteAttributesStructured'/>21
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.WriteAttributesStructuredResponse'/>22
        <see cref='org.unirail.Zigbee.ZigbeeCore.ZclFoundation.WriteAttributesUndivided'/>9
    */
    /** project
        <see cref='ZclTime'/>ŊŃǳǜĎ ĩİ

        hosts
        <see cref='TimeServer'/>ÿ
        <see cref='TimeClient'/>Ā

        connections
        <see cref='TimeLink'/>ÿ

        states
        <see cref='TimeLink.TimeCluster'/>ÿ
    */
    /**
    ZCL 3.12 Time. The two sides of the cluster are hosts: `TimeServer` holds the attributes and answers,
    `TimeClient` uses them; they talk over `TimeLink`. A device takes this project and runs the side it has.
    */
    public interface ZclTime : ZigbeeCore {
        /**
        ZCL 3.12, cluster 0x000A: a clock: UTC time, time zone and daylight saving, for devices that need the
        time of day. Times are UTCTime: seconds since 00:00:00 UTC on 1 January 2000. No commands.

        The server side of the cluster: it holds the attributes (`Attribute`), the value sets of the cluster,
        and the commands the server sends.

        <see cref='InC'/>+-
        <see cref='InCPP'/>+-
        <see cref='InRS'/>+-
        <see cref='InGO'/>+-
        <see cref='InJAVA'/>+-
        <see cref='InCS'/>+-
        <see cref='InTS'/>+-
        <see cref='InSwift'/>+-
        <see cref='InDart'/>+-
        <see cref='InPy'/>+-
        */
        struct TimeServer : Host {

            public struct Cluster {
                public const ushort ID = 0x000A;
            }

            /** ZCL 3.12.2.2, Table 3-69: the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.12.2.2.1, UTC, read/write (writable unless the clock is a master), mandatory: the current time. */
                Time = 0x0000,
                /** ZCL 3.12.2.2.2, map8 (`TimeStatus`), read/write, mandatory, default 0: where the time comes from. */
                TimeStatus = 0x0001,
                /** ZCL 3.12.2.2.3, int32, read/write, default 0: the offset of the time zone from UTC, in seconds, -86 400..+86 400. */
                TimeZone = 0x0002,
                /** ZCL 3.12.2.2.4, uint32, read/write: when daylight saving time starts this year (UTC). */
                DstStart = 0x0003,
                /** ZCL 3.12.2.2.5, uint32, read/write: when daylight saving time ends this year (UTC). */
                DstEnd = 0x0004,
                /** ZCL 3.12.2.2.6, int32, read/write, default 0: the shift of daylight saving time, in seconds, -86 400..+86 400. */
                DstShift = 0x0005,
                /** ZCL 3.12.2.2.7, uint32, read only: the local standard time: Time plus TimeZone. */
                StandardTime = 0x0006,
                /** ZCL 3.12.2.2.8, uint32, read only: the local time: StandardTime plus DstShift while daylight saving time is on. */
                LocalTime = 0x0007,
                /** ZCL 3.12.2.2.9, UTC, read only, default 0xFFFFFFFF: when Time was last set. */
                LastSetTime = 0x0008,
                /** ZCL 3.12.2.2.10, UTC, read/write, default 0xFFFFFFFF: until when the time can be trusted. */
                ValidUntilTime = 0x0009,
            }

            /** ZCL 3.12.2.2.2, Table 3-70: the bits of TimeStatus. */
            [Flags]
            public enum TimeStatus : byte {
                /** Bit 0, Master: the clock is set from an external source and serves the network; Time is then read only. */
                Master = 0x01,
                /** Bit 1, Synchronized: the clock is synchronized to a master clock of the network. */
                Synchronized = 0x02,
                /** Bit 2, MasterZoneDst: TimeZone, DstStart, DstEnd and DstShift come from the external source too. */
                MasterZoneDst = 0x04,
                /** Bit 3, Superseding: this time source wins over the other time servers of the network. */
                Superseding = 0x08,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `TimeServer` and sends the
        commands the server receives. The enums and constants of `TimeServer` are also in its code (`_<@TimeServer>`).

        <see cref='InC'/>+-
        <see cref='InCPP'/>+-
        <see cref='InRS'/>+-
        <see cref='InGO'/>+-
        <see cref='InJAVA'/>+-
        <see cref='InCS'/>+-
        <see cref='InTS'/>+-
        <see cref='InSwift'/>+-
        <see cref='InDart'/>+-
        <see cref='InPy'/>+-
        */
        struct TimeClient : Host, _<@TimeServer> {
        }

        /**
        The client and the server side of the Time cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface TimeLink : Connects<TimeClient, TimeServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct TimeCluster { }
        }
    }
}
