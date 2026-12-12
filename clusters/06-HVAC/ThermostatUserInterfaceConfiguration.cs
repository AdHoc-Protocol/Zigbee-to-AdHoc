// Zigbee Cluster Library revision 8, ThermostatUserInterfaceConfiguration: the ThermostatUserInterfaceConfiguration cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ThermostatUserInterfaceConfigurationServer.Attribute'/>Ā
        <see cref='ThermostatUserInterfaceConfigurationServer.Cluster'/>ÿ
        <see cref='ThermostatUserInterfaceConfigurationServer.TemperatureDisplayMode'/>ā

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
        <see cref='ZclThermostatUserInterfaceConfiguration'/>ŉŃǳǜĎ ħİ

        hosts
        <see cref='ThermostatUserInterfaceConfigurationServer'/>ÿ
        <see cref='ThermostatUserInterfaceConfigurationClient'/>Ā

        connections
        <see cref='ThermostatUserInterfaceConfigurationLink'/>ÿ

        states
        <see cref='ThermostatUserInterfaceConfigurationLink.ThermostatUserInterfaceConfigurationCluster'/>ÿ
    */
    /**
    ZCL ThermostatUserInterfaceConfiguration. The two sides of the cluster are hosts: `ThermostatUserInterfaceConfigurationServer` holds the attributes and answers,
    `ThermostatUserInterfaceConfigurationClient` uses them; they talk over `ThermostatUserInterfaceConfigurationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclThermostatUserInterfaceConfiguration : ZigbeeCore {
        /**
        ZCL 6.6: the keypad and display of a thermostat. No commands. ZCL 6.6.2.3 gives sample code for
        converting between the over-the-air Celsius values and half-degree Fahrenheit for display.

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
        struct ThermostatUserInterfaceConfigurationServer : Host {

            /** ZCL 6.6.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0204;
            }

            /** ZCL 6.6.2.1, Table 6-49. */
            public enum Attribute : ushort {
                /** enum8 (TemperatureDisplayMode), read/write, default 0 (Celsius), mandatory. Unit shown on the display. */
                TemperatureDisplayMode = 0x0000,
                /** enum8, read/write, default 0, mandatory, 0..5. 0: no lockout; 1..5: lockout levels, 5 leaving the least to the user; the meaning of each level is the device's. */
                KeypadLockout = 0x0001,
                /** enum8, read/write, optional, 0..1. 0: the schedule can be programmed at the thermostat; 1: local schedule programming is hidden (the schedule still runs and can be set remotely). */
                ScheduleProgrammingVisibility = 0x0002,
            }

            /** ZCL 6.6.2.1.1, Table 6-50. */
            public enum TemperatureDisplayMode : byte {
                /** Degrees Celsius. */
                Celsius = 0x00,
                /** Degrees Fahrenheit. */
                Fahrenheit = 0x01,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ThermostatUserInterfaceConfigurationServer` and sends the
        commands the server receives. The enums and constants of `ThermostatUserInterfaceConfigurationServer` are also in its code (`_<@ThermostatUserInterfaceConfigurationServer>`).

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
        struct ThermostatUserInterfaceConfigurationClient : Host, _<@ThermostatUserInterfaceConfigurationServer> {
        }

        /**
        The client and the server side of the ThermostatUserInterfaceConfiguration cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ThermostatUserInterfaceConfigurationLink : Connects<ThermostatUserInterfaceConfigurationClient, ThermostatUserInterfaceConfigurationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct ThermostatUserInterfaceConfigurationCluster { }
        }
    }
}
