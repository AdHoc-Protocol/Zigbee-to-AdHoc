// Zigbee Cluster Library revision 8, ZCL 10.3 Demand Response and Load Control: the DemandResponseLoadControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='DemandResponseLoadControlClient.ClientAttribute'/>Ċ
        <see cref='DemandResponseLoadControlClient.GetScheduledEvents'/>ă            33
        <see cref='DemandResponseLoadControlClient.ReportEventStatus'/>Ă             32
        <see cref='DemandResponseLoadControlServer.CancelAllLoadControlEvents'/>ā    31
        <see cref='DemandResponseLoadControlServer.CancelLoadControlEvent'/>Ā        30
        <see cref='DemandResponseLoadControlServer.Cluster'/>Ą
        <see cref='DemandResponseLoadControlServer.CriticalityLevel'/>Ć
        <see cref='DemandResponseLoadControlServer.DeviceClass'/>ą
        <see cref='DemandResponseLoadControlServer.EventControl'/>ć
        <see cref='DemandResponseLoadControlServer.EventStatus'/>Ĉ
        <see cref='DemandResponseLoadControlServer.LoadControlEvent'/>ÿ              29
        <see cref='DemandResponseLoadControlServer.SignatureType'/>ĉ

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
        <see cref='ZclDemandResponseLoadControl'/>ƫłǳǜĎ ǫĮ

        hosts
        <see cref='DemandResponseLoadControlServer'/>ÿ
        <see cref='DemandResponseLoadControlClient'/>Ā

        connections
        <see cref='DemandResponseLoadControlLink'/>ÿ

        states
        <see cref='DemandResponseLoadControlLink.DemandResponseLoadControlCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.3 Demand Response and Load Control. The two sides of the cluster are hosts: `DemandResponseLoadControlServer` holds the attributes and answers,
    `DemandResponseLoadControlClient` uses them; they talk over `DemandResponseLoadControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclDemandResponseLoadControl : ZigbeeCore {
        /**
        ZCL 10.3: the Demand Response and Load Control cluster. The ESI (server) schedules and cancels load control
        events for classes of devices; the devices (clients) report how they take part.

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
        struct DemandResponseLoadControlServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0701;
            }

            /** ZCL 10.3.2.3.1.1.1, Table 10-46: the device classes an event addresses. */
            [Flags]
            public enum DeviceClass : ushort {
                /** HVAC compressor or furnace. */
                HvacCompressorOrFurnace = 1 << 0,
                /** Strip or baseboard heaters. */
                StripHeaters = 1 << 1,
                /** Water heater. */
                WaterHeater = 1 << 2,
                /** Pool pump, spa or jacuzzi. */
                PoolPumpSpa = 1 << 3,
                /** Smart appliances. */
                SmartAppliances = 1 << 4,
                /** Irrigation pump. */
                IrrigationPump = 1 << 5,
                /** Managed commercial and industrial loads. */
                ManagedCommercialIndustrialLoads = 1 << 6,
                /** Simple residential on/off loads. */
                SimpleMiscLoads = 1 << 7,
                /** Exterior lighting. */
                ExteriorLighting = 1 << 8,
                /** Interior lighting. */
                InteriorLighting = 1 << 9,
                /** Electric vehicle. */
                ElectricVehicle = 1 << 10,
                /** Generation systems. */
                GenerationSystems = 1 << 11,
            }

            /** ZCL 10.3.2.3.1.1.1, Table 10-47: the criticality of an event. 0x0A..0x0F are utility defined; 0x00 and 0x10..0xFF are reserved. */
            public enum CriticalityLevel : byte {
                /** Green: energy from abnormal non-green sources; voluntary. */
                Green = 1,
                /** Level 1, voluntary. */
                Level1 = 2,
                /** Level 2, voluntary. */
                Level2 = 3,
                /** Level 3, voluntary. */
                Level3 = 4,
                /** Level 4, voluntary. */
                Level4 = 5,
                /** Level 5, voluntary. */
                Level5 = 6,
                /** Emergency: stop all non-essential use; mandatory. */
                Emergency = 7,
                /** Planned outage; mandatory. */
                PlannedOutage = 8,
                /** Service disconnect; mandatory. */
                ServiceDisconnect = 9,
                /** Utility defined 1. */
                UtilityDefined1 = 0x0A,
                /** Utility defined 2. */
                UtilityDefined2 = 0x0B,
                /** Utility defined 3. */
                UtilityDefined3 = 0x0C,
                /** Utility defined 4. */
                UtilityDefined4 = 0x0D,
                /** Utility defined 5. */
                UtilityDefined5 = 0x0E,
                /** Utility defined 6. */
                UtilityDefined6 = 0x0F,
            }

            /** ZCL 10.3.2.3.1.1.1, Table 10-48: event control bits. */
            [Flags]
            public enum EventControl : byte {
                /** Randomize the start time (by StartRandomizationMinutes). */
                RandomizeStart = 0x01,
                /** Randomize the duration (by DurationRandomizationMinutes). */
                RandomizeDuration = 0x02,
            }

            /** ZCL 10.3.3.3.1.1.1, Table 10-54: the status a device reports for an event. */
            public enum EventStatus : byte {
                /** The Load Control Event command was received. */
                CommandReceived = 0x01,
                /** The event started. */
                Started = 0x02,
                /** The event completed. */
                Completed = 0x03,
                /** The user opted out. */
                OptOut = 0x04,
                /** The user opted in. */
                OptIn = 0x05,
                /** The event was cancelled. */
                Cancelled = 0x06,
                /** The event was superseded by another. */
                Superseded = 0x07,
                /** Partially completed, the user last opted out. */
                PartiallyCompletedOptOut = 0x08,
                /** Partially completed, the user last opted in. */
                PartiallyCompletedOptIn = 0x09,
                /** Completed without user participation (opted out before). */
                CompletedNoParticipation = 0x0A,
                /** Cancel rejected (default reason). */
                RejectedInvalidCancel = 0xF8,
                /** Cancel rejected: invalid effective time. */
                RejectedInvalidEffectiveTime = 0xF9,
                /** Rejected: the event had already expired when received. */
                RejectedExpired = 0xFB,
                /** Cancel rejected: unknown event. */
                RejectedUndefinedEvent = 0xFD,
                /** The Load Control Event command was rejected. */
                Rejected = 0xFE,
            }

            /** ZCL 10.3.3.3.1.1.1, Table 10-55: the signature of a Report Event Status. */
            public enum SignatureType : byte {
                /** No signature (the signature field is then all 0xFF). */
                None = 0x00,
                /** ECDSA with the Matyas-Meyer-Oseas hash. */
                Ecdsa = 0x01,
            }

            #region ZCL 10.3.2.3: commands the server (the ESI) sends.

            /** ZCL 10.3.2.3.1: schedules a load control event. Optional fields hold their ignore value when not used. */
            public class LoadControlEvent {
                public const byte COMMAND_ID = 0x00;
                /** The event, unique per issuer; a later event with a larger id supersedes an overlapping one. */
                uint issuer_event_id;
                /** The device classes addressed. */
                DeviceClass device_class;
                /** The utility enrollment group addressed (see UtilityEnrollmentGroup); 0 addresses all groups. */
                byte utility_enrollment_group;
                /** When the event starts; 0 means now. */
                UtcTime start_time;
                /** Length of the event in minutes, at most 1440 (one day). */
                [MinMax(0, 1440)] ushort duration_in_minutes;
                /** The criticality of the event. */
                CriticalityLevel criticality_level;
                /** Degrees C (0.1 steps, 0..25.4) to add to the cooling set point (ignore value 0xFF). */
                byte? cooling_temperature_offset;
                /** Degrees C (0.1 steps, 0..25.4) to subtract from the heating set point (ignore value 0xFF). */
                byte? heating_temperature_offset;
                /** Cooling set point in 0.01 degrees C, -273.15..327.67 (ignore value 0x8000). */
                short? cooling_temperature_set_point;
                /** Heating set point in 0.01 degrees C, -273.15..327.67 (ignore value 0x8000). */
                short? heating_temperature_set_point;
                /** Percentage, -100..100, to change the average load by (ignore value 0x80). */
                [MinMax(-100, 100)] sbyte? average_load_adjustment_percentage;
                /** Maximum on state duty cycle, 0..100 percent (ignore value 0xFF). */
                [MinMax(0, 100)] byte? duty_cycle;
                /** Randomization bits. */
                EventControl event_control;
            }

            /** ZCL 10.3.2.3.2: cancels a scheduled or running event. */
            public class CancelLoadControlEvent {
                public const byte COMMAND_ID = 0x01;
                /** The event to cancel. */
                uint issuer_event_id;
                /** The device classes the cancellation applies to. */
                DeviceClass device_class;
                /** The utility enrollment group the cancellation applies to. */
                byte utility_enrollment_group;
                /** Bit 0: 1 = end the running event with the randomization of the original event, 0 = end it exactly at the effective time. */
                byte cancel_control;
                /** When the cancellation takes effect. Deprecated: a cancellation now acts at once, and senders always put 0 (now) here. */
                UtcTime effective_time;
            }

            /** ZCL 10.3.2.3.3: cancels every event. */
            public class CancelAllLoadControlEvents {
                public const byte COMMAND_ID = 0x02;
                /** Bit 0: 1 = end running events with their randomization, 0 = end them now. */
                byte cancel_control;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `DemandResponseLoadControlServer` and sends the
        commands the server receives. The enums and constants of `DemandResponseLoadControlServer` are also in its code (`_<@DemandResponseLoadControlServer>`).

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
        struct DemandResponseLoadControlClient : Host, _<@DemandResponseLoadControlServer> {

            /** ZCL 10.3.3.2: the attributes of the client. The server has none. */
            public enum ClientAttribute : ushort {
                /** ZCL 10.3.3.2, Client Cluster: uint8 0x00 to 0xFF RW 0x00 M. */
                UtilityEnrollmentGroup = 0x0000,
                /** ZCL 10.3.3.2, Client Cluster: uint8 0x00 to 0x3C RW 0x1E M. */
                StartRandomizationMinutes = 0x0001,
                /** ZCL 10.3.3.2, Client Cluster: uint8 0x00 to 0x3C RW 0x00 M. */
                DurationRandomizationMinutes = 0x0002,
                /** ZCL 10.3.3.2, Client Cluster: uint16 0x0000 to 0xFFFF RW - M. */
                DeviceClassValue = 0x0003,
            }

            #region ZCL 10.3.3.3: commands the client (the device) sends.

            /** ZCL 10.3.3.3.1: reports the state of an event on the device and what the device applied. */
            public class ReportEventStatus {
                public const byte COMMAND_ID = 0x00;
                /** The event reported on. */
                uint issuer_event_id;
                /** What happened. */
                DemandResponseLoadControlServer.EventStatus event_status;
                /** When it happened. */
                UtcTime event_status_time;
                /** The criticality level the device applied. */
                DemandResponseLoadControlServer.CriticalityLevel criticality_level_applied;
                /** The cooling set point applied, 0.01 degrees C (ignore value 0x8000). */
                ushort? cooling_temperature_set_point_applied;
                /** The heating set point applied, 0.01 degrees C (ignore value 0x8000). */
                ushort? heating_temperature_set_point_applied;
                /** The load adjustment applied, percent (ignore value 0x80). */
                sbyte? average_load_adjustment_percentage_applied;
                /** The duty cycle applied, percent (ignore value 0xFF). */
                byte? duty_cycle_applied;
                /** The event control bits applied. */
                DemandResponseLoadControlServer.EventControl event_control;
                /** Whether the report is signed. */
                DemandResponseLoadControlServer.SignatureType signature_type;
                /** ECDSA signature (r, s) over the fields before it, 42 octets; all 0xFF when not signed. */
                [D(42)] Binary[] signature;
            }

            /** ZCL 10.3.3.3.2: asks the server to resend the events that are active or scheduled. */
            public class GetScheduledEvents {
                public const byte COMMAND_ID = 0x01;
                /** Events ending at or after this time; 0 means now. */
                UtcTime start_time;
                /** The most events to send; 0 means all. */
                byte number_of_events;
                /** Only events with an issuer event id at least this (added by a later revision; may be absent). */
                uint? issuer_event_id;
            }
            #endregion
        }

        /**
        The client and the server side of the DemandResponseLoadControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface DemandResponseLoadControlLink : Connects<DemandResponseLoadControlClient, DemandResponseLoadControlServer> {
            /** ZCL 10.3: the Demand Response and Load Control cluster; left is the client (the device), right the server (the ESI). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(DemandResponseLoadControlClient.ReportEventStatus, DemandResponseLoadControlClient.GetScheduledEvents)>/*ā*/]
            [____________r<(DemandResponseLoadControlServer.LoadControlEvent, DemandResponseLoadControlServer.CancelLoadControlEvent, DemandResponseLoadControlServer.CancelAllLoadControlEvents)>/*ÿ*/]
            struct DemandResponseLoadControlCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class DemandResponseLoadControlApsDelivery : Modify<ApsDelivery>, _<(DemandResponseLoadControlClient.ReportEventStatus, DemandResponseLoadControlClient.GetScheduledEvents, DemandResponseLoadControlServer.LoadControlEvent, DemandResponseLoadControlServer.CancelLoadControlEvent, DemandResponseLoadControlServer.CancelAllLoadControlEvents)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class DemandResponseLoadControlZclHeader : Modify<ZclHeader>, _<(DemandResponseLoadControlClient.ReportEventStatus, DemandResponseLoadControlClient.GetScheduledEvents, DemandResponseLoadControlServer.LoadControlEvent, DemandResponseLoadControlServer.CancelLoadControlEvent, DemandResponseLoadControlServer.CancelAllLoadControlEvents)> { }
    }
}
