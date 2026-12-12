// Zigbee Cluster Library revision 8, AnalogInputExtended: the AnalogInputExtended cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='AnalogInputExtendedServer.Attribute'/>Ā
        <see cref='AnalogInputExtendedServer.Cluster'/>ÿ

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
        <see cref='ZclAnalogInputExtended'/>źłǳǜĎ ƉĮ

        hosts
        <see cref='AnalogInputExtendedServer'/>ÿ
        <see cref='AnalogInputExtendedClient'/>Ā

        connections
        <see cref='AnalogInputExtendedLink'/>ÿ

        states
        <see cref='AnalogInputExtendedLink.AnalogInputExtendedCluster'/>ÿ
    */
    /**
    ZCL AnalogInputExtended. The two sides of the cluster are hosts: `AnalogInputExtendedServer` holds the attributes and answers,
    `AnalogInputExtendedClient` uses them; they talk over `AnalogInputExtendedLink`. A device takes this project and runs the side it has.
    */
    public interface ZclAnalogInputExtended : ZigbeeCore {
        /**
        ZCL 9.4.3: Analog Input (BACnet Extended): the BACnet intrinsic reporting properties of an analog measurement. Attributes only, no cluster-specific commands.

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
        struct AnalogInputExtendedServer : Host {

            /** ZCL 9.4.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0603;
            }

            /** ZCL 9.4.3, Table 9-7: the attributes of the server, numbered as the BACnet properties they mirror. */
            public enum Attribute : ushort {
                /** map8 `BacnetEventTransitions`, read/write: which TO-OFFNORMAL, TO-FAULT and TO-NORMAL events were acknowledged (9.4.21.1). */
                AckedTransitions = 0x0000,
                /** uint16, read/write: the notification class a BACnet gateway uses for the events of this object (9.4.21.5). */
                NotificationClass = 0x0011,
                /** single, read/write: PresentValue must come back inside LowLimit + Deadband .. HighLimit - Deadband for a TO-NORMAL event (9.4.21.6). */
                Deadband = 0x0019,
                /** map8 `BacnetEventTransitions`, read/write: which TO-OFFNORMAL, TO-FAULT and TO-NORMAL events are reported (9.4.21.7). */
                EventEnable = 0x0023,
                /** enum8 `BacnetEventState`, read only: whether the object has an active event state (9.4.21.8). */
                EventState = 0x0024,
                /** single, read/write: PresentValue above it raises an OFF-NORMAL (HIGH-LIMIT) event (9.4.21.9). */
                HighLimit = 0x002D,
                /** map8 `BacnetLimitEnable`, read/write: which of the low and high limit events are reported (9.4.21.10). */
                LimitEnable = 0x0034,
                /** single, read/write: PresentValue below it raises an OFF-NORMAL (LOW-LIMIT) event (9.4.21.11). */
                LowLimit = 0x003B,
                /** enum8 `BacnetNotifyType`, read/write: whether the notifications are events or alarms (9.4.21.12). */
                NotifyType = 0x0048,
                /** uint8, read/write: seconds PresentValue must stay out of (or back in) the limit band before the event is raised (9.4.21.13). */
                TimeDelay = 0x0071,
                /** array[3] (sequence number, time of day, or date and time), read only: when the last TO-OFFNORMAL, TO-FAULT and TO-NORMAL notifications happened (9.4.21.14). */
                EventTimeStamps = 0x0082,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `AnalogInputExtendedServer` and sends the
        commands the server receives. The enums and constants of `AnalogInputExtendedServer` are also in its code (`_<@AnalogInputExtendedServer>`).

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
        struct AnalogInputExtendedClient : Host, _<@AnalogInputExtendedServer> {
        }

        /**
        The client and the server side of the AnalogInputExtended cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface AnalogInputExtendedLink : Connects<AnalogInputExtendedClient, AnalogInputExtendedServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct AnalogInputExtendedCluster { }
        }
    }
}
