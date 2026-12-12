// Zigbee Cluster Library revision 8, IasWd: the IasWd cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='IasWdClient.Squawk'/>Ā          30
        <see cref='IasWdClient.StartWarning'/>ÿ    29
        <see cref='IasWdServer.Attribute'/>Ă
        <see cref='IasWdServer.Cluster'/>ā
        <see cref='IasWdServer.SoundLevel'/>Ą
        <see cref='IasWdServer.SquawkMode'/>Ć
        <see cref='IasWdServer.StrobeLevel'/>ą
        <see cref='IasWdServer.WarningMode'/>ă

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
        <see cref='ZclIasWd'/>ǓłǳǜĎ Ļį

        hosts
        <see cref='IasWdServer'/>ÿ
        <see cref='IasWdClient'/>Ā

        connections
        <see cref='IasWdLink'/>ÿ

        states
        <see cref='IasWdLink.IasWdCluster'/>ÿ
    */
    /**
    ZCL IasWd. The two sides of the cluster are hosts: `IasWdServer` holds the attributes and answers,
    `IasWdClient` uses them; they talk over `IasWdLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIasWd : ZigbeeCore {
        /**
        ZCL 8.4: IAS WD, a warning device (siren, strobe). The server is the warning device; the client, usually
        the CIE, starts and stops warnings and squawks.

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
        struct IasWdServer : Host {

            /** ZCL 8.4.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0502;
            }

            /** ZCL 8.4.2.1, Table 8-19: the attributes of the server. */
            public enum Attribute : ushort {
                /** uint16 0..0xFFFE, read/write, default 240: the longest time, in seconds, a warning may sound. Mandatory. */
                MaxDuration = 0x0000,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 8.4.2.2.1, Table 8-21: the warning to sound. */
            public enum WarningMode : byte {
                /** Stop the warning. */
                Stop = 0,
                /** Burglar. */
                Burglar = 1,
                /** Fire. */
                Fire = 2,
                /** Emergency. */
                Emergency = 3,
                /** Police panic. */
                PolicePanic = 4,
                /** Fire panic. */
                FirePanic = 5,
                /** Emergency panic. */
                EmergencyPanic = 6,
            }

            /** ZCL 8.4.2.2.1, Tables 8-23 and 8-27: the loudness of the siren or of a squawk. */
            public enum SoundLevel : byte {
                /** Low. */
                Low = 0,
                /** Medium. */
                Medium = 1,
                /** High. */
                High = 2,
                /** Very high. */
                VeryHigh = 3,
            }

            /** ZCL 8.4.2.2.1, Table 8-24: the intensity of the strobe. */
            public enum StrobeLevel : byte {
                /** Low. */
                Low = 0x00,
                /** Medium. */
                Medium = 0x01,
                /** High. */
                High = 0x02,
                /** Very high. */
                VeryHigh = 0x03,
            }

            /** ZCL 8.4.2.2.2, Table 8-25: the squawk sound. */
            public enum SquawkMode : byte {
                /** The sound meaning "the system is armed". */
                SystemArmed = 0,
                /** The sound meaning "the system is disarmed". */
                SystemDisarmed = 1,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `IasWdServer` and sends the
        commands the server receives. The enums and constants of `IasWdServer` are also in its code (`_<@IasWdServer>`).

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
        struct IasWdClient : Host, _<@IasWdServer> {

            #region ZCL 8.4.2.2, Table 8-20: commands the warning device (server) receives.

            /**
            ZCL 8.4.2.2.1: start (or stop) a warning. Over the air the first octet packs the warning mode
            (bits 0..3), the strobe flag (bits 4..5) and the siren level (bits 6..7); here they are separate
            fields. Mandatory.
            */
            public class StartWarning {
                public const byte COMMAND_ID = 0x00;
                /** The warning to sound; Stop ends a warning in progress. */
                IasWdServer.WarningMode warning_mode;
                /** Flash the strobe together with the warning (Table 8-22). */
                bool strobe;
                /** The loudness of the siren. */
                IasWdServer.SoundLevel siren_level;
                /** Seconds the warning lasts; it never lasts longer than `MaxDuration`. */
                ushort warning_duration;
                /** The flash cycle, over one second: the percentage of the second the strobe is on (on first, then off), 0..100 in steps of 10; default 0. */
                [MinMax(0, 100)] byte strobe_duty_cycle;
                /** The intensity of the strobe. */
                IasWdServer.StrobeLevel strobe_level;
            }

            /**
            ZCL 8.4.2.2.2: a short sound telling that the system was armed or disarmed. Over the air one octet
            packs the squawk mode (bits 0..3), the strobe bit (bit 4) and the squawk level (bits 6..7).
            Mandatory.
            */
            public class Squawk {
                public const byte COMMAND_ID = 0x01;
                /** Which squawk. */
                IasWdServer.SquawkMode squawk_mode;
                /** Blink the strobe together with the squawk (Table 8-26). */
                bool strobe;
                /** The loudness of the squawk. */
                IasWdServer.SoundLevel squawk_level;
            }
            #endregion
        }

        /**
        The client and the server side of the IasWd cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface IasWdLink : Connects<IasWdClient, IasWdServer> {
            /** ZCL 8.4: IAS WD. Left = the CIE (client), right = the warning device (server). */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<(IasWdClient.StartWarning, IasWdClient.Squawk)>/*Ā*/]
            struct IasWdCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class IasWdApsDelivery : Modify<ApsDelivery>, _<(IasWdClient.StartWarning, IasWdClient.Squawk)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class IasWdZclHeader : Modify<ZclHeader>, _<(IasWdClient.StartWarning, IasWdClient.Squawk)> { }
    }
}
