// Zigbee Cluster Library revision 8, FanControl: the FanControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='FanControlServer.Attribute'/>Ā
        <see cref='FanControlServer.Cluster'/>ÿ
        <see cref='FanControlServer.FanMode'/>ā
        <see cref='FanControlServer.FanModeSequence'/>Ă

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
        <see cref='ZclFanControl'/>ǄłǳǜĎ ĝį

        hosts
        <see cref='FanControlServer'/>ÿ
        <see cref='FanControlClient'/>Ā

        connections
        <see cref='FanControlLink'/>ÿ

        states
        <see cref='FanControlLink.FanControlCluster'/>ÿ
    */
    /**
    ZCL FanControl. The two sides of the cluster are hosts: `FanControlServer` holds the attributes and answers,
    `FanControlClient` uses them; they talk over `FanControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclFanControl : ZigbeeCore {
        /**
        ZCL 6.4: the speed of a fan in a heating or cooling system. No commands.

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
        struct FanControlServer : Host {

            /** ZCL 6.4.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0202;
            }

            /** ZCL 6.4.2.1, Table 6-40. */
            public enum Attribute : ushort {
                /** enum8 (FanMode), read/write, default 5 (auto), mandatory. The current fan speed. */
                FanMode = 0x0000,
                /** enum8 (FanModeSequence), read/write, default 2, mandatory. The speeds the thermostat can choose. */
                FanModeSequence = 0x0001,
            }

            /** ZCL 6.4.2.1.1, Table 6-41. */
            public enum FanMode : byte {
                /** Off. */
                Off = 0x00,
                /** Low. */
                Low = 0x01,
                /** Medium. */
                Medium = 0x02,
                /** High. */
                High = 0x03,
                /** On. */
                On = 0x04,
                /** The fan regulates its own speed. */
                Auto = 0x05,
                /** Always on while the space is occupied (occupancy may come from Occupancy Sensing). */
                Smart = 0x06,
            }

            /** ZCL 6.4.2.1.2, Table 6-42 (Smart is not listed: it resolves to another mode). */
            public enum FanModeSequence : byte {
                /** Low, medium, high. */
                LowMedHigh = 0x00,
                /** Low, high. */
                LowHigh = 0x01,
                /** Low, medium, high, auto. */
                LowMedHighAuto = 0x02,
                /** Low, high, auto. */
                LowHighAuto = 0x03,
                /** On, auto. */
                OnAuto = 0x04,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `FanControlServer` and sends the
        commands the server receives. The enums and constants of `FanControlServer` are also in its code (`_<@FanControlServer>`).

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
        struct FanControlClient : Host, _<@FanControlServer> {
        }

        /**
        The client and the server side of the FanControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface FanControlLink : Connects<FanControlClient, FanControlServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct FanControlCluster { }
        }
    }
}
