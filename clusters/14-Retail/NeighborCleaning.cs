// Zigbee Cluster Library revision 8, NeighborCleaning: the NeighborCleaning cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='NeighborCleaningClient.PurgeEntries'/>ÿ    29
        <see cref='NeighborCleaningServer.Attribute'/>ā
        <see cref='NeighborCleaningServer.Cluster'/>Ā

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
        <see cref='ZclNeighborCleaning'/>ĉŃǳǜĎ Ƨį

        hosts
        <see cref='NeighborCleaningServer'/>ÿ
        <see cref='NeighborCleaningClient'/>Ā

        connections
        <see cref='NeighborCleaningLink'/>ÿ

        states
        <see cref='NeighborCleaningLink.NeighborCleaningCluster'/>ÿ
    */
    /**
    ZCL NeighborCleaning. The two sides of the cluster are hosts: `NeighborCleaningServer` holds the attributes and answers,
    `NeighborCleaningClient` uses them; they talk over `NeighborCleaningLink`. A device takes this project and runs the side it has.
    */
    public interface ZclNeighborCleaning : ZigbeeCore {
        /**
        ZCL 14.4: Neighbor Cleaning, on a router: drops the neighbour table entries of mobile devices it has not
        heard from for a while, or all of them on request. The server is the router.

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
        struct NeighborCleaningServer : Host {

            /** ZCL 14.4.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0023;
            }

            /** ZCL 14.4.2.2, Table 14-6: the attributes of the server. */
            public enum Attribute : ushort {
                /** uint16 1..0xFFFF, read/write, seconds, default 30: silence after which the entry of a mobile neighbour is cleaned. Mandatory. */
                NeighborCleaningTimeout = 0x0000,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `NeighborCleaningServer` and sends the
        commands the server receives. The enums and constants of `NeighborCleaningServer` are also in its code (`_<@NeighborCleaningServer>`).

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
        struct NeighborCleaningClient : Host, _<@NeighborCleaningServer> {

            #region ZCL 14.4.2.3, Table 14-7: commands the router (server) receives.

            /** ZCL 14.4.2.3.1: the manager of the network makes the router clean the neighbour entries of mobile devices now. Mandatory. */
            public class PurgeEntries {
                public const byte COMMAND_ID = 0x00;
            }
            #endregion
        }

        /**
        The client and the server side of the NeighborCleaning cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface NeighborCleaningLink : Connects<NeighborCleaningClient, NeighborCleaningServer> {
            /** ZCL 14.4: Neighbor Cleaning. Left = the manager (client), right = the router (server). */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<NeighborCleaningClient.PurgeEntries>/*Ā*/]
            struct NeighborCleaningCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class NeighborCleaningApsDelivery : Modify<ApsDelivery>, _<NeighborCleaningClient.PurgeEntries> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class NeighborCleaningZclHeader : Modify<ZclHeader>, _<NeighborCleaningClient.PurgeEntries> { }
    }
}
