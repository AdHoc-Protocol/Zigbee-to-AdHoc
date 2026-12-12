// Zigbee Cluster Library revision 8, BinaryValueRegular: the BinaryValueRegular cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='BinaryValueRegularServer.Attribute'/>Ā
        <see cref='BinaryValueRegularServer.Cluster'/>ÿ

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
        <see cref='ZclBinaryValueRegular'/>ƖłǳǜĎ ǁĮ

        hosts
        <see cref='BinaryValueRegularServer'/>ÿ
        <see cref='BinaryValueRegularClient'/>Ā

        connections
        <see cref='BinaryValueRegularLink'/>ÿ

        states
        <see cref='BinaryValueRegularLink.BinaryValueRegularCluster'/>ÿ
    */
    /**
    ZCL BinaryValueRegular. The two sides of the cluster are hosts: `BinaryValueRegularServer` holds the attributes and answers,
    `BinaryValueRegularClient` uses them; they talk over `BinaryValueRegularLink`. A device takes this project and runs the side it has.
    */
    public interface ZclBinaryValueRegular : ZigbeeCore {
        /**
        ZCL 9.4.12: Binary Value (BACnet Regular): the commonly used BACnet properties of a binary value. Attributes only, no cluster-specific commands.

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
        struct BinaryValueRegularServer : Host {

            /** ZCL 9.4.12: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x060C;
            }

            /** ZCL 9.4.12, Table 9-16: the attributes of the server, numbered as the BACnet properties they mirror. */
            public enum Attribute : ushort {
                /** uint32, read/write: how many times PresentValue changed state since this count was last set to zero (9.4.20.7). */
                ChangeOfStateCount = 0x000F,
                /** struct (date, time of day), read only: when PresentValue last changed state (9.4.20.8). */
                ChangeOfStateTime = 0x0010,
                /** uint32, read/write: seconds PresentValue has been ACTIVE since this count was last set to zero (9.4.20.9). */
                ElapsedActiveTime = 0x0021,
                /** bacOID, read only: the BACnet object identifier, unique in the BACnet device that holds it (9.4.20.1). Mandatory. */
                ObjectIdentifier = 0x004B,
                /** string, read only: the object name, unique in its BACnet device, at least one printable character (9.4.20.2). Mandatory. */
                ObjectName = 0x004D,
                /** enum16, read only: the BACnet object type the cluster is derived from (9.4.20.3). Mandatory. */
                ObjectType = 0x004F,
                /** struct (date, time of day), read only: when ElapsedActiveTime was last set to zero (9.4.20.10). */
                TimeOfAtReset = 0x0072,
                /** struct (date, time of day), read only: when ChangeOfStateCount was last set to zero (9.4.20.11). */
                TimeOfScReset = 0x0073,
                /** string, read/write: the BACnet object profile the cluster follows, starting with the vendor identifier and a dash (9.4.20.13). */
                ProfileName = 0x00A8,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `BinaryValueRegularServer` and sends the
        commands the server receives. The enums and constants of `BinaryValueRegularServer` are also in its code (`_<@BinaryValueRegularServer>`).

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
        struct BinaryValueRegularClient : Host, _<@BinaryValueRegularServer> {
        }

        /**
        The client and the server side of the BinaryValueRegular cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface BinaryValueRegularLink : Connects<BinaryValueRegularClient, BinaryValueRegularServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct BinaryValueRegularCluster { }
        }
    }
}
