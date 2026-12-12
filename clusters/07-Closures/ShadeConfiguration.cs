// Zigbee Cluster Library revision 8, ShadeConfiguration: the ShadeConfiguration cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ShadeConfigurationServer.Attribute'/>Ā
        <see cref='ShadeConfigurationServer.Cluster'/>ÿ
        <see cref='ShadeConfigurationServer.ShadeMode'/>Ă
        <see cref='ShadeConfigurationServer.ShadeStatus'/>ā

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
        <see cref='ZclShadeConfiguration'/>łŃǳǜĎ ęİ

        hosts
        <see cref='ShadeConfigurationServer'/>ÿ
        <see cref='ShadeConfigurationClient'/>Ā

        connections
        <see cref='ShadeConfigurationLink'/>ÿ

        states
        <see cref='ShadeConfigurationLink.ShadeConfigurationCluster'/>ÿ
    */
    /**
    ZCL ShadeConfiguration. The two sides of the cluster are hosts: `ShadeConfigurationServer` holds the attributes and answers,
    `ShadeConfigurationClient` uses them; they talk over `ShadeConfigurationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclShadeConfiguration : ZigbeeCore {
        /**
        ZCL 7.2: information about a shade and its open and closed limits. No commands.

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
        struct ShadeConfigurationServer : Host {

            /** ZCL 7.2.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0100;
            }

            /** ZCL 7.2.2.1, Tables 7-3 and 7-5. Positions are motor steps from the physically most open position (0). */
            public enum Attribute : ushort {
                /** uint16, read-only, optional, 1..0xFFFE. The most closed position the shade can physically reach (for installers); 0xFFFF: unknown. */
                PhysicalClosedLimit = 0x0000,
                /** uint8, read-only, optional, 0..0xFE. Angle of one motor step, tenths of a degree (for installers); 0xFF: unknown. */
                MotorStepSize = 0x0001,
                /** map8 (ShadeStatus), read/write (bit 3 only), default 0, mandatory. State of the shade. */
                Status = 0x0002,
                /**
                uint16, read/write, default 1, mandatory, 1..0xFFFE. The most closed position the shade may go to.
                Written directly, or learnt in Configure mode: stopping (or reaching the top) while opening sets
                the zero point, stopping (or reaching the bottom) while closing sets this limit.
                */
                ClosedLimit = 0x0010,
                /** enum8 (ShadeMode), read/write, default 0, mandatory. Operating mode; 0xFF: unknown. */
                Mode = 0x0011,
            }

            /** ZCL 7.2.2.1.1.3, Table 7-4: the Status bitmap. */
            [Flags]
            public enum ShadeStatus : byte {
                /** Read-only: the shade works. */
                Operational = 0x01,
                /** Read-only: the shade is adjusting. */
                Adjusting = 0x02,
                /** Read-only: set while opening, clear while closing. */
                Opening = 0x04,
                /** Read/write: set when the motor's forward direction opens the shade, clear when it closes it. */
                ForwardOpens = 0x08,
            }

            /** ZCL 7.2.2.1.2.2, Table 7-6. */
            public enum ShadeMode : byte {
                /** Normal operation. */
                Normal = 0x00,
                /** ClosedLimit may be learnt by moving the shade. */
                Configure = 0x01,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ShadeConfigurationServer` and sends the
        commands the server receives. The enums and constants of `ShadeConfigurationServer` are also in its code (`_<@ShadeConfigurationServer>`).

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
        struct ShadeConfigurationClient : Host, _<@ShadeConfigurationServer> {
        }

        /**
        The client and the server side of the ShadeConfiguration cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ShadeConfigurationLink : Connects<ShadeConfigurationClient, ShadeConfigurationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct ShadeConfigurationCluster { }
        }
    }
}
