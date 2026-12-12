// Zigbee Cluster Library revision 8, 3.11 Alarms: the Alarms cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='AlarmsClient.GetAlarm'/>ă            4
        <see cref='AlarmsClient.ResetAlarm'/>ā          2
        <see cref='AlarmsClient.ResetAlarmLog'/>Ą       5
        <see cref='AlarmsClient.ResetAllAlarms'/>Ă      3
        <see cref='AlarmsServer.Alarm'/>ÿ               0
        <see cref='AlarmsServer.Attribute'/>Ć
        <see cref='AlarmsServer.Cluster'/>ą
        <see cref='AlarmsServer.GetAlarmResponse'/>Ā    1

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
        <see cref='ZclAlarms'/>ŭłǳǜĎ ůĮ

        hosts
        <see cref='AlarmsServer'/>ÿ
        <see cref='AlarmsClient'/>Ā

        connections
        <see cref='AlarmsLink'/>ÿ

        states
        <see cref='AlarmsLink.AlarmsCluster'/>ÿ
    */
    /**
    ZCL 3.11 Alarms. The two sides of the cluster are hosts: `AlarmsServer` holds the attributes and answers,
    `AlarmsClient` uses them; they talk over `AlarmsLink`. A device takes this project and runs the side it has.
    */
    public interface ZclAlarms : ZigbeeCore {
        /**
        ZCL 3.11, cluster 0x0009: sends the alarms raised by the other clusters of the endpoint and keeps a log
        of them, the alarm table, ordered by time.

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
        struct AlarmsServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0009;
            }

            /** ZCL 3.11.2.2, Table 3-65: the server attribute, as a set of constants (AdHoc takes no enum of one member). */
            public struct Attribute {
                /** ZCL 3.11.2.2.1.1, uint16, read only, default 0: the number of entries in the alarm table. */
                public const ushort AlarmCount = 0x0000;
            }

            /** ZCL 3.11.2.5.1, command 0x00 (server to client): an alarm raised by a cluster of the endpoint, sent to the bindings of the Alarms cluster. */
            public class Alarm {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.11.2.5.1: the alarm code, defined by the cluster that raised it. */
                byte   alarm_code;
                /** ZCL 3.11.2.5.1: the cluster that raised the alarm. */
                ushort cluster_id;
            }

            /** ZCL 3.11.2.5.2, command 0x01 (server to client): the earliest alarm of the table, taken out of it. */
            public class GetAlarmResponse {
                public const byte COMMAND_ID = 0x01;
                /** ZCL 3.11.2.5.2: SUCCESS, or NOT_FOUND when the table is empty. */
                ZclStatus status;
                /** ZCL 3.11.2.5.2: on SUCCESS only: the alarm code. */
                byte?     alarm_code;
                /** ZCL 3.11.2.5.2: on SUCCESS only: the cluster that raised the alarm. */
                ushort?   cluster_id;
                /** ZCL 3.11.2.3.1, Table 3-66: on SUCCESS only: when the alarm happened (UTCTime, from the Time cluster), 0xFFFFFFFF if unknown. */
                uint?     time_stamp;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `AlarmsServer` and sends the
        commands the server receives. The enums and constants of `AlarmsServer` are also in its code (`_<@AlarmsServer>`).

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
        struct AlarmsClient : Host, _<@AlarmsServer> {

            /** ZCL 3.11.2.4.1, command 0x00 (client to server): resets one alarm: the cluster that raised it raises it again if its condition is still there. */
            public class ResetAlarm {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.11.2.4.1: the alarm code, defined by the cluster that raised it. */
                byte   alarm_code;
                /** ZCL 3.11.2.4.1: the cluster that raised the alarm. */
                ushort cluster_id;
            }

            /** ZCL 3.11.2.4.2, command 0x01 (client to server): resets every alarm of the endpoint. */
            public class ResetAllAlarms {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 3.11.2.4.3, command 0x02 (client to server): takes the earliest alarm out of the alarm table and returns it in a Get Alarm Response. */
            public class GetAlarm {
                public const byte COMMAND_ID = 0x02;
            }

            /** ZCL 3.11.2.4.4, command 0x03 (client to server): clears the alarm table. */
            public class ResetAlarmLog {
                public const byte COMMAND_ID = 0x03;
            }
        }

        /**
        The client and the server side of the Alarms cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface AlarmsLink : Connects<AlarmsClient, AlarmsServer> {
            /** ZCL 3.11: the Alarms cluster. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(AlarmsClient.ResetAlarm, AlarmsClient.ResetAllAlarms, AlarmsClient.GetAlarm, AlarmsClient.ResetAlarmLog)>/*ā*/]
            [____________r<(AlarmsServer.Alarm, AlarmsServer.GetAlarmResponse)>/*ÿ*/]
            struct AlarmsCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class AlarmsApsDelivery : Modify<ApsDelivery>, _<(AlarmsClient.ResetAlarm, AlarmsClient.ResetAllAlarms, AlarmsClient.GetAlarm, AlarmsClient.ResetAlarmLog, AlarmsServer.Alarm, AlarmsServer.GetAlarmResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class AlarmsZclHeader : Modify<ZclHeader>, _<(AlarmsClient.ResetAlarm, AlarmsClient.ResetAllAlarms, AlarmsClient.GetAlarm, AlarmsClient.ResetAlarmLog, AlarmsServer.Alarm, AlarmsServer.GetAlarmResponse)> { }
    }
}
