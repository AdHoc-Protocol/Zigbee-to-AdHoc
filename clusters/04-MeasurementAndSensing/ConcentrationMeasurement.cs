// Zigbee Cluster Library revision 8, ConcentrationMeasurement: the ConcentrationMeasurement cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ConcentrationMeasurementServer.Attribute'/>Ā
        <see cref='ConcentrationMeasurementServer.ClusterId'/>ÿ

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
        <see cref='ZclConcentrationMeasurement'/>ƨłǳǜĎ ǥĮ

        hosts
        <see cref='ConcentrationMeasurementServer'/>ÿ
        <see cref='ConcentrationMeasurementClient'/>Ā

        connections
        <see cref='ConcentrationMeasurementLink'/>ÿ

        states
        <see cref='ConcentrationMeasurementLink.ConcentrationMeasurementCluster'/>ÿ
    */
    /**
    ZCL ConcentrationMeasurement. The two sides of the cluster are hosts: `ConcentrationMeasurementServer` holds the attributes and answers,
    `ConcentrationMeasurementClient` uses them; they talk over `ConcentrationMeasurementLink`. A device takes this project and runs the side it has.
    */
    public interface ZclConcentrationMeasurement : ZigbeeCore {
        /**
        ZCL 4.13: concentration of a substance in air, water or soil. One layout of attributes is used under a
        cluster identifier per substance; here it is one class and the identifiers are `ClusterId`. A
        substance-specific and a generic identifier on one endpoint address the same cluster instance.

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
        struct ConcentrationMeasurementServer : Host {

            /** ZCL 4.13.1.3: the cluster identifiers that share this layout, one per substance. */
            public enum ClusterId : ushort {
                /** Carbon monoxide (CO) in air. */
                CarbonMonoxide = 0x040C,
                /** Carbon dioxide (CO2) in air. */
                CarbonDioxide = 0x040D,
                /** Ethylene in air. */
                Ethylene = 0x040E,
                /** Ethylene oxide (C2H4O) in air. */
                EthyleneOxide = 0x040F,
                /** Hydrogen (H) in air. */
                Hydrogen = 0x0410,
                /** Hydrogen sulfide (H2S) in air. */
                HydrogenSulfide = 0x0411,
                /** Nitric oxide (NO) in air. */
                NitricOxide = 0x0412,
                /** Nitrogen dioxide (NO2) in air. */
                NitrogenDioxide = 0x0413,
                /** Oxygen (O2) in air. */
                Oxygen = 0x0414,
                /** Ozone (O3) in air. */
                Ozone = 0x0415,
                /** Sulfur dioxide (SO2) in air. */
                SulfurDioxide = 0x0416,
                /** Dissolved oxygen in water. */
                DissolvedOxygen = 0x0417,
                /** Bromate in drinking water. */
                Bromate = 0x0418,
                /** Chloramines in drinking water. */
                Chloramines = 0x0419,
                /** Chlorine in drinking water. */
                Chlorine = 0x041A,
                /** Fecal coliform and E. coli in drinking water (share of positive samples). */
                FecalColiformAndEColi = 0x041B,
                /** Fluoride in drinking water. */
                Fluoride = 0x041C,
                /** Haloacetic acids in drinking water. */
                HaloaceticAcids = 0x041D,
                /** Total trihalomethanes in drinking water. */
                TotalTrihalomethanes = 0x041E,
                /** Total coliform bacteria in drinking water (share of positive samples). */
                TotalColiformBacteria = 0x041F,
                /** Turbidity of drinking water (cloudiness caused by particles). */
                Turbidity = 0x0420,
                /** Copper in drinking water. */
                Copper = 0x0421,
                /** Lead in drinking water. */
                Lead = 0x0422,
                /** Manganese in drinking water. */
                Manganese = 0x0423,
                /** Sulfate in drinking water. */
                Sulfate = 0x0424,
                /** Bromodichloromethane in drinking water. */
                Bromodichloromethane = 0x0425,
                /** Bromoform in drinking water. */
                Bromoform = 0x0426,
                /** Chlorodibromomethane in drinking water. */
                Chlorodibromomethane = 0x0427,
                /** Chloroform in drinking water. */
                Chloroform = 0x0428,
                /** Sodium in drinking water. */
                Sodium = 0x0429,
                /** Particulate matter of 2.5 µm or less in air. */
                Pm25 = 0x042A,
                /** Formaldehyde in air. */
                Formaldehyde = 0x042B,
            }

            /** ZCL 4.13.2.1, Table 4-47. Values are single-precision floats. */
            public enum Attribute : ushort {
                /** single, read/reportable, default NaN, mandatory. The concentration as a fraction of one; NaN: unknown or out of range. */
                MeasuredValue = 0x0000,
                /** single, read-only, default NaN, mandatory, 0 or more and below MaxMeasuredValue. Lowest measurable value; NaN: not defined. */
                MinMeasuredValue = 0x0001,
                /** single, read-only, default NaN, mandatory, above MinMeasuredValue and at most 1. Highest measurable value; NaN: not defined. */
                MaxMeasuredValue = 0x0002,
                /** single, read-only, optional. Possible error of MeasuredValue (4.1.3). */
                Tolerance = 0x0003,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ConcentrationMeasurementServer` and sends the
        commands the server receives. The enums and constants of `ConcentrationMeasurementServer` are also in its code (`_<@ConcentrationMeasurementServer>`).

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
        struct ConcentrationMeasurementClient : Host, _<@ConcentrationMeasurementServer> {
        }

        /**
        The client and the server side of the ConcentrationMeasurement cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ConcentrationMeasurementLink : Connects<ConcentrationMeasurementClient, ConcentrationMeasurementServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct ConcentrationMeasurementCluster { }
        }
    }
}
