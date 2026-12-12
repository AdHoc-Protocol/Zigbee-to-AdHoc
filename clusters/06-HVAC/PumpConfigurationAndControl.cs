// Zigbee Cluster Library revision 8, PumpConfigurationAndControl: the PumpConfigurationAndControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PumpConfigurationAndControlServer.Attribute'/>Ā
        <see cref='PumpConfigurationAndControlServer.Cluster'/>ÿ
        <see cref='PumpConfigurationAndControlServer.ControlMode'/>ă
        <see cref='PumpConfigurationAndControlServer.OperationMode'/>Ă
        <see cref='PumpConfigurationAndControlServer.PumpAlarms'/>Ą
        <see cref='PumpConfigurationAndControlServer.PumpStatus'/>ā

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
        <see cref='ZclPumpConfigurationAndControl'/>ıŃǳǜĎ Ƿį

        hosts
        <see cref='PumpConfigurationAndControlServer'/>ÿ
        <see cref='PumpConfigurationAndControlClient'/>Ā

        connections
        <see cref='PumpConfigurationAndControlLink'/>ÿ

        states
        <see cref='PumpConfigurationAndControlLink.PumpConfigurationAndControlCluster'/>ÿ
    */
    /**
    ZCL PumpConfigurationAndControl. The two sides of the cluster are hosts: `PumpConfigurationAndControlServer` holds the attributes and answers,
    `PumpConfigurationAndControlClient` uses them; they talk over `PumpConfigurationAndControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPumpConfigurationAndControl : ZigbeeCore {
        /**
        ZCL 6.2: setup and status of a pump. The pump's speed and setpoint are not here: On/Off and Level Control
        drive them. Remote Pressure, Flow and Temperature Measurement sensors may feed the regulation; alarms
        need the Alarms cluster on the same endpoint. No commands.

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
        struct PumpConfigurationAndControlServer : Host {

            /** ZCL 6.2.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0200;
            }

            /**
            ZCL 6.2.2.2, Tables 6-3, 6-4 and 6-6. Pressures are tenths of a kPa (0x8000: invalid), speeds RPM
            (0xFFFF: invalid), flows tenths of m³/h (0xFFFF: invalid), temperatures hundredths of °C (0x8000:
            invalid). The 0x000x limits are set by the manufacturer.
            */
            public enum Attribute : ushort {
                /** int16, read-only, mandatory. The highest pressure the pump can reach, whatever the mode. */
                MaxPressure = 0x0000,
                /** uint16, read-only, mandatory. The highest speed the pump can reach. */
                MaxSpeed = 0x0001,
                /** uint16, read-only, mandatory. The highest flow the pump can reach. */
                MaxFlow = 0x0002,
                /** int16, read-only, optional. Lowest pressure in the constant pressure control mode. */
                MinConstPressure = 0x0003,
                /** int16, read-only, optional. Highest pressure in the constant pressure control mode. */
                MaxConstPressure = 0x0004,
                /** int16, read-only, optional. Lowest compensated pressure in the proportional pressure control mode. */
                MinCompPressure = 0x0005,
                /** int16, read-only, optional. Highest compensated pressure in the proportional pressure control mode. */
                MaxCompPressure = 0x0006,
                /** uint16, read-only, optional. Lowest speed in the constant speed control mode. */
                MinConstSpeed = 0x0007,
                /** uint16, read-only, optional. Highest speed in the constant speed control mode. */
                MaxConstSpeed = 0x0008,
                /** uint16, read-only, optional. Lowest flow in the constant flow control mode. */
                MinConstFlow = 0x0009,
                /** uint16, read-only, optional. Highest flow in the constant flow control mode. */
                MaxConstFlow = 0x000A,
                /** int16, read-only, optional. Lowest temperature kept in the constant temperature control mode. */
                MinConstTemp = 0x000B,
                /** int16, read-only, optional, at least MinConstTemp. Highest temperature kept in the constant temperature control mode. */
                MaxConstTemp = 0x000C,
                /** map16 (PumpStatus), read/reportable, optional. What the pump is doing and which faults are present. */
                PumpStatus = 0x0010,
                /** enum8 (OperationMode), read-only, mandatory. The operation mode in force: OperationMode unless overridden locally. */
                EffectiveOperationMode = 0x0011,
                /** enum8 (ControlMode), read-only, mandatory. The control mode in force: ControlMode, unless a remote sensor imposes its own mode. */
                EffectiveControlMode = 0x0012,
                /** int16, read/reportable, mandatory, 0..0x7FFF. Actual capacity as a share of the effective maximum setpoint, in 0.005 % steps; 0x8000: invalid. */
                Capacity = 0x0013,
                /** uint16, read-only, optional. Actual speed, RPM; 0xFFFF: invalid. */
                Speed = 0x0014,
                /** uint24, read/write, default 0, optional. Hours the motor has run, rolling over to 0; writable after maintenance; 0xFFFFFF: unknown. */
                LifetimeRunningHours = 0x0015,
                /** uint24, read-only, optional. Actual power drawn, watts; 0xFFFFFF: unknown. */
                Power = 0x0016,
                /** uint32, read/write, default 0, optional. Energy used over the pump's life, kWh, rolling over to 0; 0xFFFFFFFF: unknown. */
                LifetimeEnergyConsumed = 0x0017,
                /** enum8 (OperationMode), read/write, default 0, mandatory. The operation mode asked for; may change while the pump runs. */
                OperationMode = 0x0020,
                /** enum8 (ControlMode), read/write, default 0, optional. The control mode asked for, used in Normal operation without a remote sensor. */
                ControlMode = 0x0021,
                /** map16 (PumpAlarms), read-only, optional. Which alarms are enabled; bit n enables alarm code n. */
                AlarmMask = 0x0022,
            }

            /** ZCL 6.2.2.2.2.1, Table 6-5: the PumpStatus bitmap. */
            [Flags]
            public enum PumpStatus : ushort {
                /** A fault of the pump itself (alarm codes 6..13). */
                DeviceFault = 0x0001,
                /** A fault of its supply (alarm codes 0..5 or 13). */
                SupplyFault = 0x0002,
                /** The setpoint is too low to reach. */
                SpeedLow = 0x0004,
                /** The setpoint is too high to reach. */
                SpeedHigh = 0x0008,
                /** The pump is under local control. */
                LocalOverride = 0x0010,
                /** The pump is running. */
                Running = 0x0020,
                /** A remote pressure sensor regulates the pump (constant pressure; setpoint as a share of the sensor's range). */
                RemotePressure = 0x0040,
                /** A remote flow sensor regulates the pump (constant flow). */
                RemoteFlow = 0x0080,
                /** A remote temperature sensor regulates the pump (constant temperature). */
                RemoteTemperature = 0x0100,
            }

            /** ZCL 6.2.2.2.3.1, Table 6-7. Maximum, Minimum and Local take precedence over the control mode (Figure 6-3). */
            public enum OperationMode : byte {
                /** Run to a setpoint (0..100 %, e.g. from Level Control), regulated by a remote sensor or by ControlMode. */
                Normal = 0,
                /** Run at the lowest speed that does not stop the pump. */
                Minimum = 1,
                /** Run at the highest speed. */
                Maximum = 2,
                /** Run on the pump's local settings. */
                Local = 3,
            }

            /** ZCL 6.2.2.2.3.2, Table 6-8: how the setpoint is read. */
            public enum ControlMode : byte {
                /** Constant speed; setpoint as a share of MaxSpeed. */
                ConstantSpeed = 0,
                /** Constant differential pressure; setpoint as a share of the pressure sensor's range (internal: Min/MaxConstPressure). */
                ConstantPressure = 1,
                /** Pressure lowered with the flow; setpoint as a share of Min/MaxCompPressure. */
                ProportionalPressure = 2,
                /** Constant flow; setpoint as a share of the flow sensor's range (internal: Min/MaxConstFlow). */
                ConstantFlow = 3,
                /** Constant temperature; setpoint as a share of the temperature sensor's range (internal: Min/MaxConstTemp). */
                ConstantTemperature = 5,
                /** The pump optimises itself for comfort and energy; it is stopped by a setpoint of 0 or by On/Off. */
                Automatic = 7,
            }

            /** ZCL 6.2.2.2.3.3, Table 6-9: alarm codes, and the bits of AlarmMask (bit n = code n). */
            [Flags]
            public enum PumpAlarms : ushort {
                /** Code 0: supply voltage too low. */
                SupplyVoltageTooLow = 0x0001,
                /** Code 1: supply voltage too high. */
                SupplyVoltageTooHigh = 0x0002,
                /** Code 2: a power phase is missing. */
                PowerMissingPhase = 0x0004,
                /** Code 3: system pressure too low. */
                SystemPressureTooLow = 0x0008,
                /** Code 4: system pressure too high. */
                SystemPressureTooHigh = 0x0010,
                /** Code 5: the pump runs dry. */
                DryRunning = 0x0020,
                /** Code 6: motor temperature too high. */
                MotorTemperatureTooHigh = 0x0040,
                /** Code 7: fatal failure of the motor. */
                PumpMotorFatalFailure = 0x0080,
                /** Code 8: electronics temperature too high. */
                ElectronicTemperatureTooHigh = 0x0100,
                /** Code 9: the pump is blocked. */
                PumpBlocked = 0x0200,
                /** Code 10: a sensor failed. */
                SensorFailure = 0x0400,
                /** Code 11: non-fatal failure of the electronics. */
                ElectronicNonFatalFailure = 0x0800,
                /** Code 12: fatal failure of the electronics. */
                ElectronicFatalFailure = 0x1000,
                /** Code 13: general fault. */
                GeneralFault = 0x2000,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PumpConfigurationAndControlServer` and sends the
        commands the server receives. The enums and constants of `PumpConfigurationAndControlServer` are also in its code (`_<@PumpConfigurationAndControlServer>`).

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
        struct PumpConfigurationAndControlClient : Host, _<@PumpConfigurationAndControlServer> {
        }

        /**
        The client and the server side of the PumpConfigurationAndControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PumpConfigurationAndControlLink : Connects<PumpConfigurationAndControlClient, PumpConfigurationAndControlServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct PumpConfigurationAndControlCluster { }
        }
    }
}
