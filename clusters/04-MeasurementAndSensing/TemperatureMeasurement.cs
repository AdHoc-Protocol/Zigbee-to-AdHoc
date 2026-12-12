// Zigbee Cluster Library revision 8, TemperatureMeasurement: the TemperatureMeasurement cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='TemperatureMeasurementServer.Attribute'/>Ā
        <see cref='TemperatureMeasurementServer.Cluster'/>ÿ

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
        <see cref='ZclTemperatureMeasurement'/>ŅŃǳǜĎ ğİ

        hosts
        <see cref='TemperatureMeasurementServer'/>ÿ
        <see cref='TemperatureMeasurementClient'/>Ā

        connections
        <see cref='TemperatureMeasurementLink'/>ÿ

        states
        <see cref='TemperatureMeasurementLink.TemperatureMeasurementCluster'/>ÿ
    */
    /**
    ZCL TemperatureMeasurement. The two sides of the cluster are hosts: `TemperatureMeasurementServer` holds the attributes and answers,
    `TemperatureMeasurementClient` uses them; they talk over `TemperatureMeasurementLink`. A device takes this project and runs the side it has.
    */
    public interface ZclTemperatureMeasurement : ZigbeeCore {
        /**
        ZCL 4.4: temperature measurement.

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
        struct TemperatureMeasurementServer : Host {

            /** ZCL 4.4.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0402;
            }

            /** ZCL 4.4.2.2.1, Table 4-13. */
            public enum Attribute : ushort {
                /**
                int16, read/reportable, mandatory. Hundredths of a degree Celsius, -273.15 °C..327.67 °C
                (0x954D..0x7FFF); 0x8000: unknown.
                */
                MeasuredValue = 0x0000,
                /** int16, read-only, mandatory, 0x954D..0x7FFE. Lowest value the sensor can measure; 0x8000: unknown. */
                MinMeasuredValue = 0x0001,
                /** int16, read-only, mandatory, 0x954E..0x7FFF. Highest value the sensor can measure; 0x8000: unknown. */
                MaxMeasuredValue = 0x0002,
                /** uint16, read-only, optional, 0x0000..0x0800. Possible error of MeasuredValue (4.1.3). */
                Tolerance = 0x0003,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `TemperatureMeasurementServer` and sends the
        commands the server receives. The enums and constants of `TemperatureMeasurementServer` are also in its code (`_<@TemperatureMeasurementServer>`).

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
        struct TemperatureMeasurementClient : Host, _<@TemperatureMeasurementServer> {
        }

        /**
        The client and the server side of the TemperatureMeasurement cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface TemperatureMeasurementLink : Connects<TemperatureMeasurementClient, TemperatureMeasurementServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct TemperatureMeasurementCluster { }
        }
    }
}
