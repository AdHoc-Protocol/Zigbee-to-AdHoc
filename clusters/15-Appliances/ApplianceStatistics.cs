// Zigbee Cluster Library revision 8, ApplianceStatistics: the ApplianceStatistics cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ApplianceStatisticsClient.LogQueueRequest'/>ą        34
        <see cref='ApplianceStatisticsClient.LogRequest'/>Ą             33
        <see cref='ApplianceStatisticsServer.ApplianceLog'/>ă
        <see cref='ApplianceStatisticsServer.Attribute'/>ć
        <see cref='ApplianceStatisticsServer.Cluster'/>Ć
        <see cref='ApplianceStatisticsServer.LogNotification'/>ÿ        29
        <see cref='ApplianceStatisticsServer.LogQueueResponse'/>ā       31
        <see cref='ApplianceStatisticsServer.LogResponse'/>Ā            30
        <see cref='ApplianceStatisticsServer.StatisticsAvailable'/>Ă    32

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
        <see cref='ZclApplianceStatistics'/>ƇłǳǜĎ ƣĮ

        hosts
        <see cref='ApplianceStatisticsServer'/>ÿ
        <see cref='ApplianceStatisticsClient'/>Ā

        connections
        <see cref='ApplianceStatisticsLink'/>ÿ

        states
        <see cref='ApplianceStatisticsLink.ApplianceStatisticsCluster'/>ÿ
    */
    /**
    ZCL ApplianceStatistics. The two sides of the cluster are hosts: `ApplianceStatisticsServer` holds the attributes and answers,
    `ApplianceStatisticsClient` uses them; they talk over `ApplianceStatisticsLink`. A device takes this project and runs the side it has.
    */
    public interface ZclApplianceStatistics : ZigbeeCore {
        /**
        ZCL 15.5: Appliance Statistics: the appliance keeps statistics logs, numbered by consecutive log IDs, and
        delivers them to a collector (a home gateway); a collector that sees a gap asks for the queue and fetches
        what is missing. Logs larger than one frame use the Partition cluster.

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
        struct ApplianceStatisticsServer : Host {

            /** ZCL 15.5.1.3: the cluster identifier (written 0x0b003 in the table, 0x0b03 in the cluster list). */
            public struct Cluster {
                public const ushort ID = 0x0B03;
            }

            /** ZCL 15.5.2.1, Table 15-22: the attributes of the server. */
            public enum Attribute : ushort {
                /** uint32, read only, default 0x3C: the largest log payload, in octets, one Log Notification or Log Response carries; above 70 octets the Partition cluster should be used. Mandatory. */
                LogMaxSize = 0x0000,
                /** uint8, read only, default 1: the most logs the appliance keeps available. Mandatory. */
                LogQueueMaxSize = 0x0001,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            #region ZCL 15.5.2.2, Table 15-23: commands the appliance (server) sends.

            /** ZCL 15.5.2.2.1: the appliance sends a log unasked. Mandatory. */
            public class LogNotification {
                public const byte COMMAND_ID = 0x00;
                /** The log. */
                ApplianceLog log;
            }

            /** ZCL 15.5.2.2.2: the answer to Log Request; same layout as Log Notification. Mandatory. */
            public class LogResponse {
                public const byte COMMAND_ID = 0x01;
                /** The log. */
                ApplianceLog log;
            }

            /** ZCL 15.5.2.2.3: the answer to Log Queue Request: the IDs of the logs available. Mandatory. */
            public class LogQueueResponse {
                public const byte COMMAND_ID = 0x02;
                /** The log IDs (a queue size octet over the air). */
                uint[,,] log_ids;
            }

            /** ZCL 15.5.2.2.4: tells the collector that logs are waiting to be fetched (for example after a Log Notification failed); same layout as Log Queue Response. Optional. */
            public class StatisticsAvailable {
                public const byte COMMAND_ID = 0x03;
                /** The log IDs that can be fetched. */
                uint[,,] log_ids;
            }
            #endregion

            /** ZCL 15.5.2.2.1, Figure 15-11: one statistics log. */
            public class ApplianceLog {
                /** UTC time of the log; 0xFFFFFFFF when the appliance cannot tell (the collector may then stamp it on receipt). */
                uint time_stamp;
                /** The log ID; consecutive. */
                uint log_id;
                /** The log data; its length (a 32-bit count over the air) stays below LogMaxSize. */
                [D(65535)] Binary[,,] log_payload;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ApplianceStatisticsServer` and sends the
        commands the server receives. The enums and constants of `ApplianceStatisticsServer` are also in its code (`_<@ApplianceStatisticsServer>`).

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
        struct ApplianceStatisticsClient : Host, _<@ApplianceStatisticsServer> {

            #region ZCL 15.5.3.2, Table 15-24: commands the collector (client) sends.

            /** ZCL 15.5.3.2.1: ask for one log. Answered by Log Response. Mandatory. */
            public class LogRequest {
                public const byte COMMAND_ID = 0x00;
                /** The log. */
                uint log_id;
            }

            /** ZCL 15.5.3.2.2: ask which logs are available. Answered by Log Queue Response. Mandatory. */
            public class LogQueueRequest {
                public const byte COMMAND_ID = 0x01;
            }
            #endregion
        }

        /**
        The client and the server side of the ApplianceStatistics cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ApplianceStatisticsLink : Connects<ApplianceStatisticsClient, ApplianceStatisticsServer> {
            /** ZCL 15.5: Appliance Statistics. Left = the collector (client), right = the appliance (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(ApplianceStatisticsClient.LogRequest, ApplianceStatisticsClient.LogQueueRequest)>/*ā*/]
            [____________r<(ApplianceStatisticsServer.LogNotification, ApplianceStatisticsServer.LogResponse, ApplianceStatisticsServer.LogQueueResponse, ApplianceStatisticsServer.StatisticsAvailable)>/*ÿ*/]
            struct ApplianceStatisticsCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ApplianceStatisticsApsDelivery : Modify<ApsDelivery>, _<(ApplianceStatisticsClient.LogRequest, ApplianceStatisticsClient.LogQueueRequest, ApplianceStatisticsServer.LogNotification, ApplianceStatisticsServer.LogResponse, ApplianceStatisticsServer.LogQueueResponse, ApplianceStatisticsServer.StatisticsAvailable)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ApplianceStatisticsZclHeader : Modify<ZclHeader>, _<(ApplianceStatisticsClient.LogRequest, ApplianceStatisticsClient.LogQueueRequest, ApplianceStatisticsServer.LogNotification, ApplianceStatisticsServer.LogResponse, ApplianceStatisticsServer.LogQueueResponse, ApplianceStatisticsServer.StatisticsAvailable)> { }
    }
}
