// Zigbee Cluster Library revision 8, 3.10 Level, 3.19 Level Control for Lighting: the Level cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='LevelClient.Move'/>Ā                      30
        <see cref='LevelClient.MoveToClosestFrequency'/>ć    37
        <see cref='LevelClient.MoveToLevel'/>ÿ               29
        <see cref='LevelClient.MoveToLevelWithOnOff'/>ă      33
        <see cref='LevelClient.MoveWithOnOff'/>Ą             34
        <see cref='LevelClient.Step'/>ā                      31
        <see cref='LevelClient.StepWithOnOff'/>ą             35
        <see cref='LevelClient.Stop'/>Ă                      32
        <see cref='LevelClient.StopWithOnOff'/>Ć             36
        <see cref='LevelServer.Attribute'/>ĉ
        <see cref='LevelServer.Cluster'/>Ĉ
        <see cref='LevelServer.MoveMode'/>Č
        <see cref='LevelServer.Options'/>Ċ
        <see cref='LevelServer.StartUpCurrentLevel'/>ċ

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
        <see cref='ZclLevel'/>ǮłǳǜĎ űį

        hosts
        <see cref='LevelServer'/>ÿ
        <see cref='LevelClient'/>Ā

        connections
        <see cref='LevelLink'/>ÿ

        states
        <see cref='LevelLink.LevelCluster'/>ÿ
    */
    /**
    ZCL 3.10 Level, 3.19 Level Control for Lighting. The two sides of the cluster are hosts: `LevelServer` holds the attributes and answers,
    `LevelClient` uses them; they talk over `LevelLink`. A device takes this project and runs the side it has.
    */
    public interface ZclLevel : ZigbeeCore {
        /**
        ZCL 3.10, cluster 0x0008: moves a level (brightness, a valve position) up, down or to a value, at a
        rate or over a transition time; optionally a frequency. ZCL 3.19 refines the same cluster for lighting:
        CurrentLevel 0x01..0xFE (1 the minimum, 0xFE the maximum the device can reach, 0xFF undefined) and the
        CoupleColorTempToLevel option.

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
        struct LevelServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0008;
            }

            /** ZCL 3.10.2.2, Table 3-56 (and 3.19.2.2, Table 3-143 for lighting): the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.10.2.2.1, uint8, MinLevel..MaxLevel, read only, reportable, in scenes, mandatory, default 0xFF: the current level. */
                CurrentLevel = 0x0000,
                /** ZCL 3.10.2.2.2, uint16, read only, default 0: the time left, in tenths of a second, until the running transition ends. */
                RemainingTime = 0x0001,
                /** ZCL 3.10.2.2.3, uint8, read only, default 0: the lowest level the device supports. */
                MinLevel = 0x0002,
                /** ZCL 3.10.2.2.4, uint8, read only, default 0xFF: the highest level the device supports. */
                MaxLevel = 0x0003,
                /** ZCL 3.10.2.2.5, uint16, read only, reportable, in scenes, default 0: the current frequency, in units of 10 Hz (3.19.2.2.2); 0 unknown. */
                CurrentFrequency = 0x0004,
                /** ZCL 3.10.2.2.6, uint16, read only, default 0: the lowest frequency the device supports. */
                MinFrequency = 0x0005,
                /** ZCL 3.10.2.2.7, uint16, read only, default 0: the highest frequency the device supports. */
                MaxFrequency = 0x0006,
                /** ZCL 3.10.2.2.8, map8 (`Options`), read/write, default 0: options for the commands, normally set during commissioning. */
                Options = 0x000F,
                /** ZCL 3.10.2.2.9, uint16, read/write, default 0: the transition time, in tenths of a second, used when an On or Off command of the On/Off cluster changes the level. */
                OnOffTransitionTime = 0x0010,
                /** ZCL 3.10.2.2.10, uint8, read/write, default 0xFF: the level the device moves to when turned on; 0xFF the level it had when turned off. */
                OnLevel = 0x0011,
                /** ZCL 3.10.2.2.11, uint16, read/write, default 0xFFFF: the transition time, in tenths of a second, of an On command; 0xFFFF uses OnOffTransitionTime. */
                OnTransitionTime = 0x0012,
                /** ZCL 3.10.2.2.12, uint16, read/write, default 0xFFFF: the transition time, in tenths of a second, of an Off command; 0xFFFF uses OnOffTransitionTime. */
                OffTransitionTime = 0x0013,
                /** ZCL 3.10.2.2.13, uint8, read/write: the rate, in units per second, of a Move command whose rate is 0xFF. */
                DefaultMoveRate = 0x0014,
                /** ZCL 3.10.2.2.14, uint8 (see `StartUpCurrentLevel`), read/write: the level after a power up. */
                StartUpCurrentLevel = 0x4000,
            }

            /** ZCL 3.10.2.2.8, Table 3-57, and 3.19.2.2.3, Table 3-144: the bits of the Options attribute and of the options fields of the commands. */
            [Flags]
            public enum Options : byte {
                /** Bit 0, ExecuteIfOff: commands without On/Off are carried out even while the On/Off cluster says off. */
                ExecuteIfOff = 0x01,
                /** Bit 1, CoupleColorTempToLevel (lighting): a level change also changes the color temperature of the Color Control cluster. */
                CoupleColorTempToLevel = 0x02,
            }

            /** ZCL 3.10.2.2.14, Table 3-58: the special values of StartUpCurrentLevel; any other value is the level to set. */
            public struct StartUpCurrentLevel {
                /** Set CurrentLevel to the lowest level the device allows. */
                public const byte MINIMUM = 0x00;
                /** Keep the level from before the power loss. */
                public const byte PREVIOUS = 0xFF;
            }

            /** ZCL 3.10.2.3.2.2, Table 3-60, and 3.10.2.3.3, Table 3-62: the direction of Move and Step. */
            public enum MoveMode : byte {
                /** Increase the level. */
                Up = 0x00,
                /** Decrease the level. */
                Down = 0x01,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `LevelServer` and sends the
        commands the server receives. The enums and constants of `LevelServer` are also in its code (`_<@LevelServer>`).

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
        struct LevelClient : Host, _<@LevelServer> {

            /**
            ZCL 3.10.2.3.1, command 0x00 (client to server): moves to a level over a transition time. The options
            mask and override fields (in every Level command) make a temporary copy of the Options attribute for
            this command: each bit set in the mask takes its value from the override.
            */
            public class MoveToLevel {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.10.2.3.1: the level to reach. */
                byte    level;
                /** ZCL 3.10.2.3.1: the time to reach it, in tenths of a second; 0xFFFF uses OnOffTransitionTime, or as fast as possible. */
                ushort  transition_time;
                /** ZCL 3.10.2.3.1: which bits of Options this command overrides. */
                LevelServer.Options options_mask;
                /** ZCL 3.10.2.3.1: the values of the overridden bits. */
                LevelServer.Options options_override;
            }

            /** ZCL 3.10.2.3.2, command 0x01 (client to server): moves the level up or down continuously, until a limit or a Stop. */
            public class Move {
                public const byte COMMAND_ID = 0x01;
                /** ZCL 3.10.2.3.2.2: the direction. */
                LevelServer.MoveMode move_mode;
                /** ZCL 3.10.2.3.2.3: the rate, in units per second; 0xFF uses DefaultMoveRate. */
                byte     rate;
                /** Which bits of Options this command overrides. */
                LevelServer.Options  options_mask;
                /** The values of the overridden bits. */
                LevelServer.Options  options_override;
            }

            /** ZCL 3.10.2.3.3, command 0x02 (client to server): moves the level up or down by a step over a transition time. */
            public class Step {
                public const byte COMMAND_ID = 0x02;
                /** ZCL 3.10.2.3.3: the direction. */
                LevelServer.MoveMode step_mode;
                /** ZCL 3.10.2.3.3: the change of level. */
                byte     step_size;
                /** ZCL 3.10.2.3.3: the time of the step, in tenths of a second; 0xFFFF as fast as possible. */
                ushort   transition_time;
                /** Which bits of Options this command overrides. */
                LevelServer.Options  options_mask;
                /** The values of the overridden bits. */
                LevelServer.Options  options_override;
            }

            /** ZCL 3.10.2.3.4, command 0x03 (client to server): stops a running Move, Move to Level or Step. */
            public class Stop {
                public const byte COMMAND_ID = 0x03;
                /** Which bits of Options this command overrides. */
                LevelServer.Options options_mask;
                /** The values of the overridden bits. */
                LevelServer.Options options_override;
            }

            /** ZCL 3.10.2.3.6, command 0x04 (client to server): Move to Level that also turns the device on (level above the minimum) or off (minimum level). */
            public class MoveToLevelWithOnOff {
                public const byte COMMAND_ID = 0x04;
                /** The level to reach. */
                byte    level;
                /** The time to reach it, in tenths of a second. */
                ushort  transition_time;
                /** Which bits of Options this command overrides. */
                LevelServer.Options options_mask;
                /** The values of the overridden bits. */
                LevelServer.Options options_override;
            }

            /** ZCL 3.10.2.3.6, command 0x05 (client to server): Move that also turns the device on or off. */
            public class MoveWithOnOff {
                public const byte COMMAND_ID = 0x05;
                /** The direction. */
                LevelServer.MoveMode move_mode;
                /** The rate, in units per second; 0xFF uses DefaultMoveRate. */
                byte     rate;
                /** Which bits of Options this command overrides. */
                LevelServer.Options  options_mask;
                /** The values of the overridden bits. */
                LevelServer.Options  options_override;
            }

            /** ZCL 3.10.2.3.6, command 0x06 (client to server): Step that also turns the device on or off. */
            public class StepWithOnOff {
                public const byte COMMAND_ID = 0x06;
                /** The direction. */
                LevelServer.MoveMode step_mode;
                /** The change of level. */
                byte     step_size;
                /** The time of the step, in tenths of a second. */
                ushort   transition_time;
                /** Which bits of Options this command overrides. */
                LevelServer.Options  options_mask;
                /** The values of the overridden bits. */
                LevelServer.Options  options_override;
            }

            /** ZCL 3.10.2.3.6, command 0x07 (client to server): the Stop of the "with On/Off" commands. */
            public class StopWithOnOff {
                public const byte COMMAND_ID = 0x07;
                /** Which bits of Options this command overrides. */
                LevelServer.Options options_mask;
                /** The values of the overridden bits. */
                LevelServer.Options options_override;
            }

            /** ZCL 3.10.2.3.5, command 0x08 (client to server): moves to the supported frequency nearest to the one given. */
            public class MoveToClosestFrequency {
                public const byte COMMAND_ID = 0x08;
                /** ZCL 3.10.2.3.5: the frequency wanted, in units of 10 Hz. */
                ushort frequency;
            }
        }

        /**
        The client and the server side of the Level cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface LevelLink : Connects<LevelClient, LevelServer> {
            /** ZCL 3.10 and 3.19: the Level cluster; the server generates no cluster-specific commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<(LevelClient.MoveToLevel, LevelClient.Move, LevelClient.Step, LevelClient.Stop, LevelClient.MoveToLevelWithOnOff, LevelClient.MoveWithOnOff, LevelClient.StepWithOnOff, LevelClient.StopWithOnOff, LevelClient.MoveToClosestFrequency)>/*Ā*/]
            struct LevelCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class LevelApsDelivery : Modify<ApsDelivery>, _<(LevelClient.MoveToLevel, LevelClient.Move, LevelClient.Step, LevelClient.Stop, LevelClient.MoveToLevelWithOnOff, LevelClient.MoveWithOnOff, LevelClient.StepWithOnOff, LevelClient.StopWithOnOff, LevelClient.MoveToClosestFrequency)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class LevelZclHeader : Modify<ZclHeader>, _<(LevelClient.MoveToLevel, LevelClient.Move, LevelClient.Step, LevelClient.Stop, LevelClient.MoveToLevelWithOnOff, LevelClient.MoveWithOnOff, LevelClient.StepWithOnOff, LevelClient.StopWithOnOff, LevelClient.MoveToClosestFrequency)> { }
    }
}
