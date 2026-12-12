// Zigbee Cluster Library revision 8, 3.5 Identify: the Identify cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='IdentifyClient.IdentifyCommand'/>Ā          30
        <see cref='IdentifyClient.IdentifyQuery'/>ā            31
        <see cref='IdentifyClient.TriggerEffect'/>Ă            32
        <see cref='IdentifyServer.Attribute'/>Ą
        <see cref='IdentifyServer.Cluster'/>ă
        <see cref='IdentifyServer.EffectIdentifier'/>ą
        <see cref='IdentifyServer.IdentifyQueryResponse'/>ÿ    29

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
        <see cref='ZclIdentify'/>ǔłǳǜĎ Ľį

        hosts
        <see cref='IdentifyServer'/>ÿ
        <see cref='IdentifyClient'/>Ā

        connections
        <see cref='IdentifyLink'/>ÿ

        states
        <see cref='IdentifyLink.IdentifyCluster'/>ÿ
    */
    /**
    ZCL 3.5 Identify. The two sides of the cluster are hosts: `IdentifyServer` holds the attributes and answers,
    `IdentifyClient` uses them; they talk over `IdentifyLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIdentify : ZigbeeCore {
        /**
        ZCL 3.5, cluster 0x0003: puts a device into identification mode (a blinking light, a beep) so a user can
        find it, used during commissioning.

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
        struct IdentifyServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0003;
            }

            /** ZCL 3.5.2.2, Table 3-31: the server attribute, as a set of constants (AdHoc takes no enum of one member). */
            public struct Attribute {
                /** ZCL 3.5.2.2.1, uint16, read/write, mandatory, default 0: the seconds left in identification mode; writing it starts or stops the mode, the device counts it down. */
                public const ushort IdentifyTime = 0x0000;
            }

            /** ZCL 3.5.2.3.3.1, Table 3-33: the effects of Trigger Effect. */
            public enum EffectIdentifier : byte {
                /** A light turns on and off once. */
                Blink = 0x00,
                /** A light fades on and off over a second, 15 times. */
                Breathe = 0x01,
                /** Confirmation: a colored light turns green for a second, a plain light flashes twice. */
                Okay = 0x02,
                /** Channel change: a colored light turns orange for 8 seconds, a plain light goes to full brightness then dims. */
                ChannelChange = 0x0B,
                /** Ends the current effect after its present step. */
                FinishEffect = 0xFE,
                /** Ends the current effect at once. */
                StopEffect = 0xFF,
            }

            /** ZCL 3.5.2.4.1, command 0x00 (server to client): the answer of a device in identification mode to Identify Query. */
            public class IdentifyQueryResponse {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.5.2.4.1.2: the seconds left in identification mode (IdentifyTime). */
                ushort timeout;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `IdentifyServer` and sends the
        commands the server receives. The enums and constants of `IdentifyServer` are also in its code (`_<@IdentifyServer>`).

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
        struct IdentifyClient : Host, _<@IdentifyServer> {

            /** ZCL 3.5.2.3.1, command 0x00 (client to server): starts identification mode for the given time, or stops it with 0. */
            public class IdentifyCommand {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.5.2.3.1: the time in seconds to stay in identification mode; written to IdentifyTime. */
                ushort identify_time;
            }

            /** ZCL 3.5.2.3.2, command 0x01 (client to server): asks every device in identification mode to answer with Identify Query Response. */
            public class IdentifyQuery {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 3.5.2.3.3, command 0x40 (client to server): plays an identification effect, for example to show that a command arrived. */
            public class TriggerEffect {
                public const byte COMMAND_ID = 0x40;
                /** ZCL 3.5.2.3.3.1: the effect to play. */
                IdentifyServer.EffectIdentifier effect_identifier;
                /** ZCL 3.5.2.3.3.2, Table 3-34: the variant of the effect; 0x00, the default, is the only one defined. */
                byte             effect_variant;
            }
        }

        /**
        The client and the server side of the Identify cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface IdentifyLink : Connects<IdentifyClient, IdentifyServer> {
            /** ZCL 3.5: the Identify cluster. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(IdentifyClient.IdentifyCommand, IdentifyClient.IdentifyQuery, IdentifyClient.TriggerEffect)>/*ā*/]
            [____________r<IdentifyServer.IdentifyQueryResponse>/*ÿ*/]
            struct IdentifyCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class IdentifyApsDelivery : Modify<ApsDelivery>, _<(IdentifyClient.IdentifyCommand, IdentifyClient.IdentifyQuery, IdentifyClient.TriggerEffect, IdentifyServer.IdentifyQueryResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class IdentifyZclHeader : Modify<ZclHeader>, _<(IdentifyClient.IdentifyCommand, IdentifyClient.IdentifyQuery, IdentifyClient.TriggerEffect, IdentifyServer.IdentifyQueryResponse)> { }
    }
}
