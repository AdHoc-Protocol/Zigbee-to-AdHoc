// Zigbee Cluster Library revision 8, WindowCovering: the WindowCovering cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='WindowCoveringClient.DownClose'/>Ā             30
        <see cref='WindowCoveringClient.GoToLiftPercentage'/>ă    33
        <see cref='WindowCoveringClient.GoToLiftValue'/>Ă         32
        <see cref='WindowCoveringClient.GoToTiltPercentage'/>ą    35
        <see cref='WindowCoveringClient.GoToTiltValue'/>Ą         34
        <see cref='WindowCoveringClient.Stop'/>ā                  31
        <see cref='WindowCoveringClient.UpOpen'/>ÿ                29
        <see cref='WindowCoveringServer.Attribute'/>ć
        <see cref='WindowCoveringServer.Cluster'/>Ć
        <see cref='WindowCoveringServer.ConfigStatus'/>ĉ
        <see cref='WindowCoveringServer.Mode'/>Ċ
        <see cref='WindowCoveringServer.WindowCoveringType'/>Ĉ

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
        <see cref='ZclWindowCovering'/>řŃǳǜĎ Ňİ

        hosts
        <see cref='WindowCoveringServer'/>ÿ
        <see cref='WindowCoveringClient'/>Ā

        connections
        <see cref='WindowCoveringLink'/>ÿ

        states
        <see cref='WindowCoveringLink.WindowCoveringCluster'/>ÿ
    */
    /**
    ZCL WindowCovering. The two sides of the cluster are hosts: `WindowCoveringServer` holds the attributes and answers,
    `WindowCoveringClient` uses them; they talk over `WindowCoveringLink`. A device takes this project and runs the side it has.
    */
    public interface ZclWindowCovering : ZigbeeCore {
        /**
        ZCL 7.4: motorised window coverings (drapes, shades, blinds): lift and tilt. Open loop devices only move
        to the ends; closed loop devices know their position. The server sends no commands of its own: it
        answers with Default Response. ZCL 7.4.2.4: a scene stores CurrentPositionLiftPercentage and
        CurrentPositionTiltPercentage; recalling them moves the covering over the transition time (an open
        loop device: 0 closes, anything else opens).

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
        struct WindowCoveringServer : Host {

            /** ZCL 7.4.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0102;
            }

            /** ZCL 7.4.2.1, Tables 7-40 and 7-43. "M*": mandatory with closed loop control of that axis. */
            public enum Attribute : ushort {
                /** enum8 (WindowCoveringType), read-only, default 0, mandatory. What is controlled. */
                WindowCoveringType = 0x0000,
                /** uint16, read-only, default 0, optional. Largest lift encoder position, cm (closed loop only). */
                PhysicalClosedLimitLift = 0x0001,
                /** uint16, read-only, default 0, optional. Largest tilt encoder position, tenths of a degree (closed loop only). */
                PhysicalClosedLimitTilt = 0x0002,
                /** uint16, read-only, default 0, optional. Lift position from the top, cm (closed loop only). */
                CurrentPositionLift = 0x0003,
                /** uint16, read-only, default 0, optional. Tilt position from open, tenths of a degree (closed loop only). */
                CurrentPositionTilt = 0x0004,
                /** uint16, read-only, default 0, optional. Lift movements since installation. */
                NumberOfActuationsLift = 0x0005,
                /** uint16, read-only, default 0, optional. Tilt movements since installation. */
                NumberOfActuationsTilt = 0x0006,
                /** map8 (ConfigStatus), read-only, mandatory. Configuration and state; change it through Mode. */
                ConfigStatus = 0x0007,
                /** uint8, read/scene/report, default 0xFF, M*, 0..100. Lift position as a percentage between the installed open and closed limits. */
                CurrentPositionLiftPercentage = 0x0008,
                /** uint8, read/scene/report, default 0xFF, M*, 0..100. Tilt position as a percentage between the installed open and closed limits. */
                CurrentPositionTiltPercentage = 0x0009,
                /** uint16, read-only, default 0, M*. Open limit of the lift, cm, encoded or timed. */
                InstalledOpenLimitLift = 0x0010,
                /** uint16, read-only, default 0xFFFF, M*. Closed limit of the lift, cm. */
                InstalledClosedLimitLift = 0x0011,
                /** uint16, read-only, default 0, M*. Open limit of the tilt, tenths of a degree. */
                InstalledOpenLimitTilt = 0x0012,
                /** uint16, read-only, default 0xFFFF, M*. Closed limit of the tilt, tenths of a degree. */
                InstalledClosedLimitTilt = 0x0013,
                /** uint16, read/write, default 0, optional. Lift speed, cm/s. */
                VelocityLift = 0x0014,
                /** uint16, read/write, default 0, optional. Ramp-up time to the lift speed, tenths of a second. */
                AccelerationTimeLift = 0x0015,
                /** uint16, read/write, default 0, optional. Ramp-down time when stopping, tenths of a second. */
                DecelerationTimeLift = 0x0016,
                /** map8 (Mode), read/write, default 0b0000_0100, mandatory. Direction, calibration, maintenance and LED settings. */
                Mode = 0x0017,
                /** octstr, read/write, default "1,0x0000", optional. Intermediate lift setpoints as comma-separated ASCII: their count, then positions ("2,0x0013,0x0030"). */
                IntermediateSetpointsLift = 0x0018,
                /** octstr, read/write, default "1,0x0000", optional. Intermediate tilt setpoints, same format. */
                IntermediateSetpointsTilt = 0x0019,
            }

            /** ZCL 7.4.2.1.2, Table 7-41. */
            public enum WindowCoveringType : byte {
                /** Roller shade (lift). */
                Rollershade = 0x00,
                /** Roller shade with two motors (lift). */
                Rollershade2Motor = 0x01,
                /** Exterior roller shade (lift). */
                RollershadeExterior = 0x02,
                /** Exterior roller shade with two motors (lift). */
                RollershadeExterior2Motor = 0x03,
                /** Drapery (lift). */
                Drapery = 0x04,
                /** Awning (lift). */
                Awning = 0x05,
                /** Shutter (tilt). */
                Shutter = 0x06,
                /** Tilt blind, tilt only. */
                TiltBlindTiltOnly = 0x07,
                /** Tilt blind, lift and tilt. */
                TiltBlindLiftAndTilt = 0x08,
                /** Projector screen (lift). */
                ProjectorScreen = 0x09,
            }

            /** ZCL 7.4.2.1.2.7, Table 7-42: the ConfigStatus bitmap; when each bit changes is the vendor's choice. */
            [Flags]
            public enum ConfigStatus : byte {
                /** The covering works. */
                Operational = 0x01,
                /** The covering may transmit over the network. */
                Online = 0x02,
                /** Up/open commands are reversed to match the installation. */
                ReversalLiftCommands = 0x04,
                /** Lift is under closed loop control (clear: open loop). */
                ClosedLoopLift = 0x08,
                /** Tilt is under closed loop control. */
                ClosedLoopTilt = 0x10,
                /** Closed loop lift uses an encoder (clear: a timer). */
                EncoderLift = 0x20,
                /** Closed loop tilt uses an encoder. */
                EncoderTilt = 0x40,
            }

            /** ZCL 7.4.2.1.3.8, Table 7-44: the Mode bitmap. */
            [Flags]
            public enum Mode : byte {
                /** The motor turns the other way for up/open. */
                MotorDirectionReversed = 0x01,
                /** Calibration mode: limits are set up or learnt. */
                CalibrationMode = 0x02,
                /** Maintenance mode: the motor does not move from the network or a local switch. */
                MaintenanceMode = 0x04,
                /** Feedback LEDs are on. */
                LedFeedback = 0x08,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `WindowCoveringServer` and sends the
        commands the server receives. The enums and constants of `WindowCoveringServer` are also in its code (`_<@WindowCoveringServer>`).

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
        struct WindowCoveringClient : Host, _<@WindowCoveringServer> {

            /** ZCL 7.4.2.2.1: move to the installed open limits of lift and tilt, as fast as possible. No payload. */
            public class UpOpen {
                /** ZCL Table 7-45. */
                public const byte COMMAND_ID = 0x00;
            }

            /** ZCL 7.4.2.2.2: move to the installed closed limits, as fast as possible. No payload. */
            public class DownClose {
                /** ZCL Table 7-45. */
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 7.4.2.2.3: stop any movement. No payload. */
            public class Stop {
                /** ZCL Table 7-45. */
                public const byte COMMAND_ID = 0x02;
            }

            /** ZCL 7.4.2.2.4: move the lift to a position within the installed limits, else INVALID_VALUE. */
            public class GoToLiftValue {
                /** ZCL Table 7-45. */
                public const byte COMMAND_ID = 0x04;
                /** The lift position, cm. */
                ushort lift_value;
            }

            /**
            ZCL 7.4.2.2.5: move the lift to a percentage between the installed limits; above 100 is refused with
            INVALID_VALUE. Open loop: 0 closes, anything else opens. A tilt-only device answers
            UNSUP_COMMAND. A device has this or GoToTiltPercentage.
            */
            public class GoToLiftPercentage {
                /** ZCL Table 7-45. */
                public const byte COMMAND_ID = 0x05;
                /** 0..100. */
                byte percentage_lift_value;
            }

            /** ZCL 7.4.2.2.6: move the tilt to a position within the installed limits, else INVALID_VALUE. */
            public class GoToTiltValue {
                /** ZCL Table 7-45. */
                public const byte COMMAND_ID = 0x07;
                /** The tilt position, tenths of a degree. */
                ushort tilt_value;
            }

            /** ZCL 7.4.2.2.7: move the tilt to a percentage, with the rules of GoToLiftPercentage. */
            public class GoToTiltPercentage {
                /** ZCL Table 7-45. */
                public const byte COMMAND_ID = 0x08;
                /** 0..100. */
                byte percentage_tilt_value;
            }
        }

        /**
        The client and the server side of the WindowCovering cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface WindowCoveringLink : Connects<WindowCoveringClient, WindowCoveringServer> {
            /** ZCL 7.4: Window Covering. Every command goes from the client to the server; the server answers with Default Response only. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<(WindowCoveringClient.UpOpen, WindowCoveringClient.DownClose, WindowCoveringClient.Stop, WindowCoveringClient.GoToLiftValue, WindowCoveringClient.GoToLiftPercentage, WindowCoveringClient.GoToTiltValue, WindowCoveringClient.GoToTiltPercentage)>/*Ā*/]
            struct WindowCoveringCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class WindowCoveringApsDelivery : Modify<ApsDelivery>, _<(WindowCoveringClient.UpOpen, WindowCoveringClient.DownClose, WindowCoveringClient.Stop, WindowCoveringClient.GoToLiftValue, WindowCoveringClient.GoToLiftPercentage, WindowCoveringClient.GoToTiltValue, WindowCoveringClient.GoToTiltPercentage)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class WindowCoveringZclHeader : Modify<ZclHeader>, _<(WindowCoveringClient.UpOpen, WindowCoveringClient.DownClose, WindowCoveringClient.Stop, WindowCoveringClient.GoToLiftValue, WindowCoveringClient.GoToLiftPercentage, WindowCoveringClient.GoToTiltValue, WindowCoveringClient.GoToTiltPercentage)> { }
    }
}
