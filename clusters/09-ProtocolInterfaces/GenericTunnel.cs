// Zigbee Cluster Library revision 8, GenericTunnel: the GenericTunnel cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='GenericTunnelClient.MatchProtocolAddress'/>ā            31
        <see cref='GenericTunnelServer.AdvertiseProtocolAddress'/>Ā        30
        <see cref='GenericTunnelServer.Attribute'/>ă
        <see cref='GenericTunnelServer.Cluster'/>Ă
        <see cref='GenericTunnelServer.MatchProtocolAddressResponse'/>ÿ    29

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
        <see cref='ZclGenericTunnel'/>ǆłǳǜĎ ġį

        hosts
        <see cref='GenericTunnelServer'/>ÿ
        <see cref='GenericTunnelClient'/>Ā

        connections
        <see cref='GenericTunnelLink'/>ÿ

        states
        <see cref='GenericTunnelLink.GenericTunnelCluster'/>ÿ
    */
    /**
    ZCL GenericTunnel. The two sides of the cluster are hosts: `GenericTunnelServer` holds the attributes and answers,
    `GenericTunnelClient` uses them; they talk over `GenericTunnelLink`. A device takes this project and runs the side it has.
    */
    public interface ZclGenericTunnel : ZigbeeCore {
        /**
        ZCL 9.2: Generic Tunnel, the minimum every protocol tunnel needs: the protocol address of the device in
        the tunnelled protocol and the transfer sizes it accepts. A protocol-specific tunnel cluster (BACnet,
        11073) sits on the same endpoint and does the transfers.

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
        struct GenericTunnelServer : Host {

            /** ZCL 9.2.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0600;
            }

            /** ZCL 9.2.2.2, Table 9-2: the attributes of the server. */
            public enum Attribute : ushort {
                /** uint16, read only, default 0: the largest protocol frame, in octets, the device can receive in one transfer. Mandatory. */
                MaximumIncomingTransferSize = 0x0001,
                /** uint16, read only, default 0: the largest protocol frame, in octets, the device can send in one transfer. Mandatory. */
                MaximumOutgoingTransferSize = 0x0002,
                /** octstr 0..255, read/write: the address of the device in the tunnelled protocol (a BACnet MAC address, for example). Mandatory. */
                ProtocolAddress = 0x0003,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            #region ZCL 9.2.2.4, Table 9-4: commands the server sends.

            /** ZCL 9.2.2.4.1: the answer of the device whose ProtocolAddress matches. Mandatory. */
            public class MatchProtocolAddressResponse {
                public const byte COMMAND_ID = 0x00;
                /** The IEEE address of the answering device. */
                IeeeAddress device_ieee_address;
                /** Its protocol address. */
                [D(255)] Binary[,,] protocol_address;
            }

            /** ZCL 9.2.2.4.3: announces the device's protocol address, for example when it starts, so gateways can learn it. Optional. */
            public class AdvertiseProtocolAddress {
                public const byte COMMAND_ID = 0x01;
                /** The protocol address of the device. */
                [D(255)] Binary[,,] protocol_address;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `GenericTunnelServer` and sends the
        commands the server receives. The enums and constants of `GenericTunnelServer` are also in its code (`_<@GenericTunnelServer>`).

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
        struct GenericTunnelClient : Host, _<@GenericTunnelServer> {

            #region ZCL 9.2.2.3, Table 9-3: commands the server receives.

            /** ZCL 9.2.2.3.1: who has this protocol address? Usually broadcast; only a device whose ProtocolAddress matches answers. Mandatory. */
            public class MatchProtocolAddress {
                public const byte COMMAND_ID = 0x00;
                /** The protocol address looked for. */
                [D(255)] Binary[,,] protocol_address;
            }
            #endregion
        }

        /**
        The client and the server side of the GenericTunnel cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface GenericTunnelLink : Connects<GenericTunnelClient, GenericTunnelServer> {
            /** ZCL 9.2: Generic Tunnel. Left = client, right = the tunnel endpoint (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<GenericTunnelClient.MatchProtocolAddress>/*ā*/]
            [____________r<(GenericTunnelServer.MatchProtocolAddressResponse, GenericTunnelServer.AdvertiseProtocolAddress)>/*ÿ*/]
            struct GenericTunnelCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class GenericTunnelApsDelivery : Modify<ApsDelivery>, _<(GenericTunnelClient.MatchProtocolAddress, GenericTunnelServer.MatchProtocolAddressResponse, GenericTunnelServer.AdvertiseProtocolAddress)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class GenericTunnelZclHeader : Modify<ZclHeader>, _<(GenericTunnelClient.MatchProtocolAddress, GenericTunnelServer.MatchProtocolAddressResponse, GenericTunnelServer.AdvertiseProtocolAddress)> { }
    }
}
