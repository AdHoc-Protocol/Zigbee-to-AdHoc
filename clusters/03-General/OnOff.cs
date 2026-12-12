// Zigbee Cluster Library revision 8, 3.8 On/Off: the OnOff cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='OnOffClient.Off'/>ÿ                        29
        <see cref='OnOffClient.OffWithEffect'/>Ă              32
        <see cref='OnOffClient.On'/>Ā                         30
        <see cref='OnOffClient.OnWithRecallGlobalScene'/>ă    33
        <see cref='OnOffClient.OnWithTimedOff'/>Ą             34
        <see cref='OnOffClient.Toggle'/>ā                     31
        <see cref='OnOffServer.Attribute'/>Ć
        <see cref='OnOffServer.Cluster'/>ą
        <see cref='OnOffServer.OffEffect'/>Ĉ
        <see cref='OnOffServer.StartUpOnOff'/>ć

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
        <see cref='ZclOnOff'/>ċŃǳǜĎ ƫį

        hosts
        <see cref='OnOffServer'/>ÿ
        <see cref='OnOffClient'/>Ā

        connections
        <see cref='OnOffLink'/>ÿ

        states
        <see cref='OnOffLink.OnOffCluster'/>ÿ
    */
    /**
    ZCL 3.8 On/Off. The two sides of the cluster are hosts: `OnOffServer` holds the attributes and answers,
    `OnOffClient` uses them; they talk over `OnOffLink`. A device takes this project and runs the side it has.
    */
    public interface ZclOnOff : ZigbeeCore {
        /**
        ZCL 3.8, cluster 0x0006: switches a device on and off, with timed and effect variants.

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
        struct OnOffServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0006;
            }

            /** ZCL 3.8.2.2, Table 3-45: the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.8.2.2.1, bool, read only, reportable, in scenes, mandatory, default 0: whether the device is on. */
                OnOff = 0x0000,
                /** ZCL 3.8.2.2.2, bool, read only, default 1: false after an Off With Effect stored a global scene, true again after On With Recall Global Scene or another On command. */
                GlobalSceneControl = 0x4000,
                /** ZCL 3.8.2.2.3, uint16, read/write, default 0: the time, in tenths of a second, the device stays on under On With Timed Off. */
                OnTime = 0x4001,
                /** ZCL 3.8.2.2.4, uint16, read/write, default 0: the time, in tenths of a second, the device ignores On commands after it was turned off by On With Timed Off. */
                OffWaitTime = 0x4002,
                /** ZCL 3.8.2.2.5, enum8 (`StartUpOnOff`), read/write: the state of OnOff after a power up. */
                StartUpOnOff = 0x4003,
            }

            /** ZCL 3.8.2.2.5, Table 3-46: the values of StartUpOnOff. */
            public enum StartUpOnOff : byte {
                /** Off. */
                Off = 0x00,
                /** On. */
                On = 0x01,
                /** The opposite of the state before the power loss. */
                Toggle = 0x02,
                /** The state before the power loss. */
                Previous = 0xFF,
            }

            /** ZCL 3.8.2.3.4.1, Table 3-48: the effects of Off With Effect. */
            public enum OffEffect : byte {
                /** Delayed all off. Variants: 0x00 fade to off in 0.8 s; 0x01 no fade; 0x02 dim down by 50 % in 0.8 s, then fade to off in 12 s. */
                DelayedAllOff = 0x00,
                /** Dying light. Variant 0x00: dim up by 20 % in 0.5 s, then fade to off in 1 s. */
                DyingLight = 0x01,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `OnOffServer` and sends the
        commands the server receives. The enums and constants of `OnOffServer` are also in its code (`_<@OnOffServer>`).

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
        struct OnOffClient : Host, _<@OnOffServer> {

            /** ZCL 3.8.2.3.1, command 0x00 (client to server): turns the device off. */
            public class Off {
                public const byte COMMAND_ID = 0x00;
            }

            /** ZCL 3.8.2.3.2, command 0x01 (client to server): turns the device on. */
            public class On {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 3.8.2.3.3, command 0x02 (client to server): turns the device on if it is off, off if it is on. */
            public class Toggle {
                public const byte COMMAND_ID = 0x02;
            }

            /** ZCL 3.8.2.3.4, command 0x40 (client to server): turns the device off with an effect, first storing its state in the global scene. */
            public class OffWithEffect {
                public const byte COMMAND_ID = 0x40;
                /** ZCL 3.8.2.3.4.1: the effect. */
                OnOffServer.OffEffect effect_identifier;
                /** ZCL 3.8.2.3.4.2, Table 3-49: the variant of the effect (see `OffEffect`). */
                byte      effect_variant;
            }

            /** ZCL 3.8.2.3.5, command 0x41 (client to server): recalls the global scene stored by Off With Effect, which turns the device on. */
            public class OnWithRecallGlobalScene {
                public const byte COMMAND_ID = 0x41;
            }

            /** ZCL 3.8.2.3.6, command 0x42 (client to server): turns the device on for a time, then off, then refuses On commands for a time. */
            public class OnWithTimedOff {
                public const byte COMMAND_ID = 0x42;
                /** ZCL 3.8.2.3.6.1, Figure 3-38: bit 0 of the on/off control field: carry out the command only when the device is already on. */
                bool         accept_only_when_on;
                /** ZCL 3.8.2.3.6.2: how long to stay on, in tenths of a second, 0x0000..0xFFFE. */
                ushort       on_time;
                /** ZCL 3.8.2.3.6.3: how long to ignore On commands after turning off, in tenths of a second, 0x0000..0xFFFE. */
                ushort       off_wait_time;
            }
        }

        /**
        The client and the server side of the OnOff cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface OnOffLink : Connects<OnOffClient, OnOffServer> {
            /** ZCL 3.8: the On/Off cluster; the server generates no cluster-specific commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<(OnOffClient.Off, OnOffClient.On, OnOffClient.Toggle, OnOffClient.OffWithEffect, OnOffClient.OnWithRecallGlobalScene, OnOffClient.OnWithTimedOff)>/*Ā*/]
            struct OnOffCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class OnOffApsDelivery : Modify<ApsDelivery>, _<(OnOffClient.Off, OnOffClient.On, OnOffClient.Toggle, OnOffClient.OffWithEffect, OnOffClient.OnWithRecallGlobalScene, OnOffClient.OnWithTimedOff)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class OnOffZclHeader : Modify<ZclHeader>, _<(OnOffClient.Off, OnOffClient.On, OnOffClient.Toggle, OnOffClient.OffWithEffect, OnOffClient.OnWithRecallGlobalScene, OnOffClient.OnWithTimedOff)> { }
    }
}
