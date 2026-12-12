// Zigbee Cluster Library revision 8, PressureMeasurement: the PressureMeasurement cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PressureMeasurementServer.Attribute'/>Ā
        <see cref='PressureMeasurementServer.Cluster'/>ÿ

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
        <see cref='ZclPressureMeasurement'/>ģŃǳǜĎ Ǜį

        hosts
        <see cref='PressureMeasurementServer'/>ÿ
        <see cref='PressureMeasurementClient'/>Ā

        connections
        <see cref='PressureMeasurementLink'/>ÿ

        states
        <see cref='PressureMeasurementLink.PressureMeasurementCluster'/>ÿ
    */
    /**
    ZCL PressureMeasurement. The two sides of the cluster are hosts: `PressureMeasurementServer` holds the attributes and answers,
    `PressureMeasurementClient` uses them; they talk over `PressureMeasurementLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPressureMeasurement : ZigbeeCore {
        /**
        ZCL 4.5: pressure measurement, with an optional extended set of finer or wider range.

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
        struct PressureMeasurementServer : Host {

            /** ZCL 4.5.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0403;
            }

            /** ZCL 4.5.2.2, Tables 4-15 and 4-16. */
            public enum Attribute : ushort {
                /** int16, read/reportable, default 0x8000, mandatory. Tenths of a kPa, -3276.7..3276.7 kPa; 0x8000: unknown. */
                MeasuredValue = 0x0000,
                /** int16, read-only, default 0x8000, mandatory, 0x8001..0x7FFE. Lowest measurable value; 0x8000: not defined. */
                MinMeasuredValue = 0x0001,
                /** int16, read-only, default 0x8000, mandatory, 0x8002..0x7FFF. Highest measurable value; 0x8000: not defined. */
                MaxMeasuredValue = 0x0002,
                /** uint16, read-only, optional, 0x0000..0x0800. Possible error of MeasuredValue (4.1.3). */
                Tolerance = 0x0003,
                /**
                int16, read-only, default 0, optional. Pressure in pascals times 10^Scale; 0x8000: invalid. The
                extended set (0x0010..0x0014) is all or nothing: a device that has one of them has all.
                */
                ScaledValue = 0x0010,
                /** int16, read-only, default 0x8000, optional, 0x8001..0x7FFE. Lowest measurable ScaledValue; 0x8000: not defined. */
                MinScaledValue = 0x0011,
                /** int16, read-only, default 0x8000, optional, 0x8002..0x7FFF. Highest measurable ScaledValue; 0x8000: not defined. */
                MaxScaledValue = 0x0012,
                /** uint16, read-only, optional, 0x0000..0x0800. Possible error of ScaledValue, in its units. */
                ScaledTolerance = 0x0013,
                /** int8, read-only, optional, -127..127. The power of ten ScaledValue is multiplied by. */
                Scale = 0x0014,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PressureMeasurementServer` and sends the
        commands the server receives. The enums and constants of `PressureMeasurementServer` are also in its code (`_<@PressureMeasurementServer>`).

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
        struct PressureMeasurementClient : Host, _<@PressureMeasurementServer> {
        }

        /**
        The client and the server side of the PressureMeasurement cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PressureMeasurementLink : Connects<PressureMeasurementClient, PressureMeasurementServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct PressureMeasurementCluster { }
        }
    }
}
