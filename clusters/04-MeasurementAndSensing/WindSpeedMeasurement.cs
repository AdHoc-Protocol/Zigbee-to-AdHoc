// Zigbee Cluster Library revision 8, WindSpeedMeasurement: the WindSpeedMeasurement cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='WindSpeedMeasurementServer.Attribute'/>Ā
        <see cref='WindSpeedMeasurementServer.Cluster'/>ÿ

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
        <see cref='ZclWindSpeedMeasurement'/>ŘŃǳǜĎ Ņİ

        hosts
        <see cref='WindSpeedMeasurementServer'/>ÿ
        <see cref='WindSpeedMeasurementClient'/>Ā

        connections
        <see cref='WindSpeedMeasurementLink'/>ÿ

        states
        <see cref='WindSpeedMeasurementLink.WindSpeedMeasurementCluster'/>ÿ
    */
    /**
    ZCL WindSpeedMeasurement. The two sides of the cluster are hosts: `WindSpeedMeasurementServer` holds the attributes and answers,
    `WindSpeedMeasurementClient` uses them; they talk over `WindSpeedMeasurementLink`. A device takes this project and runs the side it has.
    */
    public interface ZclWindSpeedMeasurement : ZigbeeCore {
        /**
        ZCL 4.12: wind speed measurement.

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
        struct WindSpeedMeasurementServer : Host {

            /** ZCL 4.12.1.3. */
            public struct Cluster {
                public const ushort ID = 0x040B;
            }

            /** ZCL 4.12.2.1, Table 4-46. */
            public enum Attribute : ushort {
                /** uint16, read/reportable, default 0xFFFF, mandatory. Hundredths of m/s; 0xFFFF: unknown. */
                MeasuredValue = 0x0000,
                /** uint16, read-only, default 0xFFFF, mandatory. Lowest measurable value; 0xFFFF: not defined. */
                MinMeasuredValue = 0x0001,
                /** uint16, read-only, default 0xFFFF, mandatory, up to 0xFFFE. Highest measurable value; 0xFFFF: not defined. */
                MaxMeasuredValue = 0x0002,
                /** uint16, read-only, optional, 0x0000..0x0308. Possible error of MeasuredValue (4.1.3). */
                Tolerance = 0x0003,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `WindSpeedMeasurementServer` and sends the
        commands the server receives. The enums and constants of `WindSpeedMeasurementServer` are also in its code (`_<@WindSpeedMeasurementServer>`).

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
        struct WindSpeedMeasurementClient : Host, _<@WindSpeedMeasurementServer> {
        }

        /**
        The client and the server side of the WindSpeedMeasurement cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface WindSpeedMeasurementLink : Connects<WindSpeedMeasurementClient, WindSpeedMeasurementServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct WindSpeedMeasurementCluster { }
        }
    }
}
