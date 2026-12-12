// Zigbee Cluster Library revision 8, Commissioning: the Commissioning cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='CommissioningClient.ResetStartupParameters'/>Ć              36
        <see cref='CommissioningClient.RestartDevice'/>ă                       33
        <see cref='CommissioningClient.RestoreStartupParameters'/>ą            35
        <see cref='CommissioningClient.SaveStartupParameters'/>Ą               34
        <see cref='CommissioningServer.Attribute'/>Ĉ
        <see cref='CommissioningServer.Cluster'/>ć
        <see cref='CommissioningServer.ResetStartupParametersResponse'/>Ă      32
        <see cref='CommissioningServer.RestartDeviceResponse'/>ÿ               29
        <see cref='CommissioningServer.RestoreStartupParametersResponse'/>ā    31
        <see cref='CommissioningServer.SaveStartupParametersResponse'/>Ā       30
        <see cref='CommissioningServer.StartupControl'/>ĉ
        <see cref='CommissioningServer.StartupMode'/>Ċ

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
        <see cref='ZclCommissioning'/>ƤłǳǜĎ ǝĮ

        hosts
        <see cref='CommissioningServer'/>ÿ
        <see cref='CommissioningClient'/>Ā

        connections
        <see cref='CommissioningLink'/>ÿ

        states
        <see cref='CommissioningLink.CommissioningCluster'/>ÿ
    */
    /**
    ZCL Commissioning. The two sides of the cluster are hosts: `CommissioningServer` holds the attributes and answers,
    `CommissioningClient` uses them; they talk over `CommissioningLink`. A device takes this project and runs the side it has.
    */
    public interface ZclCommissioning : ZigbeeCore {
        /**
        ZCL 13.2: Commissioning, remote access to the startup attributes of a device's stack (most of them mirror
        NIB and AIB attributes), so a commissioning tool can prepare a device and restart it into a network. The
        server is the device commissioned. The cluster should only be used over a secured link (13.2.1.1).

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
        struct CommissioningServer : Host {

            /** ZCL 13.2.1.4: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0015;
            }

            /** ZCL 13.2.2.2, Tables 13-2, 13-7, 13-8 and 13-9: the attributes of the server. */
            public enum Attribute : ushort {
                /** Startup parameters set. uint16 0..0xFFF7, read/write: the network address of the device (nwkNetworkAddress). Mandatory. */
                ShortAddress = 0x0000,
                /** EUI64, read/write: the extended PAN ID of the network to form or join (nwkExtendedPANID); all ones: any network. Mandatory. */
                ExtendedPanId = 0x0001,
                /** uint16, read/write: the PAN ID (nwkPANId). Mandatory. */
                PanId = 0x0002,
                /** map32, read/write: the IEEE 802.15.4 channels to use (apsChannelMask). Mandatory. */
                ChannelMask = 0x0003,
                /** uint8, read/write, 0x02: the Zigbee protocol version. Mandatory. */
                ProtocolVersion = 0x0004,
                /** uint8 1..2, read/write: the stack profile (1 Zigbee, 2 Zigbee PRO). Mandatory. */
                StackProfile = 0x0005,
                /** enum8 `StartupControl`, read/write: how the device enters a network when it starts. Mandatory. */
                StartupControl = 0x0006,
                /** EUI64, read/write, default all zeros: the IEEE address of the Trust Center (apsTrustCenterAddress). Mandatory. */
                TrustCenterAddress = 0x0010,
                /** key128, read/write, default all zeros: the Trust Center master key (used by older stack profiles). Optional. */
                TrustCenterMasterKey = 0x0011,
                /** key128, read/write: the network key. Mandatory. */
                NetworkKey = 0x0012,
                /** bool, read/write, default TRUE: whether the device may join without security (apsUseInsecureJoin). Mandatory. */
                UseInsecureJoin = 0x0013,
                /** key128, read/write: the link key with the Trust Center the device is given in advance. Mandatory. */
                PreconfiguredLinkKey = 0x0014,
                /** uint8, read/write, default 0: the sequence number of the network key. Mandatory. */
                NetworkKeySeqNum = 0x0015,
                /** enum8, read/write: the type of the network key (default 0x01 with stack profile 1, 0x05 with stack profile 2). Mandatory. */
                NetworkKeyType = 0x0016,
                /** uint16, read/write, default 0x0000 (the coordinator): the network manager (nwkManagerAddr). Mandatory. */
                NetworkManagerAddress = 0x0017,
                /** Join parameters set. uint8 1..255, read/write, default 5: scans made when looking for a network. Optional. */
                ScanAttempts = 0x0020,
                /** uint16 1..0xFFFF, read/write, default 0x64: milliseconds between two scans. Optional. */
                TimeBetweenScans = 0x0021,
                /** uint16 1..MaxRejoinInterval, read/write, default 0x3C: seconds between two rejoin attempts. Optional. */
                RejoinInterval = 0x0022,
                /** uint16 1..0xFFFF, read/write, default 0x0E10: the longest interval, in seconds, between rejoin attempts (the interval may grow up to it). Optional. */
                MaxRejoinInterval = 0x0023,
                /** End device parameters set. uint16, read/write: how often, in milliseconds, an end device polls its parent. Optional. */
                IndirectPollRate = 0x0030,
                /** uint8, read only: how many times an end device tries to reach its parent before rejoining. Optional. */
                ParentRetryThreshold = 0x0031,
                /** Concentrator parameters set. bool, read/write, default FALSE: whether the device is a concentrator (many-to-one routing). Optional. */
                ConcentratorFlag = 0x0040,
                /** uint8, read/write, default 0x0F: the radius of the concentrator's route discoveries. Optional. */
                ConcentratorRadius = 0x0041,
                /** uint8, read/write, default 0: seconds between two route discoveries of the concentrator; 0: chosen by the stack. Optional. */
                ConcentratorDiscoveryTime = 0x0042,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 13.2.2.2.1.7, Table 13-5: how the device enters a network when it starts. */
            public enum StartupControl : byte {
                /** The device already belongs to the network of ExtendedPanId: no join, no rejoin. */
                PartOfNetwork = 0x00,
                /** The device forms the network with ExtendedPanId (it becomes the coordinator). */
                FormNetwork = 0x01,
                /** The device rejoins the network with ExtendedPanId. */
                RejoinNetwork = 0x02,
                /** The device starts from scratch and joins by MAC association. */
                StartFromScratch = 0x03,
            }

            /** ZCL 13.2.2.3.1, Table 13-11: which parameters a Restart Device puts into effect. */
            public enum StartupMode : byte {
                /** Restart installing the current set of startup parameters. */
                InstallStartupParameters = 0b000,
                /** Restart keeping the current stack state, without installing the startup parameters. */
                KeepCurrentState = 0b001,
            }

            #region ZCL 13.2.2.4, Table 13-12: the answers of the device commissioned (server): each carries only a status.

            /** ZCL 13.2.2.4.1: the answer to Restart Device: SUCCESS, or FAILURE when the startup parameters are inconsistent. Mandatory. */
            public class RestartDeviceResponse {
                public const byte COMMAND_ID = 0x00;
                /** The status. */
                ZclStatus status;
            }

            /** ZCL 13.2.2.4.1: the answer to Save Startup Parameters. Optional. */
            public class SaveStartupParametersResponse {
                public const byte COMMAND_ID = 0x01;
                /** The status. */
                ZclStatus status;
            }

            /** ZCL 13.2.2.4.1: the answer to Restore Startup Parameters. Mandatory. */
            public class RestoreStartupParametersResponse {
                public const byte COMMAND_ID = 0x02;
                /** The status. */
                ZclStatus status;
            }

            /** ZCL 13.2.2.4.1: the answer to Reset Startup Parameters. Mandatory. */
            public class ResetStartupParametersResponse {
                public const byte COMMAND_ID = 0x03;
                /** The status. */
                ZclStatus status;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `CommissioningServer` and sends the
        commands the server receives. The enums and constants of `CommissioningServer` are also in its code (`_<@CommissioningServer>`).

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
        struct CommissioningClient : Host, _<@CommissioningServer> {

            #region ZCL 13.2.2.3, Table 13-10: commands the device commissioned (server) receives.

            /**
            ZCL 13.2.2.3.1: restart the device with its startup parameters, after a delay and a random jitter.
            The device checks the parameters first and answers with Restart Device Response before it
            restarts. Over the air the options octet packs the startup mode (bits 0..2) and the immediate bit
            (bit 3). Mandatory.
            */
            public class RestartDevice {
                public const byte COMMAND_ID = 0x00;
                /** Which parameters to use. */
                CommissioningServer.StartupMode startup_mode;
                /** Restart right after the delay and jitter; without it, the device may wait for a convenient moment (pending frames sent). */
                bool immediate;
                /** Seconds before the restart. */
                byte delay;
                /** The jitter added to the delay: a random number of milliseconds between 0 and jitter * 80. */
                byte jitter;
            }

            /** ZCL 13.2.2.3.2: store the current startup parameters under an index. Optional. */
            public class SaveStartupParameters {
                public const byte COMMAND_ID = 0x01;
                /** Reserved options octet; zero. */
                byte options;
                /** The index to save under. */
                byte index;
            }

            /** ZCL 13.2.2.3.3: make a saved set of startup parameters the current one. Optional. */
            public class RestoreStartupParameters {
                public const byte COMMAND_ID = 0x02;
                /** Reserved options octet; zero. */
                byte options;
                /** The index of the saved set. */
                byte index;
            }

            /** ZCL 13.2.2.3.4: reset startup parameters to their defaults. Over the air the options octet holds the three flags below. Mandatory. */
            public class ResetStartupParameters {
                public const byte COMMAND_ID = 0x03;
                /** Options bit 0: reset the current set. */
                bool reset_current;
                /** Options bit 1: reset every saved set (otherwise only the set at `index`). */
                bool reset_all;
                /** Options bit 2: also free the index of the saved set. */
                bool erase_index;
                /** The saved set concerned; ignored with reset_current or reset_all. */
                byte index;
            }
            #endregion
        }

        /**
        The client and the server side of the Commissioning cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface CommissioningLink : Connects<CommissioningClient, CommissioningServer> {
            /** ZCL 13.2: Commissioning. Left = the commissioning tool (client), right = the device commissioned (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(CommissioningClient.RestartDevice, CommissioningClient.SaveStartupParameters, CommissioningClient.RestoreStartupParameters, CommissioningClient.ResetStartupParameters)>/*ā*/]
            [____________r<(CommissioningServer.RestartDeviceResponse, CommissioningServer.SaveStartupParametersResponse, CommissioningServer.RestoreStartupParametersResponse, CommissioningServer.ResetStartupParametersResponse)>/*ÿ*/]
            struct CommissioningCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class CommissioningApsDelivery : Modify<ApsDelivery>, _<(CommissioningClient.RestartDevice, CommissioningClient.SaveStartupParameters, CommissioningClient.RestoreStartupParameters, CommissioningClient.ResetStartupParameters, CommissioningServer.RestartDeviceResponse, CommissioningServer.SaveStartupParametersResponse, CommissioningServer.RestoreStartupParametersResponse, CommissioningServer.ResetStartupParametersResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class CommissioningZclHeader : Modify<ZclHeader>, _<(CommissioningClient.RestartDevice, CommissioningClient.SaveStartupParameters, CommissioningClient.RestoreStartupParameters, CommissioningClient.ResetStartupParameters, CommissioningServer.RestartDeviceResponse, CommissioningServer.SaveStartupParametersResponse, CommissioningServer.RestoreStartupParametersResponse, CommissioningServer.ResetStartupParametersResponse)> { }
    }
}
