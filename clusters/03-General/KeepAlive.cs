// Zigbee Cluster Library revision 8, 3.18 Keep Alive: the KeepAlive cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='KeepAliveServer.Attribute'/>Ā
        <see cref='KeepAliveServer.Cluster'/>ÿ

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
        <see cref='ZclKeepAlive'/>ǪłǳǜĎ ũį

        hosts
        <see cref='KeepAliveServer'/>ÿ
        <see cref='KeepAliveClient'/>Ā

        connections
        <see cref='KeepAliveLink'/>ÿ

        states
        <see cref='KeepAliveLink.KeepAliveCluster'/>ÿ
    */
    /**
    ZCL 3.18 Keep Alive. The two sides of the cluster are hosts: `KeepAliveServer` holds the attributes and answers,
    `KeepAliveClient` uses them; they talk over `KeepAliveLink`. A device takes this project and runs the side it has.
    */
    public interface ZclKeepAlive : ZigbeeCore {
        /**
        ZCL 3.18, cluster 0x0025: tells devices how often to check that the Trust Center is still reachable (by
        reading these attributes). No commands.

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
        struct KeepAliveServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0025;
            }

            /** ZCL 3.18.2.1, Table 3-142: the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.18.2.1.1, uint8, read only, mandatory, default 0x0A: the base interval of the keep-alive, in minutes. */
                TcKeepAliveBase = 0x0000,
                /** ZCL 3.18.2.1.2, uint16, read only, mandatory, default 0x012C: a random jitter of up to this many seconds is added to the base. */
                TcKeepAliveJitter = 0x0001,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `KeepAliveServer` and sends the
        commands the server receives. The enums and constants of `KeepAliveServer` are also in its code (`_<@KeepAliveServer>`).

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
        struct KeepAliveClient : Host, _<@KeepAliveServer> {
        }

        /**
        The client and the server side of the KeepAlive cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface KeepAliveLink : Connects<KeepAliveClient, KeepAliveServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct KeepAliveCluster { }
        }
    }
}
