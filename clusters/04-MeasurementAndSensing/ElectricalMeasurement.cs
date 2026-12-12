// Zigbee Cluster Library revision 8, ElectricalMeasurement: the ElectricalMeasurement cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ElectricalMeasurementClient.GetMeasurementProfile'/>Ă            32
        <see cref='ElectricalMeasurementClient.GetProfileInfo'/>ā                   31
        <see cref='ElectricalMeasurementServer.AcAlarms'/>ć
        <see cref='ElectricalMeasurementServer.Attribute'/>Ą
        <see cref='ElectricalMeasurementServer.Cluster'/>ă
        <see cref='ElectricalMeasurementServer.DcOverloadAlarms'/>Ć
        <see cref='ElectricalMeasurementServer.GetMeasurementProfileResponse'/>Ā    30
        <see cref='ElectricalMeasurementServer.GetProfileInfoResponse'/>ÿ           29
        <see cref='ElectricalMeasurementServer.MeasurementTypes'/>ą
        <see cref='ElectricalMeasurementServer.ProfileIntervalPeriod'/>Ĉ
        <see cref='ElectricalMeasurementServer.ProfileStatus'/>ĉ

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
        <see cref='ZclElectricalMeasurement'/>ǀłǳǜĎ ĕį

        hosts
        <see cref='ElectricalMeasurementServer'/>ÿ
        <see cref='ElectricalMeasurementClient'/>Ā

        connections
        <see cref='ElectricalMeasurementLink'/>ÿ

        states
        <see cref='ElectricalMeasurementLink.ElectricalMeasurementCluster'/>ÿ
    */
    /**
    ZCL ElectricalMeasurement. The two sides of the cluster are hosts: `ElectricalMeasurementServer` holds the attributes and answers,
    `ElectricalMeasurementClient` uses them; they talk over `ElectricalMeasurementLink`. A device takes this project and runs the side it has.
    */
    public interface ZclElectricalMeasurement : ZigbeeCore {
        /**
        ZCL 4.9: electrical properties measured by the device (per endpoint: an outlet of a power strip, for
        example). Most values have a multiplier and a divisor attribute; a device that has one of the pair has
        both, and a device with a measured value has its pair. Alarms need the Alarms cluster on the same
        endpoint.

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
        struct ElectricalMeasurementServer : Host {

            /** ZCL 4.9.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0B04;
            }

            /**
            ZCL 4.9.2.2, Tables 4-29 to 4-40. Every attribute is optional except MeasurementType. A measured value
            that cannot be measured reads as 0x8000 (signed) or 0xFFFF (unsigned); a Min or Max attribute reads
            so after a reset until a measurement is made. Multipliers and divisors are never 0.
            */
            public enum Attribute : ushort {
                /** map32 (MeasurementTypes), read-only, default 0, mandatory. What the device can measure; a client uses it to know which attributes exist. */
                MeasurementType = 0x0000,

                /** int16, read/reportable. Last DC voltage, volts (scaled by DCVoltageMultiplier/Divisor). */
                DcVoltage = 0x0100,
                /** int16, read-only. Lowest DC voltage measured. */
                DcVoltageMin = 0x0101,
                /** int16, read-only. Highest DC voltage measured. */
                DcVoltageMax = 0x0102,
                /** int16, read/reportable. Last DC current, amperes. */
                DcCurrent = 0x0103,
                /** int16, read-only. Lowest DC current measured. */
                DcCurrentMin = 0x0104,
                /** int16, read-only. Highest DC current measured. */
                DcCurrentMax = 0x0105,
                /** int16, read/reportable. Last DC power, watts. */
                DcPower = 0x0106,
                /** int16, read-only. Lowest DC power measured. */
                DcPowerMin = 0x0107,
                /** int16, read-only. Highest DC power measured. */
                DcPowerMax = 0x0108,

                /** uint16, read/reportable, default 1. Multiplier of the DC voltage attributes. */
                DcVoltageMultiplier = 0x0200,
                /** uint16, read/reportable, default 1. Divisor of the DC voltage attributes. */
                DcVoltageDivisor = 0x0201,
                /** uint16, read/reportable, default 1. Multiplier of the DC current attributes. */
                DcCurrentMultiplier = 0x0202,
                /** uint16, read/reportable, default 1. Divisor of the DC current attributes. */
                DcCurrentDivisor = 0x0203,
                /** uint16, read/reportable, default 1. Multiplier of the DC power attributes. */
                DcPowerMultiplier = 0x0204,
                /** uint16, read/reportable, default 1. Divisor of the DC power attributes. */
                DcPowerDivisor = 0x0205,

                /** uint16, read/reportable, default 0xFFFF. Last AC frequency, hertz. */
                AcFrequency = 0x0300,
                /** uint16, read-only, default 0xFFFF. Lowest AC frequency measured. */
                AcFrequencyMin = 0x0301,
                /** uint16, read-only, default 0xFFFF. Highest AC frequency measured. */
                AcFrequencyMax = 0x0302,
                /** uint16, read/reportable, default 0xFFFF. Magnitude of the AC neutral current, amperes, usually derived from the phase currents. */
                NeutralCurrent = 0x0303,
                /** int32 (24-bit range), read/reportable. Net active power demand, kW; positive: delivered to the premises, negative: received from them. */
                TotalActivePower = 0x0304,
                /** int32 (24-bit range), read/reportable. Net reactive power demand, kVAr; sign as for TotalActivePower. */
                TotalReactivePower = 0x0305,
                /** uint32 (24-bit range), read/reportable. Net apparent power demand, kVA. */
                TotalApparentPower = 0x0306,
                /** int16, read/reportable, default 0x8000. 1st harmonic current, in 10^HarmonicCurrentMultiplier A. */
                Measured1stHarmonicCurrent = 0x0307,
                /** int16, read/reportable, default 0x8000. 3rd harmonic current. */
                Measured3rdHarmonicCurrent = 0x0308,
                /** int16, read/reportable, default 0x8000. 5th harmonic current. */
                Measured5thHarmonicCurrent = 0x0309,
                /** int16, read/reportable, default 0x8000. 7th harmonic current. */
                Measured7thHarmonicCurrent = 0x030A,
                /** int16, read/reportable, default 0x8000. 9th harmonic current. */
                Measured9thHarmonicCurrent = 0x030B,
                /** int16, read/reportable, default 0x8000. 11th harmonic current. */
                Measured11thHarmonicCurrent = 0x030C,
                /** int16, read/reportable, default 0x8000. Phase of the 1st harmonic current, in 10^PhaseHarmonicCurrentMultiplier degrees; positive: leading, negative: lagging. */
                MeasuredPhase1stHarmonicCurrent = 0x030D,
                /** int16, read/reportable, default 0x8000. Phase of the 3rd harmonic current. */
                MeasuredPhase3rdHarmonicCurrent = 0x030E,
                /** int16, read/reportable, default 0x8000. Phase of the 5th harmonic current. */
                MeasuredPhase5thHarmonicCurrent = 0x030F,
                /** int16, read/reportable, default 0x8000. Phase of the 7th harmonic current. */
                MeasuredPhase7thHarmonicCurrent = 0x0310,
                /** int16, read/reportable, default 0x8000. Phase of the 9th harmonic current. */
                MeasuredPhase9thHarmonicCurrent = 0x0311,
                /** int16, read/reportable, default 0x8000. Phase of the 11th harmonic current. */
                MeasuredPhase11thHarmonicCurrent = 0x0312,

                /** uint16, read/reportable, default 1. Multiplier of the AC frequency attributes. */
                AcFrequencyMultiplier = 0x0400,
                /** uint16, read/reportable, default 1. Divisor of the AC frequency attributes. */
                AcFrequencyDivisor = 0x0401,
                /** uint32 (24-bit range), read/reportable, default 1. Multiplier of every power and demand value. */
                PowerMultiplier = 0x0402,
                /** uint32 (24-bit range), read/reportable, default 1. Divisor of every power and demand value. */
                PowerDivisor = 0x0403,
                /** int8, read/reportable, default 0, -127..127. Power of ten of the unit of the harmonic currents. */
                HarmonicCurrentMultiplier = 0x0404,
                /** int8, read/reportable, default 0, -127..127. Power of ten of the unit of the harmonic current phases. */
                PhaseHarmonicCurrentMultiplier = 0x0405,

                /** uint16, read/reportable, default 0xFFFF. Single phase or phase A: AC line current (root of active² + reactive²), amperes. */
                LineCurrent = 0x0501,
                /** int16, read/reportable, default 0x8000. Active (resistive) current; positive: delivered to the premises. */
                ActiveCurrent = 0x0502,
                /** int16, read/reportable, default 0x8000. Reactive current; positive: delivered to the premises. */
                ReactiveCurrent = 0x0503,
                /** uint16, read/reportable, default 0xFFFF. RMS voltage (scaled by ACVoltageMultiplier/Divisor). */
                RmsVoltage = 0x0505,
                /** uint16, read-only, default 0xFFFF. Lowest RMS voltage measured. */
                RmsVoltageMin = 0x0506,
                /** uint16, read-only, default 0xFFFF. Highest RMS voltage measured. */
                RmsVoltageMax = 0x0507,
                /** uint16, read/reportable, default 0xFFFF. RMS current (scaled by ACCurrentMultiplier/Divisor). */
                RmsCurrent = 0x0508,
                /** uint16, read-only, default 0xFFFF. Lowest RMS current measured. */
                RmsCurrentMin = 0x0509,
                /** uint16, read-only, default 0xFFFF. Highest RMS current measured. */
                RmsCurrentMax = 0x050A,
                /** int16, read/reportable, default 0x8000. Active power, watts (scaled by ACPowerMultiplier/Divisor); positive: delivered to the premises. */
                ActivePower = 0x050B,
                /** int16, read-only, default 0x8000. Lowest active power measured. */
                ActivePowerMin = 0x050C,
                /** int16, read-only, default 0x8000. Highest active power measured. */
                ActivePowerMax = 0x050D,
                /** int16, read/reportable, default 0x8000. Reactive power, VAr. */
                ReactivePower = 0x050E,
                /** uint16, read/reportable, default 0xFFFF. Apparent power, VA. */
                ApparentPower = 0x050F,
                /** int8, read-only, default 0, -100..100. Power factor in hundredths. */
                PowerFactor = 0x0510,
                /** uint16, read/write, default 0. Seconds over which the RMS voltage is averaged. */
                AverageRmsVoltageMeasurementPeriod = 0x0511,
                /** uint16, read/write, default 0. How many times the averaged RMS voltage went above AverageRMSOverVoltage. */
                AverageRmsOverVoltageCounter = 0x0512,
                /** uint16, read/write, default 0. How many times the averaged RMS voltage went below AverageRMSUnderVoltage. */
                AverageRmsUnderVoltageCounter = 0x0513,
                /** uint16, read/write, default 0. Seconds the RMS voltage must stay above RMSExtremeOverVoltage to count as an event. */
                RmsExtremeOverVoltagePeriod = 0x0514,
                /** uint16, read/write, default 0. Seconds the RMS voltage must stay below RMSExtremeUnderVoltage to count as an event. */
                RmsExtremeUnderVoltagePeriod = 0x0515,
                /** uint16, read/write, default 0. Seconds the RMS voltage must stay below RMSVoltageSag to count as a sag. */
                RmsVoltageSagPeriod = 0x0516,
                /** uint16, read/write, default 0. Seconds the RMS voltage must stay above RMSVoltageSwell to count as a swell. */
                RmsVoltageSwellPeriod = 0x0517,

                /** uint16, read/reportable, default 1. Multiplier of the AC voltage attributes. */
                AcVoltageMultiplier = 0x0600,
                /** uint16, read/reportable, default 1. Divisor of the AC voltage attributes. */
                AcVoltageDivisor = 0x0601,
                /** uint16, read/reportable, default 1. Multiplier of the AC current attributes. */
                AcCurrentMultiplier = 0x0602,
                /** uint16, read/reportable, default 1. Divisor of the AC current attributes. */
                AcCurrentDivisor = 0x0603,
                /** uint16, read/reportable, default 1. Multiplier of the AC power attributes. */
                AcPowerMultiplier = 0x0604,
                /** uint16, read/reportable, default 1. Divisor of the AC power attributes. */
                AcPowerDivisor = 0x0605,

                /** map8 (DcOverloadAlarms), read/write, default 0. The DC alarms that may be raised. */
                DcOverloadAlarmsMask = 0x0700,
                /** int16, read-only. Manufacturer threshold: the highest output voltage the device supports. */
                DcVoltageOverload = 0x0701,
                /** int16, read-only. Manufacturer threshold: the highest output current the device supports. */
                DcCurrentOverload = 0x0702,

                /** map16 (AcAlarms), read/write, default 0. The AC alarms that may be raised. */
                AcAlarmsMask = 0x0800,
                /** int16, read-only. Manufacturer threshold: highest RMS output voltage. */
                AcVoltageOverload = 0x0801,
                /** int16, read-only. Manufacturer threshold: highest RMS output current. */
                AcCurrentOverload = 0x0802,
                /** int16, read-only. Manufacturer threshold: highest active power (scaled by ACPowerMultiplier/Divisor). */
                AcActivePowerOverload = 0x0803,
                /** int16, read-only. Manufacturer threshold: highest reactive power (scaled by ACPowerMultiplier/Divisor). */
                AcReactivePowerOverload = 0x0804,
                /** int16, read-only. Averaged RMS voltage above which an over-voltage is counted (scaled by ACVoltageMultiplier/Divisor). */
                AverageRmsOverVoltage = 0x0805,
                /** int16, read-only. Averaged RMS voltage below which an under-voltage is counted. */
                AverageRmsUnderVoltage = 0x0806,
                /** int16, read/write. RMS voltage above which an extreme over-voltage is raised. */
                RmsExtremeOverVoltage = 0x0807,
                /** int16, read/write. RMS voltage below which an extreme under-voltage is raised. */
                RmsExtremeUnderVoltage = 0x0808,
                /** int16, read/write. RMS voltage below which a sag is raised. */
                RmsVoltageSag = 0x0809,
                /** int16, read/write. RMS voltage above which a swell is raised. */
                RmsVoltageSwell = 0x080A,

                /** Phase B counterpart of LineCurrent (Table 4-39: phase B repeats 0x0501..0x0517 at 0x0901..0x0917). */
                LineCurrentPhB = 0x0901,
                /** Phase B counterpart of ActiveCurrent. */
                ActiveCurrentPhB = 0x0902,
                /** Phase B counterpart of ReactiveCurrent. */
                ReactiveCurrentPhB = 0x0903,
                /** Phase B counterpart of RmsVoltage. */
                RmsVoltagePhB = 0x0905,
                /** Phase B counterpart of RmsVoltageMin. */
                RmsVoltageMinPhB = 0x0906,
                /** Phase B counterpart of RmsVoltageMax. */
                RmsVoltageMaxPhB = 0x0907,
                /** Phase B counterpart of RmsCurrent. */
                RmsCurrentPhB = 0x0908,
                /** Phase B counterpart of RmsCurrentMin. */
                RmsCurrentMinPhB = 0x0909,
                /** Phase B counterpart of RmsCurrentMax. */
                RmsCurrentMaxPhB = 0x090A,
                /** Phase B counterpart of ActivePower. */
                ActivePowerPhB = 0x090B,
                /** Phase B counterpart of ActivePowerMin. */
                ActivePowerMinPhB = 0x090C,
                /** Phase B counterpart of ActivePowerMax. */
                ActivePowerMaxPhB = 0x090D,
                /** Phase B counterpart of ReactivePower. */
                ReactivePowerPhB = 0x090E,
                /** Phase B counterpart of ApparentPower. */
                ApparentPowerPhB = 0x090F,
                /** Phase B counterpart of PowerFactor. */
                PowerFactorPhB = 0x0910,
                /** Phase B counterpart of AverageRmsVoltageMeasurementPeriod. */
                AverageRmsVoltageMeasurementPeriodPhB = 0x0911,
                /** Phase B counterpart of AverageRmsOverVoltageCounter. */
                AverageRmsOverVoltageCounterPhB = 0x0912,
                /** Phase B counterpart of AverageRmsUnderVoltageCounter. */
                AverageRmsUnderVoltageCounterPhB = 0x0913,
                /** Phase B counterpart of RmsExtremeOverVoltagePeriod. */
                RmsExtremeOverVoltagePeriodPhB = 0x0914,
                /** Phase B counterpart of RmsExtremeUnderVoltagePeriod. */
                RmsExtremeUnderVoltagePeriodPhB = 0x0915,
                /** Phase B counterpart of RmsVoltageSagPeriod. */
                RmsVoltageSagPeriodPhB = 0x0916,
                /** Phase B counterpart of RmsVoltageSwellPeriod. */
                RmsVoltageSwellPeriodPhB = 0x0917,

                /** Phase C counterpart of LineCurrent (Table 4-40: phase C repeats 0x0501..0x0517 at 0x0A01..0x0A17). */
                LineCurrentPhC = 0x0A01,
                /** Phase C counterpart of ActiveCurrent. */
                ActiveCurrentPhC = 0x0A02,
                /** Phase C counterpart of ReactiveCurrent. */
                ReactiveCurrentPhC = 0x0A03,
                /** Phase C counterpart of RmsVoltage. */
                RmsVoltagePhC = 0x0A05,
                /** Phase C counterpart of RmsVoltageMin. */
                RmsVoltageMinPhC = 0x0A06,
                /** Phase C counterpart of RmsVoltageMax. */
                RmsVoltageMaxPhC = 0x0A07,
                /** Phase C counterpart of RmsCurrent. */
                RmsCurrentPhC = 0x0A08,
                /** Phase C counterpart of RmsCurrentMin. */
                RmsCurrentMinPhC = 0x0A09,
                /** Phase C counterpart of RmsCurrentMax. */
                RmsCurrentMaxPhC = 0x0A0A,
                /** Phase C counterpart of ActivePower. */
                ActivePowerPhC = 0x0A0B,
                /** Phase C counterpart of ActivePowerMin. */
                ActivePowerMinPhC = 0x0A0C,
                /** Phase C counterpart of ActivePowerMax. */
                ActivePowerMaxPhC = 0x0A0D,
                /** Phase C counterpart of ReactivePower. */
                ReactivePowerPhC = 0x0A0E,
                /** Phase C counterpart of ApparentPower. */
                ApparentPowerPhC = 0x0A0F,
                /** Phase C counterpart of PowerFactor. */
                PowerFactorPhC = 0x0A10,
                /** Phase C counterpart of AverageRmsVoltageMeasurementPeriod. */
                AverageRmsVoltageMeasurementPeriodPhC = 0x0A11,
                /** Phase C counterpart of AverageRmsOverVoltageCounter. */
                AverageRmsOverVoltageCounterPhC = 0x0A12,
                /** Phase C counterpart of AverageRmsUnderVoltageCounter. */
                AverageRmsUnderVoltageCounterPhC = 0x0A13,
                /** Phase C counterpart of RmsExtremeOverVoltagePeriod. */
                RmsExtremeOverVoltagePeriodPhC = 0x0A14,
                /** Phase C counterpart of RmsExtremeUnderVoltagePeriod. */
                RmsExtremeUnderVoltagePeriodPhC = 0x0A15,
                /** Phase C counterpart of RmsVoltageSagPeriod. */
                RmsVoltageSagPeriodPhC = 0x0A16,
                /** Phase C counterpart of RmsVoltageSwellPeriod. */
                RmsVoltageSwellPeriodPhC = 0x0A17,
            }

            /** ZCL 4.9.2.2.1.1, Table 4-30: the MeasurementType bitmap. */
            [Flags]
            public enum MeasurementTypes : uint {
                /** AC active power. */
                ActiveAc = 0x0000_0001,
                /** AC reactive power. */
                ReactiveAc = 0x0000_0002,
                /** AC apparent power. */
                ApparentAc = 0x0000_0004,
                /** Phase A. */
                PhaseA = 0x0000_0008,
                /** Phase B. */
                PhaseB = 0x0000_0010,
                /** Phase C. */
                PhaseC = 0x0000_0020,
                /** DC. */
                Dc = 0x0000_0040,
                /** Harmonics. */
                Harmonics = 0x0000_0080,
                /** Power quality. */
                PowerQuality = 0x0000_0100,
            }

            /** ZCL 4.9.2.2.8.1, Figure 4-4: the DcOverloadAlarmsMask bitmap. */
            [Flags]
            public enum DcOverloadAlarms : byte {
                /** Voltage overload. */
                VoltageOverload = 0x01,
                /** Current overload. */
                CurrentOverload = 0x02,
            }

            /** ZCL 4.9.2.2.9.1, Figure 4-5: the AcAlarmsMask bitmap. */
            [Flags]
            public enum AcAlarms : ushort {
                /** Voltage overload. */
                VoltageOverload = 0x0001,
                /** Current overload. */
                CurrentOverload = 0x0002,
                /** Active power overload. */
                ActivePowerOverload = 0x0004,
                /** Reactive power overload. */
                ReactivePowerOverload = 0x0008,
                /** Averaged RMS over-voltage. */
                AverageRmsOverVoltage = 0x0010,
                /** Averaged RMS under-voltage. */
                AverageRmsUnderVoltage = 0x0020,
                /** Extreme RMS over-voltage. */
                RmsExtremeOverVoltage = 0x0040,
                /** Extreme RMS under-voltage. */
                RmsExtremeUnderVoltage = 0x0080,
                /** RMS voltage sag. */
                RmsVoltageSag = 0x0100,
                /** RMS voltage swell. */
                RmsVoltageSwell = 0x0200,
            }

            /** ZCL 4.9.2.3.1.1, Figure 4-7: the length of one profiling interval. */
            public enum ProfileIntervalPeriod : byte {
                /** One day. */
                Daily = 0,
                /** 60 minutes. */
                Minutes60 = 1,
                /** 30 minutes. */
                Minutes30 = 2,
                /** 15 minutes. */
                Minutes15 = 3,
                /** 10 minutes. */
                Minutes10 = 4,
                /** 7.5 minutes. */
                Minutes7p5 = 5,
                /** 5 minutes. */
                Minutes5 = 6,
                /** 2.5 minutes. */
                Minutes2p5 = 7,
            }

            /** ZCL 4.9.2.3.1.3.1, Table 4-42: the outcome of Get Measurement Profile. */
            public enum ProfileStatus : byte {
                /** The intervals follow. */
                Success = 0x00,
                /** The attribute is not profiled. */
                AttributeProfileNotSupported = 0x01,
                /** The start time is not valid. */
                InvalidStartTime = 0x02,
                /** More intervals were asked for than can be returned. */
                MoreIntervalsRequestedThanCanBeReturned = 0x03,
                /** No interval is available for that time. */
                NoIntervalsAvailable = 0x04,
            }

            /** ZCL 4.9.2.3.1.1, server to client: the answer to GetProfileInfo. */
            public class GetProfileInfoResponse {
                /** ZCL Table 4-41. */
                public const byte COMMAND_ID = 0x00;
                /** How many profiles the device supports. */
                byte profile_count;
                /** The length of one interval. */
                ProfileIntervalPeriod profile_interval_period;
                /** The most intervals one GetMeasurementProfileResponse can carry (it must fit the fragmentation size agreed by the devices, 128 octets by default). */
                byte max_number_of_intervals;
                /** The attributes being profiled. */
                ushort[] list_of_attributes;
            }

            /** ZCL 4.9.2.3.1.3, server to client: the answer to GetMeasurementProfile. */
            public class GetMeasurementProfileResponse {
                /** ZCL Table 4-41. */
                public const byte COMMAND_ID = 0x01;
                /** UTC time: the end of the most recent interval returned. */
                uint start_time;
                /** The outcome. */
                ProfileStatus status;
                /** The length of one interval. */
                ProfileIntervalPeriod profile_interval_period;
                /** How many intervals follow (a convenience: it can be computed from `intervals`). */
                byte number_of_intervals_delivered;
                /** The attribute profiled. */
                ushort attribute_id;
                /**
                The interval values, oldest first, each in the type of `attribute_id`; an invalid interval is all
                ones (0xFFFF). Kept as raw octets because their width depends on the attribute.
                */
                [D(255)] Binary[,,] intervals;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ElectricalMeasurementServer` and sends the
        commands the server receives. The enums and constants of `ElectricalMeasurementServer` are also in its code (`_<@ElectricalMeasurementServer>`).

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
        struct ElectricalMeasurementClient : Host, _<@ElectricalMeasurementServer> {

            /** ZCL 4.9.2.4.1.1, client to server: asks which attributes the device profiles and how. No payload; answered by GetProfileInfoResponse. */
            public class GetProfileInfo {
                /** ZCL Table 4-43. */
                public const byte COMMAND_ID = 0x00;
            }

            /** ZCL 4.9.2.4.1.2, client to server: asks for the profile of one attribute; answered by GetMeasurementProfileResponse. */
            public class GetMeasurementProfile {
                /** ZCL Table 4-43. */
                public const byte COMMAND_ID = 0x01;
                /** The attribute whose profile is asked for (an `Attribute` value). */
                ushort attribute_id;
                /** UTC time, seconds since 2000-01-01: the server returns the most recent block of intervals that starts at or after it. */
                uint start_time;
                /** How many intervals are wanted; the server returns at most MaxNumberOfIntervals, and fewer if fewer exist. */
                byte number_of_intervals;
            }
        }

        /**
        The client and the server side of the ElectricalMeasurement cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ElectricalMeasurementLink : Connects<ElectricalMeasurementClient, ElectricalMeasurementServer> {
            /**
            ZCL 4.9: the profiling commands of Electrical Measurement, the only cluster of chapter 4 with commands
            of its own. The client asks, the server answers.
            */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(ElectricalMeasurementClient.GetProfileInfo, ElectricalMeasurementClient.GetMeasurementProfile)>/*ā*/]
            [____________r<(ElectricalMeasurementServer.GetProfileInfoResponse, ElectricalMeasurementServer.GetMeasurementProfileResponse)>/*ÿ*/]
            struct ElectricalMeasurementCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ElectricalMeasurementApsDelivery : Modify<ApsDelivery>, _<(ElectricalMeasurementClient.GetProfileInfo, ElectricalMeasurementClient.GetMeasurementProfile, ElectricalMeasurementServer.GetProfileInfoResponse, ElectricalMeasurementServer.GetMeasurementProfileResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ElectricalMeasurementZclHeader : Modify<ZclHeader>, _<(ElectricalMeasurementClient.GetProfileInfo, ElectricalMeasurementClient.GetMeasurementProfile, ElectricalMeasurementServer.GetProfileInfoResponse, ElectricalMeasurementServer.GetMeasurementProfileResponse)> { }
    }
}
