// Zigbee Cluster Library revision 8, Ieee11073Tunnel: the Ieee11073Tunnel cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='Ieee11073TunnelServer.Attribute'/>Ą
        <see cref='Ieee11073TunnelServer.Cluster'/>ă
        <see cref='Ieee11073TunnelServer.ConnectRequest'/>Ā               30
        <see cref='Ieee11073TunnelServer.ConnectStatus'/>ą
        <see cref='Ieee11073TunnelServer.ConnectStatusNotification'/>Ă    32
        <see cref='Ieee11073TunnelServer.DisconnectRequest'/>ā            31
        <see cref='Ieee11073TunnelServer.TransferApdu'/>ÿ                 29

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
        <see cref='ZclIeee11073Tunnel'/>ǞłǳǜĎ őį

        hosts
        <see cref='Ieee11073TunnelServer'/>ÿ
        <see cref='Ieee11073TunnelClient'/>Ā

        connections
        <see cref='Ieee11073TunnelLink'/>ÿ

        states
        <see cref='Ieee11073TunnelLink.Ieee11073TunnelCluster'/>ÿ
    */
    /**
    ZCL Ieee11073Tunnel. The two sides of the cluster are hosts: `Ieee11073TunnelServer` holds the attributes and answers,
    `Ieee11073TunnelClient` uses them; they talk over `Ieee11073TunnelLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIeee11073Tunnel : ZigbeeCore {
        /**
        ZCL 9.7: 11073 Protocol Tunnel, IEEE 11073 personal health APDUs between an agent (the measuring device,
        the server here) and a data management device (the manager). Needs the Generic Tunnel cluster on the
        same endpoint. The manager connects the tunnel, the agent reports the connection status.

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
        struct Ieee11073TunnelServer : Host {

            /** ZCL 9.7.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0614;
            }

            /** ZCL 9.7.2.2, Table 9-33: the attributes of the server. */
            public enum Attribute : ushort {
                /** array of uint16, read only, default 0xFFFF: the IEEE 11073 device specializations behind this tunnel. Optional. */
                DeviceIdList = 0x0000,
                /** EUI64, read only: the IEEE address of the manager the tunnel is (or was last) connected to. Optional. */
                ManagerTarget = 0x0001,
                /** uint8 1..255, read only: the endpoint of that manager. Optional. */
                ManagerEndpoint = 0x0002,
                /** bool, read only, default FALSE: whether the tunnel is connected now. Optional. */
                Connected = 0x0003,
                /** bool, read only, default TRUE: whether another manager may disconnect the current connection. Optional. */
                Preemptible = 0x0004,
                /** uint16 1..0xFFFF, read only: minutes without tunnelled frames before the connection is dropped; 0xFFFF: never. Optional. */
                IdleTimeout = 0x0005,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 9.7.2.3.4, Table 9-35: the connection status an agent reports. */
            public enum ConnectStatus : byte {
                /** The tunnel is disconnected. */
                Disconnected = 0x00,
                /** The tunnel is connected. */
                Connected = 0x01,
                /** The request is refused: the requester may not connect or disconnect the tunnel now. */
                NotAuthorized = 0x02,
                /** The agent asks the manager to connect the tunnel again. */
                ReconnectRequest = 0x03,
                /** The connect request failed: the agent is already connected. */
                AlreadyConnected = 0x04,
            }

            #region ZCL 9.7.2.3, Table 9-34: the commands of the cluster. The table lists them all as received by the server, while the text has the agent send Connect Status Notification and APDUs flow both ways: the cluster state lets either side send them.

            /** ZCL 9.7.2.3.1: one IEEE 11073 APDU. Mandatory. */
            public class TransferApdu {
                public const byte COMMAND_ID = 0x00;
                /** The APDU (a long octet string). */
                [D(65535)] Binary[,,] apdu;
            }

            /** ZCL 9.7.2.3.2: a manager asks the agent to connect the tunnel to it. Optional. */
            public class ConnectRequest {
                public const byte COMMAND_ID = 0x01;
                /** Connect control bit 0: other managers may take the connection over. */
                bool preemptible;
                /** Minutes without tunnelled frames before the connection is dropped; 0xFFFF: never. */
                ushort idle_timeout;
                /** The IEEE address of the manager to connect to. */
                IeeeAddress manager_target;
                /** The endpoint of that manager. */
                byte manager_endpoint;
            }

            /** ZCL 9.7.2.3.3: a manager asks the agent to disconnect the tunnel. Optional. */
            public class DisconnectRequest {
                public const byte COMMAND_ID = 0x02;
                /** The IEEE address of the manager asking. */
                IeeeAddress manager_ieee_address;
            }

            /** ZCL 9.7.2.3.4: the agent reports the tunnel status after a connect or disconnect request, after another event, or to ask for a reconnection. Optional. */
            public class ConnectStatusNotification {
                public const byte COMMAND_ID = 0x03;
                /** The status. */
                ConnectStatus connect_status;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `Ieee11073TunnelServer` and sends the
        commands the server receives. The enums and constants of `Ieee11073TunnelServer` are also in its code (`_<@Ieee11073TunnelServer>`).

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
        struct Ieee11073TunnelClient : Host, _<@Ieee11073TunnelServer> {
        }

        /**
        The client and the server side of the Ieee11073Tunnel cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface Ieee11073TunnelLink : Connects<Ieee11073TunnelClient, Ieee11073TunnelServer> {
            /** ZCL 9.7: 11073 Protocol Tunnel. Both sides send: the manager connects and sends APDUs, the agent reports the status and sends APDUs. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [_____lr_____<(Ieee11073TunnelServer.TransferApdu, Ieee11073TunnelServer.ConnectRequest, Ieee11073TunnelServer.DisconnectRequest, Ieee11073TunnelServer.ConnectStatusNotification)>/*Ā*/]
            struct Ieee11073TunnelCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class Ieee11073TunnelApsDelivery : Modify<ApsDelivery>, _<(Ieee11073TunnelServer.TransferApdu, Ieee11073TunnelServer.ConnectRequest, Ieee11073TunnelServer.DisconnectRequest, Ieee11073TunnelServer.ConnectStatusNotification)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class Ieee11073TunnelZclHeader : Modify<ZclHeader>, _<(Ieee11073TunnelServer.TransferApdu, Ieee11073TunnelServer.ConnectRequest, Ieee11073TunnelServer.DisconnectRequest, Ieee11073TunnelServer.ConnectStatusNotification)> { }
    }
}
