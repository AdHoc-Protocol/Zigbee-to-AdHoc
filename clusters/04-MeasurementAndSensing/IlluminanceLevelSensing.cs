// Zigbee Cluster Library revision 8, IlluminanceLevelSensing: the IlluminanceLevelSensing cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='IlluminanceLevelSensingServer.Attribute'/>Ā
        <see cref='IlluminanceLevelSensingServer.Cluster'/>ÿ
        <see cref='IlluminanceLevelSensingServer.LevelStatus'/>ā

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
        <see cref='ZclIlluminanceLevelSensing'/>ǡłǳǜĎ ŗį ā

        hosts
        <see cref='IlluminanceLevelSensingServer'/>ÿ
        <see cref='IlluminanceLevelSensingClient'/>Ā

        connections
        <see cref='IlluminanceLevelSensingLink'/>ÿ

        states
        <see cref='IlluminanceLevelSensingLink.IlluminanceLevelSensingCluster'/>ÿ
    */
    /**
    ZCL IlluminanceLevelSensing. The two sides of the cluster are hosts: `IlluminanceLevelSensingServer` holds the attributes and answers,
    `IlluminanceLevelSensingClient` uses them; they talk over `IlluminanceLevelSensingLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIlluminanceLevelSensing : ZclLightSensor {
        /**
        ZCL 4.3: tells whether the illuminance is below, inside or above a target band.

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
        struct IlluminanceLevelSensingServer : Host {

            /** ZCL 4.3.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0401;
            }

            /** ZCL 4.3.2.3 and 4.3.2.4, Tables 4-8 and 4-11. */
            public enum Attribute : ushort {
                /** enum8 (LevelStatus), read/reportable, mandatory. Where the measured illuminance is against the target band. */
                LevelStatus = 0x0000,
                /** enum8 (LightSensorType), read-only, optional. The electronic kind of the sensor. */
                LightSensorType = 0x0001,
                /**
                uint16, read/write, mandatory, 0x0000..0xFFFE. Centre of the target band, coded as 10 000 x
                log10(lux); 0xFFFF: not valid. The device keeps a dead band with hysteresis around it so the
                status does not flicker.
                */
                IlluminanceTargetLevel = 0x0010,
            }

            /** ZCL 4.3.2.3.1, Table 4-9. */
            public enum LevelStatus : byte {
                /** Within the band around the target. */
                OnTarget = 0x00,
                /** Below the band. */
                BelowTarget = 0x01,
                /** Above the band. */
                AboveTarget = 0x02,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `IlluminanceLevelSensingServer` and sends the
        commands the server receives. The enums and constants of `IlluminanceLevelSensingServer` are also in its code (`_<@IlluminanceLevelSensingServer>`).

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
        struct IlluminanceLevelSensingClient : Host, _<@IlluminanceLevelSensingServer> {
        }

        /**
        The client and the server side of the IlluminanceLevelSensing cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface IlluminanceLevelSensingLink : Connects<IlluminanceLevelSensingClient, IlluminanceLevelSensingServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct IlluminanceLevelSensingCluster { }
        }
    }
}
