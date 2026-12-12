// Zigbee Cluster Library revision 8, MultistateValueExtended: the MultistateValueExtended cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='MultistateValueExtendedServer.Attribute'/>Ā
        <see cref='MultistateValueExtendedServer.Cluster'/>ÿ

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
        <see cref='ZclMultistateValueExtended'/>ĆŃǳǜĎ ơį

        hosts
        <see cref='MultistateValueExtendedServer'/>ÿ
        <see cref='MultistateValueExtendedClient'/>Ā

        connections
        <see cref='MultistateValueExtendedLink'/>ÿ

        states
        <see cref='MultistateValueExtendedLink.MultistateValueExtendedCluster'/>ÿ
    */
    /**
    ZCL MultistateValueExtended. The two sides of the cluster are hosts: `MultistateValueExtendedServer` holds the attributes and answers,
    `MultistateValueExtendedClient` uses them; they talk over `MultistateValueExtendedLink`. A device takes this project and runs the side it has.
    */
    public interface ZclMultistateValueExtended : ZigbeeCore {
        /**
        ZCL 9.4.19: Multistate Value (BACnet Extended): the BACnet intrinsic reporting properties of a multistate value. Attributes only, no cluster-specific commands.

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
        struct MultistateValueExtendedServer : Host {

            /** ZCL 9.4.19: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0613;
            }

            /** ZCL 9.4.19, Table 9-23: the attributes of the server, numbered as the BACnet properties they mirror. */
            public enum Attribute : ushort {
                /** map8 `BacnetEventTransitions`, read/write: which TO-OFFNORMAL, TO-FAULT and TO-NORMAL events were acknowledged (9.4.21.1). */
                AckedTransitions = 0x0000,
                /** set of uint16, read/write: the PresentValue values that raise a TO-OFFNORMAL event (9.4.21.3). */
                AlarmValues = 0x0006,
                /** uint16, read/write: the notification class a BACnet gateway uses for the events of this object (9.4.21.5). */
                NotificationClass = 0x0011,
                /** map8 `BacnetEventTransitions`, read/write: which TO-OFFNORMAL, TO-FAULT and TO-NORMAL events are reported (9.4.21.7). */
                EventEnable = 0x0023,
                /** enum8 `BacnetEventState`, read only: whether the object has an active event state (9.4.21.8). */
                EventState = 0x0024,
                /** set of uint16, read/write: the PresentValue values that raise a TO-FAULT event (9.4.21.4). */
                FaultValues = 0x0025,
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
        The client side of the cluster: it reads, writes and is told the attributes of `MultistateValueExtendedServer` and sends the
        commands the server receives. The enums and constants of `MultistateValueExtendedServer` are also in its code (`_<@MultistateValueExtendedServer>`).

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
        struct MultistateValueExtendedClient : Host, _<@MultistateValueExtendedServer> {
        }

        /**
        The client and the server side of the MultistateValueExtended cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface MultistateValueExtendedLink : Connects<MultistateValueExtendedClient, MultistateValueExtendedServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct MultistateValueExtendedCluster { }
        }
    }
}
