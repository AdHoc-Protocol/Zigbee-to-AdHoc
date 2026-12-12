// Zigbee Cluster Library revision 8, 3.4 Device Temperature Configuration: the DeviceTemperatureConfiguration cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='DeviceTemperatureConfigurationServer.Attribute'/>Ā
        <see cref='DeviceTemperatureConfigurationServer.Cluster'/>ÿ
        <see cref='DeviceTemperatureConfigurationServer.DeviceTempAlarmMask'/>ā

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
        <see cref='ZclDeviceTemperatureConfiguration'/>ƱłǳǜĎ ǷĮ

        hosts
        <see cref='DeviceTemperatureConfigurationServer'/>ÿ
        <see cref='DeviceTemperatureConfigurationClient'/>Ā

        connections
        <see cref='DeviceTemperatureConfigurationLink'/>ÿ

        states
        <see cref='DeviceTemperatureConfigurationLink.DeviceTemperatureConfigurationCluster'/>ÿ
    */
    /**
    ZCL 3.4 Device Temperature Configuration. The two sides of the cluster are hosts: `DeviceTemperatureConfigurationServer` holds the attributes and answers,
    `DeviceTemperatureConfigurationClient` uses them; they talk over `DeviceTemperatureConfigurationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclDeviceTemperatureConfiguration : ZigbeeCore {
        /**
        ZCL 3.4, cluster 0x0002: the internal temperature of the device and its alarm thresholds. No commands.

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
        struct DeviceTemperatureConfigurationServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0002;
            }

            /** ZCL 3.4.2.2, Tables 3-28 and 3-29: the server attributes. Temperatures are in °C, -200..+200. */
            public enum Attribute : ushort {
                /** ZCL 3.4.2.2.1.1, int16, read only, mandatory: the current internal temperature. */
                CurrentTemperature = 0x0000,
                /** ZCL 3.4.2.2.1.2, int16, read only: the lowest temperature over the lifetime of the device. */
                MinTempExperienced = 0x0001,
                /** ZCL 3.4.2.2.1.3, int16, read only: the highest temperature over the lifetime of the device. */
                MaxTempExperienced = 0x0002,
                /** ZCL 3.4.2.2.1.4, uint16, read only, default 0: the total time, in hours, spent above the high threshold. */
                OverTempTotalDwell = 0x0003,
                /** ZCL 3.4.2.2.2.1, map8 (`DeviceTempAlarmMask`), read/write, default 0: which temperature alarms are raised. */
                DeviceTempAlarmMask = 0x0010,
                /** ZCL 3.4.2.2.2.2, int16, read/write: below this temperature (for the dwell trip point) the device is too cold; alarm code 0x00. */
                LowTempThreshold = 0x0011,
                /** ZCL 3.4.2.2.2.3, int16, read/write: above this temperature (for the dwell trip point) the device is too hot; alarm code 0x01. */
                HighTempThreshold = 0x0012,
                /** ZCL 3.4.2.2.2.4, uint24, read/write: how long, in seconds, the temperature must stay below the low threshold before the alarm. */
                LowTempDwellTripPoint = 0x0013,
                /** ZCL 3.4.2.2.2.5, uint24, read/write: how long, in seconds, the temperature must stay above the high threshold before the alarm. */
                HighTempDwellTripPoint = 0x0014,
            }

            /** ZCL 3.4.2.2.2.1, Table 3-30: the bits of DeviceTempAlarmMask. */
            [Flags]
            public enum DeviceTempAlarmMask : byte {
                /** Bit 0: device temperature too low. */
                TooLow = 0x01,
                /** Bit 1: device temperature too high. */
                TooHigh = 0x02,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `DeviceTemperatureConfigurationServer` and sends the
        commands the server receives. The enums and constants of `DeviceTemperatureConfigurationServer` are also in its code (`_<@DeviceTemperatureConfigurationServer>`).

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
        struct DeviceTemperatureConfigurationClient : Host, _<@DeviceTemperatureConfigurationServer> {
        }

        /**
        The client and the server side of the DeviceTemperatureConfiguration cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface DeviceTemperatureConfigurationLink : Connects<DeviceTemperatureConfigurationClient, DeviceTemperatureConfigurationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct DeviceTemperatureConfigurationCluster { }
        }
    }
}
