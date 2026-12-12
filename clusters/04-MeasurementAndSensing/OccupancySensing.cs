// Zigbee Cluster Library revision 8, OccupancySensing: the OccupancySensing cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='OccupancySensingServer.Attribute'/>Ā
        <see cref='OccupancySensingServer.Cluster'/>ÿ
        <see cref='OccupancySensingServer.OccupancySensorType'/>ā
        <see cref='OccupancySensingServer.OccupancySensorTypes'/>Ă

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
        <see cref='ZclOccupancySensing'/>ĊŃǳǜĎ Ʃį

        hosts
        <see cref='OccupancySensingServer'/>ÿ
        <see cref='OccupancySensingClient'/>Ā

        connections
        <see cref='OccupancySensingLink'/>ÿ

        states
        <see cref='OccupancySensingLink.OccupancySensingCluster'/>ÿ
    */
    /**
    ZCL OccupancySensing. The two sides of the cluster are hosts: `OccupancySensingServer` holds the attributes and answers,
    `OccupancySensingClient` uses them; they talk over `OccupancySensingLink`. A device takes this project and runs the side it has.
    */
    public interface ZclOccupancySensing : ZigbeeCore {
        /**
        ZCL 4.8: occupancy sensing by PIR, ultrasonic or physical contact sensors.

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
        struct OccupancySensingServer : Host {

            /** ZCL 4.8.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0406;
            }

            /** ZCL 4.8.2.2, Tables 4-21, 4-25, 4-26 and 4-27. Delays are in seconds. */
            public enum Attribute : ushort {
                /** map8 (bit OCCUPIED), read/reportable, mandatory. Bit 0 set: the area is occupied. */
                Occupancy = 0x0000,
                /** enum8 (OccupancySensorType), read-only, mandatory. The kind of sensor; kept in step with OccupancySensorTypeBitmap (Table 4-24). */
                OccupancySensorType = 0x0001,
                /** map8 (OccupancySensorTypes), read-only, mandatory. Every kind of sensor the device has, one bit each. */
                OccupancySensorTypeBitmap = 0x0002,
                /** uint16, read/write, default 0, optional. Seconds the PIR sensor waits after the last movement before it reports unoccupied. */
                PirOccupiedToUnoccupiedDelay = 0x0010,
                /** uint16, read/write, default 0, optional. Window, in seconds, in which PirUnoccupiedToOccupiedThreshold movements must be seen to report occupied; mandatory with the threshold. */
                PirUnoccupiedToOccupiedDelay = 0x0011,
                /** uint8, read/write, default 1, optional, 1..254. Movements the PIR sensor must see within the delay to report occupied; mandatory with the delay. */
                PirUnoccupiedToOccupiedThreshold = 0x0012,
                /** uint16, read/write, default 0, optional. The ultrasonic counterpart of PirOccupiedToUnoccupiedDelay. */
                UltrasonicOccupiedToUnoccupiedDelay = 0x0020,
                /** uint16, read/write, default 0, optional. The ultrasonic counterpart of PirUnoccupiedToOccupiedDelay. */
                UltrasonicUnoccupiedToOccupiedDelay = 0x0021,
                /** uint8, read/write, default 1, optional, 1..254. The ultrasonic counterpart of PirUnoccupiedToOccupiedThreshold. */
                UltrasonicUnoccupiedToOccupiedThreshold = 0x0022,
                /** uint16, read/write, default 0, optional. Seconds before a contact sensor reports unoccupied after its unoccupied event; 0xFFFF: it never reports that transition. */
                PhysicalContactOccupiedToUnoccupiedDelay = 0x0030,
                /** uint16, read/write, default 0, optional. Seconds before a contact sensor reports occupied after its occupied event; 0xFFFF: it never reports that transition. */
                PhysicalContactUnoccupiedToOccupiedDelay = 0x0031,
                /** uint8, read/write, default 1, optional, 1..254. Events the contact sensor must see within its delay to report occupied. */
                PhysicalContactUnoccupiedToOccupiedThreshold = 0x0032,
            }

            /** ZCL 4.8.2.2.1.1: the only defined bit of the Occupancy bitmap; set: occupied, clear: unoccupied. The other bits are reserved. */
            public const byte OCCUPIED = 0x01;

            /** ZCL 4.8.2.2.1.2, Table 4-22. A contact sensor combined with others reports the value of the others (Table 4-24). */
            public enum OccupancySensorType : byte {
                /** Passive infrared. */
                Pir = 0x00,
                /** Ultrasonic. */
                Ultrasonic = 0x01,
                /** Both passive infrared and ultrasonic. */
                PirAndUltrasonic = 0x02,
                /** Physical contact only. */
                PhysicalContact = 0x03,
            }

            /** ZCL 4.8.2.2.1.3, Table 4-23. */
            [Flags]
            public enum OccupancySensorTypes : byte {
                /** A passive infrared sensor is present. */
                Pir = 0x01,
                /** An ultrasonic sensor is present. */
                Ultrasonic = 0x02,
                /** A physical contact sensor is present. */
                PhysicalContact = 0x04,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `OccupancySensingServer` and sends the
        commands the server receives. The enums and constants of `OccupancySensingServer` are also in its code (`_<@OccupancySensingServer>`).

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
        struct OccupancySensingClient : Host, _<@OccupancySensingServer> {
        }

        /**
        The client and the server side of the OccupancySensing cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface OccupancySensingLink : Connects<OccupancySensingClient, OccupancySensingServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct OccupancySensingCluster { }
        }
    }
}
