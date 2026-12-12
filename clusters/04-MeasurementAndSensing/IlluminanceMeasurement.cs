// Zigbee Cluster Library revision 8, IlluminanceMeasurement: the IlluminanceMeasurement cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='IlluminanceMeasurementServer.Attribute'/>Ā
        <see cref='IlluminanceMeasurementServer.Cluster'/>ÿ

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
        <see cref='ZclIlluminanceMeasurement'/>ǢłǳǜĎ řį ă

        hosts
        <see cref='IlluminanceMeasurementServer'/>ÿ
        <see cref='IlluminanceMeasurementClient'/>Ā

        connections
        <see cref='IlluminanceMeasurementLink'/>ÿ

        states
        <see cref='IlluminanceMeasurementLink.IlluminanceMeasurementCluster'/>ÿ
    */
    /**
    ZCL IlluminanceMeasurement. The two sides of the cluster are hosts: `IlluminanceMeasurementServer` holds the attributes and answers,
    `IlluminanceMeasurementClient` uses them; they talk over `IlluminanceMeasurementLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIlluminanceMeasurement : ZclLightSensor {
        /**
        ZCL 4.2: illuminance measurement, reported by the server.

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
        struct IlluminanceMeasurementServer : Host {

            /** ZCL 4.2.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0400;
            }

            /** ZCL 4.2.2.2, Table 4-5. */
            public enum Attribute : ushort {
                /**
                uint16, read/reportable, default 0x0000, mandatory. Illuminance in lux, logarithmic: 10 000 x
                log10(lux) + 1, so 1 lx to about 3.576 Mlx maps to 1..0xFFFE. 0x0000: too dark to measure;
                0xFFFF: the measurement is invalid.
                */
                MeasuredValue = 0x0000,
                /** uint16, read-only, mandatory. Lowest MeasuredValue the sensor can measure, 0x0001..0xFFFD; 0xFFFF: not defined. */
                MinMeasuredValue = 0x0001,
                /** uint16, read-only, mandatory. Highest MeasuredValue the sensor can measure, 0x0002..0xFFFE; 0xFFFF: not defined. */
                MaxMeasuredValue = 0x0002,
                /** uint16, read-only, optional, 0x0000..0x0800. Possible error of MeasuredValue (4.1.3). */
                Tolerance = 0x0003,
                /** enum8 (LightSensorType), read-only, default 0xFF, optional. The electronic kind of the sensor. */
                LightSensorType = 0x0004,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `IlluminanceMeasurementServer` and sends the
        commands the server receives. The enums and constants of `IlluminanceMeasurementServer` are also in its code (`_<@IlluminanceMeasurementServer>`).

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
        struct IlluminanceMeasurementClient : Host, _<@IlluminanceMeasurementServer> {
        }

        /**
        The client and the server side of the IlluminanceMeasurement cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface IlluminanceMeasurementLink : Connects<IlluminanceMeasurementClient, IlluminanceMeasurementServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct IlluminanceMeasurementCluster { }
        }
    }
}
