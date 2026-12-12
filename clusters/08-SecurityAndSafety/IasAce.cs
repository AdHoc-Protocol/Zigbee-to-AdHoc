// Zigbee Cluster Library revision 8, IasAce: the IasAce cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='IasAceClient.Arm'/>ĉ                           38
        <see cref='IasAceClient.Bypass'/>Ċ                        39
        <see cref='IasAceClient.Emergency'/>ċ                     40
        <see cref='IasAceClient.Fire'/>Č                          41
        <see cref='IasAceClient.GetBypassedZoneList'/>đ           46
        <see cref='IasAceClient.GetPanelStatus'/>Đ                45
        <see cref='IasAceClient.GetZoneIdMap'/>Ď                  43
        <see cref='IasAceClient.GetZoneInformation'/>ď            44
        <see cref='IasAceClient.GetZoneStatus'/>Ē                 47
        <see cref='IasAceClient.Panic'/>č                         42
        <see cref='IasAceServer.AlarmStatus'/>Ę
        <see cref='IasAceServer.ArmMode'/>Ĕ
        <see cref='IasAceServer.ArmNotification'/>ĕ
        <see cref='IasAceServer.ArmResponse'/>ÿ                   29
        <see cref='IasAceServer.AudibleNotification'/>Ė
        <see cref='IasAceServer.BypassResponse'/>Ć                36
        <see cref='IasAceServer.BypassResult'/>ę
        <see cref='IasAceServer.Cluster'/>ē
        <see cref='IasAceServer.GetPanelStatusResponse'/>Ą        34
        <see cref='IasAceServer.GetZoneIdMapResponse'/>Ā          30
        <see cref='IasAceServer.GetZoneInformationResponse'/>ā    31
        <see cref='IasAceServer.GetZoneStatusResponse'/>ć         37
        <see cref='IasAceServer.IasAceZoneStatus'/>Ĉ
        <see cref='IasAceServer.PanelStatus'/>ė
        <see cref='IasAceServer.PanelStatusChanged'/>ă            33
        <see cref='IasAceServer.SetBypassedZoneList'/>ą           35
        <see cref='IasAceServer.ZoneStatusChanged'/>Ă             32
    */
    /** project
        <see cref='ZclIasAce'/>ǎłǳǜĎ ıį ă

        hosts
        <see cref='IasAceServer'/>ÿ
        <see cref='IasAceClient'/>Ā

        connections
        <see cref='IasAceLink'/>ÿ

        states
        <see cref='IasAceLink.IasAceCluster'/>ÿ
    */
    /**
    ZCL IasAce. The two sides of the cluster are hosts: `IasAceServer` holds the attributes and answers,
    `IasAceClient` uses them; they talk over `IasAceLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIasAce : ZclIasZone {
        /**
        ZCL 8.3: IAS ACE, the ancillary control equipment (a keypad, a remote) that arms, disarms and queries
        the alarm system for a level-2 user. The client is the ACE device, the server is the CIE. The server
        keeps the zone table (8.3.2.2, Table 8-12): up to 255 entries of zone ID (0..0xFE), zone type and the
        IEEE address of the zone. No cluster-specific attributes.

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
        struct IasAceServer : Host {

            /** ZCL 8.3.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0501;
            }

            /** ZCL 8.3.2.3.1, Table 8-14: what to arm. */
            public enum ArmMode : byte {
                /** Disarm the system. */
                Disarm = 0x00,
                /** Arm only the day/home zones. */
                ArmDayHomeZonesOnly = 0x01,
                /** Arm only the night/sleep zones. */
                ArmNightSleepZonesOnly = 0x02,
                /** Arm every zone. */
                ArmAllZones = 0x03,
            }

            /** ZCL 8.3.2.4.1, Table 8-16: the result of an Arm command. */
            public enum ArmNotification : byte {
                /** Every zone is disarmed. */
                AllZonesDisarmed = 0x00,
                /** Only the day/home zones are armed. */
                OnlyDayHomeZonesArmed = 0x01,
                /** Only the night/sleep zones are armed. */
                OnlyNightSleepZonesArmed = 0x02,
                /** Every zone is armed. */
                AllZonesArmed = 0x03,
                /** The arm/disarm code is wrong. */
                InvalidArmDisarmCode = 0x04,
                /** The system cannot be armed now (a zone is not ready, for example). */
                NotReadyToArm = 0x05,
                /** The system was already disarmed. */
                AlreadyDisarmed = 0x06,
            }

            /** ZCL 8.3.2.4.4, Figure 8-14: the sound an ACE device plays on a notification. 0x80..0xFF are manufacturer specific. */
            public enum AudibleNotification : byte {
                /** No sound. */
                Mute = 0x00,
                /** The default sound. */
                DefaultSound = 0x01,
            }

            /** ZCL 8.3.2.4.5, Table 8-17: the state of the alarm panel. */
            public enum PanelStatus : byte {
                /** Disarmed (every zone closed) and ready to arm. */
                PanelDisarmed = 0x00,
                /** Armed in stay mode. */
                ArmedStay = 0x01,
                /** Armed in night mode. */
                ArmedNight = 0x02,
                /** Armed in away mode. */
                ArmedAway = 0x03,
                /** The exit delay is running. */
                ExitDelay = 0x04,
                /** The entry delay is running. */
                EntryDelay = 0x05,
                /** Not ready to arm. */
                NotReadyToArm = 0x06,
                /** In alarm. */
                InAlarm = 0x07,
                /** Arming in stay mode. */
                ArmingStay = 0x08,
                /** Arming in night mode. */
                ArmingNight = 0x09,
                /** Arming in away mode. */
                ArmingAway = 0x0A,
            }

            /** ZCL 8.3.2.4.5, Figure 8-16: the kind of alarm the panel is in. */
            public enum AlarmStatus : byte {
                /** No alarm. */
                NoAlarm = 0x00,
                /** Burglar alarm. */
                Burglar = 0x01,
                /** Fire alarm. */
                Fire = 0x02,
                /** Emergency alarm. */
                Emergency = 0x03,
                /** Police panic. */
                PolicePanic = 0x04,
                /** Fire panic. */
                FirePanic = 0x05,
                /** Emergency panic (a medical issue). */
                EmergencyPanic = 0x06,
            }

            /** ZCL 8.3.2.4.8, Table 8-18: the result of bypassing one zone. */
            public enum BypassResult : byte {
                /** The zone is bypassed. */
                ZoneBypassed = 0x00,
                /** The zone could not be bypassed. */
                ZoneNotBypassed = 0x01,
                /** The zone may not be bypassed under the CIE's policy. */
                NotAllowed = 0x02,
                /** The zone ID is out of the valid range. */
                InvalidZoneId = 0x03,
                /** The zone ID is in range but no such zone is known. */
                UnknownZoneId = 0x04,
                /** The arm/disarm code is wrong. */
                InvalidArmDisarmCode = 0x05,
            }

            #region ZCL 8.3.2.4, Table 8-15: commands the CIE (server) sends to ACE devices.

            /** ZCL 8.3.2.4.1: the result of an Arm command. Mandatory. */
            public class ArmResponse {
                public const byte COMMAND_ID = 0x00;
                /** What is armed now, or why nothing changed. */
                ArmNotification arm_notification;
            }

            /**
            ZCL 8.3.2.4.2: the zone IDs in use, as a 256-bit map: section n, bit m set means zone ID 16 * n + m
            is allocated. Mandatory.
            */
            public class GetZoneIdMapResponse {
                public const byte COMMAND_ID = 0x01;
                /** The 16 sections of the map, section 0 first. */
                [D(16)] ushort[] zone_id_map_sections;
            }

            /** ZCL 8.3.2.4.3: one entry of the zone table. For an unknown zone the type is 0xFFFF and the address is all ones. Mandatory. */
            public class GetZoneInformationResponse {
                public const byte COMMAND_ID = 0x02;
                /** The zone. */
                byte zone_id;
                /** Its type. */
                IasZoneServer.ZoneType zone_type;
                /** Its IEEE address. */
                IeeeAddress ieee_address;
                /** A label the user gave the zone; may be empty. */
                string zone_label;
            }

            /** ZCL 8.3.2.4.4: the status of a zone changed; sent to the ACE devices bound to the CIE. Mandatory. */
            public class ZoneStatusChanged {
                public const byte COMMAND_ID = 0x03;
                /** The zone. */
                byte zone_id;
                /** The new status of the zone (the figure types it as a 16-bit enumeration; its values are the ZoneStatus bits). */
                IasZoneServer.ZoneStatus zone_status;
                /** The sound the ACE device plays. */
                AudibleNotification audible_notification;
                /** The zone's label; may be empty. */
                string zone_label;
            }

            /** ZCL 8.3.2.4.5: the panel status changed; sent to the bound ACE devices (also during entry and exit delays). Mandatory. */
            public class PanelStatusChanged {
                public const byte COMMAND_ID = 0x04;
                /** The new panel status. */
                PanelStatus panel_status;
                /** Seconds left of the entry or exit delay; 0 otherwise. */
                byte seconds_remaining;
                /** The sound the ACE device plays. */
                AudibleNotification audible_notification;
                /** The kind of alarm, if any. */
                AlarmStatus alarm_status;
            }

            /** ZCL 8.3.2.4.6: the answer to Get Panel Status. Same fields as Panel Status Changed. Mandatory. */
            public class GetPanelStatusResponse {
                public const byte COMMAND_ID = 0x05;
                /** The panel status. */
                PanelStatus panel_status;
                /** Seconds left of the entry or exit delay; 0 otherwise. */
                byte seconds_remaining;
                /** The sound the ACE device plays. */
                AudibleNotification audible_notification;
                /** The kind of alarm, if any. */
                AlarmStatus alarm_status;
            }

            /** ZCL 8.3.2.4.7: the zones that are bypassed; the answer to Get Bypassed Zone List, also sent when bypasses change. Mandatory. */
            public class SetBypassedZoneList {
                public const byte COMMAND_ID = 0x06;
                /** The bypassed zone IDs. */
                byte[,,] zone_ids;
            }

            /** ZCL 8.3.2.4.8: the result of a Bypass command, one result per requested zone, in the order requested. Mandatory. */
            public class BypassResponse {
                public const byte COMMAND_ID = 0x07;
                /** One result per zone of the request. */
                BypassResult[,,] bypass_results;
            }

            /** ZCL 8.3.2.4.9: the answer to Get Zone Status. Mandatory. */
            public class GetZoneStatusResponse {
                public const byte COMMAND_ID = 0x08;
                /** True when every zone that matches the request is in this response; false when more remain, to fetch with another Get Zone Status. */
                bool zone_status_complete;
                /** The zones reported. */
                IasAceZoneStatus[,,] zones;
            }
            #endregion

            /** ZCL 8.3.2.4.9, Figure 8-20: one zone of a Get Zone Status Response. */
            public class IasAceZoneStatus {
                /** The zone. */
                byte zone_id;
                /** Its status. */
                IasZoneServer.ZoneStatus zone_status;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `IasAceServer` and sends the
        commands the server receives. The enums and constants of `IasAceServer` are also in its code (`_<@IasAceServer>`).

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
        struct IasAceClient : Host, _<@IasAceServer> {

            #region ZCL 8.3.2.3, Table 8-13: commands the CIE (server) receives from the ACE device.

            /** ZCL 8.3.2.3.1: arm or disarm the system. Answered by Arm Response. Mandatory. */
            public class Arm {
                public const byte COMMAND_ID = 0x00;
                /** What to arm. */
                IasAceServer.ArmMode arm_mode;
                /** The code the user entered; the CIE checks it. */
                string arm_disarm_code;
                /** The index of the sender in the CIE zone table, or the default value when it has none. */
                byte zone_id;
            }

            /** ZCL 8.3.2.3.2: leave some zones out of the next arming. Answered by Bypass Response. Mandatory. */
            public class Bypass {
                public const byte COMMAND_ID = 0x01;
                /** The zones to bypass (a count and the IDs over the air). */
                byte[,,] zone_ids;
                /** The code the user entered. */
                string arm_disarm_code;
            }

            /** ZCL 8.3.2.3.3: the user pressed the emergency button. Mandatory. */
            public class Emergency {
                public const byte COMMAND_ID = 0x02;
            }

            /** ZCL 8.3.2.3.3: the user pressed the fire button. Mandatory. */
            public class Fire {
                public const byte COMMAND_ID = 0x03;
            }

            /** ZCL 8.3.2.3.3: the user pressed the panic button. Mandatory. */
            public class Panic {
                public const byte COMMAND_ID = 0x04;
            }

            /** ZCL 8.3.2.3.4: ask which zone IDs are in use. Answered by Get Zone ID Map Response. Mandatory. */
            public class GetZoneIdMap {
                public const byte COMMAND_ID = 0x05;
            }

            /** ZCL 8.3.2.3.5: ask for the zone table entry of one zone. Answered by Get Zone Information Response. Mandatory. */
            public class GetZoneInformation {
                public const byte COMMAND_ID = 0x06;
                /** The zone asked about. */
                byte zone_id;
            }

            /** ZCL 8.3.2.3.6: ask for the panel status, so a newly joined or woken ACE device can show it. Answered by Get Panel Status Response. Mandatory. */
            public class GetPanelStatus {
                public const byte COMMAND_ID = 0x07;
            }

            /** ZCL 8.3.2.3.7: ask which zones are bypassed. Answered by Set Bypassed Zone List. Mandatory. */
            public class GetBypassedZoneList {
                public const byte COMMAND_ID = 0x08;
            }

            /** ZCL 8.3.2.3.8: ask for the status of a range of zones, optionally only those matching a status mask. Answered by Get Zone Status Response. Mandatory. */
            public class GetZoneStatus {
                public const byte COMMAND_ID = 0x09;
                /** The first zone ID to report. */
                byte starting_zone_id;
                /** The most zones to report in the response. */
                byte max_number_of_zone_ids;
                /** True: report only zones whose status has a bit of `zone_status_mask` set. False: report every zone. */
                bool zone_status_mask_flag;
                /** The status bits that select zones when `zone_status_mask_flag` is true. */
                IasZoneServer.ZoneStatus zone_status_mask;
            }
            #endregion
        }

        /**
        The client and the server side of the IasAce cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface IasAceLink : Connects<IasAceClient, IasAceServer> {
            /** ZCL 8.3: IAS ACE. Left = the ACE device (client), right = the CIE (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(IasAceClient.Arm, IasAceClient.Bypass, IasAceClient.Emergency, IasAceClient.Fire, IasAceClient.Panic, IasAceClient.GetZoneIdMap, IasAceClient.GetZoneInformation, IasAceClient.GetPanelStatus, IasAceClient.GetBypassedZoneList, IasAceClient.GetZoneStatus)>/*ā*/]
            [____________r<(IasAceServer.ArmResponse, IasAceServer.GetZoneIdMapResponse, IasAceServer.GetZoneInformationResponse, IasAceServer.ZoneStatusChanged, IasAceServer.PanelStatusChanged, IasAceServer.GetPanelStatusResponse, IasAceServer.SetBypassedZoneList, IasAceServer.BypassResponse, IasAceServer.GetZoneStatusResponse)>/*ÿ*/]
            struct IasAceCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class IasAceApsDelivery : Modify<ApsDelivery>, _<(IasAceClient.Arm, IasAceClient.Bypass, IasAceClient.Emergency, IasAceClient.Fire, IasAceClient.Panic, IasAceClient.GetZoneIdMap, IasAceClient.GetZoneInformation, IasAceClient.GetPanelStatus, IasAceClient.GetBypassedZoneList, IasAceClient.GetZoneStatus, IasAceServer.ArmResponse, IasAceServer.GetZoneIdMapResponse, IasAceServer.GetZoneInformationResponse, IasAceServer.ZoneStatusChanged, IasAceServer.PanelStatusChanged, IasAceServer.GetPanelStatusResponse, IasAceServer.SetBypassedZoneList, IasAceServer.BypassResponse, IasAceServer.GetZoneStatusResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class IasAceZclHeader : Modify<ZclHeader>, _<(IasAceClient.Arm, IasAceClient.Bypass, IasAceClient.Emergency, IasAceClient.Fire, IasAceClient.Panic, IasAceClient.GetZoneIdMap, IasAceClient.GetZoneInformation, IasAceClient.GetPanelStatus, IasAceClient.GetBypassedZoneList, IasAceClient.GetZoneStatus, IasAceServer.ArmResponse, IasAceServer.GetZoneIdMapResponse, IasAceServer.GetZoneInformationResponse, IasAceServer.ZoneStatusChanged, IasAceServer.PanelStatusChanged, IasAceServer.GetPanelStatusResponse, IasAceServer.SetBypassedZoneList, IasAceServer.BypassResponse, IasAceServer.GetZoneStatusResponse)> { }
    }
}
