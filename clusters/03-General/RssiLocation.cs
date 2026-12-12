// Zigbee Cluster Library revision 8, 3.13 RSSI Location: the RssiLocation cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='RssiLocationClient.AnchorNodeAnnounce'/>Ď                 43
        <see cref='RssiLocationClient.GetDeviceConfiguration'/>Ċ             39
        <see cref='RssiLocationClient.GetLocationData'/>ċ                    40
        <see cref='RssiLocationClient.RssiResponse'/>Č                       41
        <see cref='RssiLocationClient.SendPings'/>č                          42
        <see cref='RssiLocationClient.SetAbsoluteLocation'/>Ĉ                37
        <see cref='RssiLocationClient.SetDeviceConfiguration'/>ĉ             38
        <see cref='RssiLocationServer.Attribute'/>Đ
        <see cref='RssiLocationServer.Cluster'/>ď
        <see cref='RssiLocationServer.CompactLocationDataNotification'/>Ă    32
        <see cref='RssiLocationServer.DeviceConfigurationResponse'/>ÿ        29
        <see cref='RssiLocationServer.LocationDataNotification'/>ā           31
        <see cref='RssiLocationServer.LocationDataRequest'/>ē
        <see cref='RssiLocationServer.LocationDataResponse'/>Ā               30
        <see cref='RssiLocationServer.LocationMethod'/>Ē
        <see cref='RssiLocationServer.LocationType'/>đ
        <see cref='RssiLocationServer.NeighborInfo'/>ą
        <see cref='RssiLocationServer.ReportRssiMeasurements'/>Ć             35
        <see cref='RssiLocationServer.RequestOwnLocation'/>ć                 36
        <see cref='RssiLocationServer.RssiPing'/>ă                           33
        <see cref='RssiLocationServer.RssiRequest'/>Ą                        34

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
        <see cref='ZclRssiLocation'/>ĴŃǳǜĎ ǽį

        hosts
        <see cref='RssiLocationServer'/>ÿ
        <see cref='RssiLocationClient'/>Ā

        connections
        <see cref='RssiLocationLink'/>ÿ

        states
        <see cref='RssiLocationLink.RssiLocationCluster'/>ÿ
    */
    /**
    ZCL 3.13 RSSI Location. The two sides of the cluster are hosts: `RssiLocationServer` holds the attributes and answers,
    `RssiLocationClient` uses them; they talk over `RssiLocationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclRssiLocation : ZigbeeCore {
        /**
        ZCL 3.13, cluster 0x000B: exchanges location information and radio channel parameters (RSSI) between
        devices, so that a device, or a central one, can compute positions.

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
        struct RssiLocationServer : Host {

            public struct Cluster {
                public const ushort ID = 0x000B;
            }

            /** ZCL 3.13.2.2, Tables 3-72 and 3-75: the server attributes. Coordinates are in units of 0.1 m. */
            public enum Attribute : ushort {
                /** ZCL 3.13.2.2.1.1, data8 (`LocationType`), read/write, mandatory: the kind of location held. */
                LocationType = 0x0000,
                /** ZCL 3.13.2.2.1.2, enum8 (`LocationMethod`), read/write, mandatory: how the location was obtained. */
                LocationMethod = 0x0001,
                /** ZCL 3.13.2.2.1.3, uint16, read only: the age of the location, in seconds; not used for absolute locations. */
                LocationAge = 0x0002,
                /** ZCL 3.13.2.2.1.4, uint8 0..100, read only: the confidence in the location, in percent. */
                QualityMeasure = 0x0003,
                /** ZCL 3.13.2.2.1.5, uint8, read only: how many devices the location was computed from. */
                NumberOfDevices = 0x0004,
                /** ZCL 3.13.2.2.2.1, int16, read/write, mandatory: the first coordinate, in units of 0.1 m. */
                Coordinate1 = 0x0010,
                /** ZCL 3.13.2.2.2.1, int16, read/write, mandatory: the second coordinate. */
                Coordinate2 = 0x0011,
                /** ZCL 3.13.2.2.2.1, int16, read/write: the third coordinate, not used for a 2-D location. */
                Coordinate3 = 0x0012,
                /** ZCL 3.13.2.2.2.2, int16, read/write, mandatory: the signal strength expected 1 m from the device, in units of 0.01 dBm. */
                Power = 0x0013,
                /** ZCL 3.13.2.2.2.3, uint16, read/write, mandatory: the path loss exponent of the radio environment, in units of 0.01. */
                PathLossExponent = 0x0014,
                /** ZCL 3.13.2.2.2.4, uint16, read/write: how often, in seconds, the device reports its location; 0 for never. */
                ReportingPeriod = 0x0015,
                /** ZCL 3.13.2.2.2.5, uint16, read/write: how often, in seconds, the device recomputes its location. */
                CalculationPeriod = 0x0016,
                /** ZCL 3.13.2.2.2.6, uint8 1..255, read/write, mandatory: how many RSSI measurements are averaged into one. */
                NumberRssiMeasurements = 0x0017,
            }

            /** ZCL 3.13.2.2.1.1, Table 3-73: the bits of LocationType. */
            [Flags]
            public enum LocationType : byte {
                /** Bit 0: an absolute location (set at commissioning, not measured); otherwise a measured one. */
                Absolute = 0x01,
                /** Bit 1: a two-dimensional location; Coordinate3 is not used. */
                TwoDimensional = 0x02,
                /** Bits 2-3: the coordinate system; 0b00 is rectangular, the others are reserved. */
                CoordinateSystemMask = 0x0C,
            }

            /** ZCL 3.13.2.2.1.2, Table 3-74: the values of LocationMethod; 0x40..0xFF are manufacturer specific. */
            public enum LocationMethod : byte {
                /** Lateration: computed from the RSSI to several neighbours of known location. */
                Lateration = 0x00,
                /** Signposting: the location of the neighbour with the best signal. */
                Signposting = 0x01,
                /** RF fingerprinting: the closest match in a database of RSSI signatures recorded at commissioning. */
                RfFingerprinting = 0x02,
                /** Out of band: given by other means. */
                OutOfBand = 0x03,
                /** Centralized: computed by a central device from data the devices report. */
                Centralized = 0x04,
            }

            /** ZCL 3.13.2.3.4.1, Figure 3-52: the bits of the first octet of Get Location Data. */
            [Flags]
            public enum LocationDataRequest : byte {
                /** Bit 0, absolute only: return only absolute locations. */
                AbsoluteOnly = 0x01,
                /** Bit 1, recalculate: compute a new location instead of returning the one held. */
                Recalculate = 0x02,
                /** Bit 2, broadcast indicator: the command is broadcast or groupcast; there is no target address. */
                BroadcastIndicator = 0x04,
                /** Bit 3, broadcast response: responses after the first are broadcast (a location beacon). */
                BroadcastResponse = 0x08,
                /** Bit 4, compact response: responses after the first are Compact Location Data Notifications. */
                CompactResponse = 0x10,
            }

            /** ZCL 3.13.2.4.1, command 0x00 (server to client): the answer to Get Device Configuration. */
            public class DeviceConfigurationResponse {
                public const byte COMMAND_ID = 0x00;
                /** SUCCESS, or NOT_FOUND when the parameters are not available; the other fields are then absent. */
                ZclStatus status;
                /** The signal strength 1 m from the device. */
                short?    power;
                /** The path loss exponent. */
                ushort?   path_loss_exponent;
                /** The calculation period, in seconds. */
                ushort?   calculation_period;
                /** The number of RSSI measurements averaged. */
                byte?     number_rssi_measurements;
                /** The reporting period, in seconds. */
                ushort?   reporting_period;
            }

            /**
            ZCL 3.13.2.4.2, command 0x01 (server to client): the answer to Get Location Data. Coordinate3 is
            absent for a 2-D location; the method, quality and age are absent for an absolute one; everything but
            the status is absent on NOT_FOUND.
            */
            public class LocationDataResponse {
                public const byte COMMAND_ID = 0x01;
                /** SUCCESS or NOT_FOUND. */
                ZclStatus       status;
                /** The kind of location. */
                LocationType?   location_type;
                /** The first coordinate. */
                short?          coordinate1;
                /** The second coordinate. */
                short?          coordinate2;
                /** The third coordinate. */
                short?          coordinate3;
                /** The signal strength 1 m from the device. */
                short?          power;
                /** The path loss exponent. */
                ushort?         path_loss_exponent;
                /** How the location was obtained. */
                LocationMethod? location_method;
                /** The confidence in the location, in percent. */
                byte?           quality_measure;
                /** The age of the location, in seconds. */
                ushort?         location_age;
            }

            /** ZCL 3.13.2.4.3, command 0x02 (server to client): the location of the device, sent every ReportingPeriod; broadcasts should use radius 1. */
            public class LocationDataNotification {
                public const byte COMMAND_ID = 0x02;
                /** The kind of location. */
                LocationType    location_type;
                /** The first coordinate. */
                short           coordinate1;
                /** The second coordinate. */
                short           coordinate2;
                /** The third coordinate; absent for a 2-D location. */
                short?          coordinate3;
                /** The signal strength 1 m from the device. */
                short           power;
                /** The path loss exponent. */
                ushort          path_loss_exponent;
                /** How the location was obtained; absent for an absolute location. */
                LocationMethod? location_method;
                /** The confidence in the location; absent for an absolute location. */
                byte?           quality_measure;
                /** The age of the location; absent for an absolute location. */
                ushort?         location_age;
            }

            /** ZCL 3.13.2.4.4, command 0x03 (server to client): Location Data Notification without power, path loss exponent and method. */
            public class CompactLocationDataNotification {
                public const byte COMMAND_ID = 0x03;
                /** The kind of location. */
                LocationType location_type;
                /** The first coordinate. */
                short        coordinate1;
                /** The second coordinate. */
                short        coordinate2;
                /** The third coordinate; absent for a 2-D location. */
                short?       coordinate3;
                /** The confidence in the location; absent for an absolute location. */
                byte?        quality_measure;
                /** The age of the location; absent for an absolute location. */
                ushort?      location_age;
            }

            /** ZCL 3.13.2.4.5, command 0x04 (server to client): a ping sent every ReportingPeriod so listeners can measure the RSSI; broadcasts should use radius 1. */
            public class RssiPing {
                public const byte COMMAND_ID = 0x04;
                /** The kind of location of the sender. */
                LocationType location_type;
            }

            /** ZCL 3.13.2.4.6, command 0x05 (server to client): asks neighbours to answer with the RSSI they measure (RSSI Response). */
            public class RssiRequest {
                public const byte COMMAND_ID = 0x05;
            }

            /** ZCL 3.13.2.4.7.1, Figure 3-61: what one neighbour measured. */
            public class NeighborInfo {
                /** The neighbour. */
                IeeeAddress neighbor;
                /** Its first coordinate. */
                short       x;
                /** Its second coordinate. */
                short       y;
                /** Its third coordinate. */
                short       z;
                /** The RSSI of the link, in dBm. */
                sbyte       rssi;
                /** How many packets the value averages. */
                byte        number_rssi_measurements;
            }

            /** ZCL 3.13.2.4.7, command 0x06 (server to client): sends the RSSI measurements of a device's neighbours to the central device. */
            public class ReportRssiMeasurements {
                public const byte COMMAND_ID = 0x06;
                /** The device that measured. */
                IeeeAddress       measuring_device;
                /** One entry per neighbour. */
                NeighborInfo[,,]  neighbors_info;
            }

            /** ZCL 3.13.2.4.8, command 0x07 (server to client): a blind node asks the central device to compute its location and send it back (Set Absolute Location). */
            public class RequestOwnLocation {
                public const byte COMMAND_ID = 0x07;
                /** The blind node. */
                IeeeAddress blind_node;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `RssiLocationServer` and sends the
        commands the server receives. The enums and constants of `RssiLocationServer` are also in its code (`_<@RssiLocationServer>`).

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
        struct RssiLocationClient : Host, _<@RssiLocationServer> {

            /** ZCL 3.13.2.3.1, command 0x00 (client to server): sets an absolute location and the radio parameters of the device. */
            public class SetAbsoluteLocation {
                public const byte COMMAND_ID = 0x00;
                /** The first coordinate. */
                short  coordinate1;
                /** The second coordinate. */
                short  coordinate2;
                /** The third coordinate. */
                short  coordinate3;
                /** The signal strength 1 m from the device (Power attribute). */
                short  power;
                /** The path loss exponent. */
                ushort path_loss_exponent;
            }

            /** ZCL 3.13.2.3.2, command 0x01 (client to server): sets the parameters a device uses to compute its own location. */
            public class SetDeviceConfiguration {
                public const byte COMMAND_ID = 0x01;
                /** The signal strength 1 m from the device. */
                short  power;
                /** The path loss exponent. */
                ushort path_loss_exponent;
                /** The calculation period, in seconds. */
                ushort calculation_period;
                /** The number of RSSI measurements to average. */
                byte   number_rssi_measurements;
                /** The reporting period, in seconds. */
                ushort reporting_period;
            }

            /** ZCL 3.13.2.3.3, command 0x02 (client to server): asks for the location parameters of a device; answered by Device Configuration Response. */
            public class GetDeviceConfiguration {
                public const byte COMMAND_ID = 0x02;
                /** ZCL 3.13.2.3.3: the device whose parameters are wanted. */
                IeeeAddress target_address;
            }

            /** ZCL 3.13.2.3.4, command 0x03 (client to server): asks for the location of a device, once or several times at the reporting period. */
            public class GetLocationData {
                public const byte COMMAND_ID = 0x03;
                /** ZCL 3.13.2.3.4.1: options. */
                RssiLocationServer.LocationDataRequest flags;
                /** ZCL 3.13.2.3.4.1: how many responses to send, at least 1. */
                byte                number_responses;
                /** ZCL 3.13.2.3.4.1: the device whose location is wanted; absent when the broadcast indicator is set. */
                IeeeAddress         target_address;
            }

            /** ZCL 3.13.2.3.5, command 0x04 (client to server): a neighbour's answer to RSSI Request: the RSSI it measured. */
            public class RssiResponse {
                public const byte COMMAND_ID = 0x04;
                /** The neighbour that answers. */
                IeeeAddress replying_device;
                /** Its first coordinate. */
                short       x;
                /** Its second coordinate. */
                short       y;
                /** Its third coordinate. */
                short       z;
                /** The RSSI it measured on the link to the requester, in dBm. */
                sbyte       rssi;
                /** How many packets the value averages (1: no average). */
                byte        number_rssi_measurements;
            }

            /** ZCL 3.13.2.3.6, command 0x05 (client to server): asks a node to send pings so its one-hop neighbours can average the RSSI of their links to it. */
            public class SendPings {
                public const byte COMMAND_ID = 0x05;
                /** The node that must send the pings. */
                IeeeAddress target_address;
                /** How many pings to send. */
                byte        number_rssi_measurements;
                /** The calculation period to use (as the CalculationPeriod attribute). */
                ushort      calculation_period;
            }

            /** ZCL 3.13.2.3.7, command 0x06 (client to server): announces an anchor node, a node of known position, to the central device. */
            public class AnchorNodeAnnounce {
                public const byte COMMAND_ID = 0x06;
                /** The anchor node. */
                IeeeAddress anchor_node_address;
                /** Its first coordinate. */
                short       x;
                /** Its second coordinate. */
                short       y;
                /** Its third coordinate. */
                short       z;
            }
        }

        /**
        The client and the server side of the RssiLocation cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface RssiLocationLink : Connects<RssiLocationClient, RssiLocationServer> {
            /** ZCL 3.13: the RSSI Location cluster. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(RssiLocationClient.SetAbsoluteLocation, RssiLocationClient.SetDeviceConfiguration, RssiLocationClient.GetDeviceConfiguration, RssiLocationClient.GetLocationData, RssiLocationClient.RssiResponse, RssiLocationClient.SendPings, RssiLocationClient.AnchorNodeAnnounce)>/*ā*/]
            [____________r<(RssiLocationServer.DeviceConfigurationResponse, RssiLocationServer.LocationDataResponse, RssiLocationServer.LocationDataNotification, RssiLocationServer.CompactLocationDataNotification, RssiLocationServer.RssiPing, RssiLocationServer.RssiRequest, RssiLocationServer.ReportRssiMeasurements, RssiLocationServer.RequestOwnLocation)>/*ÿ*/]
            struct RssiLocationCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class RssiLocationApsDelivery : Modify<ApsDelivery>, _<(RssiLocationClient.SetAbsoluteLocation, RssiLocationClient.SetDeviceConfiguration, RssiLocationClient.GetDeviceConfiguration, RssiLocationClient.GetLocationData, RssiLocationClient.RssiResponse, RssiLocationClient.SendPings, RssiLocationClient.AnchorNodeAnnounce, RssiLocationServer.DeviceConfigurationResponse, RssiLocationServer.LocationDataResponse, RssiLocationServer.LocationDataNotification, RssiLocationServer.CompactLocationDataNotification, RssiLocationServer.RssiPing, RssiLocationServer.RssiRequest, RssiLocationServer.ReportRssiMeasurements, RssiLocationServer.RequestOwnLocation)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class RssiLocationZclHeader : Modify<ZclHeader>, _<(RssiLocationClient.SetAbsoluteLocation, RssiLocationClient.SetDeviceConfiguration, RssiLocationClient.GetDeviceConfiguration, RssiLocationClient.GetLocationData, RssiLocationClient.RssiResponse, RssiLocationClient.SendPings, RssiLocationClient.AnchorNodeAnnounce, RssiLocationServer.DeviceConfigurationResponse, RssiLocationServer.LocationDataResponse, RssiLocationServer.LocationDataNotification, RssiLocationServer.CompactLocationDataNotification, RssiLocationServer.RssiPing, RssiLocationServer.RssiRequest, RssiLocationServer.ReportRssiMeasurements, RssiLocationServer.RequestOwnLocation)> { }
    }
}
