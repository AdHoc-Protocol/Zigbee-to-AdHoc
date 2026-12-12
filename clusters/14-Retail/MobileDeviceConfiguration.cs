// Zigbee Cluster Library revision 8, MobileDeviceConfiguration: the MobileDeviceConfiguration cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='MobileDeviceConfigurationServer.Attribute'/>ā
        <see cref='MobileDeviceConfigurationServer.Cluster'/>Ā
        <see cref='MobileDeviceConfigurationServer.KeepAliveNotification'/>ÿ    29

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
        <see cref='ZclMobileDeviceConfiguration'/>ǾłǳǜĎ Ƒį

        hosts
        <see cref='MobileDeviceConfigurationServer'/>ÿ
        <see cref='MobileDeviceConfigurationClient'/>Ā

        connections
        <see cref='MobileDeviceConfigurationLink'/>ÿ

        states
        <see cref='MobileDeviceConfigurationLink.MobileDeviceConfigurationCluster'/>ÿ
    */
    /**
    ZCL MobileDeviceConfiguration. The two sides of the cluster are hosts: `MobileDeviceConfigurationServer` holds the attributes and answers,
    `MobileDeviceConfigurationClient` uses them; they talk over `MobileDeviceConfigurationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclMobileDeviceConfiguration : ZigbeeCore {
        /**
        ZCL 14.3: Mobile Device Configuration, the timing of a mobile device: how often it says it is alive (to
        refresh the neighbour tables of its parents) and when it rejoins to clean stale entries. The server is the
        mobile device.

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
        struct MobileDeviceConfigurationServer : Host {

            /** ZCL 14.3.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0022;
            }

            /** ZCL 14.3.2.2, Table 14-4: the attributes of the server. */
            public enum Attribute : ushort {
                /** uint16 1..0xFFFF, read/write, seconds, default 15: the period of Keep Alive Notifications; 0xFFFF: none. Mandatory. */
                KeepAliveTime = 0x0000,
                /** uint16, read/write, seconds, default 0xFFFF (never): after it, the device makes a secure rejoin so parents that do not run Neighbor Cleaning drop its old entry. Mandatory. */
                RejoinTimeout = 0x0001,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            #region ZCL 14.3.2.4, Table 14-5: commands the mobile device (server) sends.

            /** ZCL 14.3.2.4.1: the mobile device is alive; sent every KeepAliveTime to the manager of the network. Mandatory. */
            public class KeepAliveNotification {
                public const byte COMMAND_ID = 0x00;
                /** The current KeepAliveTime. */
                ushort keep_alive_time;
                /** The current RejoinTimeout. */
                ushort rejoin_timeout;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `MobileDeviceConfigurationServer` and sends the
        commands the server receives. The enums and constants of `MobileDeviceConfigurationServer` are also in its code (`_<@MobileDeviceConfigurationServer>`).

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
        struct MobileDeviceConfigurationClient : Host, _<@MobileDeviceConfigurationServer> {
        }

        /**
        The client and the server side of the MobileDeviceConfiguration cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface MobileDeviceConfigurationLink : Connects<MobileDeviceConfigurationClient, MobileDeviceConfigurationServer> {
            /** ZCL 14.3: Mobile Device Configuration. Left = the manager (client), right = the mobile device (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [____________r<MobileDeviceConfigurationServer.KeepAliveNotification>/*ÿ*/]
            struct MobileDeviceConfigurationCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class MobileDeviceConfigurationApsDelivery : Modify<ApsDelivery>, _<MobileDeviceConfigurationServer.KeepAliveNotification> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class MobileDeviceConfigurationZclHeader : Modify<ZclHeader>, _<MobileDeviceConfigurationServer.KeepAliveNotification> { }
    }
}
