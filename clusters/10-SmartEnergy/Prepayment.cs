// Zigbee Cluster Library revision 8, ZCL 10.8 Prepayment: the Prepayment cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PrepaymentClient.ChangeDebt'/>Ĉ                        35
        <see cref='PrepaymentClient.ChangePaymentMode'/>Č                 39
        <see cref='PrepaymentClient.ConsumerTopUp'/>Ċ                     37
        <see cref='PrepaymentClient.CreditAdjustment'/>ċ                  38
        <see cref='PrepaymentClient.EmergencyCreditSetup'/>ĉ              36
        <see cref='PrepaymentClient.GetDebtRepaymentLog'/>Đ               43
        <see cref='PrepaymentClient.GetPrepaySnapshot'/>č                 40
        <see cref='PrepaymentClient.GetTopUpLog'/>Ď                       41
        <see cref='PrepaymentClient.SelectAvailableEmergencyCredit'/>ć    34
        <see cref='PrepaymentClient.SetLowCreditWarningLevel'/>ď          42
        <see cref='PrepaymentClient.SetMaximumCreditLimit'/>đ             44
        <see cref='PrepaymentClient.SetOverallDebtCap'/>Ē                 45
        <see cref='PrepaymentServer.Attribute'/>Ĕ
        <see cref='PrepaymentServer.ChangePaymentModeResponse'/>ă         30
        <see cref='PrepaymentServer.Cluster'/>ē
        <see cref='PrepaymentServer.ConsumerTopUpResponse'/>Ą             31
        <see cref='PrepaymentServer.CreditType'/>Ě
        <see cref='PrepaymentServer.DebtAmountType'/>ę
        <see cref='PrepaymentServer.DebtCreditStatus'/>ÿ
        <see cref='PrepaymentServer.DebtRecord'/>ā
        <see cref='PrepaymentServer.DebtRecoveryMethod'/>Ė
        <see cref='PrepaymentServer.DebtType'/>ě
        <see cref='PrepaymentServer.OriginatingDevice'/>Ę
        <see cref='PrepaymentServer.PaymentControlConfiguration'/>ĕ
        <see cref='PrepaymentServer.PublishDebtLog'/>Ć                    33
        <see cref='PrepaymentServer.PublishPrepaySnapshot'/>Ă             29
        <see cref='PrepaymentServer.PublishTopUpLog'/>ą                   32
        <see cref='PrepaymentServer.RecoveryFrequency'/>ė
        <see cref='PrepaymentServer.ResultType'/>Ğ
        <see cref='PrepaymentServer.SnapshotCause'/>Ĝ
        <see cref='PrepaymentServer.SnapshotPayloadType'/>ĝ
        <see cref='PrepaymentServer.TopUp'/>Ā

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
        <see cref='ZclPrepayment'/>ĝŃǳǜĎ Ǐį

        hosts
        <see cref='PrepaymentServer'/>ÿ
        <see cref='PrepaymentClient'/>Ā

        connections
        <see cref='PrepaymentLink'/>ÿ

        states
        <see cref='PrepaymentLink.PrepaymentCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.8 Prepayment. The two sides of the cluster are hosts: `PrepaymentServer` holds the attributes and answers,
    `PrepaymentClient` uses them; they talk over `PrepaymentLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPrepayment : ZigbeeCore {
        /**
        ZCL 10.8: the Prepayment cluster. The meter (server) runs credit, emergency credit, debts and top-ups; the
        ESI or an in-home display (client) tops up, configures debts and credit, and reads logs and snapshots.
        The client has no attributes.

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
        struct PrepaymentServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0705;
            }

            /** ZCL 10.8.2.2: the attributes of the Prepayment server. Sets repeated per record (top-ups #1..#5, debts #1..#3) carry the record number in their names. */
            public enum Attribute : ushort {
                /** ZCL 10.8.2.2.1, Prepayment Information: map16 0x0000 to 0xFFFF R 0x0000 M. */
                PaymentControlConfiguration = 0x0000,
                /** ZCL 10.8.2.2.1, Prepayment Information: int32 -2147483647 to 2147483647 R - O. */
                CreditRemaining = 0x0001,
                /** ZCL 10.8.2.2.1, Prepayment Information: int32 -2147483647 to 2147483647 R - O. */
                EmergencyCreditRemaining = 0x0002,
                /** ZCL 10.8.2.2.1, Prepayment Information: map8 0x00 to 0x40 R 0x00 O. */
                CreditStatus = 0x0003,
                /** ZCL 10.8.2.2.1, Prepayment Information: UTC R - O. */
                CreditRemainingTimeStamp = 0x0004,
                /** ZCL 10.8.2.2.1, Prepayment Information: int32 -2147483647 to 2147483647 R - O. */
                AccumulatedDebt = 0x0005,
                /** ZCL 10.8.2.2.1, Prepayment Information: int32 -2147483647 to 2147483647 R - O. */
                OverallDebtCap = 0x0006,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                EmergencyCreditLimitAllowance = 0x0010,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                EmergencyCreditThreshold = 0x0011,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                TotalCreditAdded = 0x0020,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                MaxCreditLimit = 0x0021,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                MaxCreditPerTopUp = 0x0022,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint8 0x00 to 0xFF R 0x0A O. */
                FriendlyCreditWarning = 0x0030,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                LowCreditWarning = 0x0031,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint32 0x00000000 to 0xFFFFFFFF RW - O. */
                IHDLowCreditWarning = 0x0032,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint8 0x00 to 0xFF R 60 O. */
                InterruptSuspendTime = 0x0033,
                /** ZCL 10.8.2.2.1, Prepayment Information: uint16 0x0000 to 0xFFFF R - O. */
                RemainingFriendlyCreditTime = 0x0034,
                /** ZCL 10.8.2.2.1, Prepayment Information: UTC R - O. */
                NextFriendlyCreditPeriod = 0x0035,
                /** ZCL 10.8.2.2.1, Prepayment Information: int32 -2147483647 to 2147483647 R - O. */
                CutOffValue = 0x0040,
                /** ZCL 10.8.2.2.1, Prepayment Information: octstr 1 to 21 Octets RW - O. */
                TokenCarrierID = 0x0080,
                /** ZCL 10.8.2.2.2, Top-up: UTC R - O. */
                TopupDateTime1 = 0x0100,
                /** ZCL 10.8.2.2.2, Top-up: int32 -2147483647 to 2147483647 R - O. */
                TopupAmount1 = 0x0101,
                /** ZCL 10.8.2.2.2, Top-up: enum8 0x00 to 0xFF R - O. */
                OriginatingDevice1 = 0x0102,
                /** ZCL 10.8.2.2.2, Top-up: octstr 1 to 26 Octets R - O. */
                TopupCode1 = 0x0103,
                /** ZCL 10.8.2.2.2, Top-up: UTC R - O. */
                TopupDateTime2 = 0x0110,
                /** ZCL 10.8.2.2.2, Top-up: int32 -2147483647 to 2147483647 R - O. */
                TopupAmount2 = 0x0111,
                /** ZCL 10.8.2.2.2, Top-up: enum8 0x00 to 0xFF R - O. */
                OriginatingDevice2 = 0x0112,
                /** ZCL 10.8.2.2.2, Top-up: octstr 1 to 26 Octets R - O. */
                TopupCode2 = 0x0113,
                /** ZCL 10.8.2.2.2, Top-up: UTC R - O. */
                TopupDateTime3 = 0x0120,
                /** ZCL 10.8.2.2.2, Top-up: int32 -2147483647 to 2147483647 R - O. */
                TopupAmount3 = 0x0121,
                /** ZCL 10.8.2.2.2, Top-up: enum8 0x00 to 0xFF R - O. */
                OriginatingDevice3 = 0x0122,
                /** ZCL 10.8.2.2.2, Top-up: octstr 1 to 26 Octets R - O. */
                TopupCode3 = 0x0123,
                /** ZCL 10.8.2.2.2, Top-up: UTC R - O. */
                TopupDateTime4 = 0x0130,
                /** ZCL 10.8.2.2.2, Top-up: int32 -2147483647 to 2147483647 R - O. */
                TopupAmount4 = 0x0131,
                /** ZCL 10.8.2.2.2, Top-up: enum8 0x00 to 0xFF R - O. */
                OriginatingDevice4 = 0x0132,
                /** ZCL 10.8.2.2.2, Top-up: octstr 1 to 26 Octets R - O. */
                TopupCode4 = 0x0133,
                /** ZCL 10.8.2.2.2, Top-up: UTC R - O. */
                TopupDateTime5 = 0x0140,
                /** ZCL 10.8.2.2.2, Top-up: int32 -2147483647 to 2147483647 R - O. */
                TopupAmount5 = 0x0141,
                /** ZCL 10.8.2.2.2, Top-up: enum8 0x00 to 0xFF R - O. */
                OriginatingDevice5 = 0x0142,
                /** ZCL 10.8.2.2.2, Top-up: octstr 1 to 26 Octets R - O. */
                TopupCode5 = 0x0143,
                /** ZCL 10.8.2.2.3, Debt: octstr 1 to 13 Octets R - O. */
                DebtLabel1 = 0x0210,
                /** ZCL 10.8.2.2.3, Debt: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                DebtAmount1 = 0x0211,
                /** ZCL 10.8.2.2.3, Debt: enum8 0x00 to 0xFF R - O. */
                DebtRecoveryMethod1 = 0x0212,
                /** ZCL 10.8.2.2.3, Debt: UTC R - O. */
                DebtRecoveryStartTime1 = 0x0213,
                /** ZCL 10.8.2.2.3, Debt: uint16 0x0000 to 0x05A0 R 0 O. */
                DebtRecoveryCollectionTime1 = 0x0214,
                /** ZCL 10.8.2.2.3, Debt: enum8 0x00 to 0xFF R - O. */
                DebtRecoveryFrequency1 = 0x0216,
                /** ZCL 10.8.2.2.3, Debt: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                DebtRecoveryAmount1 = 0x0217,
                /** ZCL 10.8.2.2.3, Debt: uint16 0x0000 to 0x2710 R 0 O. */
                DebtRecoveryTopUpPercentage1 = 0x0219,
                /** ZCL 10.8.2.2.3, Debt: octstr 1 to 13 Octets R - O. */
                DebtLabel2 = 0x0220,
                /** ZCL 10.8.2.2.3, Debt: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                DebtAmount2 = 0x0221,
                /** ZCL 10.8.2.2.3, Debt: enum8 0x00 to 0xFF R - O. */
                DebtRecoveryMethod2 = 0x0222,
                /** ZCL 10.8.2.2.3, Debt: UTC R - O. */
                DebtRecoveryStartTime2 = 0x0223,
                /** ZCL 10.8.2.2.3, Debt: uint16 0x0000 to 0x05A0 R 0 O. */
                DebtRecoveryCollectionTime2 = 0x0224,
                /** ZCL 10.8.2.2.3, Debt: enum8 0x00 to 0xFF R - O. */
                DebtRecoveryFrequency2 = 0x0226,
                /** ZCL 10.8.2.2.3, Debt: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                DebtRecoveryAmount2 = 0x0227,
                /** ZCL 10.8.2.2.3, Debt: uint16 0x0000 to 0x2710 R 0 O. */
                DebtRecoveryTopUpPercentage2 = 0x0229,
                /** ZCL 10.8.2.2.3, Debt: octstr 1 to 13 Octets R - O. */
                DebtLabel3 = 0x0230,
                /** ZCL 10.8.2.2.3, Debt: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                DebtAmount3 = 0x0231,
                /** ZCL 10.8.2.2.3, Debt: enum8 0x00 to 0xFF R - O. */
                DebtRecoveryMethod3 = 0x0232,
                /** ZCL 10.8.2.2.3, Debt: UTC R - O. */
                DebtRecoveryStartTime3 = 0x0233,
                /** ZCL 10.8.2.2.3, Debt: uint16 0x0000 to 0x05A0 R 0 O. */
                DebtRecoveryCollectionTime3 = 0x0234,
                /** ZCL 10.8.2.2.3, Debt: enum8 0x00 to 0xFF R - O. */
                DebtRecoveryFrequency3 = 0x0236,
                /** ZCL 10.8.2.2.3, Debt: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                DebtRecoveryAmount3 = 0x0237,
                /** ZCL 10.8.2.2.3, Debt: uint16 0x0000 to 0x2710 R 0 O. */
                DebtRecoveryTopUpPercentage3 = 0x0239,
                /** ZCL 10.8.2.2.5, Alarms: map16 0x0000 - 0xffff R 0x0000 O. */
                PrepaymentAlarmStatus = 0x0400,
                /** ZCL 10.8.2.2.5, Alarms: map16 0x0000 - 0xffff RW 0xFFFF O. */
                PrepayGenericAlarmMask = 0x0401,
                /** ZCL 10.8.2.2.5, Alarms: map16 0x0000 - 0xffff RW 0xFFFF O. */
                PrepaySwitchAlarmMask = 0x0402,
                /** ZCL 10.8.2.2.5, Alarms: map16 0x0000 - 0xffff RW 0xFFFF O. */
                PrepayEventAlarmMask = 0x0403,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: map8 0x00 to 0xFF R - O. */
                HistoricalCostConsumptionFormatting = 0x0500,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: enum8 0x00 to 0xFF R 0x00 O. */
                ConsumptionUnitofMeasurement = 0x0501,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: enum8 0x00 to 0xFF R - O. */
                CurrencyScalingFactor = 0x0502,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint16 0x0000 to 0xFFFF R - O. */
                Currency = 0x0503,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentDayCostConsumptionDelivered = 0x051C,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentDayCostConsumptionReceived = 0x051D,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDayCostConsumptionDelivered = 0x051E,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDayCostConsumptionReceived = 0x051F,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay2CostConsumptionDelivered = 0x0520,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay2CostConsumptionReceived = 0x0521,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay3CostConsumptionDelivered = 0x0522,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay3CostConsumptionReceived = 0x0523,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay4CostConsumptionDelivered = 0x0524,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay4CostConsumptionReceived = 0x0525,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay5CostConsumptionDelivered = 0x0526,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay5CostConsumptionReceived = 0x0527,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay6CostConsumptionDelivered = 0x0528,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay6CostConsumptionReceived = 0x0529,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay7CostConsumptionDelivered = 0x052A,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay7CostConsumptionReceived = 0x052B,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay8CostConsumptionDelivered = 0x052C,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousDay8CostConsumptionReceived = 0x052D,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentWeekCostConsumptionDelivered = 0x0530,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentWeekCostConsumptionReceived = 0x0531,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeekCostConsumptionDelivered = 0x0532,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeekCostConsumptionReceived = 0x0533,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek2CostConsumptionDelivered = 0x0534,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek2CostConsumptionReceived = 0x0535,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek3CostConsumptionDelivered = 0x0536,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek3CostConsumptionReceived = 0x0537,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek4CostConsumptionDelivered = 0x0538,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek4CostConsumptionReceived = 0x0539,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek5CostConsumptionDelivered = 0x053A,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousWeek5CostConsumptionReceived = 0x053B,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentMonthCostConsumptionDelivered = 0x0540,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                CurrentMonthCostConsumptionReceived = 0x0541,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonthCostConsumptionDelivered = 0x0542,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonthCostConsumptionReceived = 0x0543,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth2CostConsumptionDelivered = 0x0544,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth2CostConsumptionReceived = 0x0545,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth3CostConsumptionDelivered = 0x0546,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth3CostConsumptionReceived = 0x0547,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth4CostConsumptionDelivered = 0x0548,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth4CostConsumptionReceived = 0x0549,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth5CostConsumptionDelivered = 0x054A,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth5CostConsumptionReceived = 0x054B,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth6CostConsumptionDelivered = 0x054C,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth6CostConsumptionReceived = 0x054D,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth7CostConsumptionDelivered = 0x054E,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth7CostConsumptionReceived = 0x054F,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth8CostConsumptionDelivered = 0x0550,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth8CostConsumptionReceived = 0x0551,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth9CostConsumptionDelivered = 0x0552,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth9CostConsumptionReceived = 0x0553,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth10CostConsumptionDelivered = 0x0554,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth10CostConsumptionReceived = 0x0555,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth11CostConsumptionDelivered = 0x0556,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth11CostConsumptionReceived = 0x0557,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth12CostConsumptionDelivered = 0x0558,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth12CostConsumptionReceived = 0x0559,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth13CostConsumptionDelivered = 0x055A,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                PreviousMonth13CostConsumptionReceived = 0x055B,
                /** ZCL 10.8.2.2.6, Historical Cost Consumption Information: uint16 0x0000 to 0x173C R 0x0000 O. */
                HistoricalFreezeTime = 0x055C,
            }

            /** ZCL 10.8.2.2.1.1, Table 10-146: the PaymentControlConfiguration bits (bits 3 and 5 are not defined). */
            [Flags]
            public enum PaymentControlConfiguration : ushort {
                /** The supply can be disconnected. */
                DisconnectionEnabled = 1 << 0,
                /** Prepayment is enabled. */
                PrepaymentEnabled = 1 << 1,
                /** Credit management is enabled. */
                CreditManagementEnabled = 1 << 2,
                /** Credit is shown on a display. */
                CreditDisplayEnabled = 1 << 4,
                /** Account base. */
                AccountBase = 1 << 6,
                /** A contactor is fitted. */
                ContactorFitted = 1 << 7,
                /** Standing charge configuration. */
                StandingChargeConfiguration = 1 << 8,
                /** Emergency standing charge configuration. */
                EmergencyStandingChargeConfiguration = 1 << 9,
                /** Debt configuration. */
                DebtConfiguration = 1 << 10,
                /** Emergency debt configuration. */
                EmergencyDebtConfiguration = 1 << 11,
            }

            /** ZCL 10.8.2.2.3.3, Table 10-151: how a debt is recovered. */
            public enum DebtRecoveryMethod : byte {
                /** A fixed amount per period. */
                TimeBased = 0x00,
                /** A percentage of each top-up. */
                PercentageBased = 0x01,
                /** Catch-up over a fixed period. */
                CatchUpBased = 0x02,
            }

            /** ZCL 10.8.2.2.3.6, Table 10-152: the period of a time-based debt recovery. */
            public enum RecoveryFrequency : byte {
                /** Per hour. */
                PerHour = 0x00,
                /** Per day. */
                PerDay = 0x01,
                /** Per week. */
                PerWeek = 0x02,
                /** Per month. */
                PerMonth = 0x03,
                /** Per quarter. */
                PerQuarter = 0x04,
            }

            /** ZCL 10.8.2.3.1, Table 10-162: the device a command originated from. */
            public enum OriginatingDevice : byte {
                /** The energy service interface. */
                EnergyServiceInterface = 0x00,
                /** The meter. */
                Meter = 0x01,
                /** An in-home display. */
                InHomeDisplay = 0x02,
            }

            /** ZCL 10.8.2.3.3, Table 10-163: which debt a Change Debt sets, and whether the amount replaces or adds. */
            public enum DebtAmountType : byte {
                /** Debt 1, absolute amount. */
                Type1Absolute = 0x00,
                /** Debt 1, incremental amount. */
                Type1Incremental = 0x01,
                /** Debt 2, absolute amount. */
                Type2Absolute = 0x02,
                /** Debt 2, incremental amount. */
                Type2Incremental = 0x03,
                /** Debt 3, absolute amount. */
                Type3Absolute = 0x04,
                /** Debt 3, incremental amount. */
                Type3Incremental = 0x05,
            }

            /** ZCL 10.8.2.3.6, Table 10-164: whether a credit adjustment adds or replaces. */
            public enum CreditType : byte {
                /** Added to the credit. */
                Incremental = 0x00,
                /** Replaces the credit. */
                Absolute = 0x01,
            }

            /** ZCL 10.8.2.3.11, Table 10-165: a debt register. */
            public enum DebtType : byte {
                /** Debt 1. */
                Debt1 = 0x00,
                /** Debt 2. */
                Debt2 = 0x01,
                /** Debt 3. */
                Debt3 = 0x02,
                /** All debts. */
                AllDebts = 0xFF,
            }

            /** ZCL 10.8.2.4.2, Table 10-167: why a prepayment snapshot was taken (bits 2, 5..9, 11, 15..17 are reserved for the Metering cluster). */
            [Flags]
            public enum SnapshotCause : uint {
                /** General. */
                General = 1u << 0,
                /** End of a billing period. */
                EndOfBillingPeriod = 1u << 1,
                /** Tariff information changed. */
                ChangeOfTariffInformation = 1u << 3,
                /** Price matrix changed. */
                ChangeOfPriceMatrix = 1u << 4,
                /** Triggered by a client. */
                ManuallyTriggeredFromClient = 1u << 10,
                /** Change of tenancy. */
                ChangeOfTenancy = 1u << 12,
                /** Change of supplier. */
                ChangeOfSupplier = 1u << 13,
                /** Change of meter mode. */
                ChangeOfMeterMode = 1u << 14,
                /** A top-up was added. */
                TopUpAddition = 1u << 18,
                /** A debt or credit was added. */
                DebtCreditAddition = 1u << 19,
            }

            /** ZCL 10.8.2.4.2, Table 10-168: the shape of a prepayment snapshot. */
            public enum SnapshotPayloadType : byte {
                /** Debt and credit status. */
                DebtCreditStatus = 0x00,
                /** Not used. */
                NotUsed = 0xFF,
            }

            /** ZCL 10.8.2.4.4, Table 10-170: the outcome of a top-up. */
            public enum ResultType : byte {
                /** Accepted. */
                Accepted = 0x00,
                /** Rejected: invalid top-up. */
                RejectedInvalidTopUp = 0x01,
                /** Rejected: duplicate top-up. */
                RejectedDuplicateTopUp = 0x02,
                /** Rejected: error. */
                RejectedError = 0x03,
                /** Rejected: maximum credit reached. */
                RejectedMaxCreditReached = 0x04,
                /** Rejected: keypad locked. */
                RejectedKeypadLock = 0x05,
                /** Rejected: top-up value too large. */
                RejectedTopUpValueTooLarge = 0x06,
                /** Accepted, supply enabled. */
                AcceptedSupplyEnabled = 0x10,
                /** Accepted, supply disabled. */
                AcceptedSupplyDisabled = 0x11,
                /** Accepted, supply armed. */
                AcceptedSupplyArmed = 0x12,
            }

            /** ZCL 10.8.2.4.2, Figure 10-147: the debt and credit status snapshot. */
            public class DebtCreditStatus {
                /** Accumulated debt. */
                int accumulated_debt;
                /** Debt 1 remaining. */
                uint type1_debt_remaining;
                /** Debt 2 remaining. */
                uint type2_debt_remaining;
                /** Debt 3 remaining. */
                uint type3_debt_remaining;
                /** Emergency credit remaining. */
                int emergency_credit_remaining;
                /** Credit remaining. */
                int credit_remaining;
            }

            /** ZCL 10.8.2.4.5, Figure 10-151: one top-up record. */
            public class TopUp {
                /** The top-up code, up to 25 characters. */
                [D(+25)] string top_up_code;
                /** The amount, in currency or in units. */
                int top_up_amount;
                /** When it was applied. */
                UtcTime top_up_time;
            }

            /** ZCL 10.8.2.4.6, Figure 10-153: one debt repayment record. */
            public class DebtRecord {
                /** When the amount was collected. */
                UtcTime collection_time;
                /** The amount collected. */
                uint amount_collected;
                /** The debt it was collected for. */
                DebtType debt_type;
                /** The debt still outstanding. */
                uint outstanding_debt;
            }

            #region ZCL 10.8.2.4: commands the Prepayment server sends.

            /** ZCL 10.8.2.4.1: id 0x00 was Supply Status Response, moved to the Metering cluster; kept here as a constant only. */
            public const byte SUPPLY_STATUS_RESPONSE_COMMAND_ID_MOVED_TO_METERING = 0x00;

            /** ZCL 10.8.2.4.2: one prepayment snapshot (or part of one). */
            public class PublishPrepaySnapshot {
                public const byte COMMAND_ID = 0x01;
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
                /** The shape of the payload. */
                SnapshotPayloadType snapshot_payload_type;
                /** The debt and credit status (when the type is DebtCreditStatus). */
                DebtCreditStatus? snapshot_payload;
            }

            /** ZCL 10.8.2.4.3: answers Change Payment Mode. */
            public class ChangePaymentModeResponse {
                public const byte COMMAND_ID = 0x02;
                /** Table 10-169: bit 0 set when friendly credit is enabled. */
                byte friendly_credit;
                /** The calendar (IssuerCalendarID of the Calendar cluster) of the friendly credit periods. */
                uint friendly_credit_calendar_id;
                /** The emergency credit allowed. */
                uint emergency_credit_limit;
                /** The credit below which emergency credit may be selected. */
                uint emergency_credit_threshold;
            }

            /** ZCL 10.8.2.4.4: answers Consumer Top Up. */
            public class ConsumerTopUpResponse {
                public const byte COMMAND_ID = 0x03;
                /** The outcome. */
                ResultType result_type;
                /** The value of the top-up; 0xFFFFFFFF when not accepted. */
                int top_up_value;
                /** Where the top-up came from. */
                OriginatingDevice source_of_top_up;
                /** The credit now. */
                int credit_remaining;
            }

            /** ZCL 10.8.2.4.5: top-up records, possibly over several commands. */
            public class PublishTopUpLog {
                public const byte COMMAND_ID = 0x05;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the log. */
                byte total_number_of_commands;
                /** The records. */
                [D(255)] TopUp[,,] top_ups;
            }

            /** ZCL 10.8.2.4.6: debt repayment records, possibly over several commands. */
            public class PublishDebtLog {
                public const byte COMMAND_ID = 0x06;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the log. */
                byte total_number_of_commands;
                /** The records. */
                [D(255)] DebtRecord[,,] debts;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PrepaymentServer` and sends the
        commands the server receives. The enums and constants of `PrepaymentServer` are also in its code (`_<@PrepaymentServer>`).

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
        struct PrepaymentClient : Host, _<@PrepaymentServer> {

            #region ZCL 10.8.2.3: commands the Prepayment client sends.

            /** ZCL 10.8.2.3.1: the consumer takes the emergency credit offered. */
            public class SelectAvailableEmergencyCredit {
                public const byte COMMAND_ID = 0x00;
                /** When the command was issued. */
                UtcTime command_issue_date_time;
                /** Where it came from. */
                PrepaymentServer.OriginatingDevice originating_device;
            }

            /** ZCL 10.8.2.3.2: id 0x01 was Change Supply, moved to the Metering cluster; kept here as a constant only. */
            public const byte CHANGE_SUPPLY_COMMAND_ID_MOVED_TO_METERING = 0x01;

            /** ZCL 10.8.2.3.3: sets or changes a debt and how it is recovered. */
            public class ChangeDebt {
                public const byte COMMAND_ID = 0x02;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The debt label, up to 12 characters. */
                [D(+12)] string debt_label;
                /** The amount. */
                int debt_amount;
                /** How it is recovered. */
                PrepaymentServer.DebtRecoveryMethod debt_recovery_method;
                /** Which debt, absolute or incremental. */
                PrepaymentServer.DebtAmountType debt_amount_type;
                /** When recovery starts; 0xFFFFFFFF leaves it unchanged. */
                UtcTime debt_recovery_start_time;
                /** Minutes after midnight when time-based recovery collects; 0xFFFF leaves it unchanged. */
                ushort debt_recovery_collection_time;
                /** The period of time-based recovery. */
                PrepaymentServer.RecoveryFrequency debt_recovery_frequency;
                /** The amount recovered per period. */
                int debt_recovery_amount;
                /** The percentage of each top-up recovered, in 0.01 % steps. */
                ushort debt_recovery_balance_percentage;
            }

            /** ZCL 10.8.2.3.4: sets up emergency credit. */
            public class EmergencyCreditSetup {
                public const byte COMMAND_ID = 0x03;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When it applies; 0 means now, 0xFFFFFFFF cancels a pending setup with this event id. */
                UtcTime start_time;
                /** The emergency credit allowed. */
                uint emergency_credit_limit;
                /** The credit below which emergency credit may be selected. */
                uint emergency_credit_threshold;
            }

            /** ZCL 10.8.2.3.5: the consumer enters a top-up code. */
            public class ConsumerTopUp {
                public const byte COMMAND_ID = 0x04;
                /** Where it came from. */
                PrepaymentServer.OriginatingDevice originating_device;
                /** The top-up code, up to 25 characters. */
                [D(+25)] string top_up_code;
            }

            /** ZCL 10.8.2.3.6: adjusts the credit. */
            public class CreditAdjustment {
                public const byte COMMAND_ID = 0x05;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When it applies; 0 means now, 0xFFFFFFFF cancels a pending adjustment with this event id. */
                UtcTime start_time;
                /** Added or replacing. */
                PrepaymentServer.CreditType credit_adjustment_type;
                /** The value, in currency or in units, positive or negative. */
                int credit_adjustment_value;
            }

            /** ZCL 10.8.2.3.7: switches between credit and prepayment modes. */
            public class ChangePaymentMode {
                public const byte COMMAND_ID = 0x06;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the change is made; 0 means now. */
                UtcTime implementation_date_time;
                /** The new PaymentControlConfiguration. */
                PrepaymentServer.PaymentControlConfiguration proposed_payment_control_configuration;
                /** The credit at which the supply is cut off. */
                int cut_off_value;
            }

            /** ZCL 10.8.2.3.8: asks for stored prepayment snapshots. */
            public class GetPrepaySnapshot {
                public const byte COMMAND_ID = 0x07;
                /** Snapshots taken at or after this time. */
                UtcTime earliest_start_time;
                /** Snapshots taken at or before this time. */
                UtcTime latest_end_time;
                /** Which of the matching snapshots to return: 0 the first, 1 the second, and so on. */
                byte snapshot_offset;
                /** Only snapshots with these causes; 0xFFFFFFFF means any. */
                PrepaymentServer.SnapshotCause snapshot_cause;
            }

            /** ZCL 10.8.2.3.9: asks for the top-up log, newest first. */
            public class GetTopUpLog {
                public const byte COMMAND_ID = 0x08;
                /** The newest top-up time to return. */
                UtcTime latest_end_time;
                /** The most records; 0 means all. */
                byte number_of_records;
            }

            /** ZCL 10.8.2.3.10: sets the LowCreditWarningLevel attribute. */
            public class SetLowCreditWarningLevel {
                public const byte COMMAND_ID = 0x09;
                /** The credit below which the consumer is warned. */
                uint low_credit_warning_level;
            }

            /** ZCL 10.8.2.3.11: asks for the debt repayment log, newest first. */
            public class GetDebtRepaymentLog {
                public const byte COMMAND_ID = 0x0A;
                /** The newest collection time to return. */
                UtcTime latest_end_time;
                /** The most records; 0 means all. */
                byte number_of_debts;
                /** The debt asked for. */
                PrepaymentServer.DebtType debt_type;
            }

            /** ZCL 10.8.2.3.12: sets the maximum credit. */
            public class SetMaximumCreditLimit {
                public const byte COMMAND_ID = 0x0B;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When it applies; 0 means now. */
                UtcTime implementation_date_time;
                /** The most credit the meter holds. */
                uint maximum_credit_level;
                /** The largest single top-up. */
                uint maximum_credit_per_top_up;
            }

            /** ZCL 10.8.2.3.13: sets the overall debt cap. */
            public class SetOverallDebtCap {
                public const byte COMMAND_ID = 0x0C;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When it applies; 0 means now. */
                UtcTime implementation_date_time;
                /** The cap of all debts together. */
                int overall_debt_cap;
            }
            #endregion
        }

        /**
        The client and the server side of the Prepayment cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PrepaymentLink : Connects<PrepaymentClient, PrepaymentServer> {
            /** ZCL 10.8: the Prepayment cluster; left is the client (ESI or display), right the server (the meter). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(PrepaymentClient.SelectAvailableEmergencyCredit, PrepaymentClient.ChangeDebt, PrepaymentClient.EmergencyCreditSetup, PrepaymentClient.ConsumerTopUp, PrepaymentClient.CreditAdjustment, PrepaymentClient.ChangePaymentMode, PrepaymentClient.GetPrepaySnapshot, PrepaymentClient.GetTopUpLog, PrepaymentClient.SetLowCreditWarningLevel, PrepaymentClient.GetDebtRepaymentLog, PrepaymentClient.SetMaximumCreditLimit, PrepaymentClient.SetOverallDebtCap)>/*ā*/]
            [____________r<(PrepaymentServer.PublishPrepaySnapshot, PrepaymentServer.ChangePaymentModeResponse, PrepaymentServer.ConsumerTopUpResponse, PrepaymentServer.PublishTopUpLog, PrepaymentServer.PublishDebtLog)>/*ÿ*/]
            struct PrepaymentCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class PrepaymentApsDelivery : Modify<ApsDelivery>, _<(PrepaymentClient.SelectAvailableEmergencyCredit, PrepaymentClient.ChangeDebt, PrepaymentClient.EmergencyCreditSetup, PrepaymentClient.ConsumerTopUp, PrepaymentClient.CreditAdjustment, PrepaymentClient.ChangePaymentMode, PrepaymentClient.GetPrepaySnapshot, PrepaymentClient.GetTopUpLog, PrepaymentClient.SetLowCreditWarningLevel, PrepaymentClient.GetDebtRepaymentLog, PrepaymentClient.SetMaximumCreditLimit, PrepaymentClient.SetOverallDebtCap, PrepaymentServer.PublishPrepaySnapshot, PrepaymentServer.ChangePaymentModeResponse, PrepaymentServer.ConsumerTopUpResponse, PrepaymentServer.PublishTopUpLog, PrepaymentServer.PublishDebtLog)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class PrepaymentZclHeader : Modify<ZclHeader>, _<(PrepaymentClient.SelectAvailableEmergencyCredit, PrepaymentClient.ChangeDebt, PrepaymentClient.EmergencyCreditSetup, PrepaymentClient.ConsumerTopUp, PrepaymentClient.CreditAdjustment, PrepaymentClient.ChangePaymentMode, PrepaymentClient.GetPrepaySnapshot, PrepaymentClient.GetTopUpLog, PrepaymentClient.SetLowCreditWarningLevel, PrepaymentClient.GetDebtRepaymentLog, PrepaymentClient.SetMaximumCreditLimit, PrepaymentClient.SetOverallDebtCap, PrepaymentServer.PublishPrepaySnapshot, PrepaymentServer.ChangePaymentModeResponse, PrepaymentServer.ConsumerTopUpResponse, PrepaymentServer.PublishTopUpLog, PrepaymentServer.PublishDebtLog)> { }
    }
}
