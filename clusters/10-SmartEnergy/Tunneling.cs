// Zigbee Cluster Library revision 8, ZCL 10.6 Tunneling: the Tunneling cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='TunnelingClient.AckTransferData'/>ċ                     40
        <see cref='TunnelingClient.CloseTunnel'/>Ĉ                         37
        <see cref='TunnelingClient.GetSupportedTunnelProtocols'/>č         42
        <see cref='TunnelingClient.ReadyData'/>Č                           41
        <see cref='TunnelingClient.RequestTunnel'/>ć                       36
        <see cref='TunnelingClient.TransferData'/>ĉ                        38
        <see cref='TunnelingClient.TransferDataError'/>Ċ                   39
        <see cref='TunnelingServer.AckTransferData'/>ă                     32
        <see cref='TunnelingServer.Cluster'/>Ď
        <see cref='TunnelingServer.ProtocolId'/>ď
        <see cref='TunnelingServer.ReadyData'/>Ą                           33
        <see cref='TunnelingServer.RequestTunnelResponse'/>Ā               29
        <see cref='TunnelingServer.SupportedProtocol'/>ÿ
        <see cref='TunnelingServer.SupportedTunnelProtocolsResponse'/>ą    34
        <see cref='TunnelingServer.TransferData'/>ā                        30
        <see cref='TunnelingServer.TransferDataError'/>Ă                   31
        <see cref='TunnelingServer.TransferDataStatus'/>Đ
        <see cref='TunnelingServer.TunnelClosureNotification'/>Ć           35
        <see cref='TunnelingServer.TunnelStatus'/>đ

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
        <see cref='ZclTunneling'/>ŐŃǳǜĎ ĵİ

        hosts
        <see cref='TunnelingServer'/>ÿ
        <see cref='TunnelingClient'/>Ā

        connections
        <see cref='TunnelingLink'/>ÿ

        states
        <see cref='TunnelingLink.TunnelingCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.6 Tunneling. The two sides of the cluster are hosts: `TunnelingServer` holds the attributes and answers,
    `TunnelingClient` uses them; they talk over `TunnelingLink`. A device takes this project and runs the side it has.
    */
    public interface ZclTunneling : ZigbeeCore {
        /**
        ZCL 10.6: the Tunneling cluster. A client opens a tunnel to a server to carry another protocol (DLMS/COSEM,
        ANSI C12, IP and others) through the Zigbee network, optionally with flow control. Data flows both ways.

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
        struct TunnelingServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0704;
            }

            /** ZCL 10.6.2.2.1, the only attribute of the server: CloseTunnelTimeout, uint16 0x0001 to 0xFFFF, read only, default 0xFFFF, mandatory; the least number of seconds the server keeps an inactive tunnel open. */
            public const ushort ATTRIBUTE_CLOSE_TUNNEL_TIMEOUT = 0x0000;

            /** ZCL 10.6.2.3, Table 10-127: the protocol a tunnel carries. 200..254 are manufacturer-defined protocols. */
            public enum ProtocolId : byte {
                /** DLMS/COSEM (IEC 62056). */
                DlmsCosem = 0,
                /** IEC 61107. */
                Iec61107 = 1,
                /** ANSI C12. */
                AnsiC12 = 2,
                /** M-Bus. */
                MBus = 3,
                /** SML. */
                Sml = 4,
                /** ClimateTalk. */
                ClimateTalk = 5,
                /** GB-HRGP. */
                GbHrgp = 6,
                /** IPv4. */
                IpV4 = 7,
                /** IPv6. */
                IpV6 = 8,
            }

            /** ZCL 10.6.2.3, Table 10-128: why TransferData failed. */
            public enum TransferDataStatus : byte {
                /** The tunnel does not exist. */
                NoSuchTunnel = 0x00,
                /** The tunnel belongs to another device. */
                WrongDevice = 0x01,
                /** More data than the receiver's MaximumIncomingTransferSize. */
                DataOverflow = 0x02,
            }

            /** ZCL 10.6.2.5.1, Table 10-130: the answer to RequestTunnel. */
            public enum TunnelStatus : byte {
                /** The tunnel is open. */
                Success = 0x00,
                /** The server is busy; retry later (3 minutes is recommended). */
                Busy = 0x01,
                /** The server has no tunnel left. */
                NoMoreTunnelIds = 0x02,
                /** The protocol is not supported. */
                ProtocolNotSupported = 0x03,
                /** Flow control was asked for but cannot be provided. */
                FlowControlNotSupported = 0x04,
            }

            /** ZCL 10.6.2.5.6, Figure 10-118: one protocol a server supports. */
            public class SupportedProtocol {
                /** The manufacturer of a manufacturer-defined protocol; 0xFFFF when not used. */
                ushort manufacturer_code;
                /** The protocol. */
                ProtocolId protocol_id;
            }

            #region ZCL 10.6.2.5: commands the Tunneling server sends.

            /** ZCL 10.6.2.5.1: answers RequestTunnel. */
            public class RequestTunnelResponse {
                public const byte COMMAND_ID = 0x00;
                /** The tunnel opened. */
                ushort tunnel_id;
                /** The outcome. */
                TunnelStatus tunnel_status;
                /** The largest data, in octets, the server accepts in one TransferData. */
                ushort maximum_incoming_transfer_size;
            }

            /** ZCL 10.6.2.5.2: data from the server through a tunnel. */
            public class TransferData {
                public const byte COMMAND_ID = 0x01;
                /** The tunnel. */
                ushort tunnel_id;
                /** The data of the tunneled protocol. */
                [D(65_535)] Binary[,] data;
            }

            /** ZCL 10.6.2.5.3: the server reports a TransferData it could not accept. */
            public class TransferDataError {
                public const byte COMMAND_ID = 0x02;
                /** The tunnel. */
                ushort tunnel_id;
                /** Why. */
                TransferDataStatus transfer_data_status;
            }

            /** ZCL 10.6.2.5.4: flow control, the server acknowledges a TransferData. */
            public class AckTransferData {
                public const byte COMMAND_ID = 0x03;
                /** The tunnel. */
                ushort tunnel_id;
                /** Octets the server can still take; 0 stops the sender until ReadyData. */
                ushort number_of_bytes_left;
            }

            /** ZCL 10.6.2.5.5: flow control, the server can take data again. */
            public class ReadyData {
                public const byte COMMAND_ID = 0x04;
                /** The tunnel. */
                ushort tunnel_id;
                /** Octets the server can take. */
                ushort number_of_octets_left;
            }

            /** ZCL 10.6.2.5.6: the protocols the server supports. */
            public class SupportedTunnelProtocolsResponse {
                public const byte COMMAND_ID = 0x05;
                /** True when this response ends the list. */
                bool protocol_list_complete;
                /** The protocols. */
                [D(255)] SupportedProtocol[,,] protocols;
            }

            /** ZCL 10.6.2.5.7: the server closed a tunnel after CloseTunnelTimeout. */
            public class TunnelClosureNotification {
                public const byte COMMAND_ID = 0x06;
                /** The tunnel closed. */
                ushort tunnel_id;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `TunnelingServer` and sends the
        commands the server receives. The enums and constants of `TunnelingServer` are also in its code (`_<@TunnelingServer>`).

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
        struct TunnelingClient : Host, _<@TunnelingServer> {

            #region ZCL 10.6.2.4: commands the Tunneling client sends.

            /** ZCL 10.6.2.4.1: asks for a tunnel. */
            public class RequestTunnel {
                public const byte COMMAND_ID = 0x00;
                /** The protocol to carry. */
                TunnelingServer.ProtocolId protocol_id;
                /** The manufacturer of a protocol 200..254; ignored below 200; 0xFFFF when not used. */
                ushort manufacturer_code;
                /** True asks for flow control. */
                bool flow_control_support;
                /** The largest data, in octets, the client accepts in one TransferData. */
                ushort maximum_incoming_transfer_size;
            }

            /** ZCL 10.6.2.4.2: closes a tunnel. */
            public class CloseTunnel {
                public const byte COMMAND_ID = 0x01;
                /** The tunnel. */
                ushort tunnel_id;
            }

            /** ZCL 10.6.2.4.3: data from the client through a tunnel. */
            public class TransferData {
                public const byte COMMAND_ID = 0x02;
                /** The tunnel. */
                ushort tunnel_id;
                /** The data of the tunneled protocol. */
                [D(65_535)] Binary[,] data;
            }

            /** ZCL 10.6.2.4.4: the client reports a TransferData it could not accept. */
            public class TransferDataError {
                public const byte COMMAND_ID = 0x03;
                /** The tunnel. */
                ushort tunnel_id;
                /** Why. */
                TunnelingServer.TransferDataStatus transfer_data_status;
            }

            /** ZCL 10.6.2.4.5: flow control, the client acknowledges a TransferData. */
            public class AckTransferData {
                public const byte COMMAND_ID = 0x04;
                /** The tunnel. */
                ushort tunnel_id;
                /** Octets the client can still take; 0 stops the sender until ReadyData. */
                ushort number_of_bytes_left;
            }

            /** ZCL 10.6.2.4.6: flow control, the client can take data again. */
            public class ReadyData {
                public const byte COMMAND_ID = 0x05;
                /** The tunnel. */
                ushort tunnel_id;
                /** Octets the client can take. */
                ushort number_of_octets_left;
            }

            /** ZCL 10.6.2.4.7: asks which protocols the server supports. */
            public class GetSupportedTunnelProtocols {
                public const byte COMMAND_ID = 0x06;
                /** The first protocol of the list to return (for lists longer than one response). */
                byte protocol_offset;
            }
            #endregion
        }

        /**
        The client and the server side of the Tunneling cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface TunnelingLink : Connects<TunnelingClient, TunnelingServer> {
            /** ZCL 10.6: the Tunneling cluster; left is the client that opened the tunnel, right the server. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(TunnelingClient.RequestTunnel, TunnelingClient.CloseTunnel, TunnelingClient.TransferData, TunnelingClient.TransferDataError, TunnelingClient.AckTransferData, TunnelingClient.ReadyData, TunnelingClient.GetSupportedTunnelProtocols)>/*ā*/]
            [____________r<(TunnelingServer.RequestTunnelResponse, TunnelingServer.TransferData, TunnelingServer.TransferDataError, TunnelingServer.AckTransferData, TunnelingServer.ReadyData, TunnelingServer.SupportedTunnelProtocolsResponse, TunnelingServer.TunnelClosureNotification)>/*ÿ*/]
            struct TunnelingCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class TunnelingApsDelivery : Modify<ApsDelivery>, _<(TunnelingClient.RequestTunnel, TunnelingClient.CloseTunnel, TunnelingClient.TransferData, TunnelingClient.TransferDataError, TunnelingClient.AckTransferData, TunnelingClient.ReadyData, TunnelingClient.GetSupportedTunnelProtocols, TunnelingServer.RequestTunnelResponse, TunnelingServer.TransferData, TunnelingServer.TransferDataError, TunnelingServer.AckTransferData, TunnelingServer.ReadyData, TunnelingServer.SupportedTunnelProtocolsResponse, TunnelingServer.TunnelClosureNotification)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class TunnelingZclHeader : Modify<ZclHeader>, _<(TunnelingClient.RequestTunnel, TunnelingClient.CloseTunnel, TunnelingClient.TransferData, TunnelingClient.TransferDataError, TunnelingClient.AckTransferData, TunnelingClient.ReadyData, TunnelingClient.GetSupportedTunnelProtocols, TunnelingServer.RequestTunnelResponse, TunnelingServer.TransferData, TunnelingServer.TransferDataError, TunnelingServer.AckTransferData, TunnelingServer.ReadyData, TunnelingServer.SupportedTunnelProtocolsResponse, TunnelingServer.TunnelClosureNotification)> { }
    }
}
