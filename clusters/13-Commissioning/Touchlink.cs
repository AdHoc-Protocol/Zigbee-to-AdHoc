// Zigbee Cluster Library revision 8, Touchlink: the Touchlink cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='TouchlinkClient.DeviceInformationRequest'/>ċ        38
        <see cref='TouchlinkClient.GetEndpointListRequest'/>ē          46
        <see cref='TouchlinkClient.GetGroupIdentifiersRequest'/>Ē      45
        <see cref='TouchlinkClient.IdentifyRequest'/>Č                 39
        <see cref='TouchlinkClient.NetworkJoinEndDeviceRequest'/>Đ     43
        <see cref='TouchlinkClient.NetworkJoinRouterRequest'/>ď        42
        <see cref='TouchlinkClient.NetworkStartRequest'/>Ď             41
        <see cref='TouchlinkClient.NetworkUpdateRequest'/>đ            44
        <see cref='TouchlinkClient.ResetToFactoryNewRequest'/>č        40
        <see cref='TouchlinkClient.ScanRequest'/>Ċ                     37
        <see cref='TouchlinkServer.Cluster'/>Ĕ
        <see cref='TouchlinkServer.Constants'/>ĕ
        <see cref='TouchlinkServer.DeviceInformationResponse'/>Ā       30
        <see cref='TouchlinkServer.EndpointInformation'/>Ą             34
        <see cref='TouchlinkServer.GetEndpointListResponse'/>Ć         36
        <see cref='TouchlinkServer.GetGroupIdentifiersResponse'/>ą     35
        <see cref='TouchlinkServer.KeyBitmask'/>Ė
        <see cref='TouchlinkServer.NetworkJoinEndDeviceResponse'/>ă    33
        <see cref='TouchlinkServer.NetworkJoinRouterResponse'/>Ă       32
        <see cref='TouchlinkServer.NetworkStartResponse'/>ā            31
        <see cref='TouchlinkServer.NetworkStatus'/>Ę
        <see cref='TouchlinkServer.ScanResponse'/>ÿ                    29
        <see cref='TouchlinkServer.TouchlinkDeviceInformation'/>ć
        <see cref='TouchlinkServer.TouchlinkEndpointInformation'/>ĉ
        <see cref='TouchlinkServer.TouchlinkGroupInformation'/>Ĉ
        <see cref='TouchlinkServer.TouchlinkInformation'/>ė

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
        <see cref='ZclTouchlink'/>ŋŃǳǜĎ īİ

        hosts
        <see cref='TouchlinkServer'/>ÿ
        <see cref='TouchlinkClient'/>Ā

        connections
        <see cref='TouchlinkLink'/>ÿ

        states
        <see cref='TouchlinkLink.TouchlinkCluster'/>ÿ
    */
    /**
    ZCL Touchlink. The two sides of the cluster are hosts: `TouchlinkServer` holds the attributes and answers,
    `TouchlinkClient` uses them; they talk over `TouchlinkLink`. A device takes this project and runs the side it has.
    */
    public interface ZclTouchlink : ZigbeeCore {
        /**
        ZCL 13.3: Touchlink commissioning (formerly ZLL commissioning). An initiator scans its close
        neighbourhood with inter-PAN frames, picks a target by signal strength, and has it start a new network,
        join its network as a router or end device, or update its channel. The network key travels encrypted with
        a key chosen from the key bitmask (13.3.4.11). All touchlink frames of one exchange carry the same
        inter-PAN transaction identifier, a random 32-bit number the initiator chose for its scan.
        The commissioning commands (0x00..0x3F) go in inter-PAN frames with the profile 0xC05E; the
        commissioning utility commands (0x40..0x42) go in ordinary network frames under the Home Automation
        profile (13.3.4.1). The cluster has no attributes; the device keeps the touchlink attributes of
        Table 13-22 internally (free network address and group identifier ranges).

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
        struct TouchlinkServer : Host {

            /** ZCL 13.3.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x1000;
            }

            /** ZCL 13.3.4.1: the profile identifier of touchlink inter-PAN frames. */
            public const ushort INTER_PAN_PROFILE_ID = 0xC05E;

            /** ZCL 13.3.4.2, Table 13-21: the touchlink constants, in milliseconds. */
            public struct Constants {
                /** aplcInterPANTransIdLifetime: how long an inter-PAN transaction identifier stays valid. */
                public const ushort INTER_PAN_TRANS_ID_LIFETIME_MS = 8000;
                /** aplcMinStartupDelayTime: how long an initiator waits for the recipient to finish its startup. */
                public const ushort MIN_STARTUP_DELAY_TIME_MS = 2000;
                /** aplcRxWindowDuration: how long a device keeps its receiver on during joining, waiting for the configuration. */
                public const ushort RX_WINDOW_DURATION_MS = 5000;
                /** aplcScanTimeBaseDuration: the base duration of a scan, during which the receiver listens for scan responses. */
                public const ushort SCAN_TIME_BASE_DURATION_MS = 250;
            }

            /** ZCL 13.3.4.11, Table 13-23: the keys that can encrypt the network key, as bits of the key bitmask; the key index is the bit number. */
            [Flags]
            public enum KeyBitmask : ushort {
                /** Key index 0: the development key, for development only. */
                DevelopmentKey = 0x0001,
                /** Key index 4: the master key, for certified products. */
                MasterKey = 0x0010,
                /** Key index 15: the certification key, for certification testing. */
                CertificationKey = 0x8000,
            }

            /** ZCL 13.3.2.2.1, Figure 13-10, and 13.3.2.3.1, Figure 13-22: the touchlink information bits of Scan Request and Scan Response. */
            [Flags]
            public enum TouchlinkInformation : byte {
                /** Bit 0: the device is factory new. */
                FactoryNew = 0x01,
                /** Bit 1: the device can assign network addresses and group identifiers. */
                AddressAssignment = 0x02,
                /** Bit 4: the device can initiate touchlink (link initiator). */
                LinkInitiator = 0x10,
                /** Bit 5, Scan Response only: the target asks to be chosen first (touchlink priority request). */
                TouchlinkPriorityRequest = 0x20,
                /** Bit 7: the device uses the Zigbee 3.0 touchlink profile interoperability (set by Zigbee 3.0 devices). */
                ProfileInterop = 0x80,
            }

            /** ZCL 13.3.2.3.3, Table 13-16 (and 13-17, 13-18): the status of a network start or join response. */
            public enum NetworkStatus : byte {
                /** Done. */
                Success = 0x00,
                /** Failed. */
                Failure = 0x01,
            }

            #region ZCL 13.3.2.3, Table 13-15: commands the target (server) sends to the initiator.

            /**
            ZCL 13.3.2.3.1: a target answers a scan. When it has exactly one sub-device, the response also
            describes that sub-device (the nullable fields). Mandatory.
            */
            public class ScanResponse {
                public const byte COMMAND_ID = 0x01;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** A manufacturer-set correction (0..0x20) of the received signal strength, to compensate for the target's housing and antenna. */
                [MinMax(0, 0x20)] byte rssi_correction;
                /** Zigbee information bits 0..1: the target's logical type. */
                LogicalType logical_type;
                /** Zigbee information bit 2: the target's receiver is on when idle. */
                bool rx_on_when_idle;
                /** The touchlink information bits of the target. */
                TouchlinkInformation touchlink_information;
                /** The keys the target can use to decrypt the network key. */
                KeyBitmask key_bitmask;
                /** A random number of the target, used with the transaction identifier to encrypt the network key. */
                uint response_identifier;
                /** The extended PAN ID of the target's network (0 when factory new). */
                ExtendedPanId extended_pan_id;
                /** The network update identifier of the target's network. */
                byte network_update_identifier;
                /** The target's channel. */
                byte logical_channel;
                /** The PAN ID of the target's network. */
                PanId pan_id;
                /** The target's network address (0xFFFF when factory new). */
                NwkAddress network_address;
                /** How many endpoints of the target take part in touchlink. */
                byte number_of_sub_devices;
                /** How many group identifiers the target needs. */
                byte total_group_identifiers;
                /** With one sub-device: its endpoint. */
                byte? endpoint_identifier;
                /** With one sub-device: its profile. */
                ushort? profile_identifier;
                /** With one sub-device: its device identifier. */
                ushort? device_identifier;
                /** With one sub-device: its version. */
                byte? version;
                /** With one sub-device: the group identifiers it needs. */
                byte? group_identifier_count;
            }

            /** ZCL 13.3.2.3.2: the sub-devices of the target, from the start index asked. Mandatory. */
            public class DeviceInformationResponse {
                public const byte COMMAND_ID = 0x03;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** How many sub-devices the target has. */
                byte number_of_sub_devices;
                /** The index of the first record. */
                byte start_index;
                /** The records, at most 5 per frame (Figure 13-23: n * 16 octets). */
                [D(5)] TouchlinkDeviceInformation[,,] device_information_records;
            }

            /** ZCL 13.3.2.3.3: the answer to Network Start Request, with the parameters of the new network. Mandatory. */
            public class NetworkStartResponse {
                public const byte COMMAND_ID = 0x11;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** Success or failure. */
                NetworkStatus status;
                /** The extended PAN ID of the new network. */
                ExtendedPanId extended_pan_id;
                /** Its network update identifier. */
                byte network_update_identifier;
                /** Its channel. */
                byte logical_channel;
                /** Its PAN ID. */
                PanId pan_id;
            }

            /** ZCL 13.3.2.3.4: the answer to Network Join Router Request. Mandatory. */
            public class NetworkJoinRouterResponse {
                public const byte COMMAND_ID = 0x13;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** Success or failure. */
                NetworkStatus status;
            }

            /** ZCL 13.3.2.3.5: the answer to Network Join End Device Request. Mandatory. */
            public class NetworkJoinEndDeviceResponse {
                public const byte COMMAND_ID = 0x15;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** Success or failure. */
                NetworkStatus status;
            }

            /** ZCL 13.3.2.3.6: commissioning utility: a device tells a remote about one of its endpoints, so the remote can control it. Mandatory. */
            public class EndpointInformation {
                public const byte COMMAND_ID = 0x40;
                /** The IEEE address of the device. */
                IeeeAddress ieee_address;
                /** Its network address. */
                NwkAddress network_address;
                /** The endpoint. */
                byte endpoint_identifier;
                /** The profile of the endpoint. */
                ushort profile_identifier;
                /** The device identifier of the endpoint. */
                ushort device_identifier;
                /** The version of the device. */
                byte version;
            }

            /** ZCL 13.3.2.3.7: commissioning utility: the groups of the endpoint. */
            public class GetGroupIdentifiersResponse {
                public const byte COMMAND_ID = 0x41;
                /** How many groups the endpoint has. */
                byte total;
                /** The index of the first record. */
                byte start_index;
                /** The records. */
                TouchlinkGroupInformation[,,] group_information_records;
            }

            /** ZCL 13.3.2.3.8: commissioning utility: the endpoints a remote controls. */
            public class GetEndpointListResponse {
                public const byte COMMAND_ID = 0x42;
                /** How many endpoints the remote controls. */
                byte total;
                /** The index of the first record. */
                byte start_index;
                /** The records. */
                TouchlinkEndpointInformation[,,] endpoint_information_records;
            }
            #endregion

            /** ZCL 13.3.2.3.2, Figure 13-24: one sub-device in a touchlink Device Information Response. */
            public class TouchlinkDeviceInformation {
                /** The IEEE address of the device. */
                IeeeAddress ieee_address;
                /** The endpoint of the sub-device. */
                byte endpoint_identifier;
                /** Its profile. */
                ushort profile_identifier;
                /** Its device identifier. */
                ushort device_identifier;
                /** Its version. */
                byte version;
                /** How many group identifiers it needs. */
                byte group_identifier_count;
                /** The place of the sub-device in a sorted list; 0: the list is not sorted. */
                byte sort_tag;
            }

            /** ZCL 13.3.2.3.7, Figure 13-30: one group in a Get Group Identifiers Response. */
            public class TouchlinkGroupInformation {
                /** The group identifier. */
                ushort group_identifier;
                /** The group type, kept for future extensions. */
                byte group_type;
            }

            /** ZCL 13.3.2.3.8, Figure 13-32: one endpoint in a Get Endpoint List Response. */
            public class TouchlinkEndpointInformation {
                /** The network address of the device. */
                NwkAddress network_address;
                /** The endpoint. */
                byte endpoint_identifier;
                /** Its profile. */
                ushort profile_identifier;
                /** Its device identifier. */
                ushort device_identifier;
                /** Its version. */
                byte version;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `TouchlinkServer` and sends the
        commands the server receives. The enums and constants of `TouchlinkServer` are also in its code (`_<@TouchlinkServer>`).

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
        struct TouchlinkClient : Host, _<@TouchlinkServer> {

            #region ZCL 13.3.2.2, Table 13-13, and 13.3.3.3, Table 13-20: commands the initiator (client) sends to the target (server).

            /** ZCL 13.3.2.2.1: the initiator looks for targets nearby (broadcast inter-PAN). Answered by Scan Response. Mandatory. */
            public class ScanRequest {
                public const byte COMMAND_ID = 0x00;
                /** A random number the initiator chooses for this touchlink exchange. */
                uint inter_pan_transaction_identifier;
                /** Zigbee information bits 0..1: the initiator's logical type. */
                LogicalType logical_type;
                /** Zigbee information bit 2: the initiator's receiver is on when idle. */
                bool rx_on_when_idle;
                /** The touchlink information bits of the initiator. */
                TouchlinkServer.TouchlinkInformation touchlink_information;
            }

            /** ZCL 13.3.2.2.2: asks the target for its sub-devices (endpoints). Answered by Device Information Response. Mandatory. */
            public class DeviceInformationRequest {
                public const byte COMMAND_ID = 0x02;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** The first sub-device to report. */
                byte start_index;
            }

            /** ZCL 13.3.2.2.3: asks the target to identify itself (blink, beep) so the user knows which one was found. Mandatory. */
            public class IdentifyRequest {
                public const byte COMMAND_ID = 0x06;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** Table 13-14: 0: stop identifying; 1..0xFFFE: seconds to identify; 0xFFFF: identify for the target's default time. */
                ushort identify_duration;
            }

            /** ZCL 13.3.2.2.4: the target leaves its network and returns to factory new. Mandatory. */
            public class ResetToFactoryNewRequest {
                public const byte COMMAND_ID = 0x07;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
            }

            /** ZCL 13.3.2.2.5: the target (a router) starts a new network for the initiator and the initiator then joins it. Answered by Network Start Response. Mandatory. */
            public class NetworkStartRequest {
                public const byte COMMAND_ID = 0x10;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** The extended PAN ID of the new network; 0: the target chooses. */
                ExtendedPanId extended_pan_id;
                /** Which key (a bit of `KeyBitmask`) encrypts the network key. */
                byte key_index;
                /** The network key, encrypted (13.3.4.11.5). */
                Key128 encrypted_network_key;
                /** The channel of the new network; 0: the target chooses. */
                byte logical_channel;
                /** The PAN ID; 0: the target chooses. */
                PanId pan_id;
                /** The network address given to the target. */
                NwkAddress network_address;
                /** The first group identifier given to the target; 0 when none. */
                ushort group_identifiers_begin;
                /** The last group identifier given to the target; 0 when none. */
                ushort group_identifiers_end;
                /** The start of the network address range the target may assign; 0 when none. */
                ushort free_network_address_range_begin;
                /** The end of that range. */
                ushort free_network_address_range_end;
                /** The start of the group identifier range the target may assign; 0 when none. */
                ushort free_group_identifier_range_begin;
                /** The end of that range. */
                ushort free_group_identifier_range_end;
                /** The IEEE address of the initiator. */
                IeeeAddress initiator_ieee_address;
                /** The network address the initiator will use. */
                NwkAddress initiator_network_address;
            }

            /** ZCL 13.3.2.2.6: the target joins the initiator's network as a router. Answered by Network Join Router Response. Mandatory. */
            public class NetworkJoinRouterRequest {
                public const byte COMMAND_ID = 0x12;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** The extended PAN ID of the network. */
                ExtendedPanId extended_pan_id;
                /** Which key (a bit of `KeyBitmask`) encrypts the network key. */
                byte key_index;
                /** The network key, encrypted. */
                Key128 encrypted_network_key;
                /** The network update identifier of the network. */
                byte network_update_identifier;
                /** The channel of the network. */
                byte logical_channel;
                /** The PAN ID. */
                PanId pan_id;
                /** The network address given to the target. */
                NwkAddress network_address;
                /** The first group identifier given to the target; 0 when none. */
                ushort group_identifiers_begin;
                /** The last group identifier given to the target; 0 when none. */
                ushort group_identifiers_end;
                /** The start of the network address range the target may assign; 0 when none. */
                ushort free_network_address_range_begin;
                /** The end of that range. */
                ushort free_network_address_range_end;
                /** The start of the group identifier range the target may assign; 0 when none. */
                ushort free_group_identifier_range_begin;
                /** The end of that range. */
                ushort free_group_identifier_range_end;
            }

            /** ZCL 13.3.2.2.7: the target joins the initiator's network as an end device. Answered by Network Join End Device Response. Mandatory. */
            public class NetworkJoinEndDeviceRequest {
                public const byte COMMAND_ID = 0x14;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** The extended PAN ID of the network. */
                ExtendedPanId extended_pan_id;
                /** Which key (a bit of `KeyBitmask`) encrypts the network key. */
                byte key_index;
                /** The network key, encrypted. */
                Key128 encrypted_network_key;
                /** The network update identifier of the network. */
                byte network_update_identifier;
                /** The channel of the network. */
                byte logical_channel;
                /** The PAN ID. */
                PanId pan_id;
                /** The network address given to the target. */
                NwkAddress network_address;
                /** The first group identifier given to the target; 0 when none. */
                ushort group_identifiers_begin;
                /** The last group identifier given to the target; 0 when none. */
                ushort group_identifiers_end;
                /** The start of the network address range the target may assign; 0 when none. */
                ushort free_network_address_range_begin;
                /** The end of that range. */
                ushort free_network_address_range_end;
                /** The start of the group identifier range the target may assign; 0 when none. */
                ushort free_group_identifier_range_begin;
                /** The end of that range. */
                ushort free_group_identifier_range_end;
            }

            /** ZCL 13.3.2.2.8: brings a target of the network that missed a channel or PAN change up to date (13.3.4.9). No response. Mandatory. */
            public class NetworkUpdateRequest {
                public const byte COMMAND_ID = 0x16;
                /** The transaction identifier of the scan. */
                uint inter_pan_transaction_identifier;
                /** The extended PAN ID of the network. */
                ExtendedPanId extended_pan_id;
                /** The current network update identifier. */
                byte network_update_identifier;
                /** The current channel. */
                byte logical_channel;
                /** The PAN ID. */
                PanId pan_id;
                /** The target's network address. */
                NwkAddress network_address;
            }

            /** ZCL 13.3.2.2.9: commissioning utility: asks for the groups of the endpoint. Answered by Get Group Identifiers Response. Optional. */
            public class GetGroupIdentifiersRequest {
                public const byte COMMAND_ID = 0x41;
                /** The first entry to report. */
                byte start_index;
            }

            /** ZCL 13.3.2.2.10: commissioning utility: asks for the endpoints a remote controls. Answered by Get Endpoint List Response. Optional. */
            public class GetEndpointListRequest {
                public const byte COMMAND_ID = 0x42;
                /** The first entry to report. */
                byte start_index;
            }
            #endregion
        }

        /**
        The client and the server side of the Touchlink cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface TouchlinkLink : Connects<TouchlinkClient, TouchlinkServer> {
            /** ZCL 13.3: Touchlink commissioning. Left = the initiator (client), right = the target (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(TouchlinkClient.ScanRequest, TouchlinkClient.DeviceInformationRequest, TouchlinkClient.IdentifyRequest, TouchlinkClient.ResetToFactoryNewRequest, TouchlinkClient.NetworkStartRequest, TouchlinkClient.NetworkJoinRouterRequest, TouchlinkClient.NetworkJoinEndDeviceRequest, TouchlinkClient.NetworkUpdateRequest, TouchlinkClient.GetGroupIdentifiersRequest, TouchlinkClient.GetEndpointListRequest)>/*ā*/]
            [____________r<(TouchlinkServer.ScanResponse, TouchlinkServer.DeviceInformationResponse, TouchlinkServer.NetworkStartResponse, TouchlinkServer.NetworkJoinRouterResponse, TouchlinkServer.NetworkJoinEndDeviceResponse, TouchlinkServer.EndpointInformation, TouchlinkServer.GetGroupIdentifiersResponse, TouchlinkServer.GetEndpointListResponse)>/*ÿ*/]
            struct TouchlinkCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class TouchlinkApsDelivery : Modify<ApsDelivery>, _<(TouchlinkClient.ScanRequest, TouchlinkClient.DeviceInformationRequest, TouchlinkClient.IdentifyRequest, TouchlinkClient.ResetToFactoryNewRequest, TouchlinkClient.NetworkStartRequest, TouchlinkClient.NetworkJoinRouterRequest, TouchlinkClient.NetworkJoinEndDeviceRequest, TouchlinkClient.NetworkUpdateRequest, TouchlinkClient.GetGroupIdentifiersRequest, TouchlinkClient.GetEndpointListRequest, TouchlinkServer.ScanResponse, TouchlinkServer.DeviceInformationResponse, TouchlinkServer.NetworkStartResponse, TouchlinkServer.NetworkJoinRouterResponse, TouchlinkServer.NetworkJoinEndDeviceResponse, TouchlinkServer.EndpointInformation, TouchlinkServer.GetGroupIdentifiersResponse, TouchlinkServer.GetEndpointListResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class TouchlinkZclHeader : Modify<ZclHeader>, _<(TouchlinkClient.ScanRequest, TouchlinkClient.DeviceInformationRequest, TouchlinkClient.IdentifyRequest, TouchlinkClient.ResetToFactoryNewRequest, TouchlinkClient.NetworkStartRequest, TouchlinkClient.NetworkJoinRouterRequest, TouchlinkClient.NetworkJoinEndDeviceRequest, TouchlinkClient.NetworkUpdateRequest, TouchlinkClient.GetGroupIdentifiersRequest, TouchlinkClient.GetEndpointListRequest, TouchlinkServer.ScanResponse, TouchlinkServer.DeviceInformationResponse, TouchlinkServer.NetworkStartResponse, TouchlinkServer.NetworkJoinRouterResponse, TouchlinkServer.NetworkJoinEndDeviceResponse, TouchlinkServer.EndpointInformation, TouchlinkServer.GetGroupIdentifiersResponse, TouchlinkServer.GetEndpointListResponse)> { }
    }
}
