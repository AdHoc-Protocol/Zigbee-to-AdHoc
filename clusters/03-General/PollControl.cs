// Zigbee Cluster Library revision 8, 3.16 Poll Control: the PollControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PollControlClient.CheckInResponse'/>Ā         30
        <see cref='PollControlClient.FastPollStop'/>ā            31
        <see cref='PollControlClient.SetLongPollInterval'/>Ă     32
        <see cref='PollControlClient.SetShortPollInterval'/>ă    33
        <see cref='PollControlServer.Attribute'/>ą
        <see cref='PollControlServer.CheckIn'/>ÿ                 29
        <see cref='PollControlServer.Cluster'/>Ą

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
        <see cref='ZclPollControl'/>ĔŃǳǜĎ ƽį

        hosts
        <see cref='PollControlServer'/>ÿ
        <see cref='PollControlClient'/>Ā

        connections
        <see cref='PollControlLink'/>ÿ

        states
        <see cref='PollControlLink.PollControlCluster'/>ÿ
    */
    /**
    ZCL 3.16 Poll Control. The two sides of the cluster are hosts: `PollControlServer` holds the attributes and answers,
    `PollControlClient` uses them; they talk over `PollControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPollControl : ZigbeeCore {
        /**
        ZCL 3.16, cluster 0x0020: lets a sleepy end device check in at a regular interval so a controller can
        make it poll fast (stay reachable) for a while, for example to update its firmware. Times are in
        quarter-seconds.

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
        struct PollControlServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0020;
            }

            /** ZCL 3.16.4.1, Table 3-132: the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.16.4.1.1, uint32 0..0x6E0000, read/write, mandatory, default 0x3840 (1 hour): the time between two Check-in commands; 0 disables them. */
                CheckInInterval = 0x0000,
                /** ZCL 3.16.4.1.2, uint32 0x04..0x6E0000, read only, mandatory, default 0x14 (5 s): the longest time between two polls of the parent. */
                LongPollInterval = 0x0001,
                /** ZCL 3.16.4.1.3, uint16 0x01..0xFFFF, read only, mandatory, default 0x02 (0.5 s): the polling interval while fast polling. */
                ShortPollInterval = 0x0002,
                /** ZCL 3.16.4.1.4, uint16 0x01..0xFFFF, read/write, mandatory, default 0x28 (10 s): how long fast polling lasts unless a check-in response sets another time. */
                FastPollTimeout = 0x0003,
                /** ZCL 3.16.4.1.5, uint32, read only: the smallest CheckInInterval the device accepts. */
                CheckInIntervalMin = 0x0004,
                /** ZCL 3.16.4.1.6, uint32, read only: the smallest LongPollInterval the device accepts. */
                LongPollIntervalMin = 0x0005,
                /** ZCL 3.16.4.1.7, uint16, read only: the largest FastPollTimeout the device accepts. */
                FastPollTimeoutMax = 0x0006,
            }

            /** ZCL 3.16.4.4, command 0x00 (server to client): sent every CheckInInterval; the device then waits a short while for Check-in Responses. */
            public class CheckIn {
                public const byte COMMAND_ID = 0x00;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PollControlServer` and sends the
        commands the server receives. The enums and constants of `PollControlServer` are also in its code (`_<@PollControlServer>`).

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
        struct PollControlClient : Host, _<@PollControlServer> {

            /** ZCL 3.16.5.3, command 0x00 (client to server): the answer to Check-in, sent only by clients bound to the device. */
            public class CheckInResponse {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.16.5.3.1.1: true asks the device to poll fast until the timeout or a Fast Poll Stop. */
                bool   start_fast_polling;
                /** ZCL 3.16.5.3.1.2: how long to poll fast, in quarter-seconds; 0 uses FastPollTimeout. */
                ushort fast_poll_timeout;
            }

            /** ZCL 3.16.5.4, command 0x01 (client to server): ends fast polling once every client that asked for it has said so. */
            public class FastPollStop {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 3.16.5.5, command 0x02 (client to server): sets LongPollInterval. */
            public class SetLongPollInterval {
                public const byte COMMAND_ID = 0x02;
                /** ZCL 3.16.5.5.1: the new interval, in quarter-seconds, 0x04..0x6E0000 and not below LongPollIntervalMin. */
                uint new_long_poll_interval;
            }

            /** ZCL 3.16.5.6, command 0x03 (client to server): sets ShortPollInterval. */
            public class SetShortPollInterval {
                public const byte COMMAND_ID = 0x03;
                /** ZCL 3.16.5.6.1: the new interval, in quarter-seconds. */
                ushort new_short_poll_interval;
            }
        }

        /**
        The client and the server side of the PollControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PollControlLink : Connects<PollControlClient, PollControlServer> {
            /** ZCL 3.16: the Poll Control cluster; the server (the sleepy device) sends Check-in, the client answers. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(PollControlClient.CheckInResponse, PollControlClient.FastPollStop, PollControlClient.SetLongPollInterval, PollControlClient.SetShortPollInterval)>/*ā*/]
            [____________r<PollControlServer.CheckIn>/*ÿ*/]
            struct PollControlCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class PollControlApsDelivery : Modify<ApsDelivery>, _<(PollControlClient.CheckInResponse, PollControlClient.FastPollStop, PollControlClient.SetLongPollInterval, PollControlClient.SetShortPollInterval, PollControlServer.CheckIn)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class PollControlZclHeader : Modify<ZclHeader>, _<(PollControlClient.CheckInResponse, PollControlClient.FastPollStop, PollControlClient.SetLongPollInterval, PollControlClient.SetShortPollInterval, PollControlServer.CheckIn)> { }
    }
}
