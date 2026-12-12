// Zigbee Cluster Library revision 8, IasZone: the IasZone cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='IasZoneClient.InitiateNormalOperationMode'/>Ă     32
        <see cref='IasZoneClient.InitiateTestMode'/>ă                33
        <see cref='IasZoneClient.ZoneEnrollResponse'/>ā              31
        <see cref='IasZoneServer.Attribute'/>ą
        <see cref='IasZoneServer.Cluster'/>Ą
        <see cref='IasZoneServer.EnrollResponseCode'/>ĉ
        <see cref='IasZoneServer.ZoneEnrollRequest'/>Ā               30
        <see cref='IasZoneServer.ZoneState'/>Ć
        <see cref='IasZoneServer.ZoneStatus'/>Ĉ
        <see cref='IasZoneServer.ZoneStatusChangeNotification'/>ÿ    29
        <see cref='IasZoneServer.ZoneType'/>ć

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
        <see cref='ZclIasZone'/>ǌłǳǜĎ ĭį

        hosts
        <see cref='IasZoneServer'/>ÿ
        <see cref='IasZoneClient'/>Ā

        connections
        <see cref='IasZoneLink'/>ÿ

        states
        <see cref='IasZoneLink.IasZoneCluster'/>ÿ
    */
    /**
    ZCL IasZone. The two sides of the cluster are hosts: `IasZoneServer` holds the attributes and answers,
    `IasZoneClient` uses them; they talk over `IasZoneLink`. A device takes this project and runs the side it has.
    */
    public interface ZclIasZone : ZigbeeCore {
        /**
        ZCL 8.2: IAS Zone, the interface of one security zone device (motion sensor, contact switch, smoke
        detector, key fob...). A zone reports up to two alarm conditions, low battery, tamper and supervision
        to the CIE it is enrolled with. The server is the zone, the client is the CIE.
        Enrollment (8.2.2.1.3): the CIE writes its IEEE address into `IasCieAddress`; the zone then asks to be
        enrolled (Zone Enroll Request) or the CIE enrolls it unasked (Zone Enroll Response). Methods: trip-to-pair,
        auto-enroll-response, auto-enroll-request. Commands from any other address than `IasCieAddress` are not
        accepted by the zone.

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
        struct IasZoneServer : Host {

            /** ZCL 8.2.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0500;
            }

            /** ZCL 8.2.2.1, Tables 8-3 and 8-8: the attributes of the server. */
            public enum Attribute : ushort {
                /** Zone information set. enum8 `ZoneState`, read only, default NotEnrolled. Mandatory. */
                ZoneState = 0x0000,
                /** enum16 `ZoneType`, read only: what the zone is; it gives the meaning of the Alarm1 and Alarm2 bits. Mandatory. */
                ZoneType = 0x0001,
                /** map16 `ZoneStatus`, read only, default 0: the current alarm, tamper, battery and test bits. Mandatory. */
                ZoneStatus = 0x0002,
                /** Zone settings set. EUI64, read/write: the CIE the zone sends its commands to and accepts commands from. Whether a write is allowed at a given moment is up to the zone. Mandatory. */
                IasCieAddress = 0x0010,
                /** uint8, read only, default 0xFF: the index the CIE gave the zone in its zone table at enrollment; it stays until the zone is unenrolled. Mandatory. */
                ZoneId = 0x0011,
                /** uint8 2..255, read only, default 2: how many sensitivity levels the zone offers. Optional; present together with `CurrentZoneSensitivityLevel`. */
                NumberOfZoneSensitivityLevelsSupported = 0x0012,
                /** uint8, read/write, default 0: the sensitivity level in use; higher is more sensitive, 0 is the manufacturer's default level. Optional; present together with the previous one. */
                CurrentZoneSensitivityLevel = 0x0013,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 8.2.2.1.1.1, Table 8-4: the enrollment state of the zone. */
            public enum ZoneState : byte {
                /** The zone is not enrolled with a CIE. */
                NotEnrolled = 0x00,
                /** The zone is enrolled: the CIE acts on its Zone Status Change Notifications. */
                Enrolled = 0x01,
            }

            /**
            ZCL 8.2.2.1.1.2, Table 8-5: the kind of zone. 0x8000..0xFFFE are manufacturer-specific types. The
            comment of each value gives the meaning of the Alarm1 / Alarm2 bits of `ZoneStatus` for it.
            */
            public enum ZoneType : ushort {
                /** The standard CIE. Alarm1: system alarm. */
                StandardCie = 0x0000,
                /** Alarm1: intrusion; Alarm2: presence. */
                MotionSensor = 0x000D,
                /** Alarm1: first portal opened/closed; Alarm2: second portal opened/closed. */
                ContactSwitch = 0x0015,
                /** A door or window handle; the two alarm bits together give closed (0,0), tilted (1,0) or open (1,1) (Table 8-7). */
                DoorWindowHandle = 0x0016,
                /** Alarm1: fire. */
                FireSensor = 0x0028,
                /** Alarm1: water overflow. */
                WaterSensor = 0x002A,
                /** Alarm1: carbon monoxide; Alarm2: cooking. */
                CarbonMonoxideSensor = 0x002B,
                /** Alarm1: fall or concussion; Alarm2: emergency button. */
                PersonalEmergencyDevice = 0x002C,
                /** Alarm1: movement; Alarm2: vibration. */
                VibrationMovementSensor = 0x002D,
                /** Alarm1: panic; Alarm2: emergency. */
                RemoteControl = 0x010F,
                /** Alarm1: panic; Alarm2: emergency. */
                KeyFob = 0x0115,
                /** Alarm1: panic; Alarm2: emergency. */
                Keypad = 0x021D,
                /** A standard warning device (siren and strobe). */
                StandardWarningDevice = 0x0225,
                /** Alarm1: glass breakage detected. */
                GlassBreakSensor = 0x0226,
                /** A repeater for security devices that the CIE supervises. */
                SecurityRepeater = 0x0229,
                /** No valid zone type. */
                InvalidZoneType = 0xFFFF,
            }

            /** ZCL 8.2.2.1.1.3, Table 8-6: the bits of the ZoneStatus attribute. A set bit means the condition named. */
            [Flags]
            public enum ZoneStatus : ushort {
                /** Bit 0: alarm 1 (opened or alarmed); its meaning comes from `ZoneType`. */
                Alarm1 = 0x0001,
                /** Bit 1: alarm 2 (opened or alarmed); its meaning comes from `ZoneType`. */
                Alarm2 = 0x0002,
                /** Bit 2: the device is tampered with. */
                Tamper = 0x0004,
                /** Bit 3: the battery is low. */
                Battery = 0x0008,
                /** Bit 4: the zone sends periodic notifications the CIE can use as a sign of life; the interval is set by the manufacturer (often by local regulation). */
                SupervisionNotify = 0x0010,
                /** Bit 5: the zone also reports when an alarm condition ends. */
                RestoreNotify = 0x0020,
                /** Bit 6: trouble or failure. */
                Trouble = 0x0040,
                /** Bit 7: mains (AC) fault. */
                AcMainsFault = 0x0080,
                /** Bit 8: the sensor is in test mode. */
                Test = 0x0100,
                /** Bit 9: the sensor detects a defective battery. */
                BatteryDefect = 0x0200,
            }

            /** ZCL 8.2.2.2.1, Table 8-10: the answer of the CIE to an enrollment. */
            public enum EnrollResponseCode : byte {
                /** The zone is enrolled. */
                Success = 0x00,
                /** The CIE does not know or support this zone type. */
                NotSupported = 0x01,
                /** The CIE does not let new zones enroll now. */
                NoEnrollPermit = 0x02,
                /** The zone table of the CIE is full. */
                TooManyZones = 0x03,
            }

            #region ZCL 8.2.2.3, Table 8-11: commands the zone (server) sends to the CIE.

            /** ZCL 8.2.2.3.1: sent when any bit of `ZoneStatus` changes (and periodically when supervision is on). Mandatory. */
            public class ZoneStatusChangeNotification {
                public const byte COMMAND_ID = 0x00;
                /** The current value of the ZoneStatus attribute. */
                ZoneStatus zone_status;
                /** Reserved for more status information; set to zero. */
                byte extended_status;
                /** The zone's index in the CIE zone table, or the default 0xFF when the zone has none. */
                byte zone_id;
                /** Quarter-seconds between the change and the moment the notification could be sent: lets a congested network or a sleeping zone tell how late the report is. */
                ushort delay;
            }

            /** ZCL 8.2.2.3.2: the zone asks the CIE to enroll it, right after it joins the network. Mandatory. */
            public class ZoneEnrollRequest {
                public const byte COMMAND_ID = 0x01;
                /** The current value of the ZoneType attribute. */
                ZoneType zone_type;
                /** The manufacturer code of the device, as in its node descriptor. */
                ushort manufacturer_code;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `IasZoneServer` and sends the
        commands the server receives. The enums and constants of `IasZoneServer` are also in its code (`_<@IasZoneServer>`).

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
        struct IasZoneClient : Host, _<@IasZoneServer> {

            #region ZCL 8.2.2.2, Table 8-9: commands the zone (server) receives from the CIE.

            /** ZCL 8.2.2.2.1: the CIE enrolls the zone. The zone accepts it only from `IasCieAddress`. Mandatory. */
            public class ZoneEnrollResponse {
                public const byte COMMAND_ID = 0x00;
                /** The result of the enrollment. */
                IasZoneServer.EnrollResponseCode enroll_response_code;
                /** The index of the zone in the zone table of the CIE; meaningful only on success. */
                byte zone_id;
            }

            /** ZCL 8.2.2.2.2: leave test mode and work normally; settings made meanwhile stay. The zone then notifies its status with the Test bit cleared. */
            public class InitiateNormalOperationMode {
                public const byte COMMAND_ID = 0x01;
            }

            /**
            ZCL 8.2.2.2.3: put one zone into test mode for a while (walk test of a motion sensor, a test of a
            fire or CO listener), so it can be checked or tuned in place. The zone notifies its status with the
            Test bit set, reports test events meanwhile, and returns to normal operation when the time is up.
            */
            public class InitiateTestMode {
                public const byte COMMAND_ID = 0x02;
                /** Seconds to stay in test mode. */
                byte test_mode_duration;
                /** The sensitivity level to use during the test; the zone also stores it in `CurrentZoneSensitivityLevel`. */
                byte current_zone_sensitivity_level;
            }
            #endregion
        }

        /**
        The client and the server side of the IasZone cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface IasZoneLink : Connects<IasZoneClient, IasZoneServer> {
            /** ZCL 8.2: IAS Zone. Left = the CIE (client), right = the zone (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(IasZoneClient.ZoneEnrollResponse, IasZoneClient.InitiateNormalOperationMode, IasZoneClient.InitiateTestMode)>/*ā*/]
            [____________r<(IasZoneServer.ZoneStatusChangeNotification, IasZoneServer.ZoneEnrollRequest)>/*ÿ*/]
            struct IasZoneCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class IasZoneApsDelivery : Modify<ApsDelivery>, _<(IasZoneClient.ZoneEnrollResponse, IasZoneClient.InitiateNormalOperationMode, IasZoneClient.InitiateTestMode, IasZoneServer.ZoneStatusChangeNotification, IasZoneServer.ZoneEnrollRequest)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class IasZoneZclHeader : Modify<ZclHeader>, _<(IasZoneClient.ZoneEnrollResponse, IasZoneClient.InitiateNormalOperationMode, IasZoneClient.InitiateTestMode, IasZoneServer.ZoneStatusChangeNotification, IasZoneServer.ZoneEnrollRequest)> { }
    }
}
