// Zigbee Cluster Library revision 8, 3.9 On/Off Switch Configuration: the OnOffSwitchConfiguration cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='OnOffSwitchConfigurationServer.Attribute'/>Ā
        <see cref='OnOffSwitchConfigurationServer.Cluster'/>ÿ
        <see cref='OnOffSwitchConfigurationServer.SwitchActions'/>Ă
        <see cref='OnOffSwitchConfigurationServer.SwitchType'/>ā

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
        <see cref='ZclOnOffSwitchConfiguration'/>čŃǳǜĎ Ưį

        hosts
        <see cref='OnOffSwitchConfigurationServer'/>ÿ
        <see cref='OnOffSwitchConfigurationClient'/>Ā

        connections
        <see cref='OnOffSwitchConfigurationLink'/>ÿ

        states
        <see cref='OnOffSwitchConfigurationLink.OnOffSwitchConfigurationCluster'/>ÿ
    */
    /**
    ZCL 3.9 On/Off Switch Configuration. The two sides of the cluster are hosts: `OnOffSwitchConfigurationServer` holds the attributes and answers,
    `OnOffSwitchConfigurationClient` uses them; they talk over `OnOffSwitchConfigurationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclOnOffSwitchConfiguration : ZigbeeCore {
        /**
        ZCL 3.9, cluster 0x0007: configures which On/Off commands a switch sends. No commands.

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
        struct OnOffSwitchConfigurationServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0007;
            }

            /** ZCL 3.9.2.2, Tables 3-51 and 3-53: the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.9.2.2.2, enum8 (`SwitchType`), read only, mandatory: the kind of switch. */
                SwitchType = 0x0000,
                /** ZCL 3.9.2.2.3.1, enum8 (`SwitchActions`), read/write, mandatory, default 0: the commands sent when the switch moves between its states. */
                SwitchActions = 0x0010,
            }

            /** ZCL 3.9.2.2.2, Table 3-52: the values of SwitchType. */
            public enum SwitchType : byte {
                /** A switch that stays in the state it was moved to (a rocker). */
                Toggle = 0x00,
                /** A switch that goes back to its first state when released (a push button). */
                Momentary = 0x01,
                /** A switch with several functions, its behavior given by other means. */
                Multifunction = 0x02,
            }

            /** ZCL 3.9.2.2.3.1, Table 3-54: the values of SwitchActions. */
            public enum SwitchActions : byte {
                /** State 1 to 2 sends On, state 2 to 1 sends Off. */
                OnOff = 0x00,
                /** State 1 to 2 sends Off, state 2 to 1 sends On. */
                OffOn = 0x01,
                /** Both moves send Toggle. */
                Toggle = 0x02,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `OnOffSwitchConfigurationServer` and sends the
        commands the server receives. The enums and constants of `OnOffSwitchConfigurationServer` are also in its code (`_<@OnOffSwitchConfigurationServer>`).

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
        struct OnOffSwitchConfigurationClient : Host, _<@OnOffSwitchConfigurationServer> {
        }

        /**
        The client and the server side of the OnOffSwitchConfiguration cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface OnOffSwitchConfigurationLink : Connects<OnOffSwitchConfigurationClient, OnOffSwitchConfigurationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct OnOffSwitchConfigurationCluster { }
        }
    }
}
