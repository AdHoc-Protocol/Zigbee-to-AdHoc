// Zigbee Cluster Library revision 8, ZCL 10.11 Events: the Events cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='EventsClient.ClearEventLogRequest'/>Ą     33
        <see cref='EventsClient.GetEventLog'/>ă              32
        <see cref='EventsServer.ClearedEventsLogs'/>Ĉ
        <see cref='EventsServer.ClearEventLogResponse'/>Ă    31
        <see cref='EventsServer.Cluster'/>ą
        <see cref='EventsServer.EventActionControl'/>ć
        <see cref='EventsServer.LoggedEvent'/>ÿ
        <see cref='EventsServer.LogId'/>Ć
        <see cref='EventsServer.PublishEvent'/>Ā             29
        <see cref='EventsServer.PublishEventLog'/>ā          30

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
        <see cref='ZclEvents'/>ǂłǳǜĎ ęį

        hosts
        <see cref='EventsServer'/>ÿ
        <see cref='EventsClient'/>Ā

        connections
        <see cref='EventsLink'/>ÿ

        states
        <see cref='EventsLink.EventsCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.11 Events. The two sides of the cluster are hosts: `EventsServer` holds the attributes and answers,
    `EventsClient` uses them; they talk over `EventsLink`. A device takes this project and runs the side it has.
    */
    public interface ZclEvents : ZigbeeCore {
        /**
        ZCL 10.11: the Events cluster. A meter or ESI (server) keeps event logs and publishes events; clients read and clear the logs. Neither side has attributes.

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
        struct EventsServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0709;
            }

            /** ZCL 10.11.2.3.1, Table 10-202: the log, the low nibble of the Log ID fields. */
            public enum LogId : byte {
                /** All logs. */
                AllLogs = 0x0,
                /** The tamper log. */
                TamperLog = 0x1,
                /** The fault log. */
                FaultLog = 0x2,
                /** The general event log. */
                GeneralEventLog = 0x3,
                /** The security event log. */
                SecurityEventLog = 0x4,
                /** The network event log. */
                NetworkEventLog = 0x5,
            }

            /** ZCL 10.11.2.4.1, Table 10-205: what a published event asks of its receivers. */
            [Flags]
            public enum EventActionControl : byte {
                /** Publish the event to the HAN (a mirror republishes it to its bound clients). */
                ReportToHan = 0x01,
                /** Report the event to the WAN when the receiver can. */
                ReportToWan = 0x02,
            }

            /** ZCL 10.11.2.4.3, Table 10-207: the logs that were cleared. */
            [Flags]
            public enum ClearedEventsLogs : byte {
                /** All logs were cleared. */
                AllLogs = 0x01,
                /** The tamper log was cleared. */
                TamperLog = 0x02,
                /** The fault log was cleared. */
                FaultLog = 0x04,
                /** The general event log was cleared. */
                GeneralEventLog = 0x08,
                /** The security event log was cleared. */
                SecurityEventLog = 0x10,
                /** The network event log was cleared. */
                NetworkEventLog = 0x20,
            }

            /** ZCL 10.11.2.4.2, Figure 10-194: one logged event. */
            public class LoggedEvent {
                /** Low nibble `LogId`. */
                byte log_id;
                /** The event (ids of the Device Management event tables). */
                ushort event_id;
                /** When it happened. */
                UtcTime event_time;
                /** Data captured with the event; one 0x00 octet when minimal information was asked for. */
                [D(254)] Binary[,] event_data;
            }

            #region ZCL 10.11.2.4: commands the Events server sends.

            /** ZCL 10.11.2.4.1: an event as it happens. */
            public class PublishEvent {
                public const byte COMMAND_ID = 0x00;
                /** Low nibble `LogId`. */
                byte log_id;
                /** The event. */
                ushort event_id;
                /** When it happened. */
                UtcTime event_time;
                /** Where the event is to be reported. */
                EventActionControl event_control;
                /** Data captured with the event. */
                [D(254)] Binary[,] event_data;
            }

            /** ZCL 10.11.2.4.2: logged events asked for by Get Event Log, possibly over several commands. */
            public class PublishEventLog {
                public const byte COMMAND_ID = 0x01;
                /** How many events matched; more may be fetched with `event_offset`. */
                ushort total_number_of_matching_events;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the answer. */
                byte total_commands;
                /** Low nibble, Table 10-206: bit 0 set when an event crosses into the next command; high nibble: the number of events in this command. */
                byte number_of_events_log_payload_control;
                /** The events. */
                [D(15)] LoggedEvent[,,] events;
            }

            /** ZCL 10.11.2.4.3: answers Clear Event Log Request. */
            public class ClearEventLogResponse {
                public const byte COMMAND_ID = 0x02;
                /** The logs cleared. */
                ClearedEventsLogs cleared_events_logs;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `EventsServer` and sends the
        commands the server receives. The enums and constants of `EventsServer` are also in its code (`_<@EventsServer>`).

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
        struct EventsClient : Host, _<@EventsServer> {

            #region ZCL 10.11.2.3: commands the Events client sends.

            /** ZCL 10.11.2.3.1: asks for logged events, newest first. */
            public class GetEventLog {
                public const byte COMMAND_ID = 0x00;
                /** Low nibble `LogId`; bit 4 (Table 10-203): 1 asks for full information (with event data), 0 for id and time only. */
                byte event_control_log_id;
                /** The event wanted; 0 means all events. */
                ushort event_id;
                /** Events at or after this time. */
                UtcTime start_time;
                /** Events at or before this time. */
                UtcTime end_time;
                /** The most events to return; 0 means all matching events. */
                byte number_of_events;
                /** How many matching events to skip, to page through the log. */
                ushort event_offset;
            }

            /** ZCL 10.11.2.3.2: asks the server to clear a log. */
            public class ClearEventLogRequest {
                public const byte COMMAND_ID = 0x01;
                /** Low nibble `LogId`. */
                byte log_id;
            }
            #endregion
        }

        /**
        The client and the server side of the Events cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface EventsLink : Connects<EventsClient, EventsServer> {
            /** ZCL 10.11: the Events cluster; left is the client, right the server (meter or ESI). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(EventsClient.GetEventLog, EventsClient.ClearEventLogRequest)>/*ā*/]
            [____________r<(EventsServer.PublishEvent, EventsServer.PublishEventLog, EventsServer.ClearEventLogResponse)>/*ÿ*/]
            struct EventsCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class EventsApsDelivery : Modify<ApsDelivery>, _<(EventsClient.GetEventLog, EventsClient.ClearEventLogRequest, EventsServer.PublishEvent, EventsServer.PublishEventLog, EventsServer.ClearEventLogResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class EventsZclHeader : Modify<ZclHeader>, _<(EventsClient.GetEventLog, EventsClient.ClearEventLogRequest, EventsServer.PublishEvent, EventsServer.PublishEventLog, EventsServer.ClearEventLogResponse)> { }
    }
}
