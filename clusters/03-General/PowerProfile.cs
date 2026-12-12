// Zigbee Cluster Library revision 8, 3.17 Power Profile: the PowerProfile cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PowerProfileClient.EnergyPhasesScheduleNotification'/>Ē               45
        <see cref='PowerProfileClient.EnergyPhasesScheduleResponse'/>ē                   46
        <see cref='PowerProfileClient.EnergyPhasesScheduleStateRequest'/>ĕ               48
        <see cref='PowerProfileClient.GetOverallSchedulePriceResponse'/>đ                44
        <see cref='PowerProfileClient.GetPowerProfilePriceExtendedResponse'/>Ė           49
        <see cref='PowerProfileClient.GetPowerProfilePriceResponse'/>Đ                   43
        <see cref='PowerProfileClient.PowerProfileRequest'/>Ď                            41
        <see cref='PowerProfileClient.PowerProfileScheduleConstraintsRequest'/>Ĕ         47
        <see cref='PowerProfileClient.PowerProfileStateRequest'/>ď                       42
        <see cref='PowerProfileServer.Attribute'/>Ę
        <see cref='PowerProfileServer.Cluster'/>ė
        <see cref='PowerProfileServer.EnergyPhasesScheduleRequest'/>Ĉ                    35
        <see cref='PowerProfileServer.EnergyPhasesScheduleStateNotification'/>Ċ          37
        <see cref='PowerProfileServer.EnergyPhasesScheduleStateResponse'/>ĉ              36
        <see cref='PowerProfileServer.GetOverallSchedulePrice'/>ć                        34
        <see cref='PowerProfileServer.GetPowerProfilePrice'/>ą                           32
        <see cref='PowerProfileServer.GetPowerProfilePriceExtended'/>č                   40
        <see cref='PowerProfileServer.PowerProfileNotification'/>Ă                       29
        <see cref='PowerProfileServer.PowerProfileRecord'/>Ā
        <see cref='PowerProfileServer.PowerProfileResponse'/>ă                           30
        <see cref='PowerProfileServer.PowerProfileScheduleConstraintsNotification'/>ċ    38
        <see cref='PowerProfileServer.PowerProfileScheduleConstraintsResponse'/>Č        39
        <see cref='PowerProfileServer.PowerProfilesStateNotification'/>Ć                 33
        <see cref='PowerProfileServer.PowerProfileState'/>Ě
        <see cref='PowerProfileServer.PowerProfileStateResponse'/>Ą                      31
        <see cref='PowerProfileServer.PriceExtendedOptions'/>ě
        <see cref='PowerProfileServer.ScheduledPhase'/>ā
        <see cref='PowerProfileServer.ScheduleMode'/>ę
        <see cref='PowerProfileServer.TransferredPhase'/>ÿ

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
        <see cref='ZclPowerProfile'/>ĘŃǳǜĎ ǅį

        hosts
        <see cref='PowerProfileServer'/>ÿ
        <see cref='PowerProfileClient'/>Ā

        connections
        <see cref='PowerProfileLink'/>ÿ

        states
        <see cref='PowerProfileLink.PowerProfileCluster'/>ÿ
    */
    /**
    ZCL 3.17 Power Profile. The two sides of the cluster are hosts: `PowerProfileServer` holds the attributes and answers,
    `PowerProfileClient` uses them; they talk over `PowerProfileLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPowerProfile : ZigbeeCore {
        /**
        ZCL 3.17, cluster 0x001A: an appliance (a white good) describes its power profiles, their energy phases
        and their expected consumption, so an energy management system can schedule them by price or by
        renewable energy. See also chapter 15, Appliance Management.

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
        struct PowerProfileServer : Host {

            public struct Cluster {
                public const ushort ID = 0x001A;
            }

            /** ZCL 3.17.4, Table 3-135: the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.17.4.1, uint8 1..0xFE, read only, mandatory, default 1: the number of power profiles the device supports. */
                TotalProfileNum = 0x0000,
                /** ZCL 3.17.4.2, bool, read only, mandatory, default 0: whether several profiles can be scheduled at once. */
                MultipleScheduling = 0x0001,
                /** ZCL 3.17.4.3, map8, read only, mandatory: how the Energy fields are formatted (digits left and right of the point, leading zero suppression). */
                EnergyFormatting = 0x0002,
                /** ZCL 3.17.4.4, bool, read only, reportable, mandatory: Table 3-136: true when remote energy management is enabled. */
                EnergyRemote = 0x0003,
                /** ZCL 3.17.4.5, map8 (`ScheduleMode`), read/write, reportable, mandatory: the criteria the energy management system should use. */
                ScheduleMode = 0x0004,
            }

            /** ZCL 3.17.4.5.1, Table 3-137: the bits of ScheduleMode; 0 leaves the choice to the energy management system. */
            [Flags]
            public enum ScheduleMode : byte {
                /** Bit 0: schedule for the lowest cost. */
                Cheapest = 0x01,
                /** Bit 1: schedule for the most renewable energy. */
                Greenest = 0x02,
            }

            /** ZCL 3.17.6.3.1.1, Table 3-140: the states of a power profile. */
            public enum PowerProfileState : byte {
                /** The parameters of the profile are not defined. */
                PowerProfileIdle = 0x00,
                /** The profile is defined, but not scheduled. */
                PowerProfileProgrammed = 0x01,
                /** An energy phase is running. */
                EnergyPhaseRunning = 0x03,
                /** The current energy phase is paused. */
                EnergyPhasePaused = 0x04,
                /** Between two energy phases, or programmed to start but not started. */
                EnergyPhaseWaitingToStart = 0x05,
                /** Paused while waiting to start. */
                EnergyPhaseWaitingPaused = 0x06,
                /** The whole profile has ended. */
                PowerProfileEnded = 0x07,
            }

            /** ZCL 3.17.6.1.1, Figure 3-72: one energy phase of a power profile. */
            public class TransferredPhase {
                /** The energy phase. */
                byte   energy_phase_id;
                /** A reference to a label of the phase (a manufacturer table of strings). */
                byte   macro_phase_id;
                /** The expected length of the phase, in minutes. */
                ushort expected_duration;
                /** The estimated power of the phase, in W. */
                ushort peak_power;
                /** The estimated energy of the phase, in Wh, formatted as EnergyFormatting says. */
                ushort energy;
                /** The longest pause allowed before the phase, in minutes; 0 none, 0xFFFF for the first phase. */
                ushort max_activation_delay;
            }

            /** ZCL 3.17.6.3.1, Figure 3-74: the state of one power profile. */
            public class PowerProfileRecord {
                /** The power profile. */
                byte              power_profile_id;
                /** The energy phase running or next. */
                byte              energy_phase_id;
                /** Whether the profile can be controlled remotely. */
                bool              power_profile_remote_control;
                /** The state of the profile. */
                PowerProfileState power_profile_state;
            }

            /** ZCL 3.17.5.5.1, Figure 3-71: the start time scheduled for one energy phase. */
            public class ScheduledPhase {
                /** The energy phase. */
                byte   energy_phase_id;
                /** When it starts, in minutes, relative to the previous phase (or to now for the first). */
                ushort scheduled_time;
            }

            /** ZCL 3.17.6.1, command 0x00 (server to client): the device sends one of its power profiles unasked. */
            public class PowerProfileNotification {
                public const byte COMMAND_ID = 0x00;
                /** The number of profiles of the device. */
                byte                  total_profile_num;
                /** The profile. */
                byte                  power_profile_id;
                /** Its energy phases. */
                TransferredPhase[,,]  transferred_phases;
            }

            /** ZCL 3.17.6.2, command 0x01 (server to client): the answer to Power Profile Request, in the layout of Power Profile Notification. */
            public class PowerProfileResponse {
                public const byte COMMAND_ID = 0x01;
                /** The number of profiles of the device. */
                byte                  total_profile_num;
                /** The profile. */
                byte                  power_profile_id;
                /** Its energy phases. */
                TransferredPhase[,,]  transferred_phases;
            }

            /** ZCL 3.17.6.3, command 0x02 (server to client): the answer to Power Profile State Request. */
            public class PowerProfileStateResponse {
                public const byte COMMAND_ID = 0x02;
                /** One record per profile. */
                PowerProfileRecord[,,] power_profile_records;
            }

            /** ZCL 3.17.6.4, command 0x03 (server to client): asks the energy management system for the price of a profile. */
            public class GetPowerProfilePrice {
                public const byte COMMAND_ID = 0x03;
                /** The profile. */
                byte power_profile_id;
            }

            /** ZCL 3.17.6.5, command 0x04 (server to client): the state of the profiles, sent when it changes. */
            public class PowerProfilesStateNotification {
                public const byte COMMAND_ID = 0x04;
                /** One record per profile. */
                PowerProfileRecord[,,] power_profile_records;
            }

            /** ZCL 3.17.6.6, command 0x05 (server to client): asks for the price of every scheduled profile. */
            public class GetOverallSchedulePrice {
                public const byte COMMAND_ID = 0x05;
            }

            /** ZCL 3.17.6.7, command 0x06 (server to client): asks the energy management system for the schedule of a profile. */
            public class EnergyPhasesScheduleRequest {
                public const byte COMMAND_ID = 0x06;
                /** The profile. */
                byte power_profile_id;
            }

            /** ZCL 3.17.6.8, command 0x07 (server to client): the answer to Energy Phases Schedule State Request; an empty list when nothing is scheduled. */
            public class EnergyPhasesScheduleStateResponse {
                public const byte COMMAND_ID = 0x07;
                /** The profile. */
                byte                power_profile_id;
                /** The scheduled phases. */
                ScheduledPhase[,,]  scheduled_phases;
            }

            /** ZCL 3.17.6.9, command 0x08 (server to client): the schedule state of a profile, sent when it changes. */
            public class EnergyPhasesScheduleStateNotification {
                public const byte COMMAND_ID = 0x08;
                /** The profile. */
                byte                power_profile_id;
                /** The scheduled phases. */
                ScheduledPhase[,,]  scheduled_phases;
            }

            /** ZCL 3.17.6.10, command 0x09 (server to client): the time window a profile must run in, sent when it changes. */
            public class PowerProfileScheduleConstraintsNotification {
                public const byte COMMAND_ID = 0x09;
                /** The profile. */
                byte   power_profile_id;
                /** The earliest start, in minutes from now. */
                ushort start_after;
                /** The latest end, in minutes from now. */
                ushort stop_before;
            }

            /** ZCL 3.17.6.11, command 0x0A (server to client): the answer to Power Profile Schedule Constraints Request. */
            public class PowerProfileScheduleConstraintsResponse {
                public const byte COMMAND_ID = 0x0A;
                /** The profile. */
                byte   power_profile_id;
                /** The earliest start, in minutes from now. */
                ushort start_after;
                /** The latest end, in minutes from now. */
                ushort stop_before;
            }

            /** ZCL 3.17.6.12, Table 3-141: the bits of the options field of Get Power Profile Price Extended. */
            [Flags]
            public enum PriceExtendedOptions : byte {
                /** Bit 0: the start time field is present. */
                StartTimePresent = 0x01,
                /** Bit 1: price the profile as scheduled (with the pauses the energy management system set); clear: with its phases back to back. */
                AsScheduled = 0x02,
            }

            /** ZCL 3.17.6.12, command 0x0B (server to client): asks for an estimate of the price of a profile, at a given start time. */
            public class GetPowerProfilePriceExtended {
                public const byte COMMAND_ID = 0x0B;
                /** ZCL 3.17.6.12.1: the kind of estimate. */
                PriceExtendedOptions options;
                /** The profile. */
                byte                 power_profile_id;
                /** ZCL 3.17.6.12.1: when the profile could start, in minutes from now; present when the options say so. */
                ushort?              power_profile_start_time;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PowerProfileServer` and sends the
        commands the server receives. The enums and constants of `PowerProfileServer` are also in its code (`_<@PowerProfileServer>`).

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
        struct PowerProfileClient : Host, _<@PowerProfileServer> {

            /** ZCL 3.17.5.1, command 0x00 (client to server): asks for a power profile; answered by Power Profile Response. */
            public class PowerProfileRequest {
                public const byte COMMAND_ID = 0x00;
                /** The profile; 0 asks for every profile. */
                byte power_profile_id;
            }

            /** ZCL 3.17.5.2, command 0x01 (client to server): asks for the state of the power profiles; answered by Power Profile State Response. */
            public class PowerProfileStateRequest {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 3.17.5.3, command 0x02 (client to server): the answer to Get Power Profile Price. */
            public class GetPowerProfilePriceResponse {
                public const byte COMMAND_ID = 0x02;
                /** The profile. */
                byte   power_profile_id;
                /** The currency, an ISO 4217 code. */
                ushort currency;
                /** The estimated price of the profile. */
                uint   price;
                /** Where the decimal point goes in `price`: the digits to its right. */
                byte   price_trailing_digit;
            }

            /** ZCL 3.17.5.4, command 0x03 (client to server): the answer to Get Overall Schedule Price. */
            public class GetOverallSchedulePriceResponse {
                public const byte COMMAND_ID = 0x03;
                /** The currency, an ISO 4217 code. */
                ushort currency;
                /** The estimated price of every scheduled profile. */
                uint   price;
                /** Where the decimal point goes in `price`. */
                byte   price_trailing_digit;
            }

            /** ZCL 3.17.5.5, command 0x04 (client to server): the energy management system sends the schedule of the phases of a profile. */
            public class EnergyPhasesScheduleNotification {
                public const byte COMMAND_ID = 0x04;
                /** The profile. */
                byte                power_profile_id;
                /** The scheduled phases. */
                PowerProfileServer.ScheduledPhase[,,]  scheduled_phases;
            }

            /** ZCL 3.17.5.6, command 0x05 (client to server): the answer to Energy Phases Schedule Request. */
            public class EnergyPhasesScheduleResponse {
                public const byte COMMAND_ID = 0x05;
                /** The profile. */
                byte                power_profile_id;
                /** The scheduled phases. */
                PowerProfileServer.ScheduledPhase[,,]  scheduled_phases;
            }

            /** ZCL 3.17.5.7, command 0x06 (client to server): asks for the scheduling constraints of a profile. */
            public class PowerProfileScheduleConstraintsRequest {
                public const byte COMMAND_ID = 0x06;
                /** The profile. */
                byte power_profile_id;
            }

            /** ZCL 3.17.5.8, command 0x07 (client to server): asks for the schedule state of a profile. */
            public class EnergyPhasesScheduleStateRequest {
                public const byte COMMAND_ID = 0x07;
                /** The profile. */
                byte power_profile_id;
            }

            /** ZCL 3.17.5.9, command 0x08 (client to server): the answer to Get Power Profile Price Extended. */
            public class GetPowerProfilePriceExtendedResponse {
                public const byte COMMAND_ID = 0x08;
                /** The profile. */
                byte   power_profile_id;
                /** The currency, an ISO 4217 code. */
                ushort currency;
                /** The estimated price. */
                uint   price;
                /** Where the decimal point goes in `price`. */
                byte   price_trailing_digit;
            }
        }

        /**
        The client and the server side of the PowerProfile cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PowerProfileLink : Connects<PowerProfileClient, PowerProfileServer> {
            /** ZCL 3.17: the Power Profile cluster; the server is the appliance, the client the energy management system. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(PowerProfileClient.PowerProfileRequest, PowerProfileClient.PowerProfileStateRequest, PowerProfileClient.GetPowerProfilePriceResponse, PowerProfileClient.GetOverallSchedulePriceResponse, PowerProfileClient.EnergyPhasesScheduleNotification, PowerProfileClient.EnergyPhasesScheduleResponse, PowerProfileClient.PowerProfileScheduleConstraintsRequest, PowerProfileClient.EnergyPhasesScheduleStateRequest, PowerProfileClient.GetPowerProfilePriceExtendedResponse)>/*ā*/]
            [____________r<(PowerProfileServer.PowerProfileNotification, PowerProfileServer.PowerProfileResponse, PowerProfileServer.PowerProfileStateResponse, PowerProfileServer.GetPowerProfilePrice, PowerProfileServer.PowerProfilesStateNotification, PowerProfileServer.GetOverallSchedulePrice, PowerProfileServer.EnergyPhasesScheduleRequest, PowerProfileServer.EnergyPhasesScheduleStateResponse, PowerProfileServer.EnergyPhasesScheduleStateNotification, PowerProfileServer.PowerProfileScheduleConstraintsNotification, PowerProfileServer.PowerProfileScheduleConstraintsResponse, PowerProfileServer.GetPowerProfilePriceExtended)>/*ÿ*/]
            struct PowerProfileCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class PowerProfileApsDelivery : Modify<ApsDelivery>, _<(PowerProfileClient.PowerProfileRequest, PowerProfileClient.PowerProfileStateRequest, PowerProfileClient.GetPowerProfilePriceResponse, PowerProfileClient.GetOverallSchedulePriceResponse, PowerProfileClient.EnergyPhasesScheduleNotification, PowerProfileClient.EnergyPhasesScheduleResponse, PowerProfileClient.PowerProfileScheduleConstraintsRequest, PowerProfileClient.EnergyPhasesScheduleStateRequest, PowerProfileClient.GetPowerProfilePriceExtendedResponse, PowerProfileServer.PowerProfileNotification, PowerProfileServer.PowerProfileResponse, PowerProfileServer.PowerProfileStateResponse, PowerProfileServer.GetPowerProfilePrice, PowerProfileServer.PowerProfilesStateNotification, PowerProfileServer.GetOverallSchedulePrice, PowerProfileServer.EnergyPhasesScheduleRequest, PowerProfileServer.EnergyPhasesScheduleStateResponse, PowerProfileServer.EnergyPhasesScheduleStateNotification, PowerProfileServer.PowerProfileScheduleConstraintsNotification, PowerProfileServer.PowerProfileScheduleConstraintsResponse, PowerProfileServer.GetPowerProfilePriceExtended)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class PowerProfileZclHeader : Modify<ZclHeader>, _<(PowerProfileClient.PowerProfileRequest, PowerProfileClient.PowerProfileStateRequest, PowerProfileClient.GetPowerProfilePriceResponse, PowerProfileClient.GetOverallSchedulePriceResponse, PowerProfileClient.EnergyPhasesScheduleNotification, PowerProfileClient.EnergyPhasesScheduleResponse, PowerProfileClient.PowerProfileScheduleConstraintsRequest, PowerProfileClient.EnergyPhasesScheduleStateRequest, PowerProfileClient.GetPowerProfilePriceExtendedResponse, PowerProfileServer.PowerProfileNotification, PowerProfileServer.PowerProfileResponse, PowerProfileServer.PowerProfileStateResponse, PowerProfileServer.GetPowerProfilePrice, PowerProfileServer.PowerProfilesStateNotification, PowerProfileServer.GetOverallSchedulePrice, PowerProfileServer.EnergyPhasesScheduleRequest, PowerProfileServer.EnergyPhasesScheduleStateResponse, PowerProfileServer.EnergyPhasesScheduleStateNotification, PowerProfileServer.PowerProfileScheduleConstraintsNotification, PowerProfileServer.PowerProfileScheduleConstraintsResponse, PowerProfileServer.GetPowerProfilePriceExtended)> { }
    }
}
