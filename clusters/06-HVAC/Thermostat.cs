// Zigbee Cluster Library revision 8, Thermostat: the Thermostat cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ThermostatClient.ClearWeeklySchedule'/>ą            34
        <see cref='ThermostatClient.GetRelayStatusLog'/>Ć              35
        <see cref='ThermostatClient.GetWeeklySchedule'/>Ą              33
        <see cref='ThermostatClient.SetpointRaiseLower'/>Ă             31
        <see cref='ThermostatClient.SetWeeklySchedule'/>ă              32
        <see cref='ThermostatServer.AcCompressorType'/>Ė
        <see cref='ThermostatServer.AcErrors'/>ė
        <see cref='ThermostatServer.AcLouverPosition'/>Ę
        <see cref='ThermostatServer.AcRefrigerantType'/>ĕ
        <see cref='ThermostatServer.AcType'/>Ĕ
        <see cref='ThermostatServer.Attribute'/>Ĉ
        <see cref='ThermostatServer.Cluster'/>ć
        <see cref='ThermostatServer.ControlSequenceOfOperation'/>ċ
        <see cref='ThermostatServer.DayOfWeek'/>Ě
        <see cref='ThermostatServer.GetRelayStatusLogResponse'/>ā      30
        <see cref='ThermostatServer.GetWeeklyScheduleResponse'/>Ā      29
        <see cref='ThermostatServer.HvacSystemTypeConfiguration'/>ĉ
        <see cref='ThermostatServer.ModeForSequence'/>ě
        <see cref='ThermostatServer.ProgrammingOperationMode'/>đ
        <see cref='ThermostatServer.RemoteSensing'/>Ċ
        <see cref='ThermostatServer.RunningState'/>Ē
        <see cref='ThermostatServer.ScheduleTransition'/>ÿ
        <see cref='ThermostatServer.SetpointChangeSource'/>ē
        <see cref='ThermostatServer.SetpointRaiseLowerMode'/>ę
        <see cref='ThermostatServer.StartOfWeek'/>ď
        <see cref='ThermostatServer.SystemMode'/>Č
        <see cref='ThermostatServer.TemperatureSetpointHold'/>Đ
        <see cref='ThermostatServer.ThermostatAlarms'/>č
        <see cref='ThermostatServer.ThermostatRunningMode'/>Ď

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
        <see cref='ZclThermostat'/>ņŃǳǜĎ ġİ

        hosts
        <see cref='ThermostatServer'/>ÿ
        <see cref='ThermostatClient'/>Ā

        connections
        <see cref='ThermostatLink'/>ÿ

        states
        <see cref='ThermostatLink.ThermostatCluster'/>ÿ
    */
    /**
    ZCL Thermostat. The two sides of the cluster are hosts: `ThermostatServer` holds the attributes and answers,
    `ThermostatClient` uses them; they talk over `ThermostatLink`. A device takes this project and runs the side it has.
    */
    public interface ZclThermostat : ZigbeeCore {
        /**
        ZCL 6.3: a thermostat. Temperatures go over the air in Celsius (6.3.1.4; the Thermostat User Interface
        Configuration cluster has the Fahrenheit conversion). The weekly schedule is optional; a device that has
        it has StartOfWeek, NumberOfWeeklyTransitions, NumberOfDailyTransitions and the Set/Get Weekly Schedule
        commands (6.3.1.5). Alarms need the Alarms cluster; remote temperature and occupancy may come from
        Temperature Measurement and Occupancy Sensing clients on the same endpoint.
        ZCL 6.3.2.6: with the Scenes cluster, a scene stores OccupiedCoolingSetpoint, OccupiedHeatingSetpoint and
        SystemMode, in this order.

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
        struct ThermostatServer : Host {

            /** ZCL 6.3.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0201;
            }

            /**
            ZCL 6.3.2.2, Tables 6-11, 6-13, 6-20, 6-25 and 6-28. Attributes 0x0400..0x0FFF are for vendors.
            "M*": a server has at least one of these (a radiator valve may have only the heating setpoint).
            Temperatures are int16 hundredths of °C, 0x954D..0x7FFF; 0x8000: invalid.
            */
            public enum Attribute : ushort {
                /** int16, read/reportable, mandatory. Measured temperature (local or remote) plus LocalTemperatureCalibration; every setpoint acts on it. */
                LocalTemperature = 0x0000,
                /** int16, read-only, optional. Outdoor temperature, local or remote. */
                OutdoorTemperature = 0x0001,
                /** map8, read-only, default 1, optional. Bit 0 set: the space is occupied. */
                Occupancy = 0x0002,
                /** int16, read-only, default 0x02BC (7 °C), optional. The manufacturer's lowest heating setpoint. */
                AbsMinHeatSetpointLimit = 0x0003,
                /** int16, read-only, default 0x0BB8 (30 °C), optional. The manufacturer's highest heating setpoint. */
                AbsMaxHeatSetpointLimit = 0x0004,
                /** int16, read-only, default 0x0640 (16 °C), optional. The manufacturer's lowest cooling setpoint. */
                AbsMinCoolSetpointLimit = 0x0005,
                /** int16, read-only, default 0x0C80 (32 °C), optional. The manufacturer's highest cooling setpoint. */
                AbsMaxCoolSetpointLimit = 0x0006,
                /** uint8, read/reportable, optional, 0..100. Cooling demand of the PI loop, percent; 0 when off or heating. */
                PICoolingDemand = 0x0007,
                /** uint8, read/reportable, optional, 0..100. Heating demand of the PI loop, percent; 0 when off or cooling. */
                PIHeatingDemand = 0x0008,
                /** map8 (HvacSystemTypeConfiguration), read (write when set by software), default 0, optional. The HVAC system controlled. */
                HvacSystemTypeConfiguration = 0x0009,
                /** int8, read/write, default 0, optional, -25..25. Offset added to the measured temperature, tenths of °C; an out-of-range write is clamped and still answered SUCCESS. */
                LocalTemperatureCalibration = 0x0010,
                /** int16, read/write/scene, default 0x0A28 (26 °C), M*. Cooling setpoint when occupied (or occupancy unknown); at least MinSetpointDeadBand above the heating one, else INVALID_VALUE. */
                OccupiedCoolingSetpoint = 0x0011,
                /** int16, read/write/scene, default 0x07D0 (20 °C), M*. Heating setpoint when occupied (or occupancy unknown). */
                OccupiedHeatingSetpoint = 0x0012,
                /** int16, read/write, default 0x0A28 (26 °C), optional. Cooling setpoint when unoccupied. */
                UnoccupiedCoolingSetpoint = 0x0013,
                /** int16, read/write, default 0x07D0 (20 °C), optional. Heating setpoint when unoccupied. */
                UnoccupiedHeatingSetpoint = 0x0014,
                /** int16, read/write, default 0x02BC (7 °C), optional. User limit for the heating setpoint, not below AbsMinHeatSetpointLimit; absent: the absolute limit. */
                MinHeatSetpointLimit = 0x0015,
                /** int16, read/write, default 0x0BB8 (30 °C), optional. User limit, not above AbsMaxHeatSetpointLimit. */
                MaxHeatSetpointLimit = 0x0016,
                /** int16, read/write, default 0x0640 (16 °C), optional. User limit, not below AbsMinCoolSetpointLimit. */
                MinCoolSetpointLimit = 0x0017,
                /** int16, read/write, default 0x0C80 (32 °C), optional. User limit, not above AbsMaxCoolSetpointLimit. */
                MaxCoolSetpointLimit = 0x0018,
                /** int8, read (write), default 0x19 (2.5 °C), optional, 0x0A..0x19. Minimum gap between heating and cooling setpoints, tenths of °C. */
                MinSetpointDeadBand = 0x0019,
                /** map8 (RemoteSensing), read/write, default 0, optional. Which values come from remote sensors. */
                RemoteSensing = 0x001A,
                /** enum8 (ControlSequenceOfOperation), read/write, default 4, mandatory. The operating environment, which limits SystemMode. */
                ControlSequenceOfOperation = 0x001B,
                /** enum8 (SystemMode), read/write/scene, default 1, mandatory. The current mode of the thermostat. */
                SystemMode = 0x001C,
                /** map8 (ThermostatAlarms), read-only, default 0, optional. Which alarms are enabled; bit n enables alarm code n. */
                AlarmMask = 0x001D,
                /** enum8 (ThermostatRunningMode), read-only, default 0, optional. Off, cool or heat: what an Auto thermostat is doing now. */
                ThermostatRunningMode = 0x001E,
                /** enum8 (StartOfWeek), read-only, optional. The first day of the weekly schedule; reading it tells whether the schedule is supported. */
                StartOfWeek = 0x0020,
                /** uint8, read-only, default 0, optional. How many weekly transitions the thermostat can store. */
                NumberOfWeeklyTransitions = 0x0021,
                /** uint8, read-only, default 0, optional. How many daily transitions the thermostat can store. */
                NumberOfDailyTransitions = 0x0022,
                /** enum8 (TemperatureSetpointHold), read/write, default 0, optional. On: keep the current setpoint until the mode changes; off: follow the schedule. */
                TemperatureSetpointHold = 0x0023,
                /** uint16, read/write, default 0xFFFF, optional, 0..0x05A0. Minutes the hold lasts; 0xFFFF: not used. */
                TemperatureSetpointHoldDuration = 0x0024,
                /** map8 (ProgrammingOperationMode), read/write/reportable, default 0, optional. How the thermostat's programming works; reported when it changes locally. */
                ThermostatProgrammingOperationMode = 0x0025,
                /** map16 (RunningState), read-only, optional. Which relays (heat, cool, fan, stages) are on. */
                ThermostatRunningState = 0x0029,
                /** enum8 (SetpointChangeSource), read-only, default 0, optional. Who or what set the current setpoint. */
                SetpointChangeSource = 0x0030,
                /** int16, read-only, default 0x8000, optional. Signed difference between the previous and the current setpoint, hundredths of °C. */
                SetpointChangeAmount = 0x0031,
                /** UTC, read-only, default 0, optional. When the setpoint change was recorded. */
                SetpointChangeSourceTimestamp = 0x0032,
                /** uint8, read/write, default 0xFF, optional. How far, in tenths of °C, the temperature may drift past an occupied setpoint before the thermostat acts; writes clamp to Min/Max with SUCCESS; 0xFF: unused. */
                OccupiedSetback = 0x0034,
                /** uint8, read-only, default 0xFF, optional. Lowest OccupiedSetback; below OccupiedSetbackMax; 0xFF: unused. */
                OccupiedSetbackMin = 0x0035,
                /** uint8, read-only, default 0xFF, optional. Highest OccupiedSetback; 0xFF: unused. */
                OccupiedSetbackMax = 0x0036,
                /** uint8, read/write, default 0xFF, optional. The unoccupied counterpart of OccupiedSetback. */
                UnoccupiedSetback = 0x0037,
                /** uint8, read-only, default 0xFF, optional. Lowest UnoccupiedSetback. */
                UnoccupiedSetbackMin = 0x0038,
                /** uint8, read-only, default 0xFF, optional. Highest UnoccupiedSetback. */
                UnoccupiedSetbackMax = 0x0039,
                /** uint8, read/write, default 0xFF, optional. When the temperature is this many tenths of °C below the heating setpoint, the thermostat switches to its strongest heating until the setpoint is met. */
                EmergencyHeatDelta = 0x003A,
                /** enum8 (AcType), read/write, default 0, optional. Kind of mini split air conditioner. */
                AcType = 0x0040,
                /** uint16, read/write, default 0, optional. Capacity of the air conditioner, in the unit of AcCapacityFormat. */
                AcCapacity = 0x0041,
                /** enum8 (AcRefrigerantType), read/write, default 0, optional. Refrigerant used. */
                AcRefrigerantType = 0x0042,
                /** enum8 (AcCompressorType), read/write, default 0, optional. Compressor class. */
                AcCompressorType = 0x0043,
                /** map32 (AcErrors), read/write, default 0, optional. Errors present, one bit each. */
                AcErrorCode = 0x0044,
                /** enum8 (AcLouverPosition), read/write, default 0, optional. Position of the louver. */
                AcLouverPosition = 0x0045,
                /** int16, read-only, optional. Coil temperature, hundredths of °C; 0x8000: invalid. */
                AcCoilTemperature = 0x0046,
                /** enum8 (AcCapacityFormat), read/write, default 0, optional. Unit of AcCapacity. */
                AcCapacityFormat = 0x0047,
            }

            /**
            ZCL 6.3.2.2.1.10, Table 6-12: the HVACSystemTypeConfiguration bitmap. Bits 0-1 are the cooling stage
            (0..2 = stage 1..3), bits 2-3 the heating stage (0..2 = stage 1..3); the masks and shifts are below.
            */
            [Flags]
            public enum HvacSystemTypeConfiguration : byte {
                /** Bits 0-1: cooling system stage minus one. */
                CoolingStageMask = 0x03,
                /** Bits 2-3: heating system stage minus one. */
                HeatingStageMask = 0x0C,
                /** Set: heat pump; clear: conventional heating. */
                HeatPump = 0x10,
                /** Set: gas or oil (O) heating fuel; clear: electric (B). */
                GasFuel = 0x20,
            }

            /** ZCL 6.3.2.2.2.11, Table 6-14: the RemoteSensing bitmap; a set bit means the value comes from a remote sensor. */
            [Flags]
            public enum RemoteSensing : byte {
                /** The local temperature is sensed remotely. */
                LocalTemperature = 0x01,
                /** The outdoor temperature is sensed remotely. */
                OutdoorTemperature = 0x02,
                /** Occupancy is sensed remotely. */
                Occupancy = 0x04,
            }

            /** ZCL 6.3.2.2.2.12, Table 6-15. Not every value must be supported. */
            public enum ControlSequenceOfOperation : byte {
                /** Cooling only: no heat or emergency mode. */
                CoolingOnly = 0x00,
                /** Cooling with reheat: no heat or emergency mode. */
                CoolingWithReheat = 0x01,
                /** Heating only: no cool or precooling mode. */
                HeatingOnly = 0x02,
                /** Heating with reheat: no cool or precooling mode. */
                HeatingWithReheat = 0x03,
                /** Cooling and heating, 4 pipes: every mode. */
                CoolingAndHeating4Pipes = 0x04,
                /** Cooling and heating, 4 pipes, with reheat: every mode. */
                CoolingAndHeating4PipesWithReheat = 0x05,
            }

            /** ZCL 6.3.2.2.2.13, Table 6-16; Table 6-17 tells how Heat, Cool and Auto compare the temperature to the setpoints. Not every value must be supported. */
            public enum SystemMode : byte {
                /** Off. */
                Off = 0x00,
                /** Heat below the heating setpoint, cool above the cooling setpoint. */
                Auto = 0x01,
                /** Cool. */
                Cool = 0x03,
                /** Heat. */
                Heat = 0x04,
                /** Emergency heating. */
                EmergencyHeating = 0x05,
                /** Precooling. */
                Precooling = 0x06,
                /** Fan only. */
                FanOnly = 0x07,
                /** Dry. */
                Dry = 0x08,
                /** Sleep. */
                Sleep = 0x09,
            }

            /** ZCL 6.3.2.2.2.14, Table 6-18: alarm codes, and the bits of AlarmMask (bit n = code n). */
            [Flags]
            public enum ThermostatAlarms : byte {
                /** Code 0: initialisation at power-up failed. */
                InitializationFailure = 0x01,
                /** Code 1: hardware failure. */
                HardwareFailure = 0x02,
                /** Code 2: self-calibration failed. */
                SelfCalibrationFailure = 0x04,
            }

            /** ZCL 6.3.2.2.2.15, Table 6.19. */
            public enum ThermostatRunningMode : byte {
                /** Off. */
                Off = 0x00,
                /** Cooling. */
                Cool = 0x03,
                /** Heating. */
                Heat = 0x04,
            }

            /** ZCL 6.3.2.2.3.1, Table 6-21. */
            public enum StartOfWeek : byte {
                /** Sunday. */
                Sunday = 0x00,
                /** Monday. */
                Monday = 0x01,
                /** Tuesday. */
                Tuesday = 0x02,
                /** Wednesday. */
                Wednesday = 0x03,
                /** Thursday. */
                Thursday = 0x04,
                /** Friday. */
                Friday = 0x05,
                /** Saturday. */
                Saturday = 0x06,
            }

            /** ZCL 6.3.2.2.3.4, Table 6-22. */
            public enum TemperatureSetpointHold : byte {
                /** Follow the schedule. */
                SetpointHoldOff = 0x00,
                /** Keep the current setpoint. */
                SetpointHoldOn = 0x01,
            }

            /** ZCL 6.3.2.2.3.6, Table 6-23: the ThermostatProgrammingOperationMode bitmap; several modes may be active at once. */
            [Flags]
            public enum ProgrammingOperationMode : byte {
                /** Set: the weekly schedule runs; clear: simple mode, the setpoint changes only by hand or remotely. The schedule is kept either way. */
                ScheduleProgramming = 0x01,
                /** Set: auto/recovery mode on. */
                AutoRecovery = 0x02,
                /** Set: economy (EnergyStar) mode on. */
                Economy = 0x04,
            }

            /** ZCL 6.3.2.2.3.7, Table 6-24: the ThermostatRunningState bitmap of relays that are on. */
            [Flags]
            public enum RunningState : ushort {
                /** Heat. */
                Heat = 0x0001,
                /** Cool. */
                Cool = 0x0002,
                /** Fan. */
                Fan = 0x0004,
                /** Second heat stage. */
                Heat2ndStage = 0x0008,
                /** Second cool stage. */
                Cool2ndStage = 0x0010,
                /** Second fan stage. */
                Fan2ndStage = 0x0020,
                /** Third fan stage. */
                Fan3rdStage = 0x0040,
            }

            /** ZCL 6.3.2.2.4.1, Table 6-26. */
            public enum SetpointChangeSource : byte {
                /** Changed by hand on the thermostat. */
                Manual = 0x00,
                /** Changed by the schedule or internal programming. */
                Schedule = 0x01,
                /** Changed from outside (a DRLC command, an attribute write). */
                External = 0x02,
            }

            /** ZCL 6.3.2.2.5.1, Table 6-29. */
            public enum AcType : byte {
                /** Unknown. */
                Unknown = 0x00,
                /** Cooling only, fixed speed. */
                CoolingFixedSpeed = 0x01,
                /** Heat pump, fixed speed. */
                HeatPumpFixedSpeed = 0x02,
                /** Cooling only, inverter. */
                CoolingInverter = 0x03,
                /** Heat pump, inverter. */
                HeatPumpInverter = 0x04,
            }

            /** ZCL 6.3.2.2.5.3, Table 6-30. */
            public enum AcRefrigerantType : byte {
                /** Unknown. */
                Unknown = 0x00,
                /** R22. */
                R22 = 0x01,
                /** R410a. */
                R410a = 0x02,
                /** R407c. */
                R407c = 0x03,
            }

            /** ZCL 6.3.2.2.5.4, Table 6-31: compressor class by the highest ambient temperature it works in. */
            public enum AcCompressorType : byte {
                /** Unknown. */
                Unknown = 0x00,
                /** T1: up to 43 °C. */
                T1 = 0x01,
                /** T2: up to 35 °C. */
                T2 = 0x02,
                /** T3: up to 52 °C. */
                T3 = 0x03,
            }

            /** ZCL 6.3.2.2.5.5, Table 6-32: the ACErrorCode bitmap. */
            [Flags]
            public enum AcErrors : uint {
                /** Compressor failure or refrigerant leak. */
                CompressorFailureOrRefrigerantLeakage = 0x0000_0001,
                /** Room temperature sensor failure. */
                RoomTemperatureSensorFailure = 0x0000_0002,
                /** Outdoor temperature sensor failure. */
                OutdoorTemperatureSensorFailure = 0x0000_0004,
                /** Indoor coil temperature sensor failure. */
                IndoorCoilTemperatureSensorFailure = 0x0000_0008,
                /** Fan failure. */
                FanFailure = 0x0000_0010,
            }

            /** ZCL 6.3.2.2.5.6, Table 6-33. */
            public enum AcLouverPosition : byte {
                /** Fully closed. */
                FullyClosed = 0x01,
                /** Fully open. */
                FullyOpen = 0x02,
                /** A quarter open. */
                QuarterOpen = 0x03,
                /** Half open. */
                HalfOpen = 0x04,
                /** Three quarters open. */
                ThreeQuartersOpen = 0x05,
            }

            /** ZCL 6.3.2.2.5.8, Table 6-34: the unit of AcCapacity; BTU per hour is the only value defined, so it is a constant. */
            public const byte AC_CAPACITY_FORMAT_BTUH = 0x00;

            /** ZCL 6.3.2.3.1.2, Table 6-36: which setpoint Setpoint Raise/Lower changes. */
            public enum SetpointRaiseLowerMode : byte {
                /** The heating setpoint. */
                Heat = 0x00,
                /** The cooling setpoint. */
                Cool = 0x01,
                /** Both. */
                Both = 0x02,
            }

            /** ZCL 6.3.2.3.2.3, Table 6-37: the days a schedule sequence applies to. */
            [Flags]
            public enum DayOfWeek : byte {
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
                /** Away or vacation. */
                AwayOrVacation = 0x80,
            }

            /** ZCL 6.3.2.3.2.4, Table 6-38: which setpoints the transitions of a sequence carry; at least one bit is set. */
            [Flags]
            public enum ModeForSequence : byte {
                /** Every transition has a heating setpoint. */
                Heat = 0x01,
                /** Every transition has a cooling setpoint. */
                Cool = 0x02,
            }

            /**
            ZCL 6.3.2.3.2: one transition of a weekly schedule. Over the air the setpoints a transition carries
            are fixed for the whole command by its Mode for Sequence; here each is optional, present exactly
            when its mode bit is set.
            */
            public class ScheduleTransition {
                /** Start of the transition, minutes after midnight (6:00 is 360). */
                ushort transition_time;
                /** Heating setpoint from that time, hundredths of °C (with ModeForSequence.Heat). */
                short? heat_set_point;
                /** Cooling setpoint from that time, hundredths of °C (with ModeForSequence.Cool). */
                short? cool_set_point;
            }

            /** ZCL 6.3.2.4.1, server to client: the answer to GetWeeklySchedule, laid out as SetWeeklySchedule. */
            public class GetWeeklyScheduleResponse {
                /** ZCL Table 6-39. */
                public const byte COMMAND_ID = 0x00;
                /** How many transitions the whole sequence has. */
                byte number_of_transitions_for_sequence;
                /** The days these transitions apply to. */
                DayOfWeek day_of_week_for_sequence;
                /** Which setpoints the transitions carry. */
                ModeForSequence mode_for_sequence;
                /** The transitions, at most 10 per command. */
                [D(10)] ScheduleTransition[,,] transitions;
            }

            /** ZCL 6.3.2.4.2, server to client: one entry of the relay status log, which the server then deletes. */
            public class GetRelayStatusLogResponse {
                /** ZCL Table 6-39. */
                public const byte COMMAND_ID = 0x01;
                /** When the entry was taken, minutes after midnight. */
                ushort time_of_day;
                /** Relays on at that time, one bit per relay; the mapping is the manufacturer's. */
                byte relay_status;
                /** Local temperature then, hundredths of °C. */
                short local_temperature;
                /** Relative humidity then, percent. */
                byte humidity_in_percentage;
                /** Target setpoint then, hundredths of °C. */
                short set_point;
                /** Entries of the log not yet read. */
                ushort unread_entries;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ThermostatServer` and sends the
        commands the server receives. The enums and constants of `ThermostatServer` are also in its code (`_<@ThermostatServer>`).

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
        struct ThermostatClient : Host, _<@ThermostatServer> {

            /** ZCL 6.3.2.3.1: raise or lower a setpoint (or both). */
            public class SetpointRaiseLower {
                /** ZCL Table 6-35. */
                public const byte COMMAND_ID = 0x00;
                /** Which setpoint. */
                ThermostatServer.SetpointRaiseLowerMode mode;
                /** Change, tenths of °C, signed. */
                sbyte amount;
            }

            /**
            ZCL 6.3.2.3.2: replace the schedule of the given days with these transitions, from now on. A schedule
            of more than 10 transitions, or one that does not fit a frame, takes several commands. The answer is a
            Default Response: INSUFFICIENT_SPACE (to the last command) when too many transitions, INVALID_VALUE
            when a setpoint is outside the absolute limits (the whole sequence is then dropped), FAILURE for
            overlapping transitions, INVALID_FIELD when several days or modes in one command are not supported.
            */
            public class SetWeeklySchedule {
                /** ZCL Table 6-35. */
                public const byte COMMAND_ID = 0x01;
                /** How many transitions the whole sequence (possibly over several commands) has. */
                byte number_of_transitions_for_sequence;
                /** The days these transitions apply to. */
                ThermostatServer.DayOfWeek day_of_week_for_sequence;
                /** Which setpoints the transitions carry. */
                ThermostatServer.ModeForSequence mode_for_sequence;
                /** The transitions, at most 10 per command. */
                [D(10)] ThermostatServer.ScheduleTransition[,,] transitions;
            }

            /** ZCL 6.3.2.3.3: ask for the schedule of some days and modes; answered by GetWeeklyScheduleResponse (INVALID_FIELD if several days or modes are not supported). */
            public class GetWeeklySchedule {
                /** ZCL Table 6-35. */
                public const byte COMMAND_ID = 0x02;
                /** The days wanted. */
                ThermostatServer.DayOfWeek days_to_return;
                /** The setpoints wanted. */
                ThermostatServer.ModeForSequence mode_to_return;
            }

            /** ZCL 6.3.2.3.4: delete every stored transition; always answered SUCCESS. No payload. */
            public class ClearWeeklySchedule {
                /** ZCL Table 6-35. */
                public const byte COMMAND_ID = 0x03;
            }

            /**
            ZCL 6.3.2.3.5: ask for the newest entry of the relay status log (stored first in first out, read last in
            first out). No payload; answered by GetRelayStatusLogResponse. When no unread entry is left the server
            repeats the last answer or makes a new entry.
            */
            public class GetRelayStatusLog {
                /** ZCL Table 6-35. */
                public const byte COMMAND_ID = 0x04;
            }
        }

        /**
        The client and the server side of the Thermostat cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ThermostatLink : Connects<ThermostatClient, ThermostatServer> {
            /** ZCL 6.3: Thermostat. The client manages the setpoints, the weekly schedule and the relay log; the server answers the Get commands. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(ThermostatClient.SetpointRaiseLower, ThermostatClient.SetWeeklySchedule, ThermostatClient.GetWeeklySchedule, ThermostatClient.ClearWeeklySchedule, ThermostatClient.GetRelayStatusLog)>/*ā*/]
            [____________r<(ThermostatServer.GetWeeklyScheduleResponse, ThermostatServer.GetRelayStatusLogResponse)>/*ÿ*/]
            struct ThermostatCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ThermostatApsDelivery : Modify<ApsDelivery>, _<(ThermostatClient.SetpointRaiseLower, ThermostatClient.SetWeeklySchedule, ThermostatClient.GetWeeklySchedule, ThermostatClient.ClearWeeklySchedule, ThermostatClient.GetRelayStatusLog, ThermostatServer.GetWeeklyScheduleResponse, ThermostatServer.GetRelayStatusLogResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ThermostatZclHeader : Modify<ZclHeader>, _<(ThermostatClient.SetpointRaiseLower, ThermostatClient.SetWeeklySchedule, ThermostatClient.GetWeeklySchedule, ThermostatClient.ClearWeeklySchedule, ThermostatClient.GetRelayStatusLog, ThermostatServer.GetWeeklyScheduleResponse, ThermostatServer.GetRelayStatusLogResponse)> { }
    }
}
