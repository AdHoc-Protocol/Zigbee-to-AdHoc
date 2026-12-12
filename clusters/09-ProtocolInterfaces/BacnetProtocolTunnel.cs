// Zigbee Cluster Library revision 8, BacnetProtocolTunnel: the BacnetProtocolTunnel cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='BacnetProtocolTunnelClient.TransferNpdu'/>ÿ    29
        <see cref='BacnetProtocolTunnelServer.Cluster'/>Ā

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
        <see cref='ZclBacnetProtocolTunnel'/>ƉłǳǜĎ ƧĮ

        hosts
        <see cref='BacnetProtocolTunnelServer'/>ÿ
        <see cref='BacnetProtocolTunnelClient'/>Ā

        connections
        <see cref='BacnetProtocolTunnelLink'/>ÿ

        states
        <see cref='BacnetProtocolTunnelLink.BacnetProtocolTunnelCluster'/>ÿ
    */
    /**
    ZCL BacnetProtocolTunnel. The two sides of the cluster are hosts: `BacnetProtocolTunnelServer` holds the attributes and answers,
    `BacnetProtocolTunnelClient` uses them; they talk over `BacnetProtocolTunnelLink`. A device takes this project and runs the side it has.
    */
    public interface ZclBacnetProtocolTunnel : ZigbeeCore {
        /**
        ZCL 9.3: BACnet Protocol Tunnel, BACnet network PDUs carried between a Zigbee device and a BACnet
        gateway. Needs the Generic Tunnel cluster on the same endpoint. No attributes.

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
        struct BacnetProtocolTunnelServer : Host {

            /** ZCL 9.3.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0601;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `BacnetProtocolTunnelServer` and sends the
        commands the server receives. The enums and constants of `BacnetProtocolTunnelServer` are also in its code (`_<@BacnetProtocolTunnelServer>`).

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
        struct BacnetProtocolTunnelClient : Host, _<@BacnetProtocolTunnelServer> {

            #region ZCL 9.3.2.3, Table 9-5: commands the server receives.

            /** ZCL 9.3.2.3.1: one BACnet NPDU. Mandatory. */
            public class TransferNpdu {
                public const byte COMMAND_ID = 0x00;
                /** The NPDU, as BACnet encodes it. */
                [D(65535)] Binary[,,] npdu;
            }
            #endregion
        }

        /**
        The client and the server side of the BacnetProtocolTunnel cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface BacnetProtocolTunnelLink : Connects<BacnetProtocolTunnelClient, BacnetProtocolTunnelServer> {
            /** ZCL 9.3: BACnet Protocol Tunnel. Left = client, right = server. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<BacnetProtocolTunnelClient.TransferNpdu>/*Ā*/]
            struct BacnetProtocolTunnelCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class BacnetProtocolTunnelApsDelivery : Modify<ApsDelivery>, _<BacnetProtocolTunnelClient.TransferNpdu> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class BacnetProtocolTunnelZclHeader : Modify<ZclHeader>, _<BacnetProtocolTunnelClient.TransferNpdu> { }
    }
}
