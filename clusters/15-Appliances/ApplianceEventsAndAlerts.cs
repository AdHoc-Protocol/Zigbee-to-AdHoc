// Zigbee Cluster Library revision 8, ApplianceEventsAndAlerts: the ApplianceEventsAndAlerts cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ApplianceEventsAndAlertsClient.GetAlerts'/>ă              32
        <see cref='ApplianceEventsAndAlertsServer.AlertCategory'/>ą
        <see cref='ApplianceEventsAndAlertsServer.AlertsNotification'/>Ā     30
        <see cref='ApplianceEventsAndAlertsServer.ApplianceAlert'/>Ă
        <see cref='ApplianceEventsAndAlertsServer.Cluster'/>Ą
        <see cref='ApplianceEventsAndAlertsServer.EventIdentification'/>Ć
        <see cref='ApplianceEventsAndAlertsServer.EventNotification'/>ā      31
        <see cref='ApplianceEventsAndAlertsServer.GetAlertsResponse'/>ÿ      29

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
        <see cref='ZclApplianceEventsAndAlerts'/>ƄłǳǜĎ ƝĮ

        hosts
        <see cref='ApplianceEventsAndAlertsServer'/>ÿ
        <see cref='ApplianceEventsAndAlertsClient'/>Ā

        connections
        <see cref='ApplianceEventsAndAlertsLink'/>ÿ

        states
        <see cref='ApplianceEventsAndAlertsLink.ApplianceEventsAndAlertsCluster'/>ÿ
    */
    /**
    ZCL ApplianceEventsAndAlerts. The two sides of the cluster are hosts: `ApplianceEventsAndAlertsServer` holds the attributes and answers,
    `ApplianceEventsAndAlertsClient` uses them; they talk over `ApplianceEventsAndAlertsLink`. A device takes this project and runs the side it has.
    */
    public interface ZclApplianceEventsAndAlerts : ZigbeeCore {
        /**
        ZCL 15.4: EN50523 Appliance Events and Alerts: the alerts (warnings, failures) and events of the appliance. No attributes.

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
        struct ApplianceEventsAndAlertsServer : Host {

            /** ZCL 15.4.1.3: the cluster identifier (written 0x0b002 in the table, 0x0b02 in the cluster list). */
            public struct Cluster {
                public const ushort ID = 0x0B02;
            }

            /** ZCL 15.4.2.4.1, Table 15-20, bits 8..11: the category of an alert. */
            public enum AlertCategory : byte {
                /** A warning. */
                Warning = 0x1,
                /** A danger. */
                Danger = 0x2,
                /** A failure. */
                Failure = 0x3,
            }

            /** ZCL 15.4.2.4.3, Table 15-21: the events of the appliance. 0x40..0xF6 and 0xF8..0xFF are manufacturer specific. */
            public enum EventIdentification : byte {
                /** The working cycle ended. */
                EndOfCycle = 0x01,
                /** The set temperature is reached. */
                TemperatureReached = 0x04,
                /** The cooking ended. */
                EndOfCooking = 0x05,
                /** The appliance switches off. */
                SwitchingOff = 0x06,
                /** Wrong data. */
                WrongData = 0xF7,
            }

            #region ZCL 15.4.2.4, Table 15-18: commands the appliance (server) sends.

            /**
            ZCL 15.4.2.4.1: the alerts present. Over the air an octet gives the number of alerts (bits 0..3)
            and the type of alert (bits 4..7, 0 = unstructured, the only one defined). Mandatory.
            */
            public class GetAlertsResponse {
                public const byte COMMAND_ID = 0x00;
                /** The alerts, at most 15. */
                [D(15)] ApplianceAlert[,,] alerts;
            }

            /** ZCL 15.4.2.4.2: alerts appeared or were recovered; same layout as Get Alerts Response. Mandatory. */
            public class AlertsNotification {
                public const byte COMMAND_ID = 0x01;
                /** The alerts, at most 15. */
                [D(15)] ApplianceAlert[,,] alerts;
            }

            /** ZCL 15.4.2.4.3: an event happened during the normal work of the appliance. Mandatory. */
            public class EventNotification {
                public const byte COMMAND_ID = 0x02;
                /** Reserved, 0. */
                byte event_header;
                /** The event. */
                EventIdentification event_identification;
            }
            #endregion

            /** ZCL 15.4.2.4.1, Table 15-20: one alert (a 24-bit structure over the air). */
            public class ApplianceAlert {
                /** Bits 0..7: the alert ID. */
                byte alert_id;
                /** Bits 8..11: the category. */
                ApplianceEventsAndAlertsServer.AlertCategory category;
                /** Bits 12..13: true when the alert is present, false when it is recovered. */
                bool presence;
                /** Bits 16..23: manufacturer-specific bits. */
                byte manufacturer_specific;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ApplianceEventsAndAlertsServer` and sends the
        commands the server receives. The enums and constants of `ApplianceEventsAndAlertsServer` are also in its code (`_<@ApplianceEventsAndAlertsServer>`).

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
        struct ApplianceEventsAndAlertsClient : Host, _<@ApplianceEventsAndAlertsServer> {

            #region ZCL 15.4.2.3, Table 15-17: commands the appliance (server) receives.

            /** ZCL 15.4.2.3.1: ask for the alerts present. Answered by Get Alerts Response. Mandatory. */
            public class GetAlerts {
                public const byte COMMAND_ID = 0x00;
            }
            #endregion
        }

        /**
        The client and the server side of the ApplianceEventsAndAlerts cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ApplianceEventsAndAlertsLink : Connects<ApplianceEventsAndAlertsClient, ApplianceEventsAndAlertsServer> {
            /** ZCL 15.4: Appliance Events and Alerts. Left = client, right = the appliance (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<ApplianceEventsAndAlertsClient.GetAlerts>/*ā*/]
            [____________r<(ApplianceEventsAndAlertsServer.GetAlertsResponse, ApplianceEventsAndAlertsServer.AlertsNotification, ApplianceEventsAndAlertsServer.EventNotification)>/*ÿ*/]
            struct ApplianceEventsAndAlertsCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ApplianceEventsAndAlertsApsDelivery : Modify<ApsDelivery>, _<(ApplianceEventsAndAlertsClient.GetAlerts, ApplianceEventsAndAlertsServer.GetAlertsResponse, ApplianceEventsAndAlertsServer.AlertsNotification, ApplianceEventsAndAlertsServer.EventNotification)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ApplianceEventsAndAlertsZclHeader : Modify<ZclHeader>, _<(ApplianceEventsAndAlertsClient.GetAlerts, ApplianceEventsAndAlertsServer.GetAlertsResponse, ApplianceEventsAndAlertsServer.AlertsNotification, ApplianceEventsAndAlertsServer.EventNotification)> { }
    }
}
