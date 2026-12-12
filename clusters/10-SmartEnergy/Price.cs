// Zigbee Cluster Library revision 8, ZCL 10.2 Price: the Price cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PriceClient.ClientAttribute'/>Ĳ
        <see cref='PriceClient.CppEventResponse'/>Ğ             57
        <see cref='PriceClient.GetBillingPeriod'/>Ĝ             55
        <see cref='PriceClient.GetBlockPeriods'/>Ĕ              47
        <see cref='PriceClient.GetBlockThresholds'/>ę           52
        <see cref='PriceClient.GetCalorificValue'/>Ė            49
        <see cref='PriceClient.GetCo2Value'/>Ě                  53
        <see cref='PriceClient.GetConsolidatedBill'/>ĝ          56
        <see cref='PriceClient.GetConversionFactor'/>ĕ          48
        <see cref='PriceClient.GetCreditPayment'/>ğ             58
        <see cref='PriceClient.GetCurrencyConversion'/>Ġ        59
        <see cref='PriceClient.GetCurrentPrice'/>đ              44
        <see cref='PriceClient.GetPriceMatrix'/>Ę               51
        <see cref='PriceClient.GetScheduledPrices'/>Ē           45
        <see cref='PriceClient.GetTariffCancellation'/>ġ        60
        <see cref='PriceClient.GetTariffInformation'/>ė         50
        <see cref='PriceClient.GetTierLabels'/>ě                54
        <see cref='PriceClient.PriceAcknowledgement'/>ē         46
        <see cref='PriceServer.Attribute'/>ģ
        <see cref='PriceServer.BlockPeriodControl'/>Ī
        <see cref='PriceServer.CalorificValueUnit'/>Ĥ
        <see cref='PriceServer.CancelTariff'/>Đ                 43
        <see cref='PriceServer.Cluster'/>Ģ
        <see cref='PriceServer.Co2Unit'/>Ħ
        <see cref='PriceServer.CppAuth'/>İ
        <see cref='PriceServer.CppPriceTier'/>į
        <see cref='PriceServer.CreditPaymentStatus'/>ħ
        <see cref='PriceServer.CurrencyChangeControl'/>ı
        <see cref='PriceServer.DurationControl'/>Ĭ
        <see cref='PriceServer.DurationTimebase'/>ī
        <see cref='PriceServer.PaymentDiscountPeriod'/>Ĩ
        <see cref='PriceServer.PriceControl'/>ĩ
        <see cref='PriceServer.PriceMatrixEntry'/>ÿ
        <see cref='PriceServer.PublishBillingPeriod'/>ċ         38
        <see cref='PriceServer.PublishBlockPeriod'/>ă           30
        <see cref='PriceServer.PublishBlockThresholds'/>Ĉ       35
        <see cref='PriceServer.PublishCalorificValue'/>ą        32
        <see cref='PriceServer.PublishCo2Value'/>ĉ              36
        <see cref='PriceServer.PublishConsolidatedBill'/>Č      39
        <see cref='PriceServer.PublishConversionFactor'/>Ą      31
        <see cref='PriceServer.PublishCppEvent'/>č              40
        <see cref='PriceServer.PublishCreditPayment'/>Ď         41
        <see cref='PriceServer.PublishCurrencyConversion'/>ď    42
        <see cref='PriceServer.PublishPrice'/>Ă                 29
        <see cref='PriceServer.PublishPriceMatrix'/>ć           34
        <see cref='PriceServer.PublishTariffInformation'/>Ć     33
        <see cref='PriceServer.PublishTierLabels'/>Ċ            37
        <see cref='PriceServer.TariffChargingScheme'/>Į
        <see cref='PriceServer.TariffResolutionPeriod'/>ĭ
        <see cref='PriceServer.TierBlockMode'/>ĥ
        <see cref='PriceServer.TierBlockThresholds'/>Ā
        <see cref='PriceServer.TierLabel'/>ā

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
        <see cref='ZclPrice'/>ĤŃǳǜĎ ǝį ŝ

        hosts
        <see cref='PriceServer'/>ÿ
        <see cref='PriceClient'/>Ā

        connections
        <see cref='PriceLink'/>ÿ

        states
        <see cref='PriceLink.PriceCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.2 Price. The two sides of the cluster are hosts: `PriceServer` holds the attributes and answers,
    `PriceClient` uses them; they talk over `PriceLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPrice : ZclSmartEnergyUnits {
        /**
        ZCL 10.2: the Price cluster. The ESI (server) publishes the price of gas, electricity or water, tariffs,
        block thresholds, billing periods and related figures; devices of the premises (clients) ask for them and
        acknowledge them. Attribute ids carry the attribute set in their high octet: sets 0x00..0x7F describe the
        delivered direction, 0x80..0xFF the received direction.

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
        struct PriceServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0700;
            }

            /** ZCL 10.2.2.2: the attributes of the Price server. */
            public enum Attribute : ushort {
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets RW "Tier 1" O. */
                Tier1PriceLabel = 0x0000,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets RW "Tier 2" O. */
                Tier2PriceLabel = 0x0001,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets RW "Tier 3" O. */
                Tier3PriceLabel = 0x0002,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets RW "Tier 4" O. */
                Tier4PriceLabel = 0x0003,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets RW "Tier 5" O. */
                Tier5PriceLabel = 0x0004,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets RW "Tier 6" O. */
                Tier6PriceLabel = 0x0005,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 7" O. */
                Tier7PriceLabel = 0x0006,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 8" O. */
                Tier8PriceLabel = 0x0007,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 9" O. */
                Tier9PriceLabel = 0x0008,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 10" O. */
                Tier10PriceLabel = 0x0009,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 11" O. */
                Tier11PriceLabel = 0x000A,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 12" O. */
                Tier12PriceLabel = 0x000B,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 13" O. */
                Tier13PriceLabel = 0x000C,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 14" O. */
                Tier14PriceLabel = 0x000D,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 15" O. */
                Tier15PriceLabel = 0x000E,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 16" O. */
                Tier16PriceLabel = 0x000F,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 17" O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier17PriceLabel = 0x0010,
                /** ZCL 10.2.2.2.1, Tier Label (Delivered): octstr 1 to 13 Octets R "Tier 48" O. */
                Tier48PriceLabel = 0x002F,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block1Threshold = 0x0100,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block2Threshold = 0x0101,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block3Threshold = 0x0102,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block4Threshold = 0x0103,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block5Threshold = 0x0104,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block6Threshold = 0x0105,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block7Threshold = 0x0106,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block8Threshold = 0x0107,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block9Threshold = 0x0108,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block10Threshold = 0x0109,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block11Threshold = 0x010A,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block12Threshold = 0x010B,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block13Threshold = 0x010C,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block14Threshold = 0x010D,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Block15Threshold = 0x010E,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint8 0x00 to 0xFF R - O. */
                BlockThresholdCount = 0x010F,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Tier1Block1Threshold = 0x0110,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier1Block2Threshold = 0x0111,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Tier1Block15Threshold = 0x011E,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint8 0x00 to 0xFF R - O. */
                Tier1BlockThresholdCount = 0x011F,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Tier2Block1Threshold = 0x0120,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier2Block2Threshold = 0x0121,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Tier2Block15Threshold = 0x012E,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint8 0x00 to 0xFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier2BlockThresholdCount = 0x012F,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                Tier15Block15Threshold = 0x01FE,
                /** ZCL 10.2.2.2.2, Block Threshold (Delivered): uint8 0x00 to 0xFF R - O. */
                Tier15BlockThresholdCount = 0x01FF,
                /** ZCL 10.2.2.2.3, Block Period (Delivered): UTC - R - O. */
                StartofBlockPeriod = 0x0200,
                /** ZCL 10.2.2.2.3, Block Period (Delivered): uint24 0x000000 to 0xFFFFFF R - O. */
                BlockPeriodDuration = 0x0201,
                /** ZCL 10.2.2.2.3, Block Period (Delivered): uint24 0x000000 to 0xFFFFFF R - O. */
                ThresholdMultiplier = 0x0202,
                /** ZCL 10.2.2.2.3, Block Period (Delivered): uint24 0x000000 to 0xFFFFFF R - O. */
                ThresholdDivisor = 0x0203,
                /** ZCL 10.2.2.2.3, Block Period (Delivered): map8 R 0x00 O. */
                BlockPeriodDurationType = 0x0204,
                /** ZCL 10.2.2.2.4, Commodity: enum8 0x00 to 0xFF R - O. */
                CommodityType = 0x0300,
                /** ZCL 10.2.2.2.4, Commodity: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                StandingCharge = 0x0301,
                /** ZCL 10.2.2.2.4, Commodity: uint32 0x00000000 to 0xFFFFFFFF R 0x10000000 O. */
                ConversionFactor = 0x0302,
                /** ZCL 10.2.2.2.4, Commodity: map8 R 0x70 O. */
                ConversionFactorTrailingDigit = 0x0303,
                /** ZCL 10.2.2.2.4, Commodity: uint32 0x00000000 to 0xFFFFFFFF R 0x2625A00 O. */
                CalorificValue = 0x0304,
                /** ZCL 10.2.2.2.4, Commodity: enum8 R 0x1 O. */
                CalorificValueUnit = 0x0305,
                /** ZCL 10.2.2.2.4, Commodity: map8 R 0x60 O. */
                CalorificValueTrailingDigit = 0x0306,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                NoTierBlock1Price = 0x0400,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                NoTierBlock2Price = 0x0401,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                NoTierBlock3Price = 0x0402,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                NoTierBlock16Price = 0x040F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier1Block1Price = 0x0410,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier1Block2Price = 0x0411,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier1Block3Price = 0x0412,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier1Block16Price = 0x041F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier2Block1Price = 0x0420,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier2Block16Price = 0x042F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier3Block1Price = 0x0430,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier3Block16Price = 0x043F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier4Block1Price = 0x0440,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier4Block16Price = 0x044F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier5Block1Price = 0x0450,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier5Block16Price = 0x045F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier6Block1Price = 0x0460,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier6Block16Price = 0x046F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier7Block1Price = 0x0470,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier7Block16Price = 0x047F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier8Block1Price = 0x0480,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier8Block16Price = 0x048F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier9Block1Price = 0x0490,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier9Block16Price = 0x049F,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier10Block1Price = 0x04A0,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier10Block16Price = 0x04AF,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier11Block1Price = 0x04B0,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier11Block16Price = 0x04BF,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier12Block1Price = 0x04C0,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier12Block16Price = 0x04CF,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier13Block1Price = 0x04D0,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier13Block16Price = 0x04DF,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier14Block1Price = 0x04E0,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier14Block16Price = 0x04EF,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                Tier15Block1Price = 0x04F0,
                /** ZCL 10.2.2.2.5, Block Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                Tier15Block16Price = 0x04FF,
                /** ZCL 10.2.2.2.6, Extended Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                PriceTier16 = 0x050F,
                /** ZCL 10.2.2.2.6, Extended Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                PriceTier48 = 0x052F,
                /** ZCL 10.2.2.2.6, Extended Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CPP1Price = 0x05FE,
                /** ZCL 10.2.2.2.6, Extended Price Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CPP2Price = 0x05FF,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): octstr 1 to 25 Octets R 0 O. */
                TariffLabel = 0x0610,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): uint8 0 to 15 R 0 O. */
                NumberofPriceTiersInUse = 0x0611,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): uint8 0 to 15 R 0 O. */
                NumberofBlockThresholdsInUse = 0x0612,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): enum8 0x00 to 0xFF R 0xFF O. */
                TierBlockMode = 0x0613,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): enum8 0x00 to 0xFF R 0 O. */
                UnitofMeasure = 0x0615,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): uint16 0x0000 to 0xFFFF R-O. */
                Currency = 0x0616,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): map8 R 0x00 O. */
                PriceTrailingDigit = 0x0617,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): enum8 R 0 O. */
                TariffResolutionPeriod = 0x0619,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R 185 O. */
                CO2 = 0x0620,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): enum8 R 1 O. */
                CO2Unit = 0x0621,
                /** ZCL 10.2.2.2.7, Tariff Information (Delivered): map8 R 0 O. */
                CO2TrailingDigit = 0x0622,
                /** ZCL 10.2.2.2.8, Billing Information (Delivered): UTC 0x00000000 to 0xFFFFFFFF R - O. */
                CurrentBillingPeriodStart = 0x0700,
                /** ZCL 10.2.2.2.8, Billing Information (Delivered): uint24 0x000000 to 0xFFFFFF R - O. */
                CurrentBillingPeriodDuration = 0x0701,
                /** ZCL 10.2.2.2.8, Billing Information (Delivered): UTC 0x00000000 to 0xFFFFFFFF R - O. */
                LastBillingPeriodStart = 0x0702,
                /** ZCL 10.2.2.2.8, Billing Information (Delivered): uint24 0x000000 to 0xFFFFFF R - O. */
                LastBillingPeriodDuration = 0x0703,
                /** ZCL 10.2.2.2.8, Billing Information (Delivered): uint32 0x00000000 to 0xFFFFFFFF R - O. */
                LastBillingPeriodConsolidatedBill = 0x0704,
                /** ZCL 10.2.2.2.9, Credit Payment: UTC R - O. */
                CreditPaymentDueDate = 0x0800,
                /** ZCL 10.2.2.2.9, Credit Payment: enum8 0x00 to 0xFF R - O. */
                CreditPaymentStatus = 0x0801,
                /** ZCL 10.2.2.2.9, Credit Payment: int32 -2147483647 to 2147483647 R 0 O. */
                CreditPaymentOverDueAmount = 0x0802,
                /** ZCL 10.2.2.2.9, Credit Payment: int32 -2147483647 to 2147483647 R - O. */
                PaymentDiscount = 0x080A,
                /** ZCL 10.2.2.2.9, Credit Payment: enum8 0x00 to 0xFF R - O. */
                PaymentDiscountPeriod = 0x080B,
                /** ZCL 10.2.2.2.9, Credit Payment: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CreditPayment1 = 0x0810,
                /** ZCL 10.2.2.2.9, Credit Payment: UTC R - O. */
                CreditPaymentDate1 = 0x0811,
                /** ZCL 10.2.2.2.9, Credit Payment: Octstr 1-21 R - O. */
                CreditPaymentRef1 = 0x0812,
                /** ZCL 10.2.2.2.9, Credit Payment: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CreditPayment2 = 0x0820,
                /** ZCL 10.2.2.2.9, Credit Payment: UTC R - O. */
                CreditPaymentDate2 = 0x0821,
                /** ZCL 10.2.2.2.9, Credit Payment: Octstr 1-21 R - O. */
                CreditPaymentRef2 = 0x0822,
                /** ZCL 10.2.2.2.9, Credit Payment: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CreditPayment3 = 0x0830,
                /** ZCL 10.2.2.2.9, Credit Payment: UTC R - O. */
                CreditPaymentDate3 = 0x0831,
                /** ZCL 10.2.2.2.9, Credit Payment: Octstr 1-21 R - O. */
                CreditPaymentRef3 = 0x0832,
                /** ZCL 10.2.2.2.9, Credit Payment: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CreditPayment4 = 0x0840,
                /** ZCL 10.2.2.2.9, Credit Payment: UTC R - O. */
                CreditPaymentDate4 = 0x0841,
                /** ZCL 10.2.2.2.9, Credit Payment: Octstr 1-21 R - O. */
                CreditPaymentRef4 = 0x0842,
                /** ZCL 10.2.2.2.9, Credit Payment: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                CreditPayment5 = 0x0850,
                /** ZCL 10.2.2.2.9, Credit Payment: UTC R - O. */
                CreditPaymentDate5 = 0x0851,
                /** ZCL 10.2.2.2.9, Credit Payment: Octstr 1-21 R - O. */
                CreditPaymentRef5 = 0x0852,
                /** ZCL 10.2.2.2.10, Received Tier Label: octstr 1 to 13 Octets RW "Tier 1" O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                ReceivedTier1PriceLabel = 0x8000,
                /** ZCL 10.2.2.2.10, Received Tier Label: octstr 1 to 13 Octets RW "Tier 48" O. */
                ReceivedTier48PriceLabel = 0x802F,
                /** ZCL 10.2.2.2.11, Received Block Threshold: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                ReceivedBlock1Threshold = 0x8100,
                /** ZCL 10.2.2.2.11, Received Block Threshold: uint48 0x000000000000 to 0xFFFFFFFFFFFF R - O. */
                ReceivedBlock15Threshold = 0x810E,
                /** ZCL 10.2.2.2.12, Received Block Period: UTC - R - O. */
                ReceivedStartofBlockPeriod = 0x8200,
                /** ZCL 10.2.2.2.12, Received Block Period: uint24 0x000000 to 0xFFFFFF R - O. */
                ReceivedBlockPeriodDuration = 0x8201,
                /** ZCL 10.2.2.2.12, Received Block Period: uint24 0x000000 to 0xFFFFFF R - O. */
                ReceivedThresholdMultiplier = 0x8202,
                /** ZCL 10.2.2.2.12, Received Block Period: uint24 0x000000 to 0xFFFFFF R - O. */
                ReceivedThresholdDivisor = 0x8203,
                /** ZCL 10.2.2.2.13, Received Block Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                RxNoTierBlock1Price = 0x8400,
                /** ZCL 10.2.2.2.13, Received Block Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                RxNoTierBlock2Price = 0x8401,
                /** ZCL 10.2.2.2.13, Received Block Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                RxNoTierBlock3Price = 0x8402,
                /** ZCL 10.2.2.2.13, Received Block Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                RxNoTierBlock16Price = 0x840F,
                /** ZCL 10.2.2.2.13, Received Block Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                RxTier1Block1Price = 0x8410,
                /** ZCL 10.2.2.2.13, Received Block Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                RxTier15Block16Price = 0x84FF,
                /** ZCL 10.2.2.2.14, Received Extended Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedPriceTier16 = 0x850F,
                /** ZCL 10.2.2.2.14, Received Extended Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedPriceTier17 = 0x8510,
                /** ZCL 10.2.2.2.14, Received Extended Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. The table elides the ids between this one and the next listed one; they follow the same numbering pattern. */
                ReceivedPriceTier18 = 0x8511,
                /** ZCL 10.2.2.2.14, Received Extended Price Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedPriceTier48 = 0x852F,
                /** ZCL 10.2.2.2.15, Received Tariff Information: Octstr 1 to 25 Octets R 0 O. */
                ReceivedTariffLabel = 0x8610,
                /** ZCL 10.2.2.2.15, Received Tariff Information: uint8 0 to 15 R 0 O. */
                ReceivedNumberofPriceTiersInUse = 0x8611,
                /** ZCL 10.2.2.2.15, Received Tariff Information: uint8 0 to 15 R 0 O. */
                ReceivedNumberofBlockThresholdsInUse = 0x8612,
                /** ZCL 10.2.2.2.15, Received Tariff Information: uint8 0 to 1 R 0xFF O. */
                ReceivedTierBlockMode = 0x8613,
                /** ZCL 10.2.2.2.15, Received Tariff Information: enum8 0x00 to 0xFF R 0x00 O. */
                ReceivedTariffResolutionPeriod = 0x8615,
                /** ZCL 10.2.2.2.15, Received Tariff Information: uint32 0x00000000 to 0xFFFFFFFF R 185 O. */
                ReceivedCO2 = 0x8625,
                /** ZCL 10.2.2.2.15, Received Tariff Information: enum8 R 1 O. */
                ReceivedCO2Unit = 0x8626,
                /** ZCL 10.2.2.2.15, Received Tariff Information: map8 R 0 O. */
                ReceivedCO2TrailingDigit = 0x8627,
                /** ZCL 10.2.2.2.16, Received Billing Information: UTC 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedCurrentBillingPeriodStart = 0x8700,
                /** ZCL 10.2.2.2.16, Received Billing Information: uint24 0x000000 to 0xFFFFFF R - O. */
                ReceivedCurrentBillingPeriodDuration = 0x8701,
                /** ZCL 10.2.2.2.16, Received Billing Information: UTC 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedLastBillingPeriodStart = 0x8702,
                /** ZCL 10.2.2.2.16, Received Billing Information: uint24 0x000000 to 0xFFFFFF R - O. */
                ReceivedLastBillingPeriodDuration = 0x8703,
                /** ZCL 10.2.2.2.16, Received Billing Information: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedLastBillingPeriodConsolidatedBill = 0x8704,
            }

            /** ZCL 10.2.2.2.4.6, Table 10-7: the unit of a calorific value. */
            public enum CalorificValueUnit : byte {
                /** Megajoules per cubic metre. */
                MegajoulesPerCubicMeter = 0x01,
                /** Megajoules per kilogram. */
                MegajoulesPerKilogram = 0x02,
            }

            /** ZCL 10.2.2.2.7.4, Table 10-11: how block thresholds combine with TOU tiers. */
            public enum TierBlockMode : byte {
                /** One set of thresholds; all consumption of the block period is summed and compared with it. */
                SingleThresholdSet = 0x00,
                /** One set of thresholds shared by all TOU tiers; consumption is summed per tier and each sum is compared with it. */
                CommonThresholdsPerTier = 0x01,
                /** Each TOU tier has its own thresholds; consumption is summed per tier and compared with the thresholds of that tier. */
                IndividualThresholdsPerTier = 0x02,
                /** Not used. */
                NotUsed = 0xFF,
            }

            /** ZCL 10.2.2.2.7.10, Table 10-12: the unit of a CO2 figure. */
            public enum Co2Unit : byte {
                /** Kilograms per kWh. */
                KilogramsPerKwh = 0x01,
                /** Kilograms per gallon of gasoline. */
                KilogramsPerGallonOfGasoline = 0x02,
                /** Kilograms per therm of natural gas. */
                KilogramsPerThermOfNaturalGas = 0x03,
            }

            /** ZCL 10.2.2.2.9.2, Table 10-15: the state of a credit payment. */
            public enum CreditPaymentStatus : byte {
                /** Payment pending. */
                Pending = 0x00,
                /** Payment received. */
                Paid = 0x01,
                /** Payment overdue. */
                Overdue = 0x02,
                /** Two payments overdue. */
                TwoPaymentsOverdue = 0x03,
                /** Three payments overdue. */
                ThreePaymentsOverdue = 0x04,
            }

            /** ZCL 10.2.2.2.9.5, Table 10-16: the period a payment discount applies to. */
            public enum PaymentDiscountPeriod : byte {
                /** The current billing period. */
                CurrentBillingPeriod = 0x00,
                /** The current consolidated bill. */
                CurrentConsolidatedBill = 0x01,
                /** One month. */
                OneMonth = 0x02,
                /** One quarter. */
                OneQuarter = 0x03,
                /** One year. */
                OneYear = 0x04,
            }

            /** ZCL 10.2.2.4.1, Table 10-29: Price Control bits of Publish Price. */
            [Flags]
            public enum PriceControl : byte {
                /** The receiver answers with a Price Acknowledgement. */
                AcknowledgementRequired = 0x01,
                /** More than 15 tiers exist; the client reads the total with GetTariffInformation. */
                TotalTiersExceed15 = 0x02,
            }

            /** ZCL 10.2.2.4.2, Table 10-33: Block Period Control bits. */
            [Flags]
            public enum BlockPeriodControl : byte {
                /** The receiver answers with a Price Acknowledgement. */
                AcknowledgementRequired = 0x01,
                /** The block period starts again when it ends. */
                RepeatingBlock = 0x02,
            }

            /** ZCL 10.2.2.4.2, Table 10-34: the time base of a block period duration (low nibble of Block Period Duration Type). */
            public enum DurationTimebase : byte {
                /** Minutes (the default). */
                Minutes = 0x0,
                /** Days. */
                Days = 0x1,
                /** Weeks. */
                Weeks = 0x2,
                /** Months. */
                Months = 0x3,
            }

            /** ZCL 10.2.2.4.2, Table 10-35: where a day, week or month duration is counted from (high nibble of Block Period Duration Type). */
            public enum DurationControl : byte {
                /** From the start of the day, week or month. */
                StartOfTimebase = 0x0,
                /** From the end of the day, week or month. */
                EndOfTimebase = 0x1,
                /** Not specified; the value used with a time base of minutes. */
                NotSpecified = 0x2,
            }

            /** ZCL 10.2.2.4.2, Table 10-36: how a block tariff is resolved over a block period. */
            public enum TariffResolutionPeriod : byte {
                /** Not defined. */
                NotDefined = 0x00,
                /** Thresholds apply to the whole block period as published. */
                BlockPeriod = 0x01,
                /** Thresholds are prorated day by day through the block period, smoothing the cost for the customer. */
                OneDay = 0x02,
            }

            /** ZCL 10.2.2.4.5, Table 10-38: the charging scheme, the high nibble of the Tariff Type / Charging Scheme field. */
            public enum TariffChargingScheme : byte {
                /** Time-of-use tariff. */
                Tou = 0x0,
                /** Block tariff. */
                Block = 0x1,
                /** Block and TOU tariff, thresholds common to all tiers. */
                BlockTouCommonThresholds = 0x2,
                /** Block and TOU tariff, thresholds per tier. */
                BlockTouIndividualThresholds = 0x3,
            }

            /** ZCL 10.2.2.4.12, Table 10-41: the critical peak price tier. */
            public enum CppPriceTier : byte {
                /** CPP1, the price in the CPP1Price attribute. */
                Cpp1 = 0,
                /** CPP2, the price in the CPP2Price attribute. */
                Cpp2 = 1,
            }

            /** ZCL 10.2.2.4.12, Table 10-42: the state of a critical peak pricing event. */
            public enum CppAuth : byte {
                /** Waiting for the consumer's decision. */
                Pending = 0,
                /** Accepted by the consumer. */
                Accepted = 1,
                /** Rejected by the consumer. */
                Rejected = 2,
                /** Applied without the consumer's consent. */
                Forced = 3,
            }

            /** ZCL 10.2.2.4.14, Table 10-43: what to do with stored data when the currency changes. */
            [Flags]
            public enum CurrencyChangeControl : uint {
                /** Clear the billing information. */
                ClearBillingInformation = 0x01,
                /** Convert the billing information to the new currency. */
                ConvertBillingInformation = 0x02,
                /** Clear old consumption data. */
                ClearOldConsumptionData = 0x04,
                /** Convert old consumption data to the new currency. */
                ConvertOldConsumptionData = 0x08,
            }

            /** ZCL 10.2.2.4.6, Figure 10-26: one price of a price matrix. */
            public class PriceMatrixEntry {
                /**
                The tier and block the price belongs to. When bit 0 of the sub-payload control is 0: the high
                nibble is the tier (0 none, 1..15), the low nibble the block (0..15 for blocks 1..16). When it is 1:
                the whole octet is a TOU tier, 1..48.
                */
                byte tier_block_id;
                /** The price, in the currency base unit with the decimal point given by the price trailing digit. */
                uint price;
            }

            /** ZCL 10.2.2.4.7, Figure 10-28: the block thresholds of one tier. */
            public class TierBlockThresholds {
                /**
                When bit 0 of the sub-payload control is 0: the high nibble is the tier (0 none, 1..15) and the low
                nibble the number of thresholds that follow. When it is 1: the high nibble is unused (0).
                */
                byte tier_number_of_thresholds;
                /** The thresholds, at most 15. */
                [D(15)] Uint48[,,] thresholds;
            }

            /** ZCL 10.2.2.4.9, Figure 10-30: the label of one tier. */
            public class TierLabel {
                /** The tier. */
                byte tier_id;
                /** The label, UTF-8, up to 12 characters. */
                [D(+12)] string label;
            }

            #region ZCL 10.2.2.4: commands the Price server sends to clients.

            /** ZCL 10.2.2.4.1: the price in force from a start time, for a duration. Sent on request or unsolicited when the price changes. */
            public class PublishPrice {
                public const byte COMMAND_ID = 0x00;
                /** The commodity provider (several may serve one premises). */
                uint provider_id;
                /** Provider-specific text about the current rate, UTF-8, up to 12 characters. */
                [D(+12)] string rate_label;
                /** Issuer event id: a newer publication of the same period carries a larger value. */
                uint issuer_event_id;
                /** The current time of the publisher. */
                UtcTime current_time;
                /** The unit of measure the price refers to. */
                UnitOfMeasure unit_of_measure;
                /** ISO 4217 numeric currency code. */
                ushort currency;
                /** High nibble: digits after the decimal point of the price; low nibble: the price tier (Table 10-26, 0xF: see `extended_price_tier`). */
                byte price_trailing_digit_and_price_tier;
                /** High nibble: number of price tiers (0..15, 0xF: see `extended_number_of_price_tiers`); low nibble: the register tier accumulating usage (Table 10-27). */
                byte number_of_price_tiers_and_register_tier;
                /** When the price takes effect; 0 means now. */
                UtcTime start_time;
                /** Minutes the price stays in force; 0xFFFF means until changed. */
                ushort duration_in_minutes;
                /** The price per unit of measure, in the currency base unit with `price_trailing_digit` decimals. */
                uint price;
                /** Price ratio to the normal price, in steps of 0.1 (ignore value 0xFF). */
                byte? price_ratio;
                /** The price paid for energy generated (received), same format as `price` (ignore value 0xFFFFFFFF). */
                uint? generation_price;
                /** Generation price ratio, in steps of 0.1 (ignore value 0xFF). */
                byte? generation_price_ratio;
                /** An alternative cost of the delivered unit, e.g. kg of CO2 (ignore value 0xFFFFFFFF). */
                uint? alternate_cost_delivered;
                /** ZCL Table 10-28: the unit of `alternate_cost_delivered`; 0x01 = kg of CO2 per unit of measure (ignore value 0xFF). */
                byte? alternate_cost_unit;
                /** High nibble: digits after the decimal point of the alternate cost (ignore value 0xFF). */
                byte? alternate_cost_trailing_digit;
                /** Number of block thresholds available, 0..15; 1..15 means block pricing is in use (ignore value 0xFF). */
                byte? number_of_block_thresholds;
                /** `PriceControl` bits (0x00: field not used). */
                PriceControl? price_control;
                /** Number of generation tiers of the tariff, 0..48. */
                byte? number_of_generation_tiers;
                /** ZCL Table 10-30: the current generation tier, 1..48 = usage accumulating in CurrentTierNSummationReceived. */
                byte? generation_tier;
                /** Added to the 0xF of the Number of Price Tiers sub-field to give more than 15 tiers; 0 means 15 at most. */
                byte? extended_number_of_price_tiers;
                /** ZCL Table 10-31: tiers 16..48 as 0x01..0x21; 0 means the Price Tier sub-field alone. */
                byte? extended_price_tier;
                /** ZCL Table 10-32: register tiers 16..48 as 0x01..0x21; 0 means the Register Tier sub-field alone. */
                byte? extended_register_tier;
            }

            /** ZCL 10.2.2.4.2: a block period of a block tariff. */
            public class PublishBlockPeriod {
                public const byte COMMAND_ID = 0x01;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the block period starts; 0 means now, 0xFFFFFFFF cancels the period with this provider and event id. */
                UtcTime block_period_start_time;
                /** The length of the period, in the time base of `block_period_duration_type`. */
                Uint24 block_period_duration;
                /** `BlockPeriodControl` bits. */
                BlockPeriodControl block_period_control;
                /** Low nibble `DurationTimebase`, high nibble `DurationControl`. */
                byte block_period_duration_type;
                /** Low nibble `TariffType`, high nibble reserved. */
                byte tariff_type;
                /** How the block tariff is resolved over the period. */
                TariffResolutionPeriod tariff_resolution_period;
            }

            /** ZCL 10.2.2.4.3: the factor converting gas volume to energy. */
            public class PublishConversionFactor {
                public const byte COMMAND_ID = 0x02;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the factor takes effect; 0 means now. */
                UtcTime start_time;
                /** The conversion factor (the ConversionFactor attribute). */
                uint conversion_factor;
                /** High nibble: digits after the decimal point of the factor. */
                byte conversion_factor_trailing_digit;
            }

            /** ZCL 10.2.2.4.4: the calorific value of the gas. */
            public class PublishCalorificValue {
                public const byte COMMAND_ID = 0x03;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the value takes effect; 0 means now. */
                UtcTime start_time;
                /** The calorific value. */
                uint calorific_value;
                /** Its unit. */
                CalorificValueUnit calorific_value_unit;
                /** High nibble: digits after the decimal point of the value. */
                byte calorific_value_trailing_digit;
            }

            /** ZCL 10.2.2.4.5: the header of a tariff: its scheme, tiers, blocks and units. */
            public class PublishTariffInformation {
                public const byte COMMAND_ID = 0x04;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The tariff; every part of one tariff carries the same id. */
                uint issuer_tariff_id;
                /** When the tariff takes effect; 0 means now. */
                UtcTime start_time;
                /** Low nibble `TariffType`, high nibble `TariffChargingScheme`. */
                byte tariff_type_charging_scheme;
                /** The tariff label, up to 24 characters. */
                [D(+24)] string tariff_label;
                /** Number of price tiers in use. */
                byte number_of_price_tiers_in_use;
                /** Number of block thresholds in use. */
                byte number_of_block_thresholds_in_use;
                /** The unit of measure of the tariff. */
                UnitOfMeasure unit_of_measure;
                /** ISO 4217 numeric currency code. */
                ushort currency;
                /** High nibble: digits after the decimal point of prices. */
                byte price_trailing_digit;
                /** The standing charge (StandingCharge attribute); 0xFFFFFFFF: not used (always so for received tariffs). */
                uint standing_charge;
                /** `TierBlockMode`; 0xFF for tariffs without blocks. */
                TierBlockMode tier_block_mode;
                /** Multiplier applied to the block thresholds. */
                Uint24 block_threshold_multiplier;
                /** Divisor applied to the block thresholds. */
                Uint24 block_threshold_divisor;
            }

            /** ZCL 10.2.2.4.6: the prices of a tariff, possibly split over several commands. */
            public class PublishPriceMatrix {
                public const byte COMMAND_ID = 0x05;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the prices take effect; 0 means now. */
                UtcTime start_time;
                /** The tariff the prices belong to. */
                uint issuer_tariff_id;
                /** The index of this command among the commands of one matrix, from 0. */
                byte command_index;
                /** How many commands carry the matrix. */
                byte total_number_of_commands;
                /** Bit 0: 0 = the entries are block or block/TOU prices, 1 = TOU prices. */
                byte sub_payload_control;
                /** The prices. */
                [D(255)] PriceMatrixEntry[,,] price_matrix;
            }

            /** ZCL 10.2.2.4.7: the block thresholds of a tariff, possibly split over several commands. */
            public class PublishBlockThresholds {
                public const byte COMMAND_ID = 0x06;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the thresholds take effect; 0 means now. */
                UtcTime start_time;
                /** The tariff the thresholds belong to. */
                uint issuer_tariff_id;
                /** The index of this command among the commands of one set, from 0. */
                byte command_index;
                /** How many commands carry the set. */
                byte total_number_of_commands;
                /** Bit 0: 0 = each entry applies to one TOU tier, 1 = to all tiers (or block-only charging). */
                byte sub_payload_control;
                /** The thresholds, per tier. */
                [D(16)] TierBlockThresholds[,,] block_thresholds;
            }

            /** ZCL 10.2.2.4.8: the CO2 emitted per unit of the commodity. */
            public class PublishCo2Value {
                public const byte COMMAND_ID = 0x07;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the value takes effect; 0 means now, 0xFFFFFFFF cancels the value with this provider and event id. */
                UtcTime start_time;
                /** Low nibble `TariffType`. */
                byte tariff_type;
                /** The CO2 figure. */
                uint co2_value;
                /** Its unit. */
                Co2Unit co2_value_unit;
                /** High nibble: digits after the decimal point. */
                byte co2_value_trailing_digit;
            }

            /** ZCL 10.2.2.4.9: the labels of the tiers of a tariff, possibly split over several commands. */
            public class PublishTierLabels {
                public const byte COMMAND_ID = 0x08;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** The tariff the labels belong to. */
                uint issuer_tariff_id;
                /** The index of this command among the commands of one set, from 0. */
                byte command_index;
                /** How many commands carry the set. */
                byte total_number_of_commands;
                /** The labels. */
                [D(48)] TierLabel[,,] labels;
            }

            /** ZCL 10.2.2.4.10: a billing period. */
            public class PublishBillingPeriod {
                public const byte COMMAND_ID = 0x09;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the period starts; 0 means now, 0xFFFFFFFF cancels the period with this provider and event id. */
                UtcTime billing_period_start_time;
                /** The length of the period, in the time base of `billing_period_duration_type`. */
                Uint24 billing_period_duration;
                /** Low nibble `DurationTimebase`, high nibble `DurationControl`. */
                byte billing_period_duration_type;
                /** Low nibble `TariffType`. */
                byte tariff_type;
            }

            /** ZCL 10.2.2.4.11: the consolidated bill of a billing period. */
            public class PublishConsolidatedBill {
                public const byte COMMAND_ID = 0x0A;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the billing period started; 0 means now, 0xFFFFFFFF cancels the bill with this provider and event id. */
                UtcTime billing_period_start_time;
                /** The length of the period, in the time base of `billing_period_duration_type`. */
                Uint24 billing_period_duration;
                /** Low nibble `DurationTimebase`, high nibble `DurationControl`. */
                byte billing_period_duration_type;
                /** Low nibble `TariffType`. */
                byte tariff_type;
                /** The bill, in the currency base unit with `bill_trailing_digit` decimals. */
                uint consolidated_bill;
                /** ISO 4217 numeric currency code. */
                ushort currency;
                /** High nibble: digits after the decimal point of the bill. */
                byte bill_trailing_digit;
            }

            /** ZCL 10.2.2.4.12: a critical peak pricing event, which temporarily replaces the current tariff. */
            public class PublishCppEvent {
                public const byte COMMAND_ID = 0x0B;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the event starts; 0 means now, 0xFFFFFFFF cancels the event with this provider and event id. */
                UtcTime start_time;
                /** Length of the event in minutes. */
                ushort duration_in_minutes;
                /** Low nibble `TariffType`. */
                byte tariff_type;
                /** The CPP tier whose price applies. */
                CppPriceTier cpp_price_tier;
                /** The state of the event: pending (consumer to decide), accepted, rejected or forced. */
                CppAuth cpp_auth;
            }

            /** ZCL 10.2.2.4.13: one credit payment record. */
            public class PublishCreditPayment {
                public const byte COMMAND_ID = 0x0C;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the payment is due. */
                UtcTime credit_payment_due_date;
                /** The amount overdue. */
                uint credit_payment_overdue_amount;
                /** The state of the payment. */
                CreditPaymentStatus credit_payment_status;
                /** The amount paid. */
                uint credit_payment;
                /** When it was paid. */
                UtcTime credit_payment_date;
                /** The payment reference, up to 20 characters. */
                [D(+20)] string credit_payment_ref;
            }

            /** ZCL 10.2.2.4.14: a change of the currency the provider bills in. */
            public class PublishCurrencyConversion {
                public const byte COMMAND_ID = 0x0D;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the new currency takes effect; 0 means now. */
                UtcTime start_time;
                /** ISO 4217 numeric code of the old currency. */
                ushort old_currency;
                /** ISO 4217 numeric code of the new currency. */
                ushort new_currency;
                /** The factor from the old currency to the new one. */
                uint conversion_factor;
                /** High nibble: digits after the decimal point of the factor. */
                byte conversion_factor_trailing_digit;
                /** What to do with stored billing and consumption data. */
                CurrencyChangeControl currency_change_control_flags;
            }

            /** ZCL 10.2.2.4.15: cancels every part of a tariff (its information, matrix, thresholds and labels). */
            public class CancelTariff {
                public const byte COMMAND_ID = 0x0E;
                /** The commodity provider. */
                uint provider_id;
                /** The tariff to cancel. */
                uint issuer_tariff_id;
                /** Low nibble `TariffType`. */
                byte tariff_type;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PriceServer` and sends the
        commands the server receives. The enums and constants of `PriceServer` are also in its code (`_<@PriceServer>`).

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
        struct PriceClient : Host, _<@PriceServer> {

            /** ZCL 10.2.3.2: the attributes of the Price client. */
            public enum ClientAttribute : ushort {
                /** ZCL 10.2.3.2, : uint8 0x00 to 0x3C RW 0x05 O. */
                PriceIncreaseRandomizeMinutes = 0x0000,
                /** ZCL 10.2.3.2, : uint8 0x00 to 0x3C RW 0x0F O. */
                PriceDecreaseRandomizeMinutes = 0x0001,
                /** ZCL 10.2.3.2, : enum8 0x00 to 0xFF R - O. */
                CommodityType = 0x0002,
            }

            #region ZCL 10.2.2.3: commands the Price client sends to the server.

            /** ZCL 10.2.2.3.2: asks for a Publish Price of the price in force now. */
            public class GetCurrentPrice {
                public const byte COMMAND_ID = 0x00;
                /** Bit 0, Requestor Rx On When Idle: set when the requester keeps its receiver on and so will likely hear periodic price broadcasts. Bits 1..7 reserved. */
                byte command_options;
            }

            /** ZCL 10.2.2.3.3: asks for Publish Price commands of the active and scheduled price events. */
            public class GetScheduledPrices {
                public const byte COMMAND_ID = 0x01;
                /** Events ending at or after this time are sent; 0 means now. */
                UtcTime start_time;
                /** The most events to send; 0 means no limit. */
                byte number_of_events;
            }

            /** ZCL 10.2.2.3.4: acknowledges a Publish Price or Publish Block Period that asked for it; mandatory from SE 1.1. */
            public class PriceAcknowledgement {
                public const byte COMMAND_ID = 0x02;
                /** The commodity provider of the acknowledged command. */
                uint provider_id;
                /** The issuer event id of the acknowledged command. */
                uint issuer_event_id;
                /** When the acknowledgement was made. */
                UtcTime price_ack_time;
                /** The Price Control or Block Period Control field of the acknowledged command. */
                byte control;
            }

            /** ZCL 10.2.2.3.5: asks for Publish Block Period commands. */
            public class GetBlockPeriods {
                public const byte COMMAND_ID = 0x03;
                /** Block periods ending at or after this time; 0 means now. */
                UtcTime start_time;
                /** The most commands to send; 0 means all. */
                byte number_of_events;
                /** The tariff type wanted (low nibble, `TariffType`); optional. */
                byte? tariff_type;
            }

            /** ZCL 10.2.2.3.6: asks for PublishConversionFactor commands. */
            public class GetConversionFactor {
                public const byte COMMAND_ID = 0x04;
                /** The first returned value is the one active at or after this time. */
                UtcTime earliest_start_time;
                /** Only values with an issuer event id at least this; 0xFFFFFFFF means any. */
                uint min_issuer_event_id;
                /** The most commands to send; 0 means all. */
                byte number_of_commands;
            }

            /** ZCL 10.2.2.3.7: asks for PublishCalorificValue commands. */
            public class GetCalorificValue {
                public const byte COMMAND_ID = 0x05;
                /** The first returned value is the one active at or after this time. */
                UtcTime earliest_start_time;
                /** Only values with an issuer event id at least this; 0xFFFFFFFF means any. */
                uint min_issuer_event_id;
                /** The most commands to send; 0 means all. */
                byte number_of_commands;
            }

            /** ZCL 10.2.2.3.8: asks for PublishTariffInformation commands. */
            public class GetTariffInformation {
                public const byte COMMAND_ID = 0x06;
                /** The first returned tariff is the one active at or after this time. */
                UtcTime earliest_start_time;
                /** Only tariffs with an issuer event id at least this; 0xFFFFFFFF means any. */
                uint min_issuer_event_id;
                /** The most commands to send; 0 means all. */
                byte number_of_commands;
                /** The tariff type, low nibble (`TariffType`). */
                byte tariff_type;
            }

            /** ZCL 10.2.2.3.9: asks for the PublishPriceMatrix commands of a tariff. */
            public class GetPriceMatrix {
                public const byte COMMAND_ID = 0x07;
                /** The tariff. */
                uint issuer_tariff_id;
            }

            /** ZCL 10.2.2.3.10: asks for the PublishBlockThresholds commands of a tariff. */
            public class GetBlockThresholds {
                public const byte COMMAND_ID = 0x08;
                /** The tariff. */
                uint issuer_tariff_id;
            }

            /** ZCL 10.2.2.3.11: asks for PublishCO2Value commands. */
            public class GetCo2Value {
                public const byte COMMAND_ID = 0x09;
                /** The first returned value is the one active at or after this time. */
                UtcTime earliest_start_time;
                /** Only values with an issuer event id at least this; 0xFFFFFFFF means any. */
                uint min_issuer_event_id;
                /** The most commands to send; 0 means all. */
                byte number_of_commands;
                /** The tariff type (low nibble, `TariffType`); absent or 0xFF: any. */
                byte? tariff_type;
            }

            /** ZCL 10.2.2.3.12: asks for the PublishTierLabels commands of a tariff. */
            public class GetTierLabels {
                public const byte COMMAND_ID = 0x0A;
                /** The tariff. */
                uint issuer_tariff_id;
            }

            /** ZCL 10.2.2.3.13: asks for PublishBillingPeriod commands. */
            public class GetBillingPeriod {
                public const byte COMMAND_ID = 0x0B;
                /** The first returned period is the one active at or after this time. */
                UtcTime earliest_start_time;
                /** Only periods with an issuer event id at least this; 0xFFFFFFFF means any. */
                uint min_issuer_event_id;
                /** The most commands to send; 0 means all. */
                byte number_of_commands;
                /** The tariff type (low nibble, `TariffType`); absent or 0xFF: any. */
                byte? tariff_type;
            }

            /** ZCL 10.2.2.3.14: asks for PublishConsolidatedBill commands. */
            public class GetConsolidatedBill {
                public const byte COMMAND_ID = 0x0C;
                /** The first returned bill is the one active at or after this time. */
                UtcTime earliest_start_time;
                /** Only bills with an issuer event id at least this; 0xFFFFFFFF means any. */
                uint min_issuer_event_id;
                /** The most commands to send; 0 means all. */
                byte number_of_commands;
                /** The tariff type (low nibble, `TariffType`); absent or 0xFF: any. */
                byte? tariff_type;
            }

            /** ZCL 10.2.2.3.15: accepts or rejects a critical peak pricing event published by PublishCPPEvent. */
            public class CppEventResponse {
                public const byte COMMAND_ID = 0x0D;
                /** The event answered. */
                uint issuer_event_id;
                /** `CppAuth.Accepted` or `CppAuth.Rejected`. */
                PriceServer.CppAuth cpp_auth;
            }

            /** ZCL 10.2.2.3.16: asks for PublishCreditPayment commands, newest first. */
            public class GetCreditPayment {
                public const byte COMMAND_ID = 0x0E;
                /** The newest credit payment date to return. */
                UtcTime latest_end_time;
                /** The most records to send; 0 means all. */
                byte number_of_records;
            }

            /** ZCL 10.2.2.3.17: asks for the PublishCurrencyConversion command. No payload. */
            public class GetCurrencyConversion {
                public const byte COMMAND_ID = 0x0F;
            }

            /** ZCL 10.2.2.3.18: asks for the last CancelTariff command the server holds. No payload. */
            public class GetTariffCancellation {
                public const byte COMMAND_ID = 0x10;
            }
            #endregion
        }

        /**
        The client and the server side of the Price cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PriceLink : Connects<PriceClient, PriceServer> {
            /** ZCL 10.2: the Price cluster; left is the client, right the server (the ESI). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(PriceClient.GetCurrentPrice, PriceClient.GetScheduledPrices, PriceClient.PriceAcknowledgement, PriceClient.GetBlockPeriods, PriceClient.GetConversionFactor, PriceClient.GetCalorificValue, PriceClient.GetTariffInformation, PriceClient.GetPriceMatrix, PriceClient.GetBlockThresholds, PriceClient.GetCo2Value, PriceClient.GetTierLabels, PriceClient.GetBillingPeriod, PriceClient.GetConsolidatedBill, PriceClient.CppEventResponse, PriceClient.GetCreditPayment, PriceClient.GetCurrencyConversion, PriceClient.GetTariffCancellation)>/*ā*/]
            [____________r<(PriceServer.PublishPrice, PriceServer.PublishBlockPeriod, PriceServer.PublishConversionFactor, PriceServer.PublishCalorificValue, PriceServer.PublishTariffInformation, PriceServer.PublishPriceMatrix, PriceServer.PublishBlockThresholds, PriceServer.PublishCo2Value, PriceServer.PublishTierLabels, PriceServer.PublishBillingPeriod, PriceServer.PublishConsolidatedBill, PriceServer.PublishCppEvent, PriceServer.PublishCreditPayment, PriceServer.PublishCurrencyConversion, PriceServer.CancelTariff)>/*ÿ*/]
            struct PriceCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class PriceApsDelivery : Modify<ApsDelivery>, _<(PriceClient.GetCurrentPrice, PriceClient.GetScheduledPrices, PriceClient.PriceAcknowledgement, PriceClient.GetBlockPeriods, PriceClient.GetConversionFactor, PriceClient.GetCalorificValue, PriceClient.GetTariffInformation, PriceClient.GetPriceMatrix, PriceClient.GetBlockThresholds, PriceClient.GetCo2Value, PriceClient.GetTierLabels, PriceClient.GetBillingPeriod, PriceClient.GetConsolidatedBill, PriceClient.CppEventResponse, PriceClient.GetCreditPayment, PriceClient.GetCurrencyConversion, PriceClient.GetTariffCancellation, PriceServer.PublishPrice, PriceServer.PublishBlockPeriod, PriceServer.PublishConversionFactor, PriceServer.PublishCalorificValue, PriceServer.PublishTariffInformation, PriceServer.PublishPriceMatrix, PriceServer.PublishBlockThresholds, PriceServer.PublishCo2Value, PriceServer.PublishTierLabels, PriceServer.PublishBillingPeriod, PriceServer.PublishConsolidatedBill, PriceServer.PublishCppEvent, PriceServer.PublishCreditPayment, PriceServer.PublishCurrencyConversion, PriceServer.CancelTariff)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class PriceZclHeader : Modify<ZclHeader>, _<(PriceClient.GetCurrentPrice, PriceClient.GetScheduledPrices, PriceClient.PriceAcknowledgement, PriceClient.GetBlockPeriods, PriceClient.GetConversionFactor, PriceClient.GetCalorificValue, PriceClient.GetTariffInformation, PriceClient.GetPriceMatrix, PriceClient.GetBlockThresholds, PriceClient.GetCo2Value, PriceClient.GetTierLabels, PriceClient.GetBillingPeriod, PriceClient.GetConsolidatedBill, PriceClient.CppEventResponse, PriceClient.GetCreditPayment, PriceClient.GetCurrencyConversion, PriceClient.GetTariffCancellation, PriceServer.PublishPrice, PriceServer.PublishBlockPeriod, PriceServer.PublishConversionFactor, PriceServer.PublishCalorificValue, PriceServer.PublishTariffInformation, PriceServer.PublishPriceMatrix, PriceServer.PublishBlockThresholds, PriceServer.PublishCo2Value, PriceServer.PublishTierLabels, PriceServer.PublishBillingPeriod, PriceServer.PublishConsolidatedBill, PriceServer.PublishCppEvent, PriceServer.PublishCreditPayment, PriceServer.PublishCurrencyConversion, PriceServer.CancelTariff)> { }
    }
}
