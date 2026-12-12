// Zigbee Cluster Library revision 8, DehumidificationControl: the DehumidificationControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='DehumidificationControlServer.Attribute'/>Ā
        <see cref='DehumidificationControlServer.Cluster'/>ÿ
        <see cref='DehumidificationControlServer.RelativeHumidityMode'/>ā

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
        <see cref='ZclDehumidificationControl'/>ƪłǳǜĎ ǩĮ

        hosts
        <see cref='DehumidificationControlServer'/>ÿ
        <see cref='DehumidificationControlClient'/>Ā

        connections
        <see cref='DehumidificationControlLink'/>ÿ

        states
        <see cref='DehumidificationControlLink.DehumidificationControlCluster'/>ÿ
    */
    /**
    ZCL DehumidificationControl. The two sides of the cluster are hosts: `DehumidificationControlServer` holds the attributes and answers,
    `DehumidificationControlClient` uses them; they talk over `DehumidificationControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclDehumidificationControl : ZigbeeCore {
        /**
        ZCL 6.5: dehumidification. No commands; DehumidificationCooling is reported on every 1 % change and may drive a remote dehumidifier.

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
        struct DehumidificationControlServer : Host {

            /** ZCL 6.5.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0203;
            }

            /** ZCL 6.5.2.1, Tables 6-44 and 6-45. */
            public enum Attribute : ushort {
                /** uint8, read-only, optional, 0..100. Relative humidity, percent, from a local or remote sensor. */
                RelativeHumidity = 0x0000,
                /** uint8, read/reportable, mandatory, 0..DehumidificationMaxCool. Current dehumidification cooling output, percent. */
                DehumidificationCooling = 0x0001,
                /** uint8, read/write, default 0x32, mandatory, 30..100. Relative humidity at which dehumidification starts, percent. */
                RhDehumidificationSetpoint = 0x0010,
                /** enum8 (RelativeHumidityMode), read/write, default 0, optional. Where RelativeHumidity comes from. */
                RelativeHumidityMode = 0x0011,
                /** enum8, read/write, default 1, optional. 0: dehumidification is not allowed; 1: it is allowed. */
                DehumidificationLockout = 0x0012,
                /** uint8, read/write, default 2, mandatory, 2..20. Hysteresis around the setpoint, percent. */
                DehumidificationHysteresis = 0x0013,
                /** uint8, read/write, default 0x14, mandatory, 20..100. Highest dehumidification cooling output, percent. */
                DehumidificationMaxCool = 0x0014,
                /** enum8, read/write, default 0, optional. 0: RelativeHumidity is not shown to the user; 1: it is. */
                RelativeHumidityDisplay = 0x0015,
            }

            /** ZCL 6.5.2.1.2.2, Table 6-46. */
            public enum RelativeHumidityMode : byte {
                /** Measured locally. */
                MeasuredLocally = 0x00,
                /** Updated over the network. */
                UpdatedOverNetwork = 0x01,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `DehumidificationControlServer` and sends the
        commands the server receives. The enums and constants of `DehumidificationControlServer` are also in its code (`_<@DehumidificationControlServer>`).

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
        struct DehumidificationControlClient : Host, _<@DehumidificationControlServer> {
        }

        /**
        The client and the server side of the DehumidificationControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface DehumidificationControlLink : Connects<DehumidificationControlClient, DehumidificationControlServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct DehumidificationControlCluster { }
        }
    }
}
