// Zigbee Cluster Library revision 8, ZCL 10.4 Metering: the Metering cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='MeteringClient.ChangeSupply'/>Ĝ                     54
        <see cref='MeteringClient.ClientAttribute'/>ĭ
        <see cref='MeteringClient.GetProfile'/>đ                       43
        <see cref='MeteringClient.GetSampledData'/>ę                   51
        <see cref='MeteringClient.GetSnapshot'/>ė                      49
        <see cref='MeteringClient.LocalChangeSupply'/>ĝ                55
        <see cref='MeteringClient.MirrorRemoved'/>ē                    45
        <see cref='MeteringClient.MirrorReportAttributeResponse'/>Ě    52
        <see cref='MeteringClient.RequestFastPollMode'/>Ĕ              46
        <see cref='MeteringClient.RequestMirrorResponse'/>Ē            44
        <see cref='MeteringClient.ResetLoadLimitCounter'/>ě            53
        <see cref='MeteringClient.ScheduleSnapshot'/>ĕ                 47
        <see cref='MeteringClient.SetSupplyStatus'/>Ğ                  56
        <see cref='MeteringClient.SetUncontrolledFlowThreshold'/>ğ     57
        <see cref='MeteringClient.StartSampling'/>Ę                    50
        <see cref='MeteringClient.TakeSnapshot'/>Ė                     48
        <see cref='MeteringServer.Attribute'/>ġ
        <see cref='MeteringServer.BitFieldAllocation'/>Ă
        <see cref='MeteringServer.Cluster'/>Ġ
        <see cref='MeteringServer.ConfigureMirror'/>ċ                  37
        <see cref='MeteringServer.ConfigureNotificationFlags'/>č       39
        <see cref='MeteringServer.ConfigureNotificationScheme'/>Č      38
        <see cref='MeteringServer.GetNotifiedMessage'/>Ď               40
        <see cref='MeteringServer.GetProfileResponse'/>ă               29
        <see cref='MeteringServer.GetSampledDataResponse'/>Ċ           36
        <see cref='MeteringServer.IntervalChannel'/>Ĥ
        <see cref='MeteringServer.MeteringDeviceType'/>Ĭ
        <see cref='MeteringServer.NotificationScheme'/>Ī
        <see cref='MeteringServer.ProfileIntervalPeriod'/>ģ
        <see cref='MeteringServer.ProfileStatus'/>Ģ
        <see cref='MeteringServer.PublishSnapshot'/>ĉ                  35
        <see cref='MeteringServer.RemoveMirror'/>ą                     31
        <see cref='MeteringServer.RequestFastPollModeResponse'/>Ć      32
        <see cref='MeteringServer.RequestMirror'/>Ą                    30
        <see cref='MeteringServer.SampleType'/>ĩ
        <see cref='MeteringServer.ScheduleSnapshotResponse'/>ć         33
        <see cref='MeteringServer.SnapshotCause'/>ħ
        <see cref='MeteringServer.SnapshotConfirmation'/>Ħ
        <see cref='MeteringServer.SnapshotPayloadType'/>Ĩ
        <see cref='MeteringServer.SnapshotSchedule'/>Ā
        <see cref='MeteringServer.SnapshotScheduleConfirmation'/>ĥ
        <see cref='MeteringServer.SnapshotScheduleResponse'/>ā
        <see cref='MeteringServer.SnapshotSubPayload'/>ÿ
        <see cref='MeteringServer.StartSamplingResponse'/>Đ            42
        <see cref='MeteringServer.SupplyStatus'/>ī
        <see cref='MeteringServer.SupplyStatusResponse'/>ď             41
        <see cref='MeteringServer.TakeSnapshotResponse'/>Ĉ             34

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
        <see cref='ZclMetering'/>ǶłǳǜĎ Ɓį ā

        hosts
        <see cref='MeteringServer'/>ÿ
        <see cref='MeteringClient'/>Ā

        connections
        <see cref='MeteringLink'/>ÿ

        states
        <see cref='MeteringLink.MeteringCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.4 Metering. The two sides of the cluster are hosts: `MeteringServer` holds the attributes and answers,
    `MeteringClient` uses them; they talk over `MeteringLink`. A device takes this project and runs the side it has.
    */
    public interface ZclMetering : ZclSmartEnergyUnits {
        /**
        ZCL 10.4: the Metering cluster. A meter (server) exposes summations, demand, profiles, snapshots and
        supply control for electricity, gas, water, heat or cooling. An ESI can host a mirror: a Metering client
        endpoint that keeps the data a battery-operated meter pushes to it and notifies the meter of pending
        commands through its notification flag attributes.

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
        struct MeteringServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0702;
            }

            /** ZCL 10.4.2.2: the attributes of the Metering server. */
            public enum Attribute : ushort {
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - M. */
                CurrentSummationDelivered = 0x0000,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentSummationReceived = 0x0001,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentMaxDemandDelivered = 0x0002,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentMaxDemandReceived = 0x0003,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                DFTSummation = 0x0004,
                /** ZCL 10.4.2.2.1, Reading Information: uint16 0x0000 to 0x173B R 0x0000 O. */
                DailyFreezeTime = 0x0005,
                /** ZCL 10.4.2.2.1, Reading Information: int8 -100 to +100 R 0x00 O. */
                PowerFactor = 0x0006,
                /** ZCL 10.4.2.2.1, Reading Information: UTC R - O. */
                ReadingSnapShotTime = 0x0007,
                /** ZCL 10.4.2.2.1, Reading Information: UTC R - O. */
                CurrentMaxDemandDeliveredTime = 0x0008,
                /** ZCL 10.4.2.2.1, Reading Information: UTC R - O. */
                CurrentMaxDemandReceivedTime = 0x0009,
                /** ZCL 10.4.2.2.1, Reading Information: uint8 0x00 to 0xFF R 0x1E O. */
                DefaultUpdatePeriod = 0x000A,
                /** ZCL 10.4.2.2.1, Reading Information: uint8 0x00 to 0xFF R 0x05 O. */
                FastPollUpdatePeriod = 0x000B,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentBlockPeriodConsumptionDelivered = 0x000C,
                /** ZCL 10.4.2.2.1, Reading Information: uint24 0x000000 to 0xFFFFFF R - O. */
                DailyConsumptionTarget = 0x000D,
                /** ZCL 10.4.2.2.1, Reading Information: enum8 0x00 to 0x10 R - O. */
                CurrentBlock = 0x000E,
                /** ZCL 10.4.2.2.1, Reading Information: enum8 0x00 to 0xFF R - O. */
                ProfileIntervalPeriod = 0x000F,
                /** ZCL 10.4.2.2.1: deprecated; the id is no longer defined. */
                Deprecated0010 = 0x0010,
                /** ZCL 10.4.2.2.1, Reading Information: uint16 0x0000 to 0x173B R 0x0000 O. */
                PresetReadingTime = 0x0011,
                /** ZCL 10.4.2.2.1, Reading Information: uint16 0x0000 to 0xFFFF R - O. */
                SummationDeliveredPerReport = 0x0012,
                /** ZCL 10.4.2.2.1, Reading Information: uint8 0x00 to 0xFF R - O. */
                FlowRestriction = 0x0013,
                /** ZCL 10.4.2.2.1, Reading Information: enum8 0x00 to 0xFF R - O. */
                SupplyStatus = 0x0014,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O181. */
                CurrentInletEnergyCarrierSummation = 0x0015,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentOutletEnergyCarrierSummation = 0x0016,
                /** ZCL 10.4.2.2.1, Reading Information: int24 -8,388,607 to 8,388,607 R - O182. */
                InletTemperature = 0x0017,
                /** ZCL 10.4.2.2.1, Reading Information: int24 -8,388,607 to 8,388,607 R - O183. */
                OutletTemperature = 0x0018,
                /** ZCL 10.4.2.2.1, Reading Information: int24 -8,388,607 to 8,388,607 R - O. */
                ControlTemperature = 0x0019,
                /** ZCL 10.4.2.2.1, Reading Information: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentInletEnergyCarrierDemand = 0x001A,
                /** ZCL 10.4.2.2.1, Reading Information: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentOutletEnergyCarrierDemand = 0x001B,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousBlockPeriodConsumptionDelivered = 0x001C,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentBlockPeriodConsumptionReceived = 0x001D,
                /** ZCL 10.4.2.2.1, Reading Information: enum8 0x00 to 0xFF R - O. */
                CurrentBlockReceived = 0x001E,
                /** ZCL 10.4.2.2.1, Reading Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                DFTSummationReceived = 0x001F,
                /** ZCL 10.4.2.2.1, Reading Information: enum8 0 - 48 R - O. */
                ActiveRegisterTierDelivered = 0x0020,
                /** ZCL 10.4.2.2.1, Reading Information: enum8 0 - 48 R - O. */
                ActiveRegisterTierReceived = 0x0021,
                /** ZCL 10.4.2.2.1, Reading Information: UTC R - O. */
                LastBlockSwitchTime = 0x0022,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1SummationDelivered = 0x0100,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1SummationReceived = 0x0101,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier2SummationDelivered = 0x0102,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier2SummationReceived = 0x0103,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFF R - O. */
                CurrentTier3SummationDelivered = 0x0104,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier3SummationReceived = 0x0105,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier4SummationDelivered = 0x0106,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier4SummationReceived = 0x0107,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier5SummationDelivered = 0x0108,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier5SummationReceived = 0x0109,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier6SummationDelivered = 0x010A,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier6SummationReceived = 0x010B,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier7SummationDelivered = 0x010C,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier7SummationReceived = 0x010D,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier8SummationDelivered = 0x010E,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier8SummationReceived = 0x010F,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier9SummationDelivered = 0x0110,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier9SummationReceived = 0x0111,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier10SummationDelivered = 0x0112,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier10SummationReceived = 0x0113,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier11SummationDelivered = 0x0114,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier11SummationReceived = 0x0115,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier12SummationDelivered = 0x0116,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier12SummationReceived = 0x0117,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier13SummationDelivered = 0x0118,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier13SummationReceived = 0x0119,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier14SummationDelivered = 0x011A,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table prints this name as CurrentTier1SummationReceived, a typo: the id is the Tier 14 one. */
                CurrentTier14SummationReceived = 0x011B,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier15SummationDelivered = 0x011C,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier15SummationReceived = 0x011D,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier16SummationDelivered = 0x011E,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier16SummationReceived = 0x011F,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier17SummationDelivered = 0x0120,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier17SummationReceived = 0x0121,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier48SummationDelivered = 0x015E,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier48SummationReceived = 0x015F,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CPP1SummationDelivered = 0x01FC,
                /** ZCL 10.4.2.2.2, Summation TOU Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CPP2SummationDelivered = 0x01FE,
                /** ZCL 10.4.2.2.3, Meter Status: map8 0x00 to 0xFF R 0x00 M. */
                Status = 0x0200,
                /** ZCL 10.4.2.2.3, Meter Status: uint8 0x00 to 0xFF R - O. */
                RemainingBatteryLife = 0x0201,
                /** ZCL 10.4.2.2.3, Meter Status: uint24 0x000000 to 0xFFFFFF R - O189. */
                HoursInOperation = 0x0202,
                /** ZCL 10.4.2.2.3, Meter Status: uint24 0x000000 to 0xFFFFFF R - O. */
                HoursInFault = 0x0203,
                /** ZCL 10.4.2.2.3, Meter Status: map64 0x0000000000000000 to 0xFFFFFFFFFFFFFFF F R - O. */
                ExtendedStatus = 0x0204,
                /** ZCL 10.4.2.2.3, Meter Status: uint16 0x0000 to 0xFFFF R - O. */
                RemainingBatteryLifeinDays = 0x0205,
                /** ZCL 10.4.2.2.3, Meter Status: octstr R - O. */
                CurrentMeterID = 0x0206,
                /** ZCL 10.4.2.2.3, Meter Status: enum8 0x00 to 0x02 R - O. */
                AmbientConsumptionIndicator = 0x0207,
                /** ZCL 10.4.2.2.4, Formatting: enum8 0x00 to0xFF R 0x00 M. */
                UnitofMeasure = 0x0300,
                /** ZCL 10.4.2.2.4, Formatting: uint24 0x000000 to 0xFFFFFF R - O. */
                Multiplier = 0x0301,
                /** ZCL 10.4.2.2.4, Formatting: uint24 0x000000 to 0xFFFFFF R - O. */
                Divisor = 0x0302,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - M. */
                SummationFormatting = 0x0303,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - O. */
                DemandFormatting = 0x0304,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - O. */
                HistoricalConsumptionFormatting = 0x0305,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - M. */
                MeteringDeviceType = 0x0306,
                /** ZCL 10.4.2.2.4, Formatting: octstr 1 to 33 octets R - O. */
                SiteID = 0x0307,
                /** ZCL 10.4.2.2.4, Formatting: octstr 1 to 25 octets R - O. */
                MeterSerialNumber = 0x0308,
                /** ZCL 10.4.2.2.4, Formatting: enum8 0x00 to 0xFF R - O190. */
                EnergyCarrierUnitOfMeasure = 0x0309,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - O191. */
                EnergyCarrierSummationFormatting = 0x030A,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - O. */
                EnergyCarrierDemandFormatting = 0x030B,
                /** ZCL 10.4.2.2.4, Formatting: enum8 0x00 to 0xFF R - O192. */
                TemperatureUnitOfMeasure = 0x030C,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - O193. */
                TemperatureFormatting = 0x030D,
                /** ZCL 10.4.2.2.4, Formatting: octstr 1 to 25 octets R - O. */
                ModuleSerialNumber = 0x030E,
                /** ZCL 10.4.2.2.4, Formatting: octstr 1 to 25 octets R - O. */
                OperatingTariffLabelDelivered = 0x030F,
                /** ZCL 10.4.2.2.4, Formatting: octstr 1 to 25 octets R - O. */
                OperatingTariffLabelReceived = 0x0310,
                /** ZCL 10.4.2.2.4, Formatting: octstr 1 to 25 octets R - O. */
                CustomerIDNumber = 0x0311,
                /** ZCL 10.4.2.2.4, Formatting: enum8 0x00 to0xFF R 0x00 O. */
                AlternativeUnitofMeasure = 0x0312,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - O. */
                AlternativeDemandFormatting = 0x0313,
                /** ZCL 10.4.2.2.4, Formatting: map8 0x00 to 0xFF R - O. */
                AlternativeConsumptionFormatting = 0x0314,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R 0 O. */
                InstantaneousDemand = 0x0400,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentDayConsumptionDelivered = 0x0401,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentDayConsumptionReceived = 0x0402,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDayConsumptionDelivered = 0x0403,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDayConsumptionReceived = 0x0404,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: UTC R - O. */
                CurrentPartialProfileIntervalStartTimeDelivered = 0x0405,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: UTC R - O. */
                CurrentPartialProfileIntervalStartTimeReceived = 0x0406,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentPartialProfileIntervalValueDelivered = 0x0407,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentPartialProfileIntervalValueReceived = 0x0408,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                CurrentDayMaxPressure = 0x0409,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                CurrentDayMinPressure = 0x040A,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                PreviousDayMaxPressure = 0x040B,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                PreviousDayMinPressure = 0x040C,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentDayMaxDemand = 0x040D,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                PreviousDayMaxDemand = 0x040E,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentMonthMaxDemand = 0x040F,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentYearMaxDemand = 0x0410,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentDayMaxEnergyCarrierDemand = 0x0411,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                PreviousDayMaxEnergyCarrierDemand = 0x0412,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentMonthMaxEnergyCarrierDemand = 0x0413,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentMonthMinEnergyCarrierDemand = 0x0414,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentYearMaxEnergyCarrierDemand = 0x0415,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentYearMinEnergyCarrierDemand = 0x0416,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay2ConsumptionDelivered = 0x0420,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay2ConsumptionReceived = 0x0421,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay3ConsumptionDelivered = 0x0422,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay3ConsumptionReceived = 0x0423,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay4ConsumptionDelivered = 0x0424,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay4ConsumptionReceived = 0x0425,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay5ConsumptionDelivered = 0x0426,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay5ConsumptionReceived = 0x0427,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay6ConsumptionDelivered = 0x0428,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay6ConsumptionReceived = 0x0429,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay7ConsumptionDelivered = 0x042A,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay7ConsumptionReceived = 0x042B,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay8ConsumptionDelivered = 0x042C,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay8ConsumptionReceived = 0x042D,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentWeekConsumptionDelivered = 0x0430,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentWeekConsumptionReceived = 0x0431,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeekConsumptionDelivered = 0x0432,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeekConsumptionReceived = 0x0433,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek2ConsumptionDelivered = 0x0434,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek2ConsumptionReceived = 0x0435,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek3ConsumptionDelivered = 0x0436,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek3ConsumptionReceived = 0x0437,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek4ConsumptionDelivered = 0x0438,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek4ConsumptionReceived = 0x0439,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek5ConsumptionDelivered = 0x043A,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek5ConsumptionReceived = 0x043B,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CurrentMonthConsumptionDelivered = 0x0440,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CurrentMonthConsumptionReceived = 0x0441,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonthConsumptionDelivered = 0x0442,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonthConsumptionReceived = 0x0443,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth2ConsumptionDelivered = 0x0444,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth2ConsumptionReceived = 0x0445,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth3ConsumptionDelivered = 0x0446,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth3ConsumptionReceived = 0x0447,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth4ConsumptionDelivered = 0x0448,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth4ConsumptionReceived = 0x0449,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth5ConsumptionDelivered = 0x044A,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth5ConsumptionReceived = 0x044B,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth6ConsumptionDelivered = 0x044C,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth6ConsumptionReceived = 0x044D,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth7ConsumptionDelivered = 0x044E,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth7ConsumptionReceived = 0x044F,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth8ConsumptionDelivered = 0x0450,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth8ConsumptionReceived = 0x0451,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth9ConsumptionDelivered = 0x0452,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth9ConsumptionReceived = 0x0453,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth10ConsumptionDelivered = 0x0454,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth10ConsumptionReceived = 0x0455,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth11ConsumptionDelivered = 0x0456,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth11ConsumptionReceived = 0x0457,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth12ConsumptionDelivered = 0x0458,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth12ConsumptionReceived = 0x0459,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth13ConsumptionDelivered = 0x045A,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth13ConsumptionReceived = 0x045B,
                /** ZCL 10.4.2.2.5, Historical Consumption Attribute: uint16 0x0000 to 0x173B R 0x0000 O. */
                HistoricalFreezeTime = 0x045C,
                /** ZCL 10.4.2.2.6, Load Profile Configuration: uint8 0x00 to 0xFF R 0x18 O. */
                MaxNumberOfPeriodsDelivered = 0x0500,
                /** ZCL 10.4.2.2.7, Supply Limit: uint24 0x000000 to 0xFFFFFF R O. */
                CurrentDemandDelivered = 0x0600,
                /** ZCL 10.4.2.2.7, Supply Limit: uint24 0x000000 to 0xFFFFFF R O. */
                DemandLimit = 0x0601,
                /** ZCL 10.4.2.2.7, Supply Limit: uint8 0x01 to 0xFF R - O. */
                DemandIntegrationPeriod = 0x0602,
                /** ZCL 10.4.2.2.7, Supply Limit: uint8 0x01 to 0xFF R - O. */
                NumberOfDemandSubintervals = 0x0603,
                /** ZCL 10.4.2.2.7, Supply Limit: uint16 0x0000 to 0xFFFF R 0x003C O. */
                DemandLimitArmDuration = 0x0604,
                /** ZCL 10.4.2.2.7, Supply Limit: enum8 0x00 to 0xFF R 0x00 O. */
                LoadLimitSupplyState = 0x0605,
                /** ZCL 10.4.2.2.7, Supply Limit: uint8 0x00 to 0xFF R 0x01 O. */
                LoadLimitCounter = 0x0606,
                /** ZCL 10.4.2.2.7, Supply Limit: enum8 0x00 to 0xFF R 0x00 O. */
                SupplyTamperState = 0x0607,
                /** ZCL 10.4.2.2.7, Supply Limit: enum8 0x00 to 0xFF R 0x00 O. */
                SupplyDepletionState = 0x0608,
                /** ZCL 10.4.2.2.7, Supply Limit: enum8 0x00 to 0xFF R 0x00 O. */
                SupplyUncontrolledFlowState = 0x0609,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentNoTierBlock1SummationDelivered = 0x0700,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentNoTierBlock2SummationDelivered = 0x0701,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentNoTierBlock3SummationDelivered = 0x0702,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentNoTierBlock16SummationDelivered = 0x070F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1Block1SummationDelivered = 0x0710,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1Block2SummationDelivered = 0x0711,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier1Block3SummationDelivered = 0x0712,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1Block16SummationDelivered = 0x071F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier2Block1SummationDelivered = 0x0720,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier2Block16SummationDelivered = 0x072F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier3Block1SummationDelivered = 0x0730,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier3Block16SummationDelivered = 0x073F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier4Block1SummationDelivered = 0x0740,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier4Block16SummationDelivered = 0x074F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier5Block1SummationDelivered = 0x0750,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier5Block16SummationDelivered = 0x075F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier6Block1SummationDelivered = 0x0760,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier6Block16SummationDelivered = 0x076F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier7Block1SummationDelivered = 0x0770,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier7Block16SummationDelivered = 0x077F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier8Block1SummationDelivered = 0x0780,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier8Block16SummationDelivered = 0x078F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier9Block1SummationDelivered = 0x0790,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier9Block16SummationDelivered = 0x079F,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier10Block1SummationDelivered = 0x07A0,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier10Block16SummationDelivered = 0x07AF,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier11Block1SummationDelivered = 0x07B0,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier11Block16SummationDelivered = 0x07BF,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier12Block1SummationDelivered = 0x07C0,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier12Block16SummationDelivered = 0x07CF,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier13Block1SummationDelivered = 0x07D0,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier13Block16SummationDelivered = 0x07DF,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier14Block1SummationDelivered = 0x07E0,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier14Block16SummationDelivered = 0x07EF,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier15Block1SummationDelivered = 0x07F0,
                /** ZCL 10.4.2.2.8, Block Information Set (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier15Block16SummationDelivered = 0x07FF,
                /** ZCL 10.4.2.2.9, Alarms: map16 0x0000 - 0xffff RW 0xffff O. */
                GenericAlarmMask = 0x0800,
                /** ZCL 10.4.2.2.9, Alarms: map32 0x00000000 - 0xffffffff RW 0xffffffff O. */
                ElectricityAlarmMask = 0x0801,
                /** ZCL 10.4.2.2.9, Alarms: map16 0x0000 - 0xffff RW 0xffff O. */
                GenericFlowPressureAlarmMask = 0x0802,
                /** ZCL 10.4.2.2.9, Alarms: map16 0x0000 - 0xffff RW 0xffff O. */
                WaterSpecificAlarmMask = 0x0803,
                /** ZCL 10.4.2.2.9, Alarms: map16 0x0000 - 0xffff RW 0xffff O. */
                HeatandCoolingSpecificAlarmMask = 0x0804,
                /** ZCL 10.4.2.2.9, Alarms: map16 0x0000 - 0xffff RW 0xffff O. */
                GasSpecificAlarmMask = 0x0805,
                /** ZCL 10.4.2.2.9, Alarms: map48 0x000000000000 - 0xffffffffffff RW 0xffffffffffff O. */
                ExtendedGenericAlarmMask = 0x0806,
                /** ZCL 10.4.2.2.9, Alarms: map16 0x0000 - 0xffff RW 0xffff O. */
                ManufacturerAlarmMask = 0x0807,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentNoTierBlock1SummationReceived = 0x0900,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentNoTierBlock2SummationReceived = 0x0901,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentNoTierBlock3SummationReceived = 0x0902,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentNoTierBlock16SummationReceived = 0x090F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1Block1SummationReceived = 0x0910,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1Block2SummationReceived = 0x0911,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier1Block3SummationReceived = 0x0912,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier1Block16SummationReceived = 0x091F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier2Block1SummationReceived = 0x0920,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier2Block16SummationReceived = 0x092F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier3Block1SummationReceived = 0x0930,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier3Block16SummationReceived = 0x093F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier4Block1SummationReceived = 0x0940,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier4Block16SummationReceived = 0x094F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier5Block1SummationReceived = 0x0950,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier5Block16SummationReceived = 0x095F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier6Block1SummationReceived = 0x0960,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier6Block16SummationReceived = 0x096F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier7Block1SummationReceived = 0x0970,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier7Block16SummationReceived = 0x097F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier8Block1SummationReceived = 0x0980,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier8Block16SummationReceived = 0x098F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier9Block1SummationReceived = 0x0990,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier9Block16SummationReceived = 0x099F,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier10Block1SummationReceived = 0x09A0,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier10Block16SummationReceived = 0x09AF,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier11Block1SummationReceived = 0x09B0,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier11Block16SummationReceived = 0x09BF,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier12Block1SummationReceived = 0x09C0,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier12Block16SummationReceived = 0x09CF,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier13Block1SummationReceived = 0x09D0,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier13Block16SummationReceived = 0x09DF,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier14Block1SummationReceived = 0x09E0,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier14Block16SummationReceived = 0x09EF,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                CurrentTier15Block1SummationReceived = 0x09F0,
                /** ZCL 10.4.2.2.10, Block Information Attribute Set (Received): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentTier15Block16SummationReceived = 0x09FF,
                /** ZCL 10.4.2.2.11, Meter Billing: uint32 0x00000000 to 0xFFFFFFFF R 0x00000000 O. */
                BillToDateDelivered = 0x0A00,
                /** ZCL 10.4.2.2.11, Meter Billing: UTC R 0 O. */
                BillToDateTimeStampDelivered = 0x0A01,
                /** ZCL 10.4.2.2.11, Meter Billing: uint32 0x00000000 to 0xFFFFFFFF R 0x00000000 O. */
                ProjectedBillDelivered = 0x0A02,
                /** ZCL 10.4.2.2.11, Meter Billing: UTC R 0 O. */
                ProjectedBillTimeStampDelivered = 0x0A03,
                /** ZCL 10.4.2.2.11, Meter Billing: map8 R O. */
                BillDeliveredTrailingDigit = 0x0A04,
                /** ZCL 10.4.2.2.11, Meter Billing: uint32 0x00000000 to 0xFFFFFFFF R 0x00000000 O. */
                BillToDateReceived = 0x0A10,
                /** ZCL 10.4.2.2.11, Meter Billing: UTC R 0 O. */
                BillToDateTimeStampReceived = 0x0A11,
                /** ZCL 10.4.2.2.11, Meter Billing: uint32 0x00000000 to 0xFFFFFFFF R 0x00000000 O. */
                ProjectedBillReceived = 0x0A12,
                /** ZCL 10.4.2.2.11, Meter Billing: UTC R 0 O. */
                ProjectedBillTimeStampReceived = 0x0A13,
                /** ZCL 10.4.2.2.11, Meter Billing: map8 R O. */
                BillReceivedTrailingDigit = 0x0A14,
                /** ZCL 10.4.2.2.12, Supply Control: UTC R - O. */
                ProposedChangeSupplyImplementationTime = 0x0B00,
                /** ZCL 10.4.2.2.12, Supply Control: enum8 0x00 to 0xFF R - O. */
                ProposedChangeSupplyStatus = 0x0B01,
                /** ZCL 10.4.2.2.12, Supply Control: uint16 R - O. */
                UncontrolledFlowThreshold = 0x0B10,
                /** ZCL 10.4.2.2.12, Supply Control: enum8 R - O. */
                UncontrolledFlowThresholdUnitofMeasure = 0x0B11,
                /** ZCL 10.4.2.2.12, Supply Control: uint16 R 0x0001 O. */
                UncontrolledFlowMultiplier = 0x0B12,
                /** ZCL 10.4.2.2.12, Supply Control: uint16 R 0x0001 O. */
                UncontrolledFlowDivisor = 0x0B13,
                /** ZCL 10.4.2.2.12, Supply Control: uint8 R - O. */
                FlowStabilisationPeriod = 0x0B14,
                /** ZCL 10.4.2.2.12, Supply Control: uint16 R - O. */
                FlowMeasurementPeriod = 0x0B15,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: int24 -8,388,607 to 8,388,607 R 0 O. */
                AlternativeInstantaneousDemand = 0x0C00,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentDayAlternativeConsumptionDelivered = 0x0C01,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentDayAlternativeConsumptionReceived = 0x0C02,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDayAlternativeConsumptionDelivered = 0x0C03,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDayAlternativeConsumptionReceived = 0x0C04,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: UTC R - O. */
                CurrentAlternativePartialProfileIntervalStartTimeDelivered = 0x0C05,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: UTC R - O. */
                CurrentAlternativePartialProfileIntervalStartTimeReceived = 0x0C06,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentAlternativePartialProfileIntervalValueDelivered = 0x0C07,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentAlternativePartialProfileIntervalValueReceived = 0x0C08,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                CurrentDayAlternativeMaxPressure = 0x0C09,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                CurrentDayAlternativeMinPressure = 0x0C0A,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                PreviousDayAlternativeMaxPressure = 0x0C0B,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint48 0x000000 000000 to 0xFFFFFF FFFFFF R - O. */
                PreviousDayAlternativeMinPressure = 0x0C0C,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentDayAlternativeMaxDemand = 0x0C0D,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: int24 -8,388,607 to 8,388,607 R - O. */
                PreviousDayAlternativeMaxDemand = 0x0C0E,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentMonthAlternativeMaxDemand = 0x0C0F,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: int24 -8,388,607 to 8,388,607 R - O. */
                CurrentYearAlternativeMaxDemand = 0x0C10,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay2AlternativeConsumptionDelivered = 0x0C20,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay2AlternativeConsumptionReceived = 0x0C21,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay3AlternativeConsumptionDelivered = 0x0C22,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay3AlternativeConsumptionReceived = 0x0C23,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay4AlternativeConsumptionDelivered = 0x0C24,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay4AlternativeConsumptionReceived = 0x0C25,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay5AlternativeConsumptionDelivered = 0x0C26,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay5AlternativeConsumptionReceived = 0x0C27,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay6AlternativeConsumptionDelivered = 0x0C28,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay6AlternativeConsumptionReceived = 0x0C29,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay7AlternativeConsumptionDelivered = 0x0C2A,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay7AlternativeConsumptionReceived = 0x0C2B,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay8AlternativeConsumptionDelivered = 0x0C2C,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousDay8AlternativeConsumptionReceived = 0x0C2D,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentWeekAlternativeConsumptionDelivered = 0x0C30,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentWeekAlternativeConsumptionReceived = 0x0C31,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeekAlternativeConsumptionDelivered = 0x0C32,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeekAlternativeConsumptionReceived = 0x0C33,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek2AlternativeConsumptionDelivered = 0x0C34,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek2AlternativeConsumptionReceived = 0x0C35,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek3AlternativeConsumptionDelivered = 0x0C36,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek3AlternativeConsumptionReceived = 0x0C37,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek4AlternativeConsumptionDelivered = 0x0C38,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek4AlternativeConsumptionReceived = 0x0C39,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek5AlternativeConsumptionDelivered = 0x0C3A,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint24 0x000000 to 0xFFFFFF R - O. */
                PreviousWeek5AlternativeConsumptionReceived = 0x0C3B,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CurrentMonthAlternativeConsumptionDelivered = 0x0C40,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CurrentMonthAlternativeConsumptionReceived = 0x0C41,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonthAlternativeConsumptionDelivered = 0x0C42,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonthAlternativeConsumptionReceived = 0x0C43,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth2AlternativeConsumptionDelivered = 0x0C44,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth2AlternativeConsumptionReceived = 0x0C45,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth3AlternativeConsumptionDelivered = 0x0C46,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth3AlternativeConsumptionReceived = 0x0C47,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth4AlternativeConsumptionDelivered = 0x0C48,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth4AlternativeConsumptionReceived = 0x0C49,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth5AlternativeConsumptionDelivered = 0x0C4A,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth5AlternativeConsumptionReceived = 0x0C4B,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth6AlternativeConsumptionDelivered = 0x0C4C,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth6AlternativeConsumptionReceived = 0x0C4D,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth7AlternativeConsumptionDelivered = 0x0C4E,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth7AlternativeConsumptionReceived = 0x0C4F,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth8AlternativeConsumptionDelivered = 0x0C50,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth8AlternativeConsumptionReceived = 0x0C51,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth9AlternativeConsumptionDelivered = 0x0C52,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth9AlternativeConsumptionReceived = 0x0C53,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth10AlternativeConsumptionDelivered = 0x0C54,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth10AlternativeConsumptionReceived = 0x0C55,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth11AlternativeConsumptionDelivered = 0x0C56,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth11AlternativeConsumptionReceived = 0x0C57,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth12AlternativeConsumptionDelivered = 0x0C58,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth12AlternativeConsumptionReceived = 0x0C59,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth13AlternativeConsumptionDelivered = 0x0C5A,
                /** ZCL 10.4.2.2.13, Alternative Historical Consumption: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PreviousMonth13AlternativeConsumptionReceived = 0x0C5B,
            }

            /** ZCL 10.4.2.3.1.1, Table 10-94: the status of a Get Profile Response. */
            public enum ProfileStatus : byte {
                /** Success. */
                Success = 0x00,
                /** The interval channel requested is not defined. */
                UndefinedIntervalChannel = 0x01,
                /** The interval channel requested is not supported. */
                IntervalChannelNotSupported = 0x02,
                /** The end time is invalid. */
                InvalidEndTime = 0x03,
                /** More periods were requested than can be returned. */
                MorePeriodsRequestedThanCanBeReturned = 0x04,
                /** No intervals are available for the time requested. */
                NoIntervalsAvailable = 0x05,
            }

            /** ZCL 10.4.2.3.1.1, Table 10-95: the length of a profile interval. */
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
                /** 1 minute. */
                Minutes1 = 8,
            }

            /** ZCL 10.4.3.3.1.1, Table 10-110: the quantity a profile is taken of. */
            public enum IntervalChannel : byte {
                /** Consumption delivered. */
                ConsumptionDelivered = 0,
                /** Consumption received. */
                ConsumptionReceived = 1,
                /** Reactive consumption delivered. */
                ReactiveConsumptionDelivered = 2,
                /** Reactive consumption received. */
                ReactiveConsumptionReceived = 3,
            }

            /** ZCL 10.4.2.3.1.5, Table 10-96: the answer to one snapshot schedule. */
            public enum SnapshotScheduleConfirmation : byte {
                /** Accepted. */
                Accepted = 0x00,
                /** The snapshot type is not supported. */
                SnapshotTypeNotSupported = 0x01,
                /** The snapshot cause is not supported. */
                SnapshotCauseNotSupported = 0x02,
                /** The schedule is not available now. */
                ScheduleNotCurrentlyAvailable = 0x03,
                /** The device does not support snapshot schedules. */
                SchedulesNotSupported = 0x04,
                /** No room for the schedule. */
                InsufficientSpace = 0x05,
            }

            /** ZCL 10.4.2.3.1.6, Table 10-97: the answer to TakeSnapshot. */
            public enum SnapshotConfirmation : byte {
                /** Accepted. */
                Accepted = 0x00,
                /** The snapshot cause is not supported. */
                SnapshotCauseNotSupported = 0x01,
            }

            /** ZCL 10.4.2.3.1.7, Table 10-98: why a snapshot was taken. Bits 18 and 19 are reserved for the Prepayment cluster. */
            [Flags]
            public enum SnapshotCause : uint {
                /** General. */
                General = 1u << 0,
                /** End of a billing period. */
                EndOfBillingPeriod = 1u << 1,
                /** End of a block period. */
                EndOfBlockPeriod = 1u << 2,
                /** Tariff information changed. */
                ChangeOfTariffInformation = 1u << 3,
                /** Price matrix changed. */
                ChangeOfPriceMatrix = 1u << 4,
                /** Block thresholds changed. */
                ChangeOfBlockThresholds = 1u << 5,
                /** Calorific value changed. */
                ChangeOfCalorificValue = 1u << 6,
                /** Conversion factor changed. */
                ChangeOfConversionFactor = 1u << 7,
                /** Calendar changed. */
                ChangeOfCalendar = 1u << 8,
                /** Critical peak pricing. */
                CriticalPeakPricing = 1u << 9,
                /** Triggered by a client. */
                ManuallyTriggeredFromClient = 1u << 10,
                /** End of a resolve period. */
                EndOfResolvePeriod = 1u << 11,
                /** Change of tenancy. */
                ChangeOfTenancy = 1u << 12,
                /** Change of supplier. */
                ChangeOfSupplier = 1u << 13,
                /** Change of meter mode. */
                ChangeOfMeterMode = 1u << 14,
                /** A debt payment. */
                DebtPayment = 1u << 15,
                /** A scheduled snapshot. */
                ScheduledSnapshot = 1u << 16,
                /** An OTA firmware download. */
                OtaFirmwareDownload = 1u << 17,
            }

            /** ZCL 10.4.2.3.1.7, Table 10-99: the shape of the snapshot sub-payload, chosen by the charging scheme. */
            public enum SnapshotPayloadType : byte {
                /** TOU information, delivered registers (TOU charging). */
                TouDelivered = 0,
                /** TOU information, received registers (TOU charging). */
                TouReceived = 1,
                /** Block tier information, delivered (block/TOU charging). */
                BlockTierDelivered = 2,
                /** Block tier information, received (block/TOU charging). */
                BlockTierReceived = 3,
                /** TOU information delivered, without billing figures. */
                TouDeliveredNoBilling = 4,
                /** TOU information received, without billing figures. */
                TouReceivedNoBilling = 5,
                /** Block tier information delivered, without billing figures. */
                BlockTierDeliveredNoBilling = 6,
                /** Block tier information received, without billing figures. */
                BlockTierReceivedNoBilling = 7,
                /** No snapshot data is available. */
                DataUnavailable = 128,
            }

            /** ZCL 10.4.2.3.1.8, Table 10-100: the quantity sampled. */
            public enum SampleType : byte {
                /** Consumption delivered. */
                ConsumptionDelivered = 0,
                /** Consumption received. */
                ConsumptionReceived = 1,
                /** Reactive consumption delivered. */
                ReactiveConsumptionDelivered = 2,
                /** Reactive consumption received. */
                ReactiveConsumptionReceived = 3,
                /** Instantaneous demand (samples are signed 24-bit snapshots, not changes). */
                InstantaneousDemand = 4,
            }

            /** ZCL 10.4.2.3.1.9, Figure 10-74: the notification scheme of a mirror. 0x81..0xFE are for MSP requirements. */
            public enum NotificationScheme : byte {
                /** No scheme defined. */
                None = 0x00,
                /** Predefined scheme A. */
                PredefinedA = 0x01,
                /** Predefined scheme B. */
                PredefinedB = 0x02,
            }

            /** ZCL 10.4.2.3.1.13 and 10.4.3.3.1.14, Tables 10-102 and 10-114: a supply state. `Unchanged` is used by SetSupplyStatus only. */
            public enum SupplyStatus : byte {
                /** Supply off. */
                Off = 0x00,
                /** Supply off, armed (ready to be switched on locally). */
                OffArmed = 0x01,
                /** Supply on. */
                On = 0x02,
                /** Leave the supply as it is. */
                Unchanged = 0x03,
            }

            /** ZCL 10.4.2.3.1.7, Figures 10-62..10-69: the summations and billing figures of a snapshot; which members are present depends on `SnapshotPayloadType`. */
            public class SnapshotSubPayload {
                /** CurrentSummationDelivered or CurrentSummationReceived. */
                Uint48 current_summation;
                /** Bill to date (types 0..3). */
                uint? bill_to_date;
                /** When the bill to date was calculated (types 0..3). */
                UtcTime? bill_to_date_time_stamp;
                /** Projected bill (types 0..3). */
                uint? projected_bill;
                /** When the projected bill was calculated (types 0..3). */
                UtcTime? projected_bill_time_stamp;
                /** High nibble: digits after the decimal point of the bills (types 0..3). */
                byte? bill_trailing_digit;
                /** One summation per tier in use. */
                [D(48)] Uint48[,,] tier_summation;
                /** Block types (2, 3, 6, 7): high nibble number of tiers, low nibble number of block thresholds in use. */
                byte? number_of_tiers_and_block_thresholds_in_use;
                /** Block types: one summation per tier and block. */
                [D(256)] Uint48[,,] tier_block_summation;
            }

            /** ZCL 10.4.3.3.1.5, Figure 10-86: one snapshot schedule. */
            public class SnapshotSchedule {
                /** The schedule, chosen by the client. */
                byte snapshot_schedule_id;
                /** When the schedule starts. */
                UtcTime snapshot_start_time;
                /** Table 10-111: bits 0..19 the frequency, bits 20..21 its unit (day, week, month), bits 22..23 start of / end of / not used. */
                Uint24 snapshot_schedule;
                /** The payload type wanted. */
                SnapshotPayloadType snapshot_payload_type;
                /** The cause the snapshots will carry. */
                SnapshotCause snapshot_cause;
            }

            /** ZCL 10.4.2.3.1.5, Figure 10-58: the answer to one schedule of ScheduleSnapshot. */
            public class SnapshotScheduleResponse {
                /** The schedule answered. */
                byte snapshot_schedule_id;
                /** The answer. */
                SnapshotScheduleConfirmation snapshot_schedule_confirmation;
            }

            /** ZCL 10.4.2.3.1.11, Figure 10-77: the commands one notification flag bit stands for. */
            public class BitFieldAllocation {
                /** The cluster of the commands. */
                ushort cluster_id;
                /** The manufacturer code, for manufacturer-specific commands. */
                ushort manufacturer_code;
                /** The command identifiers. */
                [D(32)] byte[,,] command_ids;
            }

            #region ZCL 10.4.2.3.1: commands the Metering server sends.

            /** ZCL 10.4.2.3.1.1: the intervals asked for by Get Profile, newest first. */
            public class GetProfileResponse {
                public const byte COMMAND_ID = 0x00;
                /** The end of the newest interval returned. */
                UtcTime end_time;
                /** The outcome. */
                ProfileStatus status;
                /** The length of each interval. */
                ProfileIntervalPeriod profile_interval_period;
                /** How many intervals follow. */
                byte number_of_periods_delivered;
                /** The change of the channel in each interval, newest first; 0xFFFFFF marks an invalid interval. */
                [D(255)] Uint24[,,] intervals;
            }

            /** ZCL 10.4.2.3.1.2: a battery-operated meter asks the ESI for a mirror. No payload. */
            public class RequestMirror {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 10.4.2.3.1.3: a battery-operated meter asks the ESI to remove its mirror. No payload. */
            public class RemoveMirror {
                public const byte COMMAND_ID = 0x02;
            }

            /** ZCL 10.4.2.3.1.4: grants fast poll mode. */
            public class RequestFastPollModeResponse {
                public const byte COMMAND_ID = 0x03;
                /** The update period applied, seconds. */
                byte applied_update_period;
                /** When fast poll mode ends. */
                UtcTime fast_poll_mode_end_time;
            }

            /** ZCL 10.4.2.3.1.5: answers ScheduleSnapshot. */
            public class ScheduleSnapshotResponse {
                public const byte COMMAND_ID = 0x04;
                /** The ScheduleSnapshot answered. */
                uint issuer_event_id;
                /** One answer per schedule. */
                [D(255)] SnapshotScheduleResponse[,,] snapshot_responses;
            }

            /** ZCL 10.4.2.3.1.6: answers TakeSnapshot. */
            public class TakeSnapshotResponse {
                public const byte COMMAND_ID = 0x05;
                /** The snapshot taken. */
                uint snapshot_id;
                /** The answer. */
                SnapshotConfirmation snapshot_confirmation;
            }

            /** ZCL 10.4.2.3.1.7: one snapshot (or part of one), sent on GetSnapshot or when a schedule fires. */
            public class PublishSnapshot {
                public const byte COMMAND_ID = 0x06;
                /** The snapshot. */
                uint snapshot_id;
                /** When it was taken. */
                UtcTime snapshot_time;
                /** How many snapshots matched the request. */
                byte total_snapshots_found;
                /** The index of this command among the commands of one snapshot, from 0. */
                byte command_index;
                /** How many commands carry the snapshot. */
                byte total_number_of_commands;
                /** Why it was taken. */
                SnapshotCause snapshot_cause;
                /** The shape of `snapshot_sub_payload`. */
                SnapshotPayloadType snapshot_payload_type;
                /** The figures. */
                SnapshotSubPayload snapshot_sub_payload;
            }

            /** ZCL 10.4.2.3.1.8: the samples asked for by GetSampledData, oldest first. */
            public class GetSampledDataResponse {
                public const byte COMMAND_ID = 0x07;
                /** The sampling session. */
                ushort sample_id;
                /** When the first sample was taken. */
                UtcTime sample_start_time;
                /** The quantity sampled. */
                SampleType sample_type;
                /** Seconds between samples. */
                ushort sample_request_interval;
                /** How many samples follow. */
                ushort number_of_samples;
                /** The change since the previous sample (instantaneous demand: the value itself, signed); 0xFFFFFF marks an invalid sample. */
                [D(65535)] Uint24[,,] samples;
            }

            /** ZCL 10.4.2.3.1.9: a battery-operated meter configures how its mirror reports to it. */
            public class ConfigureMirror {
                public const byte COMMAND_ID = 0x08;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** Seconds between the meter's pushes to the mirror. */
                Uint24 reporting_interval;
                /** True: the mirror answers each push with MirrorReportAttributeResponse. */
                bool mirror_notification_reporting;
                /** The notification scheme to use. */
                NotificationScheme notification_scheme;
            }

            /** ZCL 10.4.2.3.1.10: sets the order the mirror reports the notification flag attributes in. */
            public class ConfigureNotificationScheme {
                public const byte COMMAND_ID = 0x09;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The scheme configured. */
                NotificationScheme notification_scheme;
                /** Table 10-101: the order of the notification flag attributes, one nibble each. */
                uint notification_flag_order;
            }

            /** ZCL 10.4.2.3.1.11: maps the bits of a notification flag attribute to commands. */
            public class ConfigureNotificationFlags {
                public const byte COMMAND_ID = 0x0A;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The scheme configured. */
                NotificationScheme notification_scheme;
                /** The notification flag attribute configured. */
                ushort notification_flag_attribute_id;
                /** One entry per bit of the attribute. */
                [D(32)] BitFieldAllocation[,,] bit_field_allocation;
            }

            /** ZCL 10.4.2.3.1.12: the meter tells the mirror which notification flags it has seen. */
            public class GetNotifiedMessage {
                public const byte COMMAND_ID = 0x0B;
                /** The scheme in use. */
                NotificationScheme notification_scheme;
                /** The notification flag attribute concerned. */
                ushort notification_flag_attribute_id;
                /** Its flags. */
                uint notification_flags;
            }

            /** ZCL 10.4.2.3.1.13: confirms a Change Supply that asked for it. */
            public class SupplyStatusResponse {
                public const byte COMMAND_ID = 0x0C;
                /** The commodity provider. */
                uint provider_id;
                /** The Change Supply answered. */
                uint issuer_event_id;
                /** When the change was made. */
                UtcTime implementation_date_time;
                /** The supply state now. */
                SupplyStatus supply_status;
            }

            /** ZCL 10.4.2.3.1.14: answers StartSampling. */
            public class StartSamplingResponse {
                public const byte COMMAND_ID = 0x0D;
                /** The sampling session started; 0xFFFF when it could not start. */
                ushort sample_id;
            }
            #endregion

            /**
            ZCL 10.4.2.2.4.7, Table 10-73: the kind of meter (Metering `MeteringDeviceType`); Price `CommodityType` uses the
            non-mirrored values. Values from 127 up are the same meters mirrored on an ESI for a battery-powered device.
            */
            public enum MeteringDeviceType : byte {
                /** Electricity meter. */
                Electric = 0,
                /** Gas meter. */
                Gas = 1,
                /** Water meter. */
                Water = 2,
                /** Thermal meter; deprecated. */
                Thermal = 3,
                /** Pressure meter. */
                Pressure = 4,
                /** Heat meter. */
                Heat = 5,
                /** Cooling meter. */
                Cooling = 6,
                /** End use measurement device for electric vehicle charging. */
                ElectricVehicleCharging = 7,
                /** Photovoltaic generation meter. */
                PvGeneration = 8,
                /** Wind turbine generation meter. */
                WindTurbineGeneration = 9,
                /** Water turbine generation meter. */
                WaterTurbineGeneration = 10,
                /** Micro generation meter. */
                MicroGeneration = 11,
                /** Solar hot water generation meter. */
                SolarHotWaterGeneration = 12,
                /** Electricity meter, element or phase 1. */
                ElectricPhase1 = 13,
                /** Electricity meter, element or phase 2. */
                ElectricPhase2 = 14,
                /** Electricity meter, element or phase 3. */
                ElectricPhase3 = 15,
                /** Mirrored electricity meter. */
                MirroredElectric = 127,
                /** Mirrored gas meter. */
                MirroredGas = 128,
                /** Mirrored water meter. */
                MirroredWater = 129,
                /** Mirrored thermal meter; deprecated. */
                MirroredThermal = 130,
                /** Mirrored pressure meter. */
                MirroredPressure = 131,
                /** Mirrored heat meter. */
                MirroredHeat = 132,
                /** Mirrored cooling meter. */
                MirroredCooling = 133,
                /** Mirrored end use measurement device for electric vehicle charging. */
                MirroredElectricVehicleCharging = 134,
                /** Mirrored photovoltaic generation meter. */
                MirroredPvGeneration = 135,
                /** Mirrored wind turbine generation meter. */
                MirroredWindTurbineGeneration = 136,
                /** Mirrored water turbine generation meter. */
                MirroredWaterTurbineGeneration = 137,
                /** Mirrored micro generation meter. */
                MirroredMicroGeneration = 138,
                /** Mirrored solar hot water generation meter. */
                MirroredSolarHotWaterGeneration = 139,
                /** Mirrored electricity meter, element or phase 1. */
                MirroredElectricPhase1 = 140,
                /** Mirrored electricity meter, element or phase 2. */
                MirroredElectricPhase2 = 141,
                /** Mirrored electricity meter, element or phase 3. */
                MirroredElectricPhase3 = 142,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `MeteringServer` and sends the
        commands the server receives. The enums and constants of `MeteringServer` are also in its code (`_<@MeteringServer>`).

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
        struct MeteringClient : Host, _<@MeteringServer> {

            /** ZCL 10.4.3.2: the attributes of the Metering client, kept by the mirror endpoint of an ESI. */
            public enum ClientAttribute : ushort {
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                FunctionalNotificationFlags = 0x0000,
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                NotificationFlags2 = 0x0001,
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                NotificationFlags3 = 0x0002,
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                NotificationFlags4 = 0x0003,
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                NotificationFlags5 = 0x0004,
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                NotificationFlags6 = 0x0005,
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                NotificationFlags7 = 0x0006,
                /** ZCL 10.4.3.2.1, Notification: map32, 0x00000000 to 0xFFFFFFFF, read, default 0, optional. */
                NotificationFlags8 = 0x0007,
            }

            #region ZCL 10.4.3.3.1: commands the Metering client sends.

            /** ZCL 10.4.3.3.1.1: asks for interval data. */
            public class GetProfile {
                public const byte COMMAND_ID = 0x00;
                /** The quantity wanted. */
                MeteringServer.IntervalChannel interval_channel;
                /** The newest block ending at or before this time; 0 means the newest. */
                UtcTime end_time;
                /** How many intervals, at most MaxNumberOfPeriodsDelivered. */
                byte number_of_periods;
            }

            /** ZCL 10.4.3.3.1.2: the ESI answers RequestMirror with the endpoint of the mirror. */
            public class RequestMirrorResponse {
                public const byte COMMAND_ID = 0x01;
                /** The endpoint of the mirror (0x0001..0x00F0 in the low octet); 0xFFFF when the ESI cannot mirror the meter. */
                ushort endpoint_id;
            }

            /** ZCL 10.4.3.3.1.3: the ESI answers RemoveMirror. */
            public class MirrorRemoved {
                public const byte COMMAND_ID = 0x02;
                /** The endpoint that held the mirror. */
                ushort removed_endpoint_id;
            }

            /** ZCL 10.4.3.3.1.4: asks the meter to update its readings faster for a while. */
            public class RequestFastPollMode {
                public const byte COMMAND_ID = 0x03;
                /** The update period wanted, seconds. */
                byte fast_poll_update_period;
                /** How long, minutes (at most 15). */
                byte duration;
            }

            /** ZCL 10.4.3.3.1.5: sets up snapshot schedules, possibly over several commands. */
            public class ScheduleSnapshot {
                public const byte COMMAND_ID = 0x04;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the schedules. */
                byte total_number_of_commands;
                /** The schedules. */
                [D(255)] MeteringServer.SnapshotSchedule[,,] snapshot_schedules;
            }

            /** ZCL 10.4.3.3.1.6: takes a snapshot now. */
            public class TakeSnapshot {
                public const byte COMMAND_ID = 0x05;
                /** The cause the snapshot will carry. */
                MeteringServer.SnapshotCause snapshot_cause;
            }

            /** ZCL 10.4.3.3.1.7: asks for stored snapshots. */
            public class GetSnapshot {
                public const byte COMMAND_ID = 0x06;
                /** Snapshots taken at or after this time. */
                UtcTime earliest_start_time;
                /** Snapshots taken at or before this time. */
                UtcTime latest_end_time;
                /** Which of the matching snapshots to return: 0 the first, 1 the second, and so on. */
                byte snapshot_offset;
                /** Only snapshots with these causes; 0xFFFFFFFF means any. */
                MeteringServer.SnapshotCause snapshot_cause;
            }

            /** ZCL 10.4.3.3.1.8: starts a sampling session. */
            public class StartSampling {
                public const byte COMMAND_ID = 0x07;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When sampling starts; 0 means now. */
                UtcTime start_sampling_time;
                /** The quantity to sample. */
                MeteringServer.SampleType sample_type;
                /** Seconds between samples. */
                ushort sample_request_interval;
                /** How many samples to keep. */
                ushort max_number_of_samples;
            }

            /** ZCL 10.4.3.3.1.9: asks for the samples of a session. */
            public class GetSampledData {
                public const byte COMMAND_ID = 0x08;
                /** The session. */
                ushort sample_id;
                /** The earliest sample wanted. */
                UtcTime earliest_sample_time;
                /** The quantity sampled. */
                MeteringServer.SampleType sample_type;
                /** How many samples. */
                ushort number_of_samples;
            }

            /** ZCL 10.4.3.3.1.10: the mirror answers a push of the meter with the notification flags it holds. */
            public class MirrorReportAttributeResponse {
                public const byte COMMAND_ID = 0x09;
                /** The scheme in use. */
                MeteringServer.NotificationScheme notification_scheme;
                /** The flag attributes, in the order of the scheme (scheme A: FunctionalNotificationFlags; scheme B: it and NotificationFlags2..5). */
                [D(8)] uint[,,] notification_flags;
            }

            /** ZCL 10.4.3.3.1.11: resets the LoadLimitCounter attribute. */
            public class ResetLoadLimitCounter {
                public const byte COMMAND_ID = 0x0A;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
            }

            /** ZCL 10.4.3.3.1.12: asks the meter to change the supply (from the head end). */
            public class ChangeSupply {
                public const byte COMMAND_ID = 0x0B;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the change was requested. */
                UtcTime request_date_time;
                /** When to make it; 0 means now, 0xFFFFFFFF cancels a pending change. */
                UtcTime implementation_date_time;
                /** The supply state wanted (Off, OffArmed or On). */
                MeteringServer.SupplyStatus proposed_supply_status;
                /** Table 10-112: bit 0 set asks for a Supply Status Response. */
                byte supply_control_bits;
            }

            /** ZCL 10.4.3.3.1.13: a local change of the supply, from a device of the premises. */
            public class LocalChangeSupply {
                public const byte COMMAND_ID = 0x0C;
                /** Table 10-113: OffArmed or On. */
                MeteringServer.SupplyStatus proposed_supply_status;
            }

            /** ZCL 10.4.3.3.1.14: sets the supply state the meter applies after each kind of event. */
            public class SetSupplyStatus {
                public const byte COMMAND_ID = 0x0D;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The supply state after a tamper event. */
                MeteringServer.SupplyStatus supply_tamper_state;
                /** The supply state when the supply is depleted. */
                MeteringServer.SupplyStatus supply_depletion_state;
                /** The supply state after uncontrolled flow. */
                MeteringServer.SupplyStatus supply_uncontrolled_flow_state;
                /** The supply state when the load limit is exceeded. */
                MeteringServer.SupplyStatus load_limit_supply_state;
            }

            /** ZCL 10.4.3.3.1.15: sets the threshold of uncontrolled flow detection (gas and water). */
            public class SetUncontrolledFlowThreshold {
                public const byte COMMAND_ID = 0x0E;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The flow above which flow counts as uncontrolled. */
                ushort uncontrolled_flow_threshold;
                /** The unit of the threshold. */
                UnitOfMeasure unit_of_measure;
                /** Multiplier of the threshold. */
                ushort multiplier;
                /** Divisor of the threshold. */
                ushort divisor;
                /** Seconds the flow must stay above the threshold. */
                byte stabilisation_period;
                /** Seconds over which the flow is measured. */
                ushort measurement_period;
            }
            #endregion
        }

        /**
        The client and the server side of the Metering cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface MeteringLink : Connects<MeteringClient, MeteringServer> {
            /** ZCL 10.4: the Metering cluster; left is the client (or the mirror of an ESI), right the server (the meter). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(MeteringClient.GetProfile, MeteringClient.RequestMirrorResponse, MeteringClient.MirrorRemoved, MeteringClient.RequestFastPollMode, MeteringClient.ScheduleSnapshot, MeteringClient.TakeSnapshot, MeteringClient.GetSnapshot, MeteringClient.StartSampling, MeteringClient.GetSampledData, MeteringClient.MirrorReportAttributeResponse, MeteringClient.ResetLoadLimitCounter, MeteringClient.ChangeSupply, MeteringClient.LocalChangeSupply, MeteringClient.SetSupplyStatus, MeteringClient.SetUncontrolledFlowThreshold)>/*ā*/]
            [____________r<(MeteringServer.GetProfileResponse, MeteringServer.RequestMirror, MeteringServer.RemoveMirror, MeteringServer.RequestFastPollModeResponse, MeteringServer.ScheduleSnapshotResponse, MeteringServer.TakeSnapshotResponse, MeteringServer.PublishSnapshot, MeteringServer.GetSampledDataResponse, MeteringServer.ConfigureMirror, MeteringServer.ConfigureNotificationScheme, MeteringServer.ConfigureNotificationFlags, MeteringServer.GetNotifiedMessage, MeteringServer.SupplyStatusResponse, MeteringServer.StartSamplingResponse)>/*ÿ*/]
            struct MeteringCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class MeteringApsDelivery : Modify<ApsDelivery>, _<(MeteringClient.GetProfile, MeteringClient.RequestMirrorResponse, MeteringClient.MirrorRemoved, MeteringClient.RequestFastPollMode, MeteringClient.ScheduleSnapshot, MeteringClient.TakeSnapshot, MeteringClient.GetSnapshot, MeteringClient.StartSampling, MeteringClient.GetSampledData, MeteringClient.MirrorReportAttributeResponse, MeteringClient.ResetLoadLimitCounter, MeteringClient.ChangeSupply, MeteringClient.LocalChangeSupply, MeteringClient.SetSupplyStatus, MeteringClient.SetUncontrolledFlowThreshold, MeteringServer.GetProfileResponse, MeteringServer.RequestMirror, MeteringServer.RemoveMirror, MeteringServer.RequestFastPollModeResponse, MeteringServer.ScheduleSnapshotResponse, MeteringServer.TakeSnapshotResponse, MeteringServer.PublishSnapshot, MeteringServer.GetSampledDataResponse, MeteringServer.ConfigureMirror, MeteringServer.ConfigureNotificationScheme, MeteringServer.ConfigureNotificationFlags, MeteringServer.GetNotifiedMessage, MeteringServer.SupplyStatusResponse, MeteringServer.StartSamplingResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class MeteringZclHeader : Modify<ZclHeader>, _<(MeteringClient.GetProfile, MeteringClient.RequestMirrorResponse, MeteringClient.MirrorRemoved, MeteringClient.RequestFastPollMode, MeteringClient.ScheduleSnapshot, MeteringClient.TakeSnapshot, MeteringClient.GetSnapshot, MeteringClient.StartSampling, MeteringClient.GetSampledData, MeteringClient.MirrorReportAttributeResponse, MeteringClient.ResetLoadLimitCounter, MeteringClient.ChangeSupply, MeteringClient.LocalChangeSupply, MeteringClient.SetSupplyStatus, MeteringClient.SetUncontrolledFlowThreshold, MeteringServer.GetProfileResponse, MeteringServer.RequestMirror, MeteringServer.RemoveMirror, MeteringServer.RequestFastPollModeResponse, MeteringServer.ScheduleSnapshotResponse, MeteringServer.TakeSnapshotResponse, MeteringServer.PublishSnapshot, MeteringServer.GetSampledDataResponse, MeteringServer.ConfigureMirror, MeteringServer.ConfigureNotificationScheme, MeteringServer.ConfigureNotificationFlags, MeteringServer.GetNotifiedMessage, MeteringServer.SupplyStatusResponse, MeteringServer.StartSamplingResponse)> { }
    }
}
