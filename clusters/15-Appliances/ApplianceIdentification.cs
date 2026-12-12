// Zigbee Cluster Library revision 8, ApplianceIdentification: the ApplianceIdentification cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ApplianceIdentificationServer.Attribute'/>Ā
        <see cref='ApplianceIdentificationServer.Cluster'/>ÿ
        <see cref='ApplianceIdentificationServer.ProductTypeIds'/>ā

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
        <see cref='ZclApplianceIdentification'/>ƆłǳǜĎ ơĮ

        hosts
        <see cref='ApplianceIdentificationServer'/>ÿ
        <see cref='ApplianceIdentificationClient'/>Ā

        connections
        <see cref='ApplianceIdentificationLink'/>ÿ

        states
        <see cref='ApplianceIdentificationLink.ApplianceIdentificationCluster'/>ÿ
    */
    /**
    ZCL ApplianceIdentification. The two sides of the cluster are hosts: `ApplianceIdentificationServer` holds the attributes and answers,
    `ApplianceIdentificationClient` uses them; they talk over `ApplianceIdentificationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclApplianceIdentification : ZigbeeCore {
        /**
        ZCL 15.3: EN50523 Appliance Identification: who made the appliance and what it is. Attributes only.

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
        struct ApplianceIdentificationServer : Host {

            /** ZCL 15.3.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0B00;
            }

            /** ZCL 15.3.2, Tables 15-12 and 15-15: the attributes of the server. */
            public enum Attribute : ushort {
                /**
                Basic set. uint56, read only: the minimum identification every appliance gives (Table 15-13):
                company ID (bits 0..15), brand ID (16..31), product type ID (32..47) and CECED specification
                version (48..55). Mandatory.
                */
                BasicIdentification = 0x0000,
                /** Extended set. string 0..16 octets, read only: the company name. Optional. */
                CompanyName = 0x0010,
                /** uint16, read only: the company ID, as in EN 50523. Optional. */
                CompanyId = 0x0011,
                /** string 0..16 octets, read only: the brand name. Optional. */
                BrandName = 0x0012,
                /** uint16, read only: the brand ID, as in EN 50523. Optional. */
                BrandId = 0x0013,
                /** octstr 0..16 octets, read only: the model. Optional. */
                Model = 0x0014,
                /** octstr 0..16 octets, read only: the part number. Optional. */
                PartNumber = 0x0015,
                /** octstr 0..6 octets, read only: the product revision. Optional. */
                ProductRevision = 0x0016,
                /** octstr 0..6 octets, read only: the software revision. Optional. */
                SoftwareRevision = 0x0017,
                /** octstr 2 octets, read only: the product type name. Optional. */
                ProductTypeName = 0x0018,
                /** uint16, read only: the product type ID (`ProductTypeIds`). Optional. */
                ProductTypeId = 0x0019,
                /** uint8, read only: the CECED specification version the appliance follows: high nibble the major version, low nibble 0 (not certified) or 0xA (certified). Optional. */
                CecedSpecificationVersion = 0x001A,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 15.3.2.3, Table 15-14: product type IDs, after EN 50523. */
            public enum ProductTypeIds : ushort {
                /** White goods. */
                WhiteGoods = 0x0000,
                /** Dishwasher. */
                Dishwasher = 0x5601,
                /** Tumble dryer. */
                TumbleDryer = 0x5602,
                /** Washer dryer. */
                WasherDryer = 0x5603,
                /** Washing machine. */
                WashingMachine = 0x5604,
                /** Oven. */
                Oven = 0x5E01,
                /** Hobs. */
                Hobs = 0x5E03,
                /** Electrical oven. */
                ElectricalOven = 0x5E06,
                /** Induction hobs. */
                InductionHobs = 0x5E09,
                /** Refrigerator freezer. */
                RefrigeratorFreezer = 0x6601,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ApplianceIdentificationServer` and sends the
        commands the server receives. The enums and constants of `ApplianceIdentificationServer` are also in its code (`_<@ApplianceIdentificationServer>`).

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
        struct ApplianceIdentificationClient : Host, _<@ApplianceIdentificationServer> {
        }

        /**
        The client and the server side of the ApplianceIdentification cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ApplianceIdentificationLink : Connects<ApplianceIdentificationClient, ApplianceIdentificationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct ApplianceIdentificationCluster { }
        }
    }
}
