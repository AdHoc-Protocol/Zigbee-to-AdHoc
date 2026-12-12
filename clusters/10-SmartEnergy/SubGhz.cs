// Zigbee Cluster Library revision 8, ZCL 10.12 Sub-GHz: the SubGhz cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='SubGhzClient.GetSuspendClusterMessagesStatus'/>Ā    30
        <see cref='SubGhzServer.Attribute'/>Ă
        <see cref='SubGhzServer.Cluster'/>ā
        <see cref='SubGhzServer.SuspendClusterMessages'/>ÿ             29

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
        <see cref='ZclSubGhz'/>ŃŃǳǜĎ ěİ

        hosts
        <see cref='SubGhzServer'/>ÿ
        <see cref='SubGhzClient'/>Ā

        connections
        <see cref='SubGhzLink'/>ÿ

        states
        <see cref='SubGhzLink.SubGhzCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.12 Sub-GHz. The two sides of the cluster are hosts: `SubGhzServer` holds the attributes and answers,
    `SubGhzClient` uses them; they talk over `SubGhzLink`. A device takes this project and runs the side it has.
    */
    public interface ZclSubGhz : ZigbeeCore {
        /**
        ZCL 10.12: the Sub-GHz cluster. On sub-GHz channel pages the coordinator (server) is bound by a duty cycle
        limit; it can tell devices (clients) to hold back their cluster messages for a while. The client has no
        attributes.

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
        struct SubGhzServer : Host {

            public struct Cluster {
                public const ushort ID = 0x070B;
            }

            /** ZCL 10.12.2.2: the attributes of the Sub-GHz server. */
            public enum Attribute : ushort {
                /** ZCL 10.12.2.2, : map32 0x00000000 to 0xFFFFFFFF R - M. */
                ChannelChange = 0x0000,
                /** ZCL 10.12.2.2, : map32 0xE0000000 to 0xE7FFFFFF R 0xE7FFFFFF O. */
                Page28ChannelMask = 0x0001,
                /** ZCL 10.12.2.2, : map32 0xE8000000 to 0xE80001FF R 0xE80001FF O. */
                Page29ChannelMask = 0x0002,
                /** ZCL 10.12.2.2, : map32 0xF0000000 to 0xF7FFFFFF R 0xF7FFFFFF O. */
                Page30ChannelMask = 0x0003,
                /** ZCL 10.12.2.2, : map32 0xF8000000 to 0xFFFFFFFF R 0xFFFFFFFF O. */
                Page31ChannelMask = 0x0004,
            }

            #region ZCL 10.12.2.3: commands the Sub-GHz server sends.

            /** ZCL 10.12.2.3.1: the client stops sending cluster messages to the server for a while; also the answer to Get Suspend Cluster Messages Status. */
            public class SuspendClusterMessages {
                public const byte COMMAND_ID = 0x00;
                /** Minutes to stay silent; 0 means messages are not suspended. */
                byte suspension_period;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `SubGhzServer` and sends the
        commands the server receives. The enums and constants of `SubGhzServer` are also in its code (`_<@SubGhzServer>`).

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
        struct SubGhzClient : Host, _<@SubGhzServer> {

            #region ZCL 10.12.3.3: commands the Sub-GHz client sends.

            /** ZCL 10.12.3.3.1: asks whether the client's messages are suspended; mandatory for battery-operated meters. No payload. */
            public class GetSuspendClusterMessagesStatus {
                public const byte COMMAND_ID = 0x00;
            }
            #endregion
        }

        /**
        The client and the server side of the SubGhz cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface SubGhzLink : Connects<SubGhzClient, SubGhzServer> {
            /** ZCL 10.12: the Sub-GHz cluster; left is the client (a device), right the server (the coordinator). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<SubGhzClient.GetSuspendClusterMessagesStatus>/*ā*/]
            [____________r<SubGhzServer.SuspendClusterMessages>/*ÿ*/]
            struct SubGhzCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class SubGhzApsDelivery : Modify<ApsDelivery>, _<(SubGhzClient.GetSuspendClusterMessagesStatus, SubGhzServer.SuspendClusterMessages)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class SubGhzZclHeader : Modify<ZclHeader>, _<(SubGhzClient.GetSuspendClusterMessagesStatus, SubGhzServer.SuspendClusterMessages)> { }
    }
}
