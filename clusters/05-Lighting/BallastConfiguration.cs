// Zigbee Cluster Library revision 8, BallastConfiguration: the BallastConfiguration cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='BallastConfigurationServer.Attribute'/>Ā
        <see cref='BallastConfigurationServer.BallastStatus'/>ā
        <see cref='BallastConfigurationServer.Cluster'/>ÿ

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
        <see cref='ZclBallastConfiguration'/>ƋłǳǜĎ ƫĮ

        hosts
        <see cref='BallastConfigurationServer'/>ÿ
        <see cref='BallastConfigurationClient'/>Ā

        connections
        <see cref='BallastConfigurationLink'/>ÿ

        states
        <see cref='BallastConfigurationLink.BallastConfigurationCluster'/>ÿ
    */
    /**
    ZCL BallastConfiguration. The two sides of the cluster are hosts: `BallastConfigurationServer` holds the attributes and answers,
    `BallastConfigurationClient` uses them; they talk over `BallastConfigurationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclBallastConfiguration : ZigbeeCore {
        /**
        ZCL 5.3: configuration of a lighting ballast. No commands. Alarms need the Alarms cluster on the same
        endpoint. Light output follows the dimming curve of 5.3.4: a logarithmic curve where level 1 is 0.1 % and
        254 is 100 % of the light, after MinLevel and MaxLevel are applied to the CurrentLevel of Level Control.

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
        struct BallastConfigurationServer : Host {

            /** ZCL 5.3.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0301;
            }

            /** ZCL 5.3.2.2, Tables 5.30, 5.32, 5.33 and 5.34. Levels are points of the dimming curve. */
            public enum Attribute : ushort {
                /** uint8, read-only, default 1, mandatory, 1..0xFE. The lowest light output the ballast can give. */
                PhysicalMinLevel = 0x0000,
                /** uint8, read-only, default 0xFE, mandatory, 1..0xFE. The highest light output the ballast can give. */
                PhysicalMaxLevel = 0x0001,
                /** map8 (BallastStatus), read-only, default 0, optional. Which faults are present. */
                BallastStatus = 0x0002,
                /** uint8, read/write, default PhysicalMinLevel, mandatory. Output at CurrentLevel 1; between PhysicalMinLevel and MaxLevel, else INVALID_VALUE. */
                MinLevel = 0x0010,
                /** uint8, read/write, default PhysicalMaxLevel, mandatory. Output at CurrentLevel 0xFE; between MinLevel and PhysicalMaxLevel, else INVALID_VALUE. */
                MaxLevel = 0x0011,
                /** uint8, read/write, deprecated. Level at power-on. */
                PowerOnLevel = 0x0012,
                /** uint16, read/write, deprecated. Fade time at power-on. */
                PowerOnFadeTime = 0x0013,
                /** uint8, read/write, optional. Ballast factor of the ballast and lamp, in percent, before adjustment; 0xFF: invalid. */
                IntrinsicBallastFactor = 0x0014,
                /** uint8, read/write, default 0xFF, optional, from 0x64. Percentage applied to the configured light output (to compensate lamp ageing); range set by the manufacturer; 0xFF: not used. */
                BallastFactorAdjustment = 0x0015,
                /** uint8, read-only, optional, 0..0xFE. Lamps connected to the ballast, whether or not in their sockets. */
                LampQuantity = 0x0020,
                /** string, read/write, default empty, optional, up to 16 octets. Type and wattage of the lamps; the lamp settings apply to all lamps as a set. */
                LampType = 0x0030,
                /** string, read/write, default empty, optional, up to 16 octets. Maker of the lamps. */
                LampManufacturer = 0x0031,
                /** uint24, read/write, default 0xFFFFFF, optional. Rated life of the lamps in hours; 0xFFFFFF: unknown. */
                LampRatedHours = 0x0032,
                /** uint24, read/write, default 0, optional. Hours the lamps have been lit since the last relamping; reset when lamps change; 0xFFFFFF: unknown. */
                LampBurnHours = 0x0033,
                /** map8, read/write, default 0, optional. Bit 0 set: LampBurnHours may raise an alarm. */
                LampAlarmMode = 0x0034,
                /** uint24, read/write, default 0xFFFFFF, optional. LampBurnHours at which an alarm with code 0x01 is raised; 0xFFFFFF: never. */
                LampBurnHoursTripPoint = 0x0035,
            }

            /** ZCL 5.3.2.2.1.3, Table 5.31: the BallastStatus bitmap. */
            [Flags]
            public enum BallastStatus : byte {
                /** The ballast is not fully operational. */
                BallastNonOperational = 0x01,
                /** At least one lamp is missing from its socket or faulty. */
                LampFailure = 0x02,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `BallastConfigurationServer` and sends the
        commands the server receives. The enums and constants of `BallastConfigurationServer` are also in its code (`_<@BallastConfigurationServer>`).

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
        struct BallastConfigurationClient : Host, _<@BallastConfigurationServer> {
        }

        /**
        The client and the server side of the BallastConfiguration cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface BallastConfigurationLink : Connects<BallastConfigurationClient, BallastConfigurationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct BallastConfigurationCluster { }
        }
    }
}
