// Zigbee Cluster Library revision 8, DoorLock: the DoorLock cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='DoorLockClient.ClearAllPinCodes'/>ģ                65
        <see cref='DoorLockClient.ClearAllRfidCodes'/>Ĵ               82
        <see cref='DoorLockClient.ClearHolidaySchedule'/>Į            76
        <see cref='DoorLockClient.ClearPinCode'/>Ģ                    64
        <see cref='DoorLockClient.ClearRfidCode'/>ĳ                   81
        <see cref='DoorLockClient.ClearWeekDaySchedule'/>Ĩ            70
        <see cref='DoorLockClient.ClearYearDaySchedule'/>ī            73
        <see cref='DoorLockClient.GetHolidaySchedule'/>ĭ              75
        <see cref='DoorLockClient.GetLogRecord'/>ğ                    61
        <see cref='DoorLockClient.GetPinCode'/>ġ                      63
        <see cref='DoorLockClient.GetRfidCode'/>Ĳ                     80
        <see cref='DoorLockClient.GetUserStatus'/>ĥ                   67
        <see cref='DoorLockClient.GetUserType'/>İ                     78
        <see cref='DoorLockClient.GetWeekDaySchedule'/>ħ              69
        <see cref='DoorLockClient.GetYearDaySchedule'/>Ī              72
        <see cref='DoorLockClient.LockDoor'/>ě                        57
        <see cref='DoorLockClient.SetHolidaySchedule'/>Ĭ              74
        <see cref='DoorLockClient.SetPinCode'/>Ġ                      62
        <see cref='DoorLockClient.SetRfidCode'/>ı                     79
        <see cref='DoorLockClient.SetUserStatus'/>Ĥ                   66
        <see cref='DoorLockClient.SetUserType'/>į                     77
        <see cref='DoorLockClient.SetWeekDaySchedule'/>Ħ              68
        <see cref='DoorLockClient.SetYearDaySchedule'/>ĩ              71
        <see cref='DoorLockClient.Toggle'/>ĝ                          59
        <see cref='DoorLockClient.UnlockDoor'/>Ĝ                      58
        <see cref='DoorLockClient.UnlockWithTimeout'/>Ğ               60
        <see cref='DoorLockServer.Alarms'/>ŀ
        <see cref='DoorLockServer.Attribute'/>Ķ
        <see cref='DoorLockServer.ClearAllPinCodesResponse'/>ć        37
        <see cref='DoorLockServer.ClearAllRfidCodesResponse'/>Ę       54
        <see cref='DoorLockServer.ClearHolidayScheduleResponse'/>Ē    48
        <see cref='DoorLockServer.ClearPinCodeResponse'/>Ć            36
        <see cref='DoorLockServer.ClearRfidCodeResponse'/>ė           53
        <see cref='DoorLockServer.ClearWeekDayScheduleResponse'/>Č    42
        <see cref='DoorLockServer.ClearYearDayScheduleResponse'/>ď    45
        <see cref='DoorLockServer.Cluster'/>ĵ
        <see cref='DoorLockServer.DaysMask'/>Ń
        <see cref='DoorLockServer.DefaultConfiguration'/>ľ
        <see cref='DoorLockServer.DoorState'/>Ĺ
        <see cref='DoorLockServer.EventSource'/>Ņ
        <see cref='DoorLockServer.EventType'/>ń
        <see cref='DoorLockServer.GetHolidayScheduleResponse'/>đ      47
        <see cref='DoorLockServer.GetLogRecordResponse'/>ă            33
        <see cref='DoorLockServer.GetPinCodeResponse'/>ą              35
        <see cref='DoorLockServer.GetRfidCodeResponse'/>Ė             52
        <see cref='DoorLockServer.GetUserStatusResponse'/>ĉ           39
        <see cref='DoorLockServer.GetUserTypeResponse'/>Ĕ             50
        <see cref='DoorLockServer.GetWeekDayScheduleResponse'/>ċ      41
        <see cref='DoorLockServer.GetYearDayScheduleResponse'/>Ď      44
        <see cref='DoorLockServer.KeypadOperationEvents'/>ň
        <see cref='DoorLockServer.KeypadProgrammingEvents'/>Ō
        <see cref='DoorLockServer.LedSettings'/>ļ
        <see cref='DoorLockServer.LockDoorResponse'/>ÿ                29
        <see cref='DoorLockServer.LockState'/>ķ
        <see cref='DoorLockServer.LockType'/>ĸ
        <see cref='DoorLockServer.ManualOperationEvents'/>Ŋ
        <see cref='DoorLockServer.OperatingMode'/>ĺ
        <see cref='DoorLockServer.OperationEventCode'/>ņ
        <see cref='DoorLockServer.OperationEventNotification'/>ę      55
        <see cref='DoorLockServer.PassFail'/>Ő
        <see cref='DoorLockServer.ProgrammingEventCode'/>Ň
        <see cref='DoorLockServer.ProgrammingEventNotification'/>Ě    56
        <see cref='DoorLockServer.RfidOperationEvents'/>ŋ
        <see cref='DoorLockServer.RfidProgrammingEvents'/>Ŏ
        <see cref='DoorLockServer.RfOperationEvents'/>ŉ
        <see cref='DoorLockServer.RfProgrammingEvents'/>ō
        <see cref='DoorLockServer.SecurityLevel'/>Ŀ
        <see cref='DoorLockServer.SetCodeStatus'/>ŏ
        <see cref='DoorLockServer.SetHolidayScheduleResponse'/>Đ      46
        <see cref='DoorLockServer.SetPinCodeResponse'/>Ą              34
        <see cref='DoorLockServer.SetRfidCodeResponse'/>ĕ             51
        <see cref='DoorLockServer.SetUserStatusResponse'/>Ĉ           38
        <see cref='DoorLockServer.SetUserTypeResponse'/>ē             49
        <see cref='DoorLockServer.SetWeekDayScheduleResponse'/>Ċ      40
        <see cref='DoorLockServer.SetYearDayScheduleResponse'/>č      43
        <see cref='DoorLockServer.SoundVolume'/>Ľ
        <see cref='DoorLockServer.SupportedOperatingModes'/>Ļ
        <see cref='DoorLockServer.ToggleResponse'/>ā                  31
        <see cref='DoorLockServer.UnlockDoorResponse'/>Ā              30
        <see cref='DoorLockServer.UnlockWithTimeoutResponse'/>Ă       32
        <see cref='DoorLockServer.UserStatus'/>Ł
        <see cref='DoorLockServer.UserType'/>ł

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
        <see cref='ZclDoorLock'/>ƳłǳǜĎ ǻĮ

        hosts
        <see cref='DoorLockServer'/>ÿ
        <see cref='DoorLockClient'/>Ā

        connections
        <see cref='DoorLockLink'/>ÿ

        states
        <see cref='DoorLockLink.DoorLockCluster'/>ÿ
    */
    /**
    ZCL DoorLock. The two sides of the cluster are hosts: `DoorLockServer` holds the attributes and answers,
    `DoorLockClient` uses them; they talk over `DoorLockLink`. A device takes this project and runs the side it has.
    */
    public interface ZclDoorLock : ZigbeeCore {
        /**
        ZCL 7.3: a door lock with users, PIN and RFID codes, schedules and a log. The lock (server) answers each
        command with its own response command, and on its own sends operation and programming event
        notifications to bound devices, filtered by the event mask attributes. Alarms go through the Alarms
        cluster.
        ZCL 7.3.2.3: LocalTime is seconds since 2000-01-01 in the local time zone with daylight saving.
        ZCL 7.3.2.4: PIN and RFID codes are octet strings of ASCII characters ("1234" is 0x31 0x32 0x33 0x34);
        when SendPINOverTheAir is false the lock replaces every code octet with 0xFF.
        ZCL 7.3.2.5/7.3.2.6: a user with a schedule is created by Set PIN Code, then Set Week Day or Year Day
        Schedule, then Set User Type; clearing all schedules of a user ends with Set User Type to unrestricted.
        ZCL 7.3.2.2 (provisional): a lock may require APS encryption with a link key from a random install code
        (see SecurityLevel). ZCL 7.3.2.17: a scene may store LockState; recalling it locks or unlocks after the
        transition time.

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
        struct DoorLockServer : Host {

            /** ZCL 7.3.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0101;
            }

            /** ZCL 7.3.2.9..7.3.2.14, Tables 7-8, 7-13, 7-14, 7-20 and 7-21. "Report" means the attribute is reportable. */
            public enum Attribute : ushort {
                /** enum8 (LockState), read/report, mandatory. Whether the lock is locked. */
                LockState = 0x0000,
                /** enum8 (LockType), read-only, mandatory. The kind of lock. */
                LockType = 0x0001,
                /** bool, read-only, mandatory. Whether the lock can carry out remote Lock, Unlock and Unlock with Timeout now. */
                ActuatorEnabled = 0x0002,
                /** enum8 (DoorState), read/report, optional. State of the door. */
                DoorState = 0x0003,
                /** uint32, read/write, optional. Door openings since the counter was last zeroed. */
                DoorOpenEvents = 0x0004,
                /** uint32, read/write, optional. Door closings since the counter was last zeroed. */
                DoorClosedEvents = 0x0005,
                /** uint16, read/write, optional. Minutes the door has been open since it last opened. */
                OpenPeriod = 0x0006,
                /** uint16, read-only, default 0, optional. Log records available. */
                NumberOfLogRecordsSupported = 0x0010,
                /** uint16, read-only, default 0, optional. Total users: the larger of the PIN and RFID user counts. */
                NumberOfTotalUsersSupported = 0x0011,
                /** uint16, read-only, default 0, optional. PIN users supported. */
                NumberOfPinUsersSupported = 0x0012,
                /** uint16, read-only, default 0, optional. RFID users supported. */
                NumberOfRfidUsersSupported = 0x0013,
                /** uint8, read-only, default 0, optional. Week day schedules per user. */
                NumberOfWeekDaySchedulesSupportedPerUser = 0x0014,
                /** uint8, read-only, default 0, optional. Year day schedules per user. */
                NumberOfYearDaySchedulesSupportedPerUser = 0x0015,
                /** uint8, read-only, default 0, optional. Holiday schedules for the whole lock. */
                NumberOfHolidaySchedulesSupported = 0x0016,
                /** uint8, read-only, default 8, optional. Longest PIN, octets. */
                MaxPinCodeLength = 0x0017,
                /** uint8, read-only, default 4, optional. Shortest PIN, octets. */
                MinPinCodeLength = 0x0018,
                /** uint8, read-only, default 0x14, optional. Longest RFID code, octets (20 suits a 10-octet ISO 14443A UID). */
                MaxRfidCodeLength = 0x0019,
                /** uint8, read-only, default 8, optional. Shortest RFID code, octets (8 suits a 4-octet UID). */
                MinRfidCodeLength = 0x001A,
                /** bool, read (write)/report, default 0, optional. Whether events are logged on the lock. */
                EnableLogging = 0x0020,
                /** string, read (write)/report, optional. Language of the user interface: a two-letter ISO 639-1 code ("en"). */
                Language = 0x0021,
                /** uint8 (LedSettings), read (write)/report, default 0, optional. How the LED signals events. */
                LedSettings = 0x0022,
                /** uint32, read (write)/report, default 0, optional. Seconds after any unlock before the lock locks again; 0: never. */
                AutoRelockTime = 0x0023,
                /** uint8 (SoundVolume), read (write)/report, default 0, optional. Sound volume. */
                SoundVolume = 0x0024,
                /** enum8 (OperatingMode), read (write)/report, default 0, optional. Which interfaces work now. */
                OperatingMode = 0x0025,
                /** map16 (SupportedOperatingModes), read-only, default 0x0001, optional. The operating modes this lock has. */
                SupportedOperatingModes = 0x0026,
                /** map16 (DefaultConfiguration), read/report, default 0, optional. The factory (e.g. DIP switch) defaults of some settings, to see what was changed. */
                DefaultConfigurationRegister = 0x0027,
                /** bool, read (write)/report, default 1, optional. Whether users and schedules can be programmed at the lock. */
                EnableLocalProgramming = 0x0028,
                /** bool, read/write/report, default 0, optional. Whether one touch locks the lock. */
                EnableOneTouchLocking = 0x0029,
                /** bool, read/write/report, default 0, optional. Whether the inside LED shows the lock state. */
                EnableInsideStatusLed = 0x002A,
                /** bool, read/write/report, default 0, optional. Whether the inside privacy mode button works. */
                EnablePrivacyModeButton = 0x002B,
                /** uint8, read (write)/report, default 0, optional. Wrong codes or RFID tries allowed before the lock refuses users for UserCodeTemporaryDisableTime. */
                WrongCodeEntryLimit = 0x0030,
                /** uint8, read (write)/report, default 0, optional, 1..255. Seconds the lock refuses users after too many wrong codes. */
                UserCodeTemporaryDisableTime = 0x0031,
                /** bool, read (write)/report, default 0, optional. Whether the lock may send codes in its messages; when false they go masked. */
                SendPinOverTheAir = 0x0032,
                /** bool, read (write)/report, default 0, optional. Whether Lock, Unlock and Toggle must carry a code. */
                RequirePinForRfOperation = 0x0033,
                /** enum8 (SecurityLevel), read/report, default 0, optional. The security the lock requires; changed locally only, and only effective when joining a network. */
                SecurityLevel = 0x0034,
                /** map16 (Alarms), read/write/report, default 0, optional. Which alarm groups are on. */
                AlarmMask = 0x0040,
                /** map16 (KeypadOperationEvents), read/write/report, default 0, optional. Which keypad operation events are sent (logging is not affected). */
                KeypadOperationEventMask = 0x0041,
                /** map16 (RfOperationEvents), read/write/report, default 0, optional. Which RF operation events are sent. */
                RfOperationEventMask = 0x0042,
                /** map16 (ManualOperationEvents), read/write/report, default 0, optional. Which manual operation events are sent. */
                ManualOperationEventMask = 0x0043,
                /** map16 (RfidOperationEvents), read/write/report, default 0, optional. Which RFID operation events are sent. */
                RfidOperationEventMask = 0x0044,
                /** map16 (KeypadProgrammingEvents), read/write/report, default 0, optional. Which keypad programming events are sent. */
                KeypadProgrammingEventMask = 0x0045,
                /** map16 (RfProgrammingEvents), read/write/report, default 0, optional. Which RF programming events are sent. */
                RfProgrammingEventMask = 0x0046,
                /** map16 (RfidProgrammingEvents), read/write/report, default 0, optional. Which RFID programming events are sent. */
                RfidProgrammingEventMask = 0x0047,
            }

            /** ZCL 7.3.2.10.1, Table 7-9. */
            public enum LockState : byte {
                /** Not fully locked. */
                NotFullyLocked = 0x00,
                /** Locked. */
                Locked = 0x01,
                /** Unlocked. */
                Unlocked = 0x02,
                /** Undefined. */
                Undefined = 0xFF,
            }

            /** ZCL 7.3.2.10.2, Table 7-10. */
            public enum LockType : byte {
                /** Dead bolt. */
                DeadBolt = 0x00,
                /** Magnetic. */
                Magnetic = 0x01,
                /** Other. */
                Other = 0x02,
                /** Mortise. */
                Mortise = 0x03,
                /** Rim. */
                Rim = 0x04,
                /** Latch bolt. */
                LatchBolt = 0x05,
                /** Cylindrical lock. */
                CylindricalLock = 0x06,
                /** Tubular lock. */
                TubularLock = 0x07,
                /** Interconnected lock. */
                InterconnectedLock = 0x08,
                /** Dead latch. */
                DeadLatch = 0x09,
                /** Door furniture. */
                DoorFurniture = 0x0A,
            }

            /** ZCL 7.3.2.10.4, Table 7-12. */
            public enum DoorState : byte {
                /** Open. */
                Open = 0x00,
                /** Closed. */
                Closed = 0x01,
                /** Error: jammed. */
                ErrorJammed = 0x02,
                /** Error: forced open. */
                ErrorForcedOpen = 0x03,
                /** Error of another kind. */
                ErrorUnspecified = 0x04,
                /** Undefined. */
                Undefined = 0xFF,
            }

            /**
            ZCL 7.3.2.12.3, Table 7-15. A mode that disables RF makes the lock answer Lock, Unlock, Toggle and
            Unlock with Timeout with FAILURE; it stays on the network and answers everything else.
            */
            public enum OperatingMode : byte {
                /** Keypad, RF and RFID all work. */
                Normal = 0x00,
                /** Only RF works; the keypad does not. */
                Vacation = 0x01,
                /** No outside interaction; only the inside (thumb turn or similar) ends it. */
                Privacy = 0x02,
                /** RF lock and unlock commands are refused; the rest works. */
                NoRfLockOrUnlock = 0x03,
                /** The lock opens and closes freely, with no user check. */
                Passage = 0x04,
            }

            /** ZCL 7.3.2.12.4, Table 7-16: bit n is set when operating mode n is supported. */
            [Flags]
            public enum SupportedOperatingModes : ushort {
                /** Normal. */
                Normal = 0x0001,
                /** Vacation. */
                Vacation = 0x0002,
                /** Privacy. */
                Privacy = 0x0004,
                /** No RF lock or unlock. */
                NoRfLockOrUnlock = 0x0008,
                /** Passage. */
                Passage = 0x0010,
            }

            /** ZCL 7.3.2.12.5, Table 7-17. */
            public enum LedSettings : byte {
                /** The LED never signals. */
                NeverUseLed = 0x00,
                /** The LED signals every event except access allowed. */
                UseLedExceptAccessAllowed = 0x01,
                /** The LED signals every event. */
                UseLedForAllEvents = 0x02,
            }

            /** ZCL 7.3.2.12.7, Table 7-18. */
            public enum SoundVolume : byte {
                /** Silent. */
                Silent = 0x00,
                /** Low. */
                Low = 0x01,
                /** High. */
                High = 0x02,
            }

            /** ZCL 7.3.2.12.8, Table 7-19: the DefaultConfigurationRegister bitmap; a set bit means the factory default is on (or not zero). */
            [Flags]
            public enum DefaultConfiguration : ushort {
                /** EnableLocalProgramming defaults to enabled. */
                LocalProgrammingEnabled = 0x0001,
                /** The keypad interface is enabled by default. */
                KeypadInterfaceEnabled = 0x0002,
                /** The RF interface is enabled by default. */
                RfInterfaceEnabled = 0x0004,
                /** SoundVolume defaults to a non-silent value. */
                SoundVolumeNotSilent = 0x0020,
                /** AutoRelockTime defaults to a non-zero value. */
                AutoRelockTimeSet = 0x0040,
                /** LedSettings defaults to a non-zero value. */
                LedSettingsSet = 0x0080,
            }

            /** ZCL 7.3.2.13.5. */
            public enum SecurityLevel : byte {
                /** Network security only (the default). */
                NetworkSecurity = 0,
                /** APS security as well. */
                ApsSecurity = 1,
            }

            /** ZCL 7.3.2.14.1, Table 7-22: alarm groups; bit n of AlarmMask enables alarm code n of the Alarms cluster for this cluster. */
            [Flags]
            public enum Alarms : ushort {
                /** Code 0: the deadbolt is jammed. */
                DeadboltJammed = 0x0001,
                /** Code 1: the lock was reset to factory defaults. */
                LockResetToFactoryDefaults = 0x0002,
                /** Code 3: the RF module was power cycled. */
                RfModulePowerCycled = 0x0008,
                /** Code 4: tamper, too many wrong codes. */
                TamperWrongCodeEntryLimit = 0x0010,
                /** Code 5: tamper, the front escutcheon was removed. */
                TamperFrontEscutcheonRemoved = 0x0020,
                /** Code 6: the door was forced open while locked. */
                ForcedDoorOpenUnderDoorLockedCondition = 0x0040,
            }

            /** ZCL 7.3.2.15.6, Table 7-24. */
            public enum UserStatus : byte {
                /** The user ID is free. */
                Available = 0,
                /** In use and enabled. */
                OccupiedEnabled = 1,
                /** In use and disabled. */
                OccupiedDisabled = 3,
                /** Not supported. */
                NotSupported = 0xFF,
            }

            /** ZCL 7.3.2.15.6, Table 7-25. */
            public enum UserType : byte {
                /** Access at any time with the right code (the default). */
                Unrestricted = 0,
                /** Access within a time period (a guest). */
                YearDayScheduleUser = 1,
                /** Access within a weekly repeating period (a cleaner). */
                WeekDayScheduleUser = 2,
                /** Can operate the lock and manage users and schedules; the only user that can disable an interface. */
                MasterUser = 3,
                /** Recognised but cannot open the lock; only causes event notifications. */
                NonAccessUser = 4,
                /** Not supported. */
                NotSupported = 0xFF,
            }

            /** ZCL 7.3.2.15.13, Figure 7-14 and 7.3.2.16.13.4, Figure 7-39: the days of a week day schedule; bit 7 is used only in responses. */
            [Flags]
            public enum DaysMask : byte {
                /** Sunday. */
                Sunday = 0x01,
                /** Monday. */
                Monday = 0x02,
                /** Tuesday. */
                Tuesday = 0x04,
                /** Wednesday. */
                Wednesday = 0x08,
                /** Thursday. */
                Thursday = 0x10,
                /** Friday. */
                Friday = 0x20,
                /** Saturday. */
                Saturday = 0x40,
                /** In Get Week Day Schedule Response: the schedule is enabled. */
                Enabled = 0x80,
            }

            /** ZCL 7.3.2.16.5: the kind of a log entry. */
            public enum EventType : byte {
                /** An operation event. */
                Operation = 0x00,
                /** A programming event. */
                Programming = 0x01,
                /** An alarm. */
                Alarm = 0x02,
            }

            /** ZCL 7.3.2.16.27.1 and 7.3.2.16.28.1, Tables 7-28 and 7-34: where an event came from (programming events have no Manual source). */
            public enum EventSource : byte {
                /** The keypad. */
                Keypad = 0x00,
                /** RF (a command over the network). */
                Rf = 0x01,
                /** By hand. */
                Manual = 0x02,
                /** An RFID card. */
                Rfid = 0x03,
                /** Not known. */
                Indeterminate = 0xFF,
            }

            /** ZCL 7.3.2.16.27.2, Table 7-29: operation event codes (not every code applies to every source). */
            public enum OperationEventCode : byte {
                /** Unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x00,
                /** Locked. */
                Lock = 0x01,
                /** Unlocked. */
                Unlock = 0x02,
                /** Lock refused: wrong PIN or ID. */
                LockFailureInvalidPinOrId = 0x03,
                /** Lock refused: outside the user's schedule. */
                LockFailureInvalidSchedule = 0x04,
                /** Unlock refused: wrong PIN or ID. */
                UnlockFailureInvalidPinOrId = 0x05,
                /** Unlock refused: outside the user's schedule. */
                UnlockFailureInvalidSchedule = 0x06,
                /** One touch lock. */
                OneTouchLock = 0x07,
                /** Locked with a key. */
                KeyLock = 0x08,
                /** Unlocked with a key. */
                KeyUnlock = 0x09,
                /** Locked automatically. */
                AutoLock = 0x0A,
                /** Locked by a schedule. */
                ScheduleLock = 0x0B,
                /** Unlocked by a schedule. */
                ScheduleUnlock = 0x0C,
                /** Locked by hand (key or thumb turn). */
                ManualLock = 0x0D,
                /** Unlocked by hand (key or thumb turn). */
                ManualUnlock = 0x0E,
                /** A non-access user operated the lock. */
                NonAccessUserOperationalEvent = 0x0F,
            }

            /** ZCL 7.3.2.16.28.2, Table 7-35: programming event codes. */
            public enum ProgrammingEventCode : byte {
                /** Unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x00,
                /** The master code changed. */
                MasterCodeChanged = 0x01,
                /** A PIN was added. */
                PinCodeAdded = 0x02,
                /** A PIN was deleted. */
                PinCodeDeleted = 0x03,
                /** A PIN was changed. */
                PinCodeChanged = 0x04,
                /** An RFID code was added. */
                RfidCodeAdded = 0x05,
                /** An RFID code was deleted. */
                RfidCodeDeleted = 0x06,
            }

            /** ZCL 7.3.2.16.27.7, Table 7-30: KeypadOperationEventMask (source keypad). */
            [Flags]
            public enum KeypadOperationEvents : ushort {
                /** Code 0x00: unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x0001,
                /** Code 0x01: lock. */
                Lock = 0x0002,
                /** Code 0x02: unlock. */
                Unlock = 0x0004,
                /** Code 0x03: lock refused, wrong PIN. */
                LockInvalidPin = 0x0008,
                /** Code 0x04: lock refused, schedule. */
                LockInvalidSchedule = 0x0010,
                /** Code 0x05: unlock refused, wrong code. */
                UnlockInvalidCode = 0x0020,
                /** Code 0x06: unlock refused, schedule. */
                UnlockInvalidSchedule = 0x0040,
                /** Code 0x0F: non-access user event. */
                NonAccessUserOperationEvent = 0x0080,
            }

            /** ZCL 7.3.2.16.27.8, Table 7-31: RfOperationEventMask (source RF). */
            [Flags]
            public enum RfOperationEvents : ushort {
                /** Code 0x00: unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x0001,
                /** Code 0x01: lock. */
                Lock = 0x0002,
                /** Code 0x02: unlock. */
                Unlock = 0x0004,
                /** Code 0x03: lock refused, wrong code. */
                LockInvalidCode = 0x0008,
                /** Code 0x04: lock refused, schedule. */
                LockInvalidSchedule = 0x0010,
                /** Code 0x05: unlock refused, wrong code. */
                UnlockInvalidCode = 0x0020,
                /** Code 0x06: unlock refused, schedule. */
                UnlockInvalidSchedule = 0x0040,
            }

            /** ZCL 7.3.2.16.27.9, Table 7-32: ManualOperationEventMask (source manual). */
            [Flags]
            public enum ManualOperationEvents : ushort {
                /** Code 0x00: unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x0001,
                /** Code 0x01: thumb turn lock. */
                ThumbturnLock = 0x0002,
                /** Code 0x02: thumb turn unlock. */
                ThumbturnUnlock = 0x0004,
                /** Code 0x07: one touch lock. */
                OneTouchLock = 0x0008,
                /** Code 0x08: key lock. */
                KeyLock = 0x0010,
                /** Code 0x09: key unlock. */
                KeyUnlock = 0x0020,
                /** Code 0x0A: auto lock. */
                AutoLock = 0x0040,
                /** Code 0x0B: schedule lock. */
                ScheduleLock = 0x0080,
                /** Code 0x0C: schedule unlock. */
                ScheduleUnlock = 0x0100,
                /** Code 0x0D: manual lock (key or thumb turn). */
                ManualLock = 0x0200,
                /** Code 0x0E: manual unlock (key or thumb turn). */
                ManualUnlock = 0x0400,
            }

            /** ZCL 7.3.2.16.27.10, Table 7-33: RfidOperationEventMask (source RFID). */
            [Flags]
            public enum RfidOperationEvents : ushort {
                /** Code 0x00: unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x0001,
                /** Code 0x01: lock. */
                Lock = 0x0002,
                /** Code 0x02: unlock. */
                Unlock = 0x0004,
                /** Code 0x03: lock refused, wrong RFID ID. */
                LockInvalidRfidId = 0x0008,
                /** Code 0x04: lock refused, schedule. */
                LockInvalidSchedule = 0x0010,
                /** Code 0x05: unlock refused, wrong RFID ID. */
                UnlockInvalidRfidId = 0x0020,
                /** Code 0x06: unlock refused, schedule. */
                UnlockInvalidSchedule = 0x0040,
            }

            /** ZCL 7.3.2.16.28.9, Table 7-36: KeypadProgrammingEventMask (source keypad). */
            [Flags]
            public enum KeypadProgrammingEvents : ushort {
                /** Code 0x00: unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x0001,
                /** Code 0x01: master code changed. */
                MasterCodeChanged = 0x0002,
                /** Code 0x02: PIN added. */
                PinAdded = 0x0004,
                /** Code 0x03: PIN deleted. */
                PinDeleted = 0x0008,
                /** Code 0x04: PIN changed. */
                PinChanged = 0x0010,
            }

            /** ZCL 7.3.2.16.28.10, Table 7-37: RfProgrammingEventMask (source RF). */
            [Flags]
            public enum RfProgrammingEvents : ushort {
                /** Code 0x00: unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x0001,
                /** Code 0x02: PIN added. */
                PinAdded = 0x0004,
                /** Code 0x03: PIN deleted. */
                PinDeleted = 0x0008,
                /** Code 0x04: PIN changed. */
                PinChanged = 0x0010,
                /** Code 0x05: RFID code added. */
                RfidCodeAdded = 0x0020,
                /** Code 0x06: RFID code deleted. */
                RfidCodeDeleted = 0x0040,
            }

            /** ZCL 7.3.2.16.28.11, Table 7-38: RfidProgrammingEventMask (source RFID). */
            [Flags]
            public enum RfidProgrammingEvents : ushort {
                /** Code 0x00: unknown or manufacturer-specific. */
                UnknownOrMfgSpecific = 0x0001,
                /** Code 0x05: ID added. */
                IdAdded = 0x0020,
                /** Code 0x06: ID deleted. */
                IdDeleted = 0x0040,
            }

            /** ZCL 7.3.2.16.6 and 7.3.2.16.23: the outcome of Set PIN Code and Set RFID Code. */
            public enum SetCodeStatus : byte {
                /** Stored. */
                Success = 0,
                /** General failure. */
                GeneralFailure = 1,
                /** No room left. */
                MemoryFull = 2,
                /** The code already exists. */
                DuplicateCode = 3,
            }

            /** The pass/fail status of the simple Door Lock responses (Figures 7-33 and following). */
            public enum PassFail : byte {
                /** Done. */
                Pass = 0,
                /** Not done. */
                Fail = 1,
            }

            /** ZCL 7.3.2.16.1: the answer to LockDoor. It says only whether the command was taken; LockState and DoorState tell the outcome. */
            public class LockDoorResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x00;
                /** SUCCESS or FAILURE. */
                ZclStatus status;
            }

            /** ZCL 7.3.2.16.2: the answer to UnlockDoor. */
            public class UnlockDoorResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x01;
                /** SUCCESS or FAILURE. */
                ZclStatus status;
            }

            /** ZCL 7.3.2.16.3: the answer to Toggle. */
            public class ToggleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x02;
                /** SUCCESS or FAILURE. */
                ZclStatus status;
            }

            /** ZCL 7.3.2.16.4: the answer to UnlockWithTimeout. */
            public class UnlockWithTimeoutResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x03;
                /** SUCCESS or FAILURE. */
                ZclStatus status;
            }

            /** ZCL 7.3.2.16.5: the answer to GetLogRecord; an invalid index returns the newest record. */
            public class GetLogRecordResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x04;
                /** Index of the record in the log. */
                ushort log_entry_id;
                /** When it happened, LocalTime. */
                uint timestamp;
                /** Operation, programming or alarm. */
                EventType event_type;
                /** Where it came from; usually Indeterminate for an alarm. */
                EventSource source;
                /** The event code (OperationEventCode or ProgrammingEventCode) or the alarm code. */
                byte event_id_or_alarm_code;
                /** The user who caused it; 0xFFFF: none. */
                ushort user_id;
                /** The PIN or RFID code used, when there is one. */
                [D(254)] Binary[,,] pin;
            }

            /** ZCL 7.3.2.16.6: the answer to SetPinCode. */
            public class SetPinCodeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x05;
                /** The outcome. */
                SetCodeStatus status;
            }

            /** ZCL 7.3.2.16.7: the answer to GetPinCode. A valid user without a code gets status Available, type NotSupported and an empty code; an invalid user gets a Default Response with an error. */
            public class GetPinCodeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x06;
                /** The user. */
                ushort user_id;
                /** The user's status. */
                UserStatus user_status;
                /** The user's type. */
                UserType user_type;
                /** The PIN (masked when SendPinOverTheAir is false). */
                [D(254)] Binary[,,] code;
            }

            /** ZCL 7.3.2.16.8: the answer to ClearPinCode. */
            public class ClearPinCodeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x07;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.9: the answer to ClearAllPinCodes. */
            public class ClearAllPinCodesResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x08;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.10: the answer to SetUserStatus. */
            public class SetUserStatusResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x09;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.11: the answer to GetUserStatus. */
            public class GetUserStatusResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x0A;
                /** The user. */
                ushort user_id;
                /** The user's status. */
                UserStatus user_status;
            }

            /** ZCL 7.3.2.16.12: the answer to SetWeekDaySchedule. */
            public class SetWeekDayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x0B;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.13: the answer to GetWeekDaySchedule. The schedule fields are present only with SUCCESS. */
            public class GetWeekDayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x0C;
                /** The schedule asked for. */
                byte schedule_id;
                /** The user asked for. */
                ushort user_id;
                /** SUCCESS; INVALID_FIELD when an ID is out of range; NOT_FOUND when there is no such schedule. */
                ZclStatus status;
                /** The days, bit 7 telling whether the schedule is enabled. */
                DaysMask? days_mask;
                /** Start hour, 0..23. */
                byte? start_hour;
                /** Start minute, 0..59. */
                byte? start_minute;
                /** End hour, 0..23. */
                byte? end_hour;
                /** End minute, 0..59. */
                byte? end_minute;
            }

            /** ZCL 7.3.2.16.14: the answer to ClearWeekDaySchedule. */
            public class ClearWeekDayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x0D;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.15: the answer to SetYearDaySchedule. */
            public class SetYearDayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x0E;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.16: the answer to GetYearDaySchedule. The times are present only with SUCCESS. */
            public class GetYearDayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x0F;
                /** The schedule asked for. */
                byte schedule_id;
                /** The user asked for. */
                ushort user_id;
                /** SUCCESS, INVALID_FIELD or NOT_FOUND. */
                ZclStatus status;
                /** Start, LocalTime. */
                uint? local_start_time;
                /** End, LocalTime. */
                uint? local_end_time;
            }

            /** ZCL 7.3.2.16.17: the answer to ClearYearDaySchedule. */
            public class ClearYearDayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x10;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.18: the answer to SetHolidaySchedule. */
            public class SetHolidayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x11;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.19: the answer to GetHolidaySchedule. The other fields are present only with SUCCESS. */
            public class GetHolidayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x12;
                /** The holiday schedule asked for. */
                byte holiday_schedule_id;
                /** SUCCESS, INVALID_FIELD or NOT_FOUND. */
                ZclStatus status;
                /** Start, LocalTime. */
                uint? local_start_time;
                /** End, LocalTime. */
                uint? local_end_time;
                /** The operating mode during the holiday. */
                OperatingMode? operating_mode_during_holiday;
            }

            /** ZCL 7.3.2.16.20: the answer to ClearHolidaySchedule. */
            public class ClearHolidayScheduleResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x13;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.21: the answer to SetUserType. */
            public class SetUserTypeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x14;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.22: the answer to GetUserType. */
            public class GetUserTypeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x15;
                /** The user. */
                ushort user_id;
                /** The user's type. */
                UserType user_type;
            }

            /** ZCL 7.3.2.16.23: the answer to SetRfidCode. */
            public class SetRfidCodeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x16;
                /** The outcome. */
                SetCodeStatus status;
            }

            /** ZCL 7.3.2.16.24: the answer to GetRfidCode, with the same rules as GetPinCodeResponse. */
            public class GetRfidCodeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x17;
                /** The user. */
                ushort user_id;
                /** The user's status. */
                UserStatus user_status;
                /** The user's type. */
                UserType user_type;
                /** The RFID code. */
                [D(254)] Binary[,,] rfid_code;
            }

            /** ZCL 7.3.2.16.25: the answer to ClearRfidCode. */
            public class ClearRfidCodeResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x18;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.26: the answer to ClearAllRfidCodes. */
            public class ClearAllRfidCodesResponse {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x19;
                /** Pass or fail. */
                PassFail status;
            }

            /** ZCL 7.3.2.16.27: sent by the lock to bound devices when an operation event enabled in the event masks happens. */
            public class OperationEventNotification {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x20;
                /** Where the event came from. */
                EventSource operation_event_source;
                /** What happened. */
                OperationEventCode operation_event_code;
                /** The user who did it. */
                ushort user_id;
                /** That user's PIN. */
                [D(254)] Binary[,,] pin;
                /** When, LocalTime; 0xFFFFFFFF when the lock keeps no time. */
                uint local_time;
                /** Manufacturer-specific data; usually empty. */
                string data;
            }

            /** ZCL 7.3.2.16.28: sent by the lock to bound devices when a programming event enabled in the event masks happens. */
            public class ProgrammingEventNotification {
                /** ZCL Table 7-27. */
                public const byte COMMAND_ID = 0x21;
                /** Where the event came from (Keypad, Rf, Rfid or Indeterminate). */
                EventSource program_event_source;
                /** What happened. */
                ProgrammingEventCode program_event_code;
                /** The user concerned (for MasterCodeChanged, the master user). */
                ushort user_id;
                /** The code concerned, when codes may be sent over the air. */
                [D(254)] Binary[,,] pin;
                /** The user's type, or the default. */
                UserType user_type;
                /** The user's status, or the default. */
                UserStatus user_status;
                /** When, LocalTime; 0xFFFFFFFF when the lock keeps no time. */
                uint local_time;
                /** Manufacturer-specific data; usually empty. */
                string data;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `DoorLockServer` and sends the
        commands the server receives. The enums and constants of `DoorLockServer` are also in its code (`_<@DoorLockServer>`).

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
        struct DoorLockClient : Host, _<@DoorLockServer> {

            /** ZCL 7.3.2.15.1: lock the door; the lock may require the code (RequirePinForRfOperation). Answered by LockDoorResponse. */
            public class LockDoor {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x00;
                /** PIN or RFID code, ASCII; may be empty. */
                [D(254)] Binary[,,] pin_or_rfid_code;
            }

            /** ZCL 7.3.2.15.2: unlock the door (it relocks after AutoRelockTime if that is set). Answered by UnlockDoorResponse. */
            public class UnlockDoor {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x01;
                /** PIN or RFID code, ASCII; may be empty. */
                [D(254)] Binary[,,] pin_or_rfid_code;
            }

            /** ZCL 7.3.2.15.3: toggle the lock. Answered by ToggleResponse. */
            public class Toggle {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x02;
                /** PIN or RFID code, ASCII; may be empty. */
                [D(254)] Binary[,,] pin_or_rfid_code;
            }

            /** ZCL 7.3.2.15.4: unlock, then relock after the given time (this once, overriding AutoRelockTime). Answered by UnlockWithTimeoutResponse. */
            public class UnlockWithTimeout {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x03;
                /** Seconds before relocking. */
                ushort timeout;
                /** PIN or RFID code, ASCII; may be empty. */
                [D(254)] Binary[,,] pin_or_rfid_code;
            }

            /** ZCL 7.3.2.15.5: ask for a log record. Answered by GetLogRecordResponse. */
            public class GetLogRecord {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x04;
                /** 1..NumberOfLogRecordsSupported; 0: the newest record. */
                ushort log_index;
            }

            /** ZCL 7.3.2.15.7: store a PIN for a user (changing a code needs no clearing first). Answered by SetPinCodeResponse. */
            public class SetPinCode {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x05;
                /** 0..NumberOfPinUsersSupported. */
                ushort user_id;
                /** OccupiedEnabled or OccupiedDisabled only. */
                DoorLockServer.UserStatus user_status;
                /** The user's type. */
                DoorLockServer.UserType user_type;
                /** The PIN, ASCII. */
                [D(254)] Binary[,,] pin;
            }

            /** ZCL 7.3.2.15.8: ask for a user's PIN. Answered by GetPinCodeResponse. */
            public class GetPinCode {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x06;
                /** 0..NumberOfPinUsersSupported. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.9: delete a user's PIN; without an RFID code the user becomes available, of default type, with default schedules. Answered by ClearPinCodeResponse. */
            public class ClearPinCode {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x07;
                /** 0..NumberOfPinUsersSupported. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.10: delete every PIN, with the same effect on users as ClearPinCode. No payload. Answered by ClearAllPinCodesResponse. */
            public class ClearAllPinCodes {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x08;
            }

            /** ZCL 7.3.2.15.11: set a user's status (Available is not allowed: clear the code instead). Answered by SetUserStatusResponse. */
            public class SetUserStatus {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x09;
                /** The user. */
                ushort user_id;
                /** The new status. */
                DoorLockServer.UserStatus user_status;
            }

            /** ZCL 7.3.2.15.12: ask for a user's status. Answered by GetUserStatusResponse. */
            public class GetUserStatus {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x0A;
                /** The user. */
                ushort user_id;
            }

            /**
            ZCL 7.3.2.15.13: set a weekly repeating access period for a user; the lock may then change the user's
            type. A lock that takes one day per command answers several days with INVALID_FIELD. The end is
            after the start. Answered by SetWeekDayScheduleResponse.
            */
            public class SetWeekDaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x0B;
                /** 0..NumberOfWeekDaySchedulesSupportedPerUser. */
                byte schedule_id;
                /** 0..NumberOfTotalUsersSupported. */
                ushort user_id;
                /** The days the period applies to (bit 7 reserved here). */
                DoorLockServer.DaysMask days_mask;
                /** Start hour. */
                [MinMax(0, 23)] byte start_hour;
                /** Start minute. */
                [MinMax(0, 59)] byte start_minute;
                /** End hour, not before the start hour. */
                [MinMax(0, 23)] byte end_hour;
                /** End minute; after the start minute when the hours are equal. */
                [MinMax(0, 59)] byte end_minute;
            }

            /** ZCL 7.3.2.15.14: ask for a week day schedule of a user. Answered by GetWeekDayScheduleResponse. */
            public class GetWeekDaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x0C;
                /** The schedule. */
                byte schedule_id;
                /** The user. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.15: delete a week day schedule of a user. Answered by ClearWeekDayScheduleResponse. */
            public class ClearWeekDaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x0D;
                /** The schedule. */
                byte schedule_id;
                /** The user. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.16: set an access period between two local times for a user; the lock may then change the user's type. Answered by SetYearDayScheduleResponse. */
            public class SetYearDaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x0E;
                /** 0..NumberOfYearDaySchedulesSupportedPerUser. */
                byte schedule_id;
                /** 0..NumberOfTotalUsersSupported. */
                ushort user_id;
                /** Start, LocalTime. */
                uint local_start_time;
                /** End, LocalTime, after the start. */
                uint local_end_time;
            }

            /** ZCL 7.3.2.15.17: ask for a year day schedule of a user. Answered by GetYearDayScheduleResponse. */
            public class GetYearDaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x0F;
                /** The schedule. */
                byte schedule_id;
                /** The user. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.18: delete a year day schedule of a user. Answered by ClearYearDayScheduleResponse. */
            public class ClearYearDaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x10;
                /** The schedule. */
                byte schedule_id;
                /** The user. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.19: set a holiday period with the operating mode the lock takes during it. Answered by SetHolidayScheduleResponse. */
            public class SetHolidaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x11;
                /** 0..NumberOfHolidaySchedulesSupported. */
                byte holiday_schedule_id;
                /** Start, LocalTime. */
                uint local_start_time;
                /** End, LocalTime, after the start. */
                uint local_end_time;
                /** The operating mode during the holiday. */
                DoorLockServer.OperatingMode operating_mode_during_holiday;
            }

            /** ZCL 7.3.2.15.20: ask for a holiday schedule. Answered by GetHolidayScheduleResponse. */
            public class GetHolidaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x12;
                /** The holiday schedule. */
                byte holiday_schedule_id;
            }

            /** ZCL 7.3.2.15.21: delete a holiday schedule. Answered by ClearHolidayScheduleResponse. */
            public class ClearHolidaySchedule {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x13;
                /** The holiday schedule. */
                byte holiday_schedule_id;
            }

            /** ZCL 7.3.2.15.22: set a user's type (leaving a schedule type may delete the user's schedules). Answered by SetUserTypeResponse. */
            public class SetUserType {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x14;
                /** The user. */
                ushort user_id;
                /** The new type. */
                DoorLockServer.UserType user_type;
            }

            /** ZCL 7.3.2.15.23: ask for a user's type. Answered by GetUserTypeResponse. */
            public class GetUserType {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x15;
                /** The user. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.24: store an RFID code for a user. Answered by SetRfidCodeResponse. */
            public class SetRfidCode {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x16;
                /** 0..NumberOfRfidUsersSupported. */
                ushort user_id;
                /** OccupiedEnabled or OccupiedDisabled only. */
                DoorLockServer.UserStatus user_status;
                /** The user's type. */
                DoorLockServer.UserType user_type;
                /** The RFID code. */
                [D(254)] Binary[,,] rfid_code;
            }

            /** ZCL 7.3.2.15.25: ask for a user's RFID code. Answered by GetRfidCodeResponse. */
            public class GetRfidCode {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x17;
                /** 0..NumberOfRfidUsersSupported. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.26: delete a user's RFID code; without a PIN the user becomes available, of default type, with default schedules. Answered by ClearRfidCodeResponse. */
            public class ClearRfidCode {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x18;
                /** 0..NumberOfRfidUsersSupported. */
                ushort user_id;
            }

            /** ZCL 7.3.2.15.27: delete every RFID code, with the same effect on users as ClearRfidCode. No payload. Answered by ClearAllRfidCodesResponse. */
            public class ClearAllRfidCodes {
                /** ZCL Table 7-23. */
                public const byte COMMAND_ID = 0x19;
            }
        }

        /**
        The client and the server side of the DoorLock cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface DoorLockLink : Connects<DoorLockClient, DoorLockServer> {
            /**
            ZCL 7.3: Door Lock. The client sends the lock commands; the lock answers each with its response command
            and sends operation and programming event notifications on its own.
            */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(DoorLockClient.LockDoor, DoorLockClient.UnlockDoor, DoorLockClient.Toggle, DoorLockClient.UnlockWithTimeout, DoorLockClient.GetLogRecord, DoorLockClient.SetPinCode, DoorLockClient.GetPinCode, DoorLockClient.ClearPinCode, DoorLockClient.ClearAllPinCodes, DoorLockClient.SetUserStatus, DoorLockClient.GetUserStatus, DoorLockClient.SetWeekDaySchedule, DoorLockClient.GetWeekDaySchedule, DoorLockClient.ClearWeekDaySchedule, DoorLockClient.SetYearDaySchedule, DoorLockClient.GetYearDaySchedule, DoorLockClient.ClearYearDaySchedule, DoorLockClient.SetHolidaySchedule, DoorLockClient.GetHolidaySchedule, DoorLockClient.ClearHolidaySchedule, DoorLockClient.SetUserType, DoorLockClient.GetUserType, DoorLockClient.SetRfidCode, DoorLockClient.GetRfidCode, DoorLockClient.ClearRfidCode, DoorLockClient.ClearAllRfidCodes)>/*ā*/]
            [____________r<(DoorLockServer.LockDoorResponse, DoorLockServer.UnlockDoorResponse, DoorLockServer.ToggleResponse, DoorLockServer.UnlockWithTimeoutResponse, DoorLockServer.GetLogRecordResponse, DoorLockServer.SetPinCodeResponse, DoorLockServer.GetPinCodeResponse, DoorLockServer.ClearPinCodeResponse, DoorLockServer.ClearAllPinCodesResponse, DoorLockServer.SetUserStatusResponse, DoorLockServer.GetUserStatusResponse, DoorLockServer.SetWeekDayScheduleResponse, DoorLockServer.GetWeekDayScheduleResponse, DoorLockServer.ClearWeekDayScheduleResponse, DoorLockServer.SetYearDayScheduleResponse, DoorLockServer.GetYearDayScheduleResponse, DoorLockServer.ClearYearDayScheduleResponse, DoorLockServer.SetHolidayScheduleResponse, DoorLockServer.GetHolidayScheduleResponse, DoorLockServer.ClearHolidayScheduleResponse, DoorLockServer.SetUserTypeResponse, DoorLockServer.GetUserTypeResponse, DoorLockServer.SetRfidCodeResponse, DoorLockServer.GetRfidCodeResponse, DoorLockServer.ClearRfidCodeResponse, DoorLockServer.ClearAllRfidCodesResponse, DoorLockServer.OperationEventNotification, DoorLockServer.ProgrammingEventNotification)>/*ÿ*/]
            struct DoorLockCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class DoorLockApsDelivery : Modify<ApsDelivery>, _<(DoorLockClient.LockDoor, DoorLockClient.UnlockDoor, DoorLockClient.Toggle, DoorLockClient.UnlockWithTimeout, DoorLockClient.GetLogRecord, DoorLockClient.SetPinCode, DoorLockClient.GetPinCode, DoorLockClient.ClearPinCode, DoorLockClient.ClearAllPinCodes, DoorLockClient.SetUserStatus, DoorLockClient.GetUserStatus, DoorLockClient.SetWeekDaySchedule, DoorLockClient.GetWeekDaySchedule, DoorLockClient.ClearWeekDaySchedule, DoorLockClient.SetYearDaySchedule, DoorLockClient.GetYearDaySchedule, DoorLockClient.ClearYearDaySchedule, DoorLockClient.SetHolidaySchedule, DoorLockClient.GetHolidaySchedule, DoorLockClient.ClearHolidaySchedule, DoorLockClient.SetUserType, DoorLockClient.GetUserType, DoorLockClient.SetRfidCode, DoorLockClient.GetRfidCode, DoorLockClient.ClearRfidCode, DoorLockClient.ClearAllRfidCodes, DoorLockServer.LockDoorResponse, DoorLockServer.UnlockDoorResponse, DoorLockServer.ToggleResponse, DoorLockServer.UnlockWithTimeoutResponse, DoorLockServer.GetLogRecordResponse, DoorLockServer.SetPinCodeResponse, DoorLockServer.GetPinCodeResponse, DoorLockServer.ClearPinCodeResponse, DoorLockServer.ClearAllPinCodesResponse, DoorLockServer.SetUserStatusResponse, DoorLockServer.GetUserStatusResponse, DoorLockServer.SetWeekDayScheduleResponse, DoorLockServer.GetWeekDayScheduleResponse, DoorLockServer.ClearWeekDayScheduleResponse, DoorLockServer.SetYearDayScheduleResponse, DoorLockServer.GetYearDayScheduleResponse, DoorLockServer.ClearYearDayScheduleResponse, DoorLockServer.SetHolidayScheduleResponse, DoorLockServer.GetHolidayScheduleResponse, DoorLockServer.ClearHolidayScheduleResponse, DoorLockServer.SetUserTypeResponse, DoorLockServer.GetUserTypeResponse, DoorLockServer.SetRfidCodeResponse, DoorLockServer.GetRfidCodeResponse, DoorLockServer.ClearRfidCodeResponse, DoorLockServer.ClearAllRfidCodesResponse, DoorLockServer.OperationEventNotification, DoorLockServer.ProgrammingEventNotification)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class DoorLockZclHeader : Modify<ZclHeader>, _<(DoorLockClient.LockDoor, DoorLockClient.UnlockDoor, DoorLockClient.Toggle, DoorLockClient.UnlockWithTimeout, DoorLockClient.GetLogRecord, DoorLockClient.SetPinCode, DoorLockClient.GetPinCode, DoorLockClient.ClearPinCode, DoorLockClient.ClearAllPinCodes, DoorLockClient.SetUserStatus, DoorLockClient.GetUserStatus, DoorLockClient.SetWeekDaySchedule, DoorLockClient.GetWeekDaySchedule, DoorLockClient.ClearWeekDaySchedule, DoorLockClient.SetYearDaySchedule, DoorLockClient.GetYearDaySchedule, DoorLockClient.ClearYearDaySchedule, DoorLockClient.SetHolidaySchedule, DoorLockClient.GetHolidaySchedule, DoorLockClient.ClearHolidaySchedule, DoorLockClient.SetUserType, DoorLockClient.GetUserType, DoorLockClient.SetRfidCode, DoorLockClient.GetRfidCode, DoorLockClient.ClearRfidCode, DoorLockClient.ClearAllRfidCodes, DoorLockServer.LockDoorResponse, DoorLockServer.UnlockDoorResponse, DoorLockServer.ToggleResponse, DoorLockServer.UnlockWithTimeoutResponse, DoorLockServer.GetLogRecordResponse, DoorLockServer.SetPinCodeResponse, DoorLockServer.GetPinCodeResponse, DoorLockServer.ClearPinCodeResponse, DoorLockServer.ClearAllPinCodesResponse, DoorLockServer.SetUserStatusResponse, DoorLockServer.GetUserStatusResponse, DoorLockServer.SetWeekDayScheduleResponse, DoorLockServer.GetWeekDayScheduleResponse, DoorLockServer.ClearWeekDayScheduleResponse, DoorLockServer.SetYearDayScheduleResponse, DoorLockServer.GetYearDayScheduleResponse, DoorLockServer.ClearYearDayScheduleResponse, DoorLockServer.SetHolidayScheduleResponse, DoorLockServer.GetHolidayScheduleResponse, DoorLockServer.ClearHolidayScheduleResponse, DoorLockServer.SetUserTypeResponse, DoorLockServer.GetUserTypeResponse, DoorLockServer.SetRfidCodeResponse, DoorLockServer.GetRfidCodeResponse, DoorLockServer.ClearRfidCodeResponse, DoorLockServer.ClearAllRfidCodesResponse, DoorLockServer.OperationEventNotification, DoorLockServer.ProgrammingEventNotification)> { }
    }
}
