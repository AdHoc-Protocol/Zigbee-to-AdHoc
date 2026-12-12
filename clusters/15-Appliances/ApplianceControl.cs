// Zigbee Cluster Library revision 8, ApplianceControl: the ApplianceControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ApplianceControlClient.ExecutionOfACommand'/>Ă        31
        <see cref='ApplianceControlClient.OverloadPause'/>Ć              35
        <see cref='ApplianceControlClient.OverloadPauseResume'/>ą        34
        <see cref='ApplianceControlClient.OverloadWarning'/>ć            36
        <see cref='ApplianceControlClient.SignalState'/>ă                32
        <see cref='ApplianceControlClient.WriteFunctions'/>Ą             33
        <see cref='ApplianceControlServer.ApplianceFunctionRecord'/>ā
        <see cref='ApplianceControlServer.ApplianceStatus'/>Č
        <see cref='ApplianceControlServer.Attribute'/>ĉ
        <see cref='ApplianceControlServer.Cluster'/>Ĉ
        <see cref='ApplianceControlServer.CommandIdentification'/>Ċ
        <see cref='ApplianceControlServer.DeviceStatus2Structure'/>Ď
        <see cref='ApplianceControlServer.RemoteEnableFlags'/>č
        <see cref='ApplianceControlServer.SignalStateNotification'/>Ā    30
        <see cref='ApplianceControlServer.SignalStateResponse'/>ÿ        29
        <see cref='ApplianceControlServer.WarningEvent'/>ċ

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
        <see cref='ZclApplianceControl'/>ƂłǳǜĎ ƙĮ

        hosts
        <see cref='ApplianceControlServer'/>ÿ
        <see cref='ApplianceControlClient'/>Ā

        connections
        <see cref='ApplianceControlLink'/>ÿ

        states
        <see cref='ApplianceControlLink.ApplianceControlCluster'/>ÿ
    */
    /**
    ZCL ApplianceControl. The two sides of the cluster are hosts: `ApplianceControlServer` holds the attributes and answers,
    `ApplianceControlClient` uses them; they talk over `ApplianceControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclApplianceControl : ZigbeeCore {
        /**
        ZCL 15.2: EN50523 Appliance Control: start, stop or pause the appliance cycle, read its state, set its
        functions, and react to power overload warnings from an energy manager.
        StartTime, FinishTime and RemainingTime share one 16-bit time encoding (Table 15-4): bits 0..5 minutes
        (0..59), bits 6..7 the encoding (0 relative, 1 absolute), bits 8..15 hours (0..255 relative, 0..23
        absolute).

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
        struct ApplianceControlServer : Host {

            /** ZCL 15.2.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x001B;
            }

            /** ZCL 15.2.3, Table 15-3: the attributes of the server (the appliance functions set). Access RP: read and reportable. */
            public enum Attribute : ushort {
                /** uint16 in the time encoding, default 0: when the cycle starts (ovens use absolute time by default, other appliances relative). Mandatory. */
                StartTime = 0x0000,
                /** uint16 in the time encoding, default 0: when the cycle is expected to end; should be after StartTime. Mandatory. */
                FinishTime = 0x0001,
                /** uint16 in relative time encoding, default 0: the time left of the cycle, updated while running; 0 otherwise. Optional. */
                RemainingTime = 0x0002,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 15.2.4.1, Table 15-6: the commands an Execution of a Command carries. 0x80..0xFF are manufacturer specific. */
            public enum CommandIdentification : byte {
                /** Start the appliance cycle. */
                Start = 0x01,
                /** Stop the appliance cycle. */
                Stop = 0x02,
                /** Pause the appliance cycle. */
                Pause = 0x03,
                /** Start superfreezing. */
                StartSuperfreezing = 0x04,
                /** Stop superfreezing. */
                StopSuperfreezing = 0x05,
                /** Start supercooling. */
                StartSupercooling = 0x06,
                /** Stop supercooling. */
                StopSupercooling = 0x07,
                /** Disable the gas. */
                DisableGas = 0x08,
                /** Enable the gas. */
                EnableGas = 0x09,
            }

            /** ZCL 15.2.4.6, Table 15-7: the power overload warnings of an energy manager. */
            public enum WarningEvent : byte {
                /** Warning 1: the total power is above the available power. */
                AboveAvailablePower = 0x00,
                /** Warning 2: the total power is above the power threshold. */
                AbovePowerThreshold = 0x01,
                /** Warning 3: the total power is back below the available power. */
                BackBelowAvailablePower = 0x02,
                /** Warning 4: the total power is back below the power threshold. */
                BackBelowPowerThreshold = 0x03,
                /** Warning 5: starting the appliance could bring the total power above the available power. */
                MayExceedAvailablePowerIfStarted = 0x04,
            }

            /** ZCL 15.2.5.1, Table 15-9: the state of the appliance. 0x80..0xFF are manufacturer specific. */
            public enum ApplianceStatus : byte {
                /** Off. */
                Off = 0x01,
                /** Stand-by. */
                StandBy = 0x02,
                /** Programmed. */
                Programmed = 0x03,
                /** Programmed and ready, waiting to start (StartTime not reached). */
                ProgrammedWaitingToStart = 0x04,
                /** Running. */
                Running = 0x05,
                /** Paused. */
                Pause = 0x06,
                /** The programmed tasks ended. */
                EndProgrammed = 0x07,
                /** In a failure state. */
                Failure = 0x08,
                /** The programmed tasks were interrupted. */
                ProgrammeInterrupted = 0x09,
                /** Idle. */
                Idle = 0x0A,
                /** Rinse hold. */
                RinseHold = 0x0B,
                /** In service. */
                Service = 0x0C,
                /** Superfreezing. */
                Superfreezing = 0x0D,
                /** Supercooling. */
                Supercooling = 0x0E,
                /** Superheating. */
                Superheating = 0x0F,
            }

            /** ZCL 15.2.5.1, Table 15-10, bits 0..3: whether the appliance accepts remote control. */
            public enum RemoteEnableFlags : byte {
                /** Remote control disabled. */
                Disabled = 0x0,
                /** Remote control and energy control enabled. */
                EnabledRemoteAndEnergyControl = 0x1,
                /** Temporarily locked or disabled. */
                TemporarilyLockedDisabled = 0x7,
                /** Remote control enabled. */
                EnabledRemoteControl = 0xF,
            }

            /** ZCL 15.2.5.1, Table 15-10, bits 4..7: the format of the Appliance Status 2 field. */
            public enum DeviceStatus2Structure : byte {
                /** Proprietary content. */
                Proprietary = 0x0,
                /** Proprietary content (second code). */
                Proprietary1 = 0x1,
                /** An IRIS symptom code: three octets for its three digits. */
                IrisSymptomCode = 0x2,
            }

            #region ZCL 15.2.5, Table 15-8: commands the appliance (server) sends.

            /** ZCL 15.2.5.1: the answer to Signal State. Over the air one octet packs the remote enable flags and the device status 2 structure. Mandatory. */
            public class SignalStateResponse {
                public const byte COMMAND_ID = 0x00;
                /** The state of the appliance. */
                ApplianceStatus appliance_status;
                /** Whether remote control is enabled. */
                RemoteEnableFlags remote_enable_flags;
                /** The format of appliance_status_2. */
                DeviceStatus2Structure device_status_2_structure;
                /** A detailed, non-standard state (3 octets, uint24), if the appliance gives one. */
                [MinMax(0, 0xFFFFFF)] uint? appliance_status_2;
            }

            /** ZCL 15.2.5.2: the state of the appliance changed; same fields as Signal State Response. Mandatory. */
            public class SignalStateNotification {
                public const byte COMMAND_ID = 0x01;
                /** The state of the appliance. */
                ApplianceStatus appliance_status;
                /** Whether remote control is enabled. */
                RemoteEnableFlags remote_enable_flags;
                /** The format of appliance_status_2. */
                DeviceStatus2Structure device_status_2_structure;
                /** A detailed, non-standard state (3 octets, uint24), if the appliance gives one. */
                [MinMax(0, 0xFFFFFF)] uint? appliance_status_2;
            }
            #endregion

            /** ZCL 15.2.4.3, Figure 15-4: one function of a Write Functions command. */
            public class ApplianceFunctionRecord {
                /** The function, that is the attribute that mirrors it. */
                ushort function_identifier;
                /** The ZCL data type of the value (ZCL 2.6.2). */
                byte function_data_type;
                /** The value, encoded as its data type says. */
                [D(255)] Binary[,,] function_data;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ApplianceControlServer` and sends the
        commands the server receives. The enums and constants of `ApplianceControlServer` are also in its code (`_<@ApplianceControlServer>`).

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
        struct ApplianceControlClient : Host, _<@ApplianceControlServer> {

            #region ZCL 15.2.4, Table 15-5: commands the appliance (server) receives.

            /** ZCL 15.2.4.1: run a command on the appliance; it then sends a Signal State Notification with its new state. Optional. */
            public class ExecutionOfACommand {
                public const byte COMMAND_ID = 0x00;
                /** The command. */
                ApplianceControlServer.CommandIdentification command_identification;
            }

            /** ZCL 15.2.4.2: ask for the state of the appliance. Answered by Signal State Response. Mandatory. */
            public class SignalState {
                public const byte COMMAND_ID = 0x01;
            }

            /**
            ZCL 15.2.4.3: set appliance functions (cycle parameters such as start or finish time). A function
            is mirrored by an attribute, which changes only once the appliance has applied it. Optional.
            */
            public class WriteFunctions {
                public const byte COMMAND_ID = 0x02;
                /** The functions to write. */
                ApplianceControlServer.ApplianceFunctionRecord[,,] functions;
            }

            /** ZCL 15.2.4.4: resume normal behaviour after an Overload Pause. Optional. */
            public class OverloadPauseResume {
                public const byte COMMAND_ID = 0x03;
            }

            /** ZCL 15.2.4.5: pause the appliance because of a power overload. Optional. */
            public class OverloadPause {
                public const byte COMMAND_ID = 0x04;
            }

            /** ZCL 15.2.4.6: an energy manager warns the appliance about the total power. Optional. */
            public class OverloadWarning {
                public const byte COMMAND_ID = 0x05;
                /** The warning (the figure gives the field 2 octets of type enum8). */
                ApplianceControlServer.WarningEvent warning_event;
            }
            #endregion
        }

        /**
        The client and the server side of the ApplianceControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ApplianceControlLink : Connects<ApplianceControlClient, ApplianceControlServer> {
            /** ZCL 15.2: Appliance Control. Left = the controller (client), right = the appliance (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(ApplianceControlClient.ExecutionOfACommand, ApplianceControlClient.SignalState, ApplianceControlClient.WriteFunctions, ApplianceControlClient.OverloadPauseResume, ApplianceControlClient.OverloadPause, ApplianceControlClient.OverloadWarning)>/*ā*/]
            [____________r<(ApplianceControlServer.SignalStateResponse, ApplianceControlServer.SignalStateNotification)>/*ÿ*/]
            struct ApplianceControlCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ApplianceControlApsDelivery : Modify<ApsDelivery>, _<(ApplianceControlClient.ExecutionOfACommand, ApplianceControlClient.SignalState, ApplianceControlClient.WriteFunctions, ApplianceControlClient.OverloadPauseResume, ApplianceControlClient.OverloadPause, ApplianceControlClient.OverloadWarning, ApplianceControlServer.SignalStateResponse, ApplianceControlServer.SignalStateNotification)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ApplianceControlZclHeader : Modify<ZclHeader>, _<(ApplianceControlClient.ExecutionOfACommand, ApplianceControlClient.SignalState, ApplianceControlClient.WriteFunctions, ApplianceControlClient.OverloadPauseResume, ApplianceControlClient.OverloadPause, ApplianceControlClient.OverloadWarning, ApplianceControlServer.SignalStateResponse, ApplianceControlServer.SignalStateNotification)> { }
    }
}
