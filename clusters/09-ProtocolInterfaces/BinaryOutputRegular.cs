// Zigbee Cluster Library revision 8, BinaryOutputRegular: the BinaryOutputRegular cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='BinaryOutputRegularServer.Attribute'/>Ā
        <see cref='BinaryOutputRegularServer.Cluster'/>ÿ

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
        <see cref='ZclBinaryOutputRegular'/>ƓłǳǜĎ ƻĮ

        hosts
        <see cref='BinaryOutputRegularServer'/>ÿ
        <see cref='BinaryOutputRegularClient'/>Ā

        connections
        <see cref='BinaryOutputRegularLink'/>ÿ

        states
        <see cref='BinaryOutputRegularLink.BinaryOutputRegularCluster'/>ÿ
    */
    /**
    ZCL BinaryOutputRegular. The two sides of the cluster are hosts: `BinaryOutputRegularServer` holds the attributes and answers,
    `BinaryOutputRegularClient` uses them; they talk over `BinaryOutputRegularLink`. A device takes this project and runs the side it has.
    */
    public interface ZclBinaryOutputRegular : ZigbeeCore {
        /**
        ZCL 9.4.10: Binary Output (BACnet Regular): the commonly used BACnet properties of a binary output. Attributes only, no cluster-specific commands.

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
        struct BinaryOutputRegularServer : Host {

            /** ZCL 9.4.10: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x060A;
            }

            /** ZCL 9.4.10, Table 9-14: the attributes of the server, numbered as the BACnet properties they mirror. */
            public enum Attribute : ushort {
                /** uint32, read/write: how many times PresentValue changed state since this count was last set to zero (9.4.20.7). */
                ChangeOfStateCount = 0x000F,
                /** struct (date, time of day), read only: when PresentValue last changed state (9.4.20.8). */
                ChangeOfStateTime = 0x0010,
                /** string, read only: a text description of the physical device behind the input, output or value (9.4.20.5). */
                DeviceType = 0x001F,
                /** uint32, read/write: seconds PresentValue has been ACTIVE since this count was last set to zero (9.4.20.9). */
                ElapsedActiveTime = 0x0021,
                /** enum8 0..1, read/write: the value PresentValue must differ from for an OFFNORMAL event, and return to for a TO-NORMAL event (9.4.20.12). */
                FeedbackValue = 0x0028,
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
        The client side of the cluster: it reads, writes and is told the attributes of `BinaryOutputRegularServer` and sends the
        commands the server receives. The enums and constants of `BinaryOutputRegularServer` are also in its code (`_<@BinaryOutputRegularServer>`).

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
        struct BinaryOutputRegularClient : Host, _<@BinaryOutputRegularServer> {
        }

        /**
        The client and the server side of the BinaryOutputRegular cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface BinaryOutputRegularLink : Connects<BinaryOutputRegularClient, BinaryOutputRegularServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct BinaryOutputRegularCluster { }
        }
    }
}
