// Zigbee Cluster Library revision 8, 3.20 Pulse Width Modulation: the PulseWidthModulation cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PulseWidthModulationClient.Move'/>Ā                      30
        <see cref='PulseWidthModulationClient.MoveToClosestFrequency'/>ć    37
        <see cref='PulseWidthModulationClient.MoveToLevel'/>ÿ               29
        <see cref='PulseWidthModulationClient.MoveToLevelWithOnOff'/>ă      33
        <see cref='PulseWidthModulationClient.MoveWithOnOff'/>Ą             34
        <see cref='PulseWidthModulationClient.Step'/>ā                      31
        <see cref='PulseWidthModulationClient.StepWithOnOff'/>ą             35
        <see cref='PulseWidthModulationClient.Stop'/>Ă                      32
        <see cref='PulseWidthModulationClient.StopWithOnOff'/>Ć             36
        <see cref='PulseWidthModulationServer.Cluster'/>Ĉ
    */
    /** project
        <see cref='ZclPulseWidthModulation'/>ĭŃǳǜĎ ǯį Ž

        hosts
        <see cref='PulseWidthModulationServer'/>ÿ
        <see cref='PulseWidthModulationClient'/>Ā

        connections
        <see cref='PulseWidthModulationLink'/>ÿ

        states
        <see cref='PulseWidthModulationLink.PulseWidthModulationCluster'/>ÿ
    */
    /**
    ZCL 3.20 Pulse Width Modulation. The two sides of the cluster are hosts: `PulseWidthModulationServer` holds the attributes and answers,
    `PulseWidthModulationClient` uses them; they talk over `PulseWidthModulationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPulseWidthModulation : ZclLevel {
        /**
        ZCL 3.20, cluster 0x001C: the Level cluster applied to a pulse width modulated output: CurrentLevel is a
        duty cycle in percent (MinLevel..MaxLevel, at most 100) and CurrentFrequency the PWM frequency in units of
        10 Hz. The attributes are those of `Level.Attribute`; the commands have the fields of the Level commands
        of the same name.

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
        struct PulseWidthModulationServer : Host {

            public struct Cluster {
                public const ushort ID = 0x001C;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PulseWidthModulationServer` and sends the
        commands the server receives. The enums and constants of `PulseWidthModulationServer` are also in its code (`_<@PulseWidthModulationServer>`).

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
        struct PulseWidthModulationClient : Host, _<@PulseWidthModulationServer> {

            /** ZCL 3.20.2.2, command 0x00: as `LevelClient.MoveToLevel`. */
            public class MoveToLevel : LevelClient.MoveToLevel { }

            /** ZCL 3.20.2.2, command 0x01: as `LevelClient.Move`. */
            public class Move : LevelClient.Move { }

            /** ZCL 3.20.2.2, command 0x02: as `LevelClient.Step`. */
            public class Step : LevelClient.Step { }

            /** ZCL 3.20.2.2, command 0x03: as `LevelClient.Stop`. */
            public class Stop : LevelClient.Stop { }

            /** ZCL 3.20.2.2, command 0x04: as `LevelClient.MoveToLevelWithOnOff`. */
            public class MoveToLevelWithOnOff : LevelClient.MoveToLevelWithOnOff { }

            /** ZCL 3.20.2.2, command 0x05: as `LevelClient.MoveWithOnOff`. */
            public class MoveWithOnOff : LevelClient.MoveWithOnOff { }

            /** ZCL 3.20.2.2, command 0x06: as `LevelClient.StepWithOnOff`. */
            public class StepWithOnOff : LevelClient.StepWithOnOff { }

            /** ZCL 3.20.2.2, command 0x07: as `LevelClient.StopWithOnOff`. */
            public class StopWithOnOff : LevelClient.StopWithOnOff { }

            /** ZCL 3.20.2.2, command 0x08 (mandatory here): as `LevelClient.MoveToClosestFrequency`. */
            public class MoveToClosestFrequency : LevelClient.MoveToClosestFrequency { }
        }

        /**
        The client and the server side of the PulseWidthModulation cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PulseWidthModulationLink : Connects<PulseWidthModulationClient, PulseWidthModulationServer> {
            /** ZCL 3.20: the Pulse Width Modulation cluster; the server generates no cluster-specific commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<(PulseWidthModulationClient.MoveToLevel, PulseWidthModulationClient.Move, PulseWidthModulationClient.Step, PulseWidthModulationClient.Stop, PulseWidthModulationClient.MoveToLevelWithOnOff, PulseWidthModulationClient.MoveWithOnOff, PulseWidthModulationClient.StepWithOnOff, PulseWidthModulationClient.StopWithOnOff, PulseWidthModulationClient.MoveToClosestFrequency)>/*Ā*/]
            struct PulseWidthModulationCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class PulseWidthModulationApsDelivery : Modify<ApsDelivery>, _<(PulseWidthModulationClient.MoveToLevel, PulseWidthModulationClient.Move, PulseWidthModulationClient.Step, PulseWidthModulationClient.Stop, PulseWidthModulationClient.MoveToLevelWithOnOff, PulseWidthModulationClient.MoveWithOnOff, PulseWidthModulationClient.StepWithOnOff, PulseWidthModulationClient.StopWithOnOff, PulseWidthModulationClient.MoveToClosestFrequency)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class PulseWidthModulationZclHeader : Modify<ZclHeader>, _<(PulseWidthModulationClient.MoveToLevel, PulseWidthModulationClient.Move, PulseWidthModulationClient.Step, PulseWidthModulationClient.Stop, PulseWidthModulationClient.MoveToLevelWithOnOff, PulseWidthModulationClient.MoveWithOnOff, PulseWidthModulationClient.StepWithOnOff, PulseWidthModulationClient.StopWithOnOff, PulseWidthModulationClient.MoveToClosestFrequency)> { }
    }
}
