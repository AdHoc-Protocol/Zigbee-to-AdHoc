// Zigbee Cluster Library revision 8, ZCL 10.13 Meter Identification: the MeterIdentification cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='MeterIdentificationServer.Attribute'/>Ā
        <see cref='MeterIdentificationServer.Cluster'/>ÿ
        <see cref='MeterIdentificationServer.DataQualityId'/>Ă
        <see cref='MeterIdentificationServer.MeterTypeId'/>ā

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
        <see cref='ZclMeterIdentification'/>ǴłǳǜĎ Žį

        hosts
        <see cref='MeterIdentificationServer'/>ÿ
        <see cref='MeterIdentificationClient'/>Ā

        connections
        <see cref='MeterIdentificationLink'/>ÿ

        states
        <see cref='MeterIdentificationLink.MeterIdentificationCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.13 Meter Identification. The two sides of the cluster are hosts: `MeterIdentificationServer` holds the attributes and answers,
    `MeterIdentificationClient` uses them; they talk over `MeterIdentificationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclMeterIdentification : ZigbeeCore {
        /**
        ZCL 10.13: the Meter Identification cluster: attributes that identify a utility meter and its data quality. It has no commands and no client attributes.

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
        struct MeterIdentificationServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0B01;
            }

            /** ZCL 10.13.2.1: the attributes of the server. */
            public enum Attribute : ushort {
                /** ZCL 10.13.2.1, Meter Identification: string 0 to 16 Octets R MS M. */
                CompanyName = 0x0000,
                /** ZCL 10.13.2.1, Meter Identification: uint16 0x0000 to 0xffff R MS M. */
                MeterTypeID = 0x0001,
                /** ZCL 10.13.2.1, Meter Identification: uint16 0x0000 to 0xffff R MS M. */
                DataQualityID = 0x0004,
                /** ZCL 10.13.2.1, Meter Identification: string 0 to 16 Octets RW MS O. */
                CustomerName = 0x0005,
                /** ZCL 10.13.2.1, Meter Identification: octstr 0 to 16 Octets R MS O. */
                Model = 0x0006,
                /** ZCL 10.13.2.1, Meter Identification: octstr 0 to 16 Octets R MS O. */
                PartNumber = 0x0007,
                /** ZCL 10.13.2.1, Meter Identification: octstr 0 to 6 Octets R MS O. */
                ProductRevision = 0x0008,
                /** ZCL 10.13.2.1, Meter Identification: octstr 0 to 6 Octets R MS O. */
                SoftwareRevision = 0x000A,
                /** ZCL 10.13.2.1, Meter Identification: string 0 to 16 Octets R MS O. */
                UtilityName = 0x000B,
                /** ZCL 10.13.2.1, Meter Identification: string 0 to 16 Octets R MS M. */
                POD = 0x000C,
                /** ZCL 10.13.2.1, Meter Identification: int24 0x000000 to 0xffffff R MS M. */
                AvailablePower = 0x000D,
                /** ZCL 10.13.2.1, Meter Identification: int24 0x000000 to 0xffffff R MS M. */
                PowerThreshold = 0x000E,
            }

            /** ZCL 10.13.2.1.2, Table 10-216: the MeterTypeID attribute. */
            public enum MeterTypeId : ushort {
                /** Utility primary meter. */
                UtilityPrimaryMeter = 0x0000,
                /** Utility production meter. */
                UtilityProductionMeter = 0x0001,
                /** Utility secondary meter. */
                UtilitySecondaryMeter = 0x0002,
                /** Private primary meter. */
                PrivatePrimaryMeter = 0x0100,
                /** Private production meter. */
                PrivateProductionMeter = 0x0101,
                /** Private secondary meters. */
                PrivateSecondaryMeters = 0x0102,
                /** Generic meter. */
                GenericMeter = 0x0110,
            }

            /** ZCL 10.13.2.1.3, Table 10-217: the DataQualityID attribute. */
            public enum DataQualityId : ushort {
                /** All data certified. */
                AllDataCertified = 0x0000,
                /** All but the instantaneous power certified. */
                OnlyInstantaneousPowerNotCertified = 0x0001,
                /** All but the cumulated consumption certified. */
                OnlyCumulatedConsumptionNotCertified = 0x0002,
                /** Data not certified. */
                NotCertified = 0x0003,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `MeterIdentificationServer` and sends the
        commands the server receives. The enums and constants of `MeterIdentificationServer` are also in its code (`_<@MeterIdentificationServer>`).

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
        struct MeterIdentificationClient : Host, _<@MeterIdentificationServer> {
        }

        /**
        The client and the server side of the MeterIdentification cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface MeterIdentificationLink : Connects<MeterIdentificationClient, MeterIdentificationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct MeterIdentificationCluster { }
        }
    }
}
