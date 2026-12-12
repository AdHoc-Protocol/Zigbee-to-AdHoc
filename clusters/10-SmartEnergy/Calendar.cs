// Zigbee Cluster Library revision 8, ZCL 10.9 Calendar: the Calendar cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='CalendarClient.GetCalendar'/>ĉ                35
        <see cref='CalendarClient.GetCalendarCancellation'/>Ď    40
        <see cref='CalendarClient.GetDayProfiles'/>Ċ             36
        <see cref='CalendarClient.GetSeasons'/>Č                 38
        <see cref='CalendarClient.GetSpecialDays'/>č             39
        <see cref='CalendarClient.GetWeekProfiles'/>ċ            37
        <see cref='CalendarServer.Attribute'/>Đ
        <see cref='CalendarServer.CalendarTimeReference'/>Ē
        <see cref='CalendarServer.CalendarType'/>đ
        <see cref='CalendarServer.CancelCalendar'/>Ĉ             34
        <see cref='CalendarServer.Cluster'/>ď
        <see cref='CalendarServer.PublishCalendar'/>ă            29
        <see cref='CalendarServer.PublishDayProfile'/>Ą          30
        <see cref='CalendarServer.PublishSeasons'/>Ć             32
        <see cref='CalendarServer.PublishSpecialDays'/>ć         33
        <see cref='CalendarServer.PublishWeekProfile'/>ą         31
        <see cref='CalendarServer.ScheduleEntry'/>Ā
        <see cref='CalendarServer.SeasonEntry'/>ā
        <see cref='CalendarServer.SpecialDayEntry'/>Ă
        <see cref='CalendarServer.ZclDate'/>ÿ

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
        <see cref='ZclCalendar'/>ƗłǳǜĎ ǃĮ

        hosts
        <see cref='CalendarServer'/>ÿ
        <see cref='CalendarClient'/>Ā

        connections
        <see cref='CalendarLink'/>ÿ

        states
        <see cref='CalendarLink.CalendarCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.9 Calendar. The two sides of the cluster are hosts: `CalendarServer` holds the attributes and answers,
    `CalendarClient` uses them; they talk over `CalendarLink`. A device takes this project and runs the side it has.
    */
    public interface ZclCalendar : ZigbeeCore {
        /**
        ZCL 10.9: the Calendar cluster. The ESI or meter (server) publishes time-of-use calendars: day profiles
        (what changes at which time of day), week profiles (a day profile per weekday), seasons (a week profile
        from a date) and special days. The same structure drives prices, friendly credit and auxiliary load
        switches. The client has no attributes.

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
        struct CalendarServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0707;
            }

            /** ZCL 10.9.2.2: the attributes of the Calendar server. */
            public enum Attribute : ushort {
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 1" O. */
                AuxSwitch1Label = 0x0000,
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 2" O. */
                AuxSwitch2Label = 0x0001,
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 3" O. */
                AuxSwitch3Label = 0x0002,
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 4" O. */
                AuxSwitch4Label = 0x0003,
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 5" O. */
                AuxSwitch5Label = 0x0004,
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 6" O. */
                AuxSwitch6Label = 0x0005,
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 7" O. */
                AuxSwitch7Label = 0x0006,
                /** ZCL 10.9.2.2.1, Auxiliary Switch Label: octstr 1 to 23 Octets RW "Auxiliary 8" O. */
                AuxSwitch8Label = 0x0007,
            }

            /** ZCL 10.9.2.3.1, Table 10-175: what a calendar drives. */
            public enum CalendarType : byte {
                /** Delivered (import) tariff. */
                Delivered = 0x00,
                /** Received (export) tariff. */
                Received = 0x01,
                /** Delivered and received tariff. */
                DeliveredAndReceived = 0x02,
                /** Friendly credit periods. */
                FriendlyCredit = 0x03,
                /** Auxiliary load switches. */
                AuxiliaryLoadSwitch = 0x04,
                /** Not specified: in a Get command, any type. */
                NotSpecified = 0xFF,
            }

            /** ZCL 10.9.2.3.1, Table 10-176: the clock the start times of a calendar refer to. */
            public enum CalendarTimeReference : byte {
                /** UTC. */
                Utc = 0x00,
                /** Standard time: UTC adjusted to the time zone. */
                StandardTime = 0x01,
                /** Local time: standard time adjusted for daylight saving. */
                LocalTime = 0x02,
            }

            /** ZCL 2.6.2 (Date) as used by 10.9.2.3.4 and 10.9.2.3.5: a calendar date; 0xFF in a member means any (a wildcard). */
            public class ZclDate {
                /** Years since 1900. */
                byte year;
                /** Month, 1..12. */
                byte month;
                /** Day of the month, 1..31. */
                byte day_of_month;
                /** Day of the week, 1 (Monday)..7 (Sunday). */
                byte day_of_week;
            }

            /**
            ZCL 10.9.2.3.2, Figures 10-159..10-161: one entry of a day profile. What `entry_value` holds depends on the
            calendar type: a price tier (Price Tier enumeration of Publish Price) for tariff calendars, a boolean
            (friendly credit enabled) for friendly credit calendars, a bitmap of auxiliary switch states (bit n =
            switch n+1 on) for auxiliary load switch calendars.
            */
            public class ScheduleEntry {
                /** Minutes from midnight when the entry takes effect. */
                ushort start_time;
                /** The price tier, friendly credit enable or auxiliary load switch state. */
                byte entry_value;
            }

            /** ZCL 10.9.2.3.4, Figure 10-164: a season. */
            public class SeasonEntry {
                /** The first day of the season. */
                ZclDate season_start_date;
                /** The week profile used in the season. */
                byte week_id_ref;
            }

            /** ZCL 10.9.2.3.5, Figure 10-166: a special day. */
            public class SpecialDayEntry {
                /** The date (wildcards allowed). */
                ZclDate special_day_date;
                /** The day profile used on that day. */
                byte day_id_ref;
            }

            #region ZCL 10.9.2.3: commands the Calendar server sends.

            /** ZCL 10.9.2.3.1: the header of a calendar. */
            public class PublishCalendar {
                public const byte COMMAND_ID = 0x00;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** When the calendar takes effect; 0 means now. */
                UtcTime start_time;
                /** What it drives. */
                CalendarType calendar_type;
                /** The clock its start times refer to. */
                CalendarTimeReference calendar_time_reference;
                /** The name, UTF-8, up to 12 characters. */
                [D(+12)] string calendar_name;
                /** Number of season entries; 0 means seasons are not used. */
                byte number_of_seasons;
                /** Number of week profiles. */
                byte number_of_week_profiles;
                /** Number of day profiles. */
                byte number_of_day_profiles;
            }

            /** ZCL 10.9.2.3.2: one day profile, possibly over several commands. */
            public class PublishDayProfile {
                public const byte COMMAND_ID = 0x01;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** The day profile. */
                byte day_id;
                /** Number of entries of the whole profile. */
                byte total_number_of_schedule_entries;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the profile. */
                byte total_number_of_commands;
                /** What the calendar drives (and so what the entries hold). */
                CalendarType calendar_type;
                /** The entries carried by this command. */
                [D(255)] ScheduleEntry[,,] day_schedule_entries;
            }

            /** ZCL 10.9.2.3.3: one week profile: a day profile for each weekday. */
            public class PublishWeekProfile {
                public const byte COMMAND_ID = 0x02;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** The week profile. */
                byte week_id;
                /** Day profile of Monday. */
                byte day_id_ref_monday;
                /** Day profile of Tuesday. */
                byte day_id_ref_tuesday;
                /** Day profile of Wednesday. */
                byte day_id_ref_wednesday;
                /** Day profile of Thursday. */
                byte day_id_ref_thursday;
                /** Day profile of Friday. */
                byte day_id_ref_friday;
                /** Day profile of Saturday. */
                byte day_id_ref_saturday;
                /** Day profile of Sunday. */
                byte day_id_ref_sunday;
            }

            /** ZCL 10.9.2.3.4: the seasons of a calendar, possibly over several commands. */
            public class PublishSeasons {
                public const byte COMMAND_ID = 0x03;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the seasons. */
                byte total_number_of_commands;
                /** The seasons. */
                [D(255)] SeasonEntry[,,] season_entries;
            }

            /** ZCL 10.9.2.3.5: special days, possibly over several commands. */
            public class PublishSpecialDays {
                public const byte COMMAND_ID = 0x04;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** When the special days take effect; 0 means now. */
                UtcTime start_time;
                /** What the calendar drives. */
                CalendarType calendar_type;
                /** Number of special days in all commands. */
                byte total_number_of_special_days;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the special days. */
                byte total_number_of_commands;
                /** The special days. */
                [D(255)] SpecialDayEntry[,,] special_day_entries;
            }

            /** ZCL 10.9.2.3.6: cancels a calendar and everything published for it. */
            public class CancelCalendar {
                public const byte COMMAND_ID = 0x05;
                /** The commodity provider. */
                uint provider_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** What it drives. */
                CalendarType calendar_type;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `CalendarServer` and sends the
        commands the server receives. The enums and constants of `CalendarServer` are also in its code (`_<@CalendarServer>`).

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
        struct CalendarClient : Host, _<@CalendarServer> {

            #region ZCL 10.9.2.4: commands the Calendar client sends.

            /** ZCL 10.9.2.4.1: asks for PublishCalendar commands. */
            public class GetCalendar {
                public const byte COMMAND_ID = 0x00;
                /** The first returned calendar is the one active at or after this time. */
                UtcTime earliest_start_time;
                /** Only calendars with an issuer event id at least this; 0xFFFFFFFF means any. */
                uint min_issuer_event_id;
                /** The most calendars; 0 means all. */
                byte number_of_calendars;
                /** The type wanted; 0xFF means any. */
                CalendarServer.CalendarType calendar_type;
                /** The provider wanted. */
                uint provider_id;
            }

            /** ZCL 10.9.2.4.2: asks for PublishDayProfile commands. */
            public class GetDayProfiles {
                public const byte COMMAND_ID = 0x01;
                /** The commodity provider. */
                uint provider_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** The first day profile. */
                byte start_day_id;
                /** The most day profiles; 0 means every profile from the first. */
                byte number_of_days;
            }

            /** ZCL 10.9.2.4.3: asks for PublishWeekProfile commands. */
            public class GetWeekProfiles {
                public const byte COMMAND_ID = 0x02;
                /** The commodity provider. */
                uint provider_id;
                /** The calendar. */
                uint issuer_calendar_id;
                /** The first week profile. */
                byte start_week_id;
                /** The most week profiles; 0 means every profile from the first. */
                byte number_of_weeks;
            }

            /** ZCL 10.9.2.4.4: asks for the PublishSeasons commands of a calendar. */
            public class GetSeasons {
                public const byte COMMAND_ID = 0x03;
                /** The commodity provider. */
                uint provider_id;
                /** The calendar. */
                uint issuer_calendar_id;
            }

            /** ZCL 10.9.2.4.5: asks for PublishSpecialDays commands. */
            public class GetSpecialDays {
                public const byte COMMAND_ID = 0x04;
                /** Special days at or after this time. */
                UtcTime start_time;
                /** The most commands; 0 means all. */
                byte number_of_events;
                /** The type wanted; 0xFF means any. */
                CalendarServer.CalendarType calendar_type;
                /** The provider wanted. */
                uint provider_id;
                /** The calendar wanted. */
                uint issuer_calendar_id;
            }

            /** ZCL 10.9.2.4.6: asks for the last CancelCalendar the server holds. No payload. */
            public class GetCalendarCancellation {
                public const byte COMMAND_ID = 0x05;
            }
            #endregion
        }

        /**
        The client and the server side of the Calendar cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface CalendarLink : Connects<CalendarClient, CalendarServer> {
            /** ZCL 10.9: the Calendar cluster; left is the client, right the server. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(CalendarClient.GetCalendar, CalendarClient.GetDayProfiles, CalendarClient.GetWeekProfiles, CalendarClient.GetSeasons, CalendarClient.GetSpecialDays, CalendarClient.GetCalendarCancellation)>/*ā*/]
            [____________r<(CalendarServer.PublishCalendar, CalendarServer.PublishDayProfile, CalendarServer.PublishWeekProfile, CalendarServer.PublishSeasons, CalendarServer.PublishSpecialDays, CalendarServer.CancelCalendar)>/*ÿ*/]
            struct CalendarCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class CalendarApsDelivery : Modify<ApsDelivery>, _<(CalendarClient.GetCalendar, CalendarClient.GetDayProfiles, CalendarClient.GetWeekProfiles, CalendarClient.GetSeasons, CalendarClient.GetSpecialDays, CalendarClient.GetCalendarCancellation, CalendarServer.PublishCalendar, CalendarServer.PublishDayProfile, CalendarServer.PublishWeekProfile, CalendarServer.PublishSeasons, CalendarServer.PublishSpecialDays, CalendarServer.CancelCalendar)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class CalendarZclHeader : Modify<ZclHeader>, _<(CalendarClient.GetCalendar, CalendarClient.GetDayProfiles, CalendarClient.GetWeekProfiles, CalendarClient.GetSeasons, CalendarClient.GetSpecialDays, CalendarClient.GetCalendarCancellation, CalendarServer.PublishCalendar, CalendarServer.PublishDayProfile, CalendarServer.PublishWeekProfile, CalendarServer.PublishSeasons, CalendarServer.PublishSpecialDays, CalendarServer.CancelCalendar)> { }
    }
}
