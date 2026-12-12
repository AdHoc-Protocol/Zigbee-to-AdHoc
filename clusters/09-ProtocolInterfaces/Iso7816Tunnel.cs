// Zigbee Cluster Library revision 8, Iso7816Tunnel: the Iso7816Tunnel cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='Iso7816TunnelClient.ExtractSmartCard'/>Ă    32
        <see cref='Iso7816TunnelClient.InsertSmartCard'/>ā     31
        <see cref='Iso7816TunnelClient.TransferApdu'/>Ā        30
        <see cref='Iso7816TunnelServer.Attribute'/>Ą
        <see cref='Iso7816TunnelServer.Cluster'/>ă
        <see cref='Iso7816TunnelServer.TransferApdu'/>ÿ        29
        <see cref='Iso7816TunnelServer.TunnelStatus'/>ą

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
        <see cref='ZclIso7816Tunnel'/>ǧłǳǜĎ ţį

        hosts
        <see cref='Iso7816TunnelServer'/>ÿ
        <see cref='Iso7816TunnelClient'/>Ā

        connections
        <see cref='Iso7816TunnelLink'/>ÿ

        states
        <see cref='Iso7816TunnelLink.Iso7816TunnelCluster'/>ÿ
    */
    /**
    ZCL Iso7816Tunnel. The two sides of the cluster are hosts: `Iso7816TunnelServer` holds the attributes and answers,
    `Iso7816TunnelClient` uses them; they talk over `Iso7816TunnelLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIso7816Tunnel : ZigbeeCore {
        /**
        ZCL 9.5: ISO 7816 Protocol Tunnel (the cluster list names it "ISO 7818"), smart-card APDUs between a
        mobile terminal (client) and a device holding a card reader (server), for mobile office uses such as
        access authorization.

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
        struct Iso7816TunnelServer : Host {

            /** ZCL 9.5.4.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0615;
            }

            /** ZCL 9.5.5.2, Table 9-25: the attributes of the server. */
            public enum Attribute : ushort {
                /** uint8 `TunnelStatus`, read only: whether the server is free or busy (a client is connected); usage is up to the application. Mandatory. */
                Status = 0x0001,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 9.5.5.2.1, Table 9-26: the values of the Status attribute. */
            public enum TunnelStatus : byte {
                /** Free. */
                Free = 0x00,
                /** Busy. */
                Busy = 0x01,
            }

            #region ZCL 9.5.5.4, Table 9-28: commands the server sends.

            /** ZCL 9.5.5.5: one APDU from the smart card (the answer). Mandatory. */
            public class TransferApdu {
                public const byte COMMAND_ID = 0x00;
                /** The APDU. */
                [D(65535)] Binary[,,] apdu;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `Iso7816TunnelServer` and sends the
        commands the server receives. The enums and constants of `Iso7816TunnelServer` are also in its code (`_<@Iso7816TunnelServer>`).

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
        struct Iso7816TunnelClient : Host, _<@Iso7816TunnelServer> {

            #region ZCL 9.5.5.3, Table 9-27: commands the server receives.

            /** ZCL 9.5.5.3.1: one APDU to the smart card. Mandatory. */
            public class TransferApdu {
                public const byte COMMAND_ID = 0x00;
                /** The APDU. */
                [D(65535)] Binary[,,] apdu;
            }

            /** ZCL 9.5.5.3.2: a smart card was inserted: the server marks itself busy. Mandatory. */
            public class InsertSmartCard {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 9.5.5.3.3: the smart card was extracted: the server marks itself free. Mandatory. */
            public class ExtractSmartCard {
                public const byte COMMAND_ID = 0x02;
            }
            #endregion
        }

        /**
        The client and the server side of the Iso7816Tunnel cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface Iso7816TunnelLink : Connects<Iso7816TunnelClient, Iso7816TunnelServer> {
            /** ZCL 9.5: ISO 7816 Protocol Tunnel. Left = the mobile terminal (client), right = the card reader (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(Iso7816TunnelClient.TransferApdu, Iso7816TunnelClient.InsertSmartCard, Iso7816TunnelClient.ExtractSmartCard)>/*ā*/]
            [____________r<Iso7816TunnelServer.TransferApdu>/*ÿ*/]
            struct Iso7816TunnelCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class Iso7816TunnelApsDelivery : Modify<ApsDelivery>, _<(Iso7816TunnelClient.TransferApdu, Iso7816TunnelClient.InsertSmartCard, Iso7816TunnelClient.ExtractSmartCard, Iso7816TunnelServer.TransferApdu)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class Iso7816TunnelZclHeader : Modify<ZclHeader>, _<(Iso7816TunnelClient.TransferApdu, Iso7816TunnelClient.InsertSmartCard, Iso7816TunnelClient.ExtractSmartCard, Iso7816TunnelServer.TransferApdu)> { }
    }
}
