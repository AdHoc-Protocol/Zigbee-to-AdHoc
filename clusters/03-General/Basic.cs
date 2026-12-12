// Zigbee Cluster Library revision 8, 3.2 Basic: the Basic cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='BasicClient.ResetToFactoryDefaults'/>ÿ    29
        <see cref='BasicServer.AlarmMask'/>ć
        <see cref='BasicServer.Attribute'/>ā
        <see cref='BasicServer.Cluster'/>Ā
        <see cref='BasicServer.DisableLocalConfig'/>Ĉ
        <see cref='BasicServer.GenericDeviceClass'/>ă
        <see cref='BasicServer.GenericDeviceType'/>Ą
        <see cref='BasicServer.PhysicalEnvironment'/>Ć
        <see cref='BasicServer.PowerSource'/>Ă
        <see cref='BasicServer.ProductCodeType'/>ą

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
        <see cref='ZclBasic'/>ƍłǳǜĎ ƯĮ

        hosts
        <see cref='BasicServer'/>ÿ
        <see cref='BasicClient'/>Ā

        connections
        <see cref='BasicLink'/>ÿ

        states
        <see cref='BasicLink.BasicCluster'/>ÿ
    */
    /**
    ZCL 3.2 Basic. The two sides of the cluster are hosts: `BasicServer` holds the attributes and answers,
    `BasicClient` uses them; they talk over `BasicLink`. A device takes this project and runs the side it has.
    */
    public interface ZclBasic : ZigbeeCore {
        /**
        ZCL 3.2, cluster 0x0000: basic facts about a device (versions, manufacturer, model, power source) and
        the switch that enables or disables it. Every endpoint with application clusters has one.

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
        struct BasicServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0000;
            }

            /** ZCL 3.2.2.2, Table 3-7: the server attributes. */
            public enum Attribute : ushort {
                /** ZCL 3.2.2.2.1, uint8, read only, mandatory: the revision of chapter 2 of the Cluster Library the device follows; 8 for this revision. */
                ZclVersion = 0x0000,
                /** ZCL 3.2.2.2.2, uint8, read only, default 0: the version of the application software, manufacturer defined. */
                ApplicationVersion = 0x0001,
                /** ZCL 3.2.2.2.3, uint8, read only, default 0: the version of the stack implementation, manufacturer defined. */
                StackVersion = 0x0002,
                /** ZCL 3.2.2.2.4, uint8, read only, default 0: the version of the hardware, manufacturer defined. */
                HwVersion = 0x0003,
                /** ZCL 3.2.2.2.5, string of up to 32 characters, read only: the name of the manufacturer. */
                ManufacturerName = 0x0004,
                /** ZCL 3.2.2.2.6, string of up to 32 characters, read only: the model identifier the manufacturer assigned. */
                ModelIdentifier = 0x0005,
                /** ZCL 3.2.2.2.7, string of up to 16 characters, read only: the manufacturing date as YYYYMMDD, then up to 8 characters of manufacturer information. */
                DateCode = 0x0006,
                /** ZCL 3.2.2.2.8, enum8 (`PowerSource`), read only, mandatory: the power source(s) of the device. */
                PowerSource = 0x0007,
                /** ZCL 3.2.2.2.9, enum8 (`GenericDeviceClass`), read only, default 0xFF: the field of application of GenericDeviceType. */
                GenericDeviceClass = 0x0008,
                /** ZCL 3.2.2.2.10, enum8 (`GenericDeviceType`), read only, default 0xFF: what the device is, so a user interface can show an icon. */
                GenericDeviceType = 0x0009,
                /** ZCL 3.2.2.2.11, octstr, read only: a product code: one octet of `ProductCodeType`, then the code itself. */
                ProductCode = 0x000A,
                /** ZCL 3.2.2.2.12, string, read only: a link to a web page about the product, without the scheme prefix. */
                ProductUrl = 0x000B,
                /** ZCL 3.2.2.2.13, string, read only: human readable versions of the firmware parts of the device, vendor specific. */
                ManufacturerVersionDetails = 0x000C,
                /** ZCL 3.2.2.2.14, string, read only: the serial number. */
                SerialNumber = 0x000D,
                /** ZCL 3.2.2.2.15, string, read only: the product label, as printed on the device. */
                ProductLabel = 0x000E,
                /** ZCL 3.2.2.2.16, string of up to 16 characters, read/write: where the device is, set during commissioning. */
                LocationDescription = 0x0010,
                /** ZCL 3.2.2.2.17, enum8 (`PhysicalEnvironment`), read/write, default 0: the kind of place the device works in. */
                PhysicalEnvironment = 0x0011,
                /** ZCL 3.2.2.2.18, bool, read/write, default 1: false disables the device; it then answers only to attribute reads and writes on this cluster. */
                DeviceEnabled = 0x0012,
                /** ZCL 3.2.2.2.19, map8 (`AlarmMask`), read/write, default 0: which general alarms the device raises. */
                AlarmMask = 0x0013,
                /** ZCL 3.2.2.2.20, map8 (`DisableLocalConfig`), read/write, default 0: which local (button) configuration functions are disabled. */
                DisableLocalConfig = 0x0014,
                /** ZCL 3.2.2.2.21, string of up to 16 characters, read only: the software build identifier, manufacturer specific. */
                SwBuildId = 0x4000,
            }

            /** ZCL 3.2.2.2.8, Table 3-8: the values of PowerSource. Bits 0-6 name the primary source; bit 7 is set when a battery backs it up. */
            public enum PowerSource : byte {
                /** Unknown. */
                Unknown = 0x00,
                /** Mains, single phase. */
                MainsSinglePhase = 0x01,
                /** Mains, three phases. */
                MainsThreePhase = 0x02,
                /** Battery. */
                Battery = 0x03,
                /** DC source. */
                DcSource = 0x04,
                /** Emergency mains, always powered. */
                EmergencyMainsConstantlyPowered = 0x05,
                /** Emergency mains with a transfer switch. */
                EmergencyMainsAndTransferSwitch = 0x06,
                /** Bit 7 alone: unknown primary source with a battery backup. */
                UnknownWithBatteryBackup = 0x80,
                /** Mains, single phase, with a battery backup. */
                MainsSinglePhaseWithBatteryBackup = 0x81,
                /** Mains, three phases, with a battery backup. */
                MainsThreePhaseWithBatteryBackup = 0x82,
                /** Battery, with a battery backup. */
                BatteryWithBatteryBackup = 0x83,
                /** DC source, with a battery backup. */
                DcSourceWithBatteryBackup = 0x84,
                /** Emergency mains, always powered, with a battery backup. */
                EmergencyMainsConstantlyPoweredWithBatteryBackup = 0x85,
                /** Emergency mains with a transfer switch and a battery backup. */
                EmergencyMainsAndTransferSwitchWithBatteryBackup = 0x86,
            }

            /** ZCL 3.2.2.2.9, Table 3-9: the values of GenericDeviceClass. */
            public enum GenericDeviceClass : byte {
                /** Lighting: GenericDeviceType takes the values of `GenericDeviceType`. */
                Lighting = 0x00,
                /** Not set. */
                Unspecified = 0xFF,
            }

            /** ZCL 3.2.2.2.10, Table 3-10: the values of GenericDeviceType for the lighting class. */
            public enum GenericDeviceType : byte {
                /** Incandescent lamp. */ Incandescent = 0x00,
                /** Halogen spotlight. */ SpotlightHalogen = 0x01,
                /** Halogen bulb. */ HalogenBulb = 0x02,
                /** Compact fluorescent lamp. */ Cfl = 0x03,
                /** Linear fluorescent lamp. */ LinearFluorescent = 0x04,
                /** LED bulb. */ LedBulb = 0x05,
                /** LED spotlight. */ SpotlightLed = 0x06,
                /** LED strip. */ LedStrip = 0x07,
                /** LED tube. */ LedTube = 0x08,
                /** Generic indoor luminaire or light fixture. */ GenericIndoorLuminaire = 0x09,
                /** Generic outdoor luminaire or light fixture. */ GenericOutdoorLuminaire = 0x0A,
                /** Pendant luminaire. */ PendantLuminaire = 0x0B,
                /** Floor standing luminaire. */ FloorStandingLuminaire = 0x0C,
                /** Generic controller, a remote control for example. */ GenericController = 0xE0,
                /** Wall switch. */ WallSwitch = 0xE1,
                /** Portable remote controller. */ PortableRemoteController = 0xE2,
                /** Motion or light sensor. */ MotionOrLightSensor = 0xE3,
                /** Generic actuator. */ GenericActuator = 0xF0,
                /** Wall socket. */ WallSocket = 0xF1,
                /** Gateway or bridge. */ GatewayBridge = 0xF2,
                /** Plug-in unit. */ PlugInUnit = 0xF3,
                /** Retrofit actuator. */ RetrofitActuator = 0xF4,
                /** No proper category. */ Unspecified = 0xFF,
            }

            /** ZCL 3.2.2.2.11, Table 3-11: the first octet of ProductCode, the kind of code that follows. */
            public enum ProductCodeType : byte {
                /** A code the manufacturer defines. */ ManufacturerDefined = 0x00,
                /** International article number (EAN). */ Ean = 0x01,
                /** Global trade item number (GTIN). */ Gtin = 0x02,
                /** Universal product code (UPC). */ Upc = 0x03,
                /** Stock keeping unit (SKU). */ Sku = 0x04,
            }

            /** ZCL 3.2.2.2.17, Table 3-12: the values of PhysicalEnvironment, the kind of room or place of the device. */
            public enum PhysicalEnvironment : byte {
                /** Not specified. */ Unspecified = 0x00,
                /** Deprecated for profile 0x0104: under the Smart Energy profile (0x0109) a mirror (now `Mirror`), under any other profile an atrium (now `Atrium`). */
                MirrorOrAtriumLegacy = 0x01,
                /** Bar. */ Bar = 0x02,
                /** Courtyard. */ Courtyard = 0x03,
                /** Bathroom. */ Bathroom = 0x04,
                /** Bedroom. */ Bedroom = 0x05,
                /** Billiard room. */ BilliardRoom = 0x06,
                /** Utility room. */ UtilityRoom = 0x07,
                /** Cellar. */ Cellar = 0x08,
                /** Storage closet. */ StorageCloset = 0x09,
                /** Theater. */ Theater = 0x0A,
                /** Office. */ Office = 0x0B,
                /** Deck. */ Deck = 0x0C,
                /** Den. */ Den = 0x0D,
                /** Dining room. */ DiningRoom = 0x0E,
                /** Electrical room. */ ElectricalRoom = 0x0F,
                /** Elevator. */ Elevator = 0x10,
                /** Entry. */ Entry = 0x11,
                /** Family room. */ FamilyRoom = 0x12,
                /** Main floor. */ MainFloor = 0x13,
                /** Upstairs. */ Upstairs = 0x14,
                /** Downstairs. */ Downstairs = 0x15,
                /** Basement or lower level. */ Basement = 0x16,
                /** Gallery. */ Gallery = 0x17,
                /** Game room. */ GameRoom = 0x18,
                /** Garage. */ Garage = 0x19,
                /** Gym. */ Gym = 0x1A,
                /** Hallway. */ Hallway = 0x1B,
                /** House. */ House = 0x1C,
                /** Kitchen. */ Kitchen = 0x1D,
                /** Laundry room. */ LaundryRoom = 0x1E,
                /** Library. */ Library = 0x1F,
                /** Master bedroom. */ MasterBedroom = 0x20,
                /** Mud room, a small room for coats and boots. */ MudRoom = 0x21,
                /** Nursery. */ Nursery = 0x22,
                /** Pantry. */ Pantry = 0x23,
                /** Office (a second code for it). */ SecondOffice = 0x24,
                /** Outside. */ Outside = 0x25,
                /** Pool. */ Pool = 0x26,
                /** Porch. */ Porch = 0x27,
                /** Sewing room. */ SewingRoom = 0x28,
                /** Sitting room. */ SittingRoom = 0x29,
                /** Stairway. */ Stairway = 0x2A,
                /** Yard. */ Yard = 0x2B,
                /** Attic. */ Attic = 0x2C,
                /** Hot tub. */ HotTub = 0x2D,
                /** Living room. */ LivingRoom = 0x2E,
                /** Sauna. */ Sauna = 0x2F,
                /** Shop or workshop. */ Workshop = 0x30,
                /** Guest bedroom. */ GuestBedroom = 0x31,
                /** Guest bath. */ GuestBath = 0x32,
                /** Powder room (half bath). */ PowderRoom = 0x33,
                /** Back yard. */ BackYard = 0x34,
                /** Front yard. */ FrontYard = 0x35,
                /** Patio. */ Patio = 0x36,
                /** Driveway. */ Driveway = 0x37,
                /** Sun room. */ SunRoom = 0x38,
                /** Living room (a second code for it). */ SecondLivingRoom = 0x39,
                /** Spa. */ Spa = 0x3A,
                /** Whirlpool. */ Whirlpool = 0x3B,
                /** Shed. */ Shed = 0x3C,
                /** Equipment storage. */ EquipmentStorage = 0x3D,
                /** Hobby or craft room. */ CraftRoom = 0x3E,
                /** Fountain. */ Fountain = 0x3F,
                /** Pond. */ Pond = 0x40,
                /** Reception room. */ ReceptionRoom = 0x41,
                /** Breakfast room. */ BreakfastRoom = 0x42,
                /** Nook. */ Nook = 0x43,
                /** Garden. */ Garden = 0x44,
                /** Balcony. */ Balcony = 0x45,
                /** Panic room. */ PanicRoom = 0x46,
                /** Terrace. */ Terrace = 0x47,
                /** Roof. */ Roof = 0x48,
                /** Toilet. */ Toilet = 0x49,
                /** Main toilet. */ ToiletMain = 0x4A,
                /** Outside toilet. */ OutsideToilet = 0x4B,
                /** Shower room. */ ShowerRoom = 0x4C,
                /** Study. */ Study = 0x4D,
                /** Front garden. */ FrontGarden = 0x4E,
                /** Back garden. */ BackGarden = 0x4F,
                /** Kettle. */ Kettle = 0x50,
                /** Television. */ Television = 0x51,
                /** Stove. */ Stove = 0x52,
                /** Microwave. */ Microwave = 0x53,
                /** Toaster. */ Toaster = 0x54,
                /** Vacuum. */ Vacuum = 0x55,
                /** Appliance. */ Appliance = 0x56,
                /** Front door. */ FrontDoor = 0x57,
                /** Back door. */ BackDoor = 0x58,
                /** Fridge door. */ FridgeDoor = 0x59,
                /** Medication cabinet door. */ MedicationCabinetDoor = 0x60,
                /** Wardrobe door. */ WardrobeDoor = 0x61,
                /** Front cupboard door. */ FrontCupboardDoor = 0x62,
                /** Other door. */ OtherDoor = 0x63,
                /** Waiting room. */ WaitingRoom = 0x64,
                /** Triage room. */ TriageRoom = 0x65,
                /** Doctor's office. */ DoctorsOffice = 0x66,
                /** Patient's private room. */ PatientsPrivateRoom = 0x67,
                /** Consultation room. */ ConsultationRoom = 0x68,
                /** Nurse station. */ NurseStation = 0x69,
                /** Ward. */ Ward = 0x6A,
                /** Corridor. */ Corridor = 0x6B,
                /** Operating theatre. */ OperatingTheatre = 0x6C,
                /** Dental surgery room. */ DentalSurgeryRoom = 0x6D,
                /** Medical imaging room. */ MedicalImagingRoom = 0x6E,
                /** Decontamination room. */ DecontaminationRoom = 0x6F,
                /** Atrium. */ Atrium = 0x70,
                /** Mirror (Smart Energy). */ Mirror = 0x71,
                /** Unknown environment. */ UnknownEnvironment = 0xFF,
            }

            /** ZCL 3.2.2.2.19, Table 3-14: the bits of AlarmMask. A set bit enables the alarm. */
            [Flags]
            public enum AlarmMask : byte {
                /** Bit 0: general hardware fault. */
                GeneralHardwareFault = 0x01,
                /** Bit 1: general software fault. */
                GeneralSoftwareFault = 0x02,
            }

            /** ZCL 3.2.2.2.20, Table 3-15: the bits of DisableLocalConfig. */
            [Flags]
            public enum DisableLocalConfig : byte {
                /** Bit 0: the local reset to factory defaults is disabled. */
                ResetDisabled = 0x01,
                /** Bit 1: local device configuration is disabled. */
                DeviceConfigurationDisabled = 0x02,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `BasicServer` and sends the
        commands the server receives. The enums and constants of `BasicServer` are also in its code (`_<@BasicServer>`).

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
        struct BasicClient : Host, _<@BasicServer> {

            /**
            ZCL 3.2.2.3.1, command 0x00 (client to server): resets every attribute of every cluster on the
            endpoint to its factory default. Network settings, bindings, groups and other persistent data stay.
            */
            public class ResetToFactoryDefaults {
                public const byte COMMAND_ID = 0x00;
            }
        }

        /**
        The client and the server side of the Basic cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface BasicLink : Connects<BasicClient, BasicServer> {
            /** ZCL 3.2: the Basic cluster; the client sends Reset to Factory Defaults. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<BasicClient.ResetToFactoryDefaults>/*Ā*/]
            struct BasicCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class BasicApsDelivery : Modify<ApsDelivery>, _<BasicClient.ResetToFactoryDefaults> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class BasicZclHeader : Modify<ZclHeader>, _<BasicClient.ResetToFactoryDefaults> { }
    }
}
