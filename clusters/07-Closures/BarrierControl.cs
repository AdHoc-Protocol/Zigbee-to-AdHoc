// Zigbee Cluster Library revision 8, BarrierControl: the BarrierControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='BarrierControlClient.GoToPercent'/>ÿ     29
        <see cref='BarrierControlClient.Stop'/>Ā            30
        <see cref='BarrierControlServer.Attribute'/>Ă
        <see cref='BarrierControlServer.Cluster'/>ā
        <see cref='BarrierControlServer.MovingState'/>ă
        <see cref='BarrierControlServer.SafetyStatus'/>Ą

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
        <see cref='ZclBarrierControl'/>ƌłǳǜĎ ƭĮ

        hosts
        <see cref='BarrierControlServer'/>ÿ
        <see cref='BarrierControlClient'/>Ā

        connections
        <see cref='BarrierControlLink'/>ÿ

        states
        <see cref='BarrierControlLink.BarrierControlCluster'/>ÿ
    */
    /**
    ZCL BarrierControl. The two sides of the cluster are hosts: `BarrierControlServer` holds the attributes and answers,
    `BarrierControlClient` uses them; they talk over `BarrierControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclBarrierControl : ZigbeeCore {
        /**
        ZCL 7.5: garage doors, gates and automatic doors. A safety lockout can block remote operation until the
        problem is handled on site. The server sends no commands. ZCL 7.5.2.4: a scene stores BarrierPosition.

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
        struct BarrierControlServer : Host {

            /** ZCL 7.5.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0103;
            }

            /** ZCL 7.5.2.1, Table 7-46. Event counters stop at 0xFFFE instead of rolling over and may be cleared by writing 0. */
            public enum Attribute : ushort {
                /** enum8 (MovingState), read/report, mandatory. Whether the barrier moves, and which way (its real state, not the command). */
                MovingState = 0x0001,
                /** map16 (SafetyStatus), read/report, mandatory. State of the safety mechanisms. */
                SafetyStatus = 0x0002,
                /** map8 (bit CAPABILITY_PARTIAL_BARRIER), read-only, mandatory. What the barrier can do. */
                Capabilities = 0x0003,
                /** uint16, read/write, default 0, optional. Times the barrier opened (position from 0 to non-zero), by command or locally. */
                OpenEvents = 0x0004,
                /** uint16, read/write, default 0, optional. Times the barrier closed (position from non-zero to 0). */
                CloseEvents = 0x0005,
                /** uint16, read/write, default 0, optional. Times a command moved the barrier towards open. */
                CommandOpenEvents = 0x0006,
                /** uint16, read/write, default 0, optional. Times a command moved the barrier towards closed. */
                CommandCloseEvents = 0x0007,
                /** uint16, read/write, optional. Longest expected time to open fully, tenths of a second; kept over power loss; overrunning it may trigger a lockout. */
                OpenPeriod = 0x0008,
                /** uint16, read/write, optional. Longest expected time to close fully, tenths of a second. */
                ClosePeriod = 0x0009,
                /** uint8, read/report/scene, default 0xFF, mandatory, 0..100. Percent open (0 closed, 100 open); 0xFF: unknown, or moving without the partial barrier capability. */
                BarrierPosition = 0x000A,
            }

            /** ZCL 7.5.2.1.1, Table 7-47. */
            public enum MovingState : byte {
                /** Stopped. */
                Stopped = 0x00,
                /** Moving towards closed. */
                Closing = 0x01,
                /** Moving towards open. */
                Opening = 0x02,
            }

            /** ZCL 7.5.2.1.2, Table 7-48: the SafetyStatus bitmap; bit n is also alarm code n of the Alarms cluster. */
            [Flags]
            public enum SafetyStatus : ushort {
                /** Commands that move the barrier are ignored until handled locally; the other bits say why. */
                RemoteLockout = 0x0001,
                /** Tampering with sensors or safety equipment was detected. */
                TamperDetected = 0x0002,
                /** Communication with sensors or safety equipment failed. */
                FailedCommunication = 0x0004,
                /** The barrier did not reach the position asked for. */
                PositionFailure = 0x0008,
            }

            /**
            ZCL 7.5.2.1.3, Table 7-49: the only defined bit of Capabilities. Set: BarrierPosition takes any value
            0..100 and the barrier can be sent to positions in between.
            */
            public const byte CAPABILITY_PARTIAL_BARRIER = 0x01;
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `BarrierControlServer` and sends the
        commands the server receives. The enums and constants of `BarrierControlServer` are also in its code (`_<@BarrierControlServer>`).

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
        struct BarrierControlClient : Host, _<@BarrierControlServer> {

            /** ZCL 7.5.2.2.1: move to a percentage open; without the partial barrier capability only 0 and 100 are valid, else INVALID_VALUE. */
            public class GoToPercent {
                /** ZCL Table 7-50. */
                public const byte COMMAND_ID = 0x00;
                /** 0..100. */
                [MinMax(0, 100)] byte percent_open;
            }

            /** ZCL 7.5.2.2.2: stop the barrier; no effect when it is not moving. No payload. */
            public class Stop {
                /** ZCL Table 7-50. */
                public const byte COMMAND_ID = 0x01;
            }
        }

        /**
        The client and the server side of the BarrierControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface BarrierControlLink : Connects<BarrierControlClient, BarrierControlServer> {
            /** ZCL 7.5: Barrier Control. Every command goes from the client to the server. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<(BarrierControlClient.GoToPercent, BarrierControlClient.Stop)>/*Ā*/]
            struct BarrierControlCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class BarrierControlApsDelivery : Modify<ApsDelivery>, _<(BarrierControlClient.GoToPercent, BarrierControlClient.Stop)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class BarrierControlZclHeader : Modify<ZclHeader>, _<(BarrierControlClient.GoToPercent, BarrierControlClient.Stop)> { }
    }
}
