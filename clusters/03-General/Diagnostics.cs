// Zigbee Cluster Library revision 8, 3.15 Diagnostics: the Diagnostics cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='DiagnosticsServer.Attribute'/>Ā
        <see cref='DiagnosticsServer.Cluster'/>ÿ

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
        <see cref='ZclDiagnostics'/>ƲłǳǜĎ ǹĮ

        hosts
        <see cref='DiagnosticsServer'/>ÿ
        <see cref='DiagnosticsClient'/>Ā

        connections
        <see cref='DiagnosticsLink'/>ÿ

        states
        <see cref='DiagnosticsLink.DiagnosticsCluster'/>ÿ
    */
    /**
    ZCL 3.15 Diagnostics. The two sides of the cluster are hosts: `DiagnosticsServer` holds the attributes and answers,
    `DiagnosticsClient` uses them; they talk over `DiagnosticsLink`. A device takes this project and runs the side it has.
    */
    public interface ZclDiagnostics : ZigbeeCore {
        /**
        ZCL 3.15, cluster 0x0B05: counters of the hardware and of the stack, for finding faults in a network. No commands.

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
        struct DiagnosticsServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0B05;
            }

            /** ZCL 3.15.2.2, Tables 3-130 and 3-131: the server attributes, all read only, default 0. Many counters wrap quickly. */
            public enum Attribute : ushort {
                /** ZCL 3.15.2.2.1.1, uint16: how many times the device reset. */
                NumberOfResets = 0x0000,
                /** ZCL 3.15.2.2.1.2, uint16: how many writes to persistent memory, which wears out. */
                PersistentMemoryWrites = 0x0001,
                /** ZCL 3.15.2.2.2.1, uint32: MAC broadcasts received. */
                MacRxBcast = 0x0100,
                /** ZCL 3.15.2.2.2.2, uint32: MAC broadcasts sent. */
                MacTxBcast = 0x0101,
                /** ZCL 3.15.2.2.2.3, uint32: MAC unicasts received. */
                MacRxUcast = 0x0102,
                /** ZCL 3.15.2.2.2.4, uint32: MAC unicasts sent. */
                MacTxUcast = 0x0103,
                /** ZCL 3.15.2.2.2.5, uint16: MAC unicast retries. */
                MacTxUcastRetry = 0x0104,
                /** ZCL 3.15.2.2.2.6, uint16: MAC unicasts that failed. */
                MacTxUcastFail = 0x0105,
                /** ZCL 3.15.2.2.2.7, uint16: APS broadcasts received. */
                ApsRxBcast = 0x0106,
                /** ZCL 3.15.2.2.2.8, uint16: APS broadcasts sent. */
                ApsTxBcast = 0x0107,
                /** ZCL 3.15.2.2.2.9, uint16: APS unicasts received. */
                ApsRxUcast = 0x0108,
                /** ZCL 3.15.2.2.2.10, uint16: APS unicasts delivered. */
                ApsTxUcastSuccess = 0x0109,
                /** ZCL 3.15.2.2.2.11, uint16: APS unicast retries. */
                ApsTxUcastRetry = 0x010A,
                /** ZCL 3.15.2.2.2.12, uint16: APS unicasts that failed. */
                ApsTxUcastFail = 0x010B,
                /** ZCL 3.15.2.2.2.13, uint16: route discoveries started. */
                RouteDiscInitiated = 0x010C,
                /** ZCL 3.15.2.2.2.14, uint16: neighbours added to the neighbour table. */
                NeighborAdded = 0x010D,
                /** ZCL 3.15.2.2.2.15, uint16: neighbours removed. */
                NeighborRemoved = 0x010E,
                /** ZCL 3.15.2.2.2.16, uint16: neighbours removed as stale. */
                NeighborStale = 0x010F,
                /** ZCL 3.15.2.2.2.17, uint16: devices that joined through this one. */
                JoinIndication = 0x0110,
                /** ZCL 3.15.2.2.2.18, uint16: children that moved away. */
                ChildMoved = 0x0111,
                /** ZCL 3.15.2.2.2.19, uint16: NWK frames dropped for a bad frame counter. */
                NwkFcFailure = 0x0112,
                /** ZCL 3.15.2.2.2.20, uint16: APS frames dropped for a bad frame counter. */
                ApsFcFailure = 0x0113,
                /** ZCL 3.15.2.2.2.21, uint16: APS frames dropped because they used the wrong key. */
                ApsUnauthorizedKey = 0x0114,
                /** ZCL 3.15.2.2.2.22, uint16: NWK frames that failed to decrypt. */
                NwkDecryptFailures = 0x0115,
                /** ZCL 3.15.2.2.2.23, uint16: APS frames that failed to decrypt. */
                ApsDecryptFailures = 0x0116,
                /** ZCL 3.15.2.2.2.24, uint16: packet buffer allocations that failed. */
                PacketBufferAllocateFailures = 0x0117,
                /** ZCL 3.15.2.2.2.25, uint16: unicasts relayed. */
                RelayedUcast = 0x0118,
                /** ZCL 3.15.2.2.2.26, uint16: frames dropped because the PHY to MAC queue was full. */
                PhyToMacQueueLimitReached = 0x0119,
                /** ZCL 3.15.2.2.2.27, uint16: frames dropped by validation. */
                PacketValidateDropCount = 0x011A,
                /** ZCL 3.15.2.2.2.28, uint16: the average number of MAC retries per APS message sent. */
                AverageMacRetryPerApsMessageSent = 0x011B,
                /** ZCL 3.15.2.2.2.29, uint8: the LQI of the last message received. */
                LastMessageLqi = 0x011C,
                /** ZCL 3.15.2.2.2.30, int8 -127..127: the RSSI of the last message received, in dBm. */
                LastMessageRssi = 0x011D,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `DiagnosticsServer` and sends the
        commands the server receives. The enums and constants of `DiagnosticsServer` are also in its code (`_<@DiagnosticsServer>`).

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
        struct DiagnosticsClient : Host, _<@DiagnosticsServer> {
        }

        /**
        The client and the server side of the Diagnostics cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface DiagnosticsLink : Connects<DiagnosticsClient, DiagnosticsServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct DiagnosticsCluster { }
        }
    }
}
