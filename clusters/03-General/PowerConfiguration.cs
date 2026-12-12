// Zigbee Cluster Library revision 8, 3.3 Power Configuration: the PowerConfiguration cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PowerConfigurationServer.AlarmCode'/>Ą
        <see cref='PowerConfigurationServer.Attribute'/>Ā
        <see cref='PowerConfigurationServer.BatteryAlarmMask'/>ă
        <see cref='PowerConfigurationServer.BatteryAlarmState'/>ą
        <see cref='PowerConfigurationServer.BatterySize'/>Ă
        <see cref='PowerConfigurationServer.Cluster'/>ÿ
        <see cref='PowerConfigurationServer.MainsAlarmMask'/>ā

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
        <see cref='ZclPowerConfiguration'/>ėŃǳǜĎ ǃį

        hosts
        <see cref='PowerConfigurationServer'/>ÿ
        <see cref='PowerConfigurationClient'/>Ā

        connections
        <see cref='PowerConfigurationLink'/>ÿ

        states
        <see cref='PowerConfigurationLink.PowerConfigurationCluster'/>ÿ
    */
    /**
    ZCL 3.3 Power Configuration. The two sides of the cluster are hosts: `PowerConfigurationServer` holds the attributes and answers,
    `PowerConfigurationClient` uses them; they talk over `PowerConfigurationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPowerConfiguration : ZigbeeCore {
        /**
        ZCL 3.3, cluster 0x0001: the power source of the device (mains, up to three batteries) and the
        thresholds below which it raises alarms (through the Alarms cluster). No commands.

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
        struct PowerConfigurationServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0001;
            }

            /**
            ZCL 3.3.2.2, Tables 3-17..3-22: the server attributes, in attribute sets: mains information 0x000x,
            mains settings 0x001x, battery source 1 information 0x002x and settings 0x003x, source 2 0x004x and
            0x005x, source 3 0x006x and 0x007x (the sets of sources 2 and 3 repeat those of source 1 at +0x20
            and +0x40).
            */
            public enum Attribute : ushort {
                /** ZCL 3.3.2.2.1.1, uint16, read only: the RMS mains voltage, in units of 100 mV. */
                MainsVoltage = 0x0000,
                /** ZCL 3.3.2.2.1.2, uint8, read only: half the mains frequency in Hz; 0 for DC or too low, 0xFE too high to measure, 0xFF unknown. */
                MainsFrequency = 0x0001,
                /** ZCL 3.3.2.2.2.1, map8 (`MainsAlarmMask`), read/write, default 0: which mains alarms are raised. */
                MainsAlarmMask = 0x0010,
                /** ZCL 3.3.2.2.2.2, uint16, read/write: the mains voltage, in units of 100 mV, below which (for the dwell trip point) it is too low. */
                MainsVoltageMinThreshold = 0x0011,
                /** ZCL 3.3.2.2.2.3, uint16, read/write: the mains voltage, in units of 100 mV, above which (for the dwell trip point) it is too high. */
                MainsVoltageMaxThreshold = 0x0012,
                /** ZCL 3.3.2.2.2.4, uint16, read/write, default 0: how long, in seconds, the mains voltage must stay out of range before the alarm; 0xFFFF disables the alarm. */
                MainsVoltageDwellTripPoint = 0x0013,
                /** ZCL 3.3.2.2.3.1, uint8, read only: the battery voltage, in units of 100 mV; 0xFF unknown. */
                BatteryVoltage = 0x0020,
                /** ZCL 3.3.2.2.3.2, uint8, read only, reportable: the remaining charge in half percent: 0 empty, 200 full, 0xFF unknown. */
                BatteryPercentageRemaining = 0x0021,
                /** ZCL 3.3.2.2.4.1, string of up to 16 characters, read/write: the battery manufacturer. */
                BatteryManufacturer = 0x0030,
                /** ZCL 3.3.2.2.4.2, enum8 (`BatterySize`), read/write, default 0xFF: the battery type. */
                BatterySize = 0x0031,
                /** ZCL 3.3.2.2.4.3, uint16, read/write: the capacity of one battery, in units of 10 mAh. */
                BatteryAHrRating = 0x0032,
                /** ZCL 3.3.2.2.4.4, uint8, read/write: the number of battery cells. */
                BatteryQuantity = 0x0033,
                /** ZCL 3.3.2.2.4.5, uint8, read/write: the rated voltage of one battery, in units of 100 mV. */
                BatteryRatedVoltage = 0x0034,
                /** ZCL 3.3.2.2.4.6, map8 (`BatteryAlarmMask`), read/write, default 0: which battery alarms are raised. */
                BatteryAlarmMask = 0x0035,
                /** ZCL 3.3.2.2.4.7, uint8, read/write, default 0: the voltage, in units of 100 mV, below which the battery cannot run the device (alarm code 0x10). */
                BatteryVoltageMinThreshold = 0x0036,
                /** ZCL 3.3.2.2.4.8, uint8, read/write: first warning voltage, in units of 100 mV (alarm code 0x11). */
                BatteryVoltageThreshold1 = 0x0037,
                /** ZCL 3.3.2.2.4.8, uint8, read/write: second warning voltage (alarm code 0x12). */
                BatteryVoltageThreshold2 = 0x0038,
                /** ZCL 3.3.2.2.4.8, uint8, read/write: third warning voltage (alarm code 0x13). */
                BatteryVoltageThreshold3 = 0x0039,
                /** ZCL 3.3.2.2.4.9, uint8, read/write: the remaining charge, in half percent, below which the battery is too low (alarm code 0x10). */
                BatteryPercentageMinThreshold = 0x003A,
                /** ZCL 3.3.2.2.4.10, uint8, read/write: first warning charge, in half percent (alarm code 0x11). */
                BatteryPercentageThreshold1 = 0x003B,
                /** ZCL 3.3.2.2.4.10, uint8, read/write: second warning charge (alarm code 0x12). */
                BatteryPercentageThreshold2 = 0x003C,
                /** ZCL 3.3.2.2.4.10, uint8, read/write: third warning charge (alarm code 0x13). */
                BatteryPercentageThreshold3 = 0x003D,
                /** ZCL 3.3.2.2.4.11, map32 (`BatteryAlarmState`), read only, reportable: which battery alarm conditions are active now. */
                BatteryAlarmState = 0x003E,
                /** ZCL 3.3.2.2.5: BatteryVoltage of battery source 2. */
                Battery2Voltage = 0x0040,
                /** ZCL 3.3.2.2.5: BatteryPercentageRemaining of battery source 2. */
                Battery2PercentageRemaining = 0x0041,
                /** ZCL 3.3.2.2.6: BatteryManufacturer of battery source 2. */
                Battery2Manufacturer = 0x0050,
                /** ZCL 3.3.2.2.6: BatterySize of battery source 2. */
                Battery2Size = 0x0051,
                /** ZCL 3.3.2.2.6: BatteryAHrRating of battery source 2. */
                Battery2AHrRating = 0x0052,
                /** ZCL 3.3.2.2.6: BatteryQuantity of battery source 2. */
                Battery2Quantity = 0x0053,
                /** ZCL 3.3.2.2.6: BatteryRatedVoltage of battery source 2. */
                Battery2RatedVoltage = 0x0054,
                /** ZCL 3.3.2.2.6: BatteryAlarmMask of battery source 2. */
                Battery2AlarmMask = 0x0055,
                /** ZCL 3.3.2.2.6: BatteryVoltageMinThreshold of battery source 2 (alarm code 0x20). */
                Battery2VoltageMinThreshold = 0x0056,
                /** ZCL 3.3.2.2.6: BatteryVoltageThreshold1 of battery source 2 (alarm code 0x21). */
                Battery2VoltageThreshold1 = 0x0057,
                /** ZCL 3.3.2.2.6: BatteryVoltageThreshold2 of battery source 2 (alarm code 0x22). */
                Battery2VoltageThreshold2 = 0x0058,
                /** ZCL 3.3.2.2.6: BatteryVoltageThreshold3 of battery source 2 (alarm code 0x23). */
                Battery2VoltageThreshold3 = 0x0059,
                /** ZCL 3.3.2.2.6: BatteryPercentageMinThreshold of battery source 2. */
                Battery2PercentageMinThreshold = 0x005A,
                /** ZCL 3.3.2.2.6: BatteryPercentageThreshold1 of battery source 2. */
                Battery2PercentageThreshold1 = 0x005B,
                /** ZCL 3.3.2.2.6: BatteryPercentageThreshold2 of battery source 2. */
                Battery2PercentageThreshold2 = 0x005C,
                /** ZCL 3.3.2.2.6: BatteryPercentageThreshold3 of battery source 2. */
                Battery2PercentageThreshold3 = 0x005D,
                /** ZCL 3.3.2.2.6: BatteryAlarmState of battery source 2. */
                Battery2AlarmState = 0x005E,
                /** ZCL 3.3.2.2.7: BatteryVoltage of battery source 3. */
                Battery3Voltage = 0x0060,
                /** ZCL 3.3.2.2.7: BatteryPercentageRemaining of battery source 3. */
                Battery3PercentageRemaining = 0x0061,
                /** ZCL 3.3.2.2.8: BatteryManufacturer of battery source 3. */
                Battery3Manufacturer = 0x0070,
                /** ZCL 3.3.2.2.8: BatterySize of battery source 3. */
                Battery3Size = 0x0071,
                /** ZCL 3.3.2.2.8: BatteryAHrRating of battery source 3. */
                Battery3AHrRating = 0x0072,
                /** ZCL 3.3.2.2.8: BatteryQuantity of battery source 3. */
                Battery3Quantity = 0x0073,
                /** ZCL 3.3.2.2.8: BatteryRatedVoltage of battery source 3. */
                Battery3RatedVoltage = 0x0074,
                /** ZCL 3.3.2.2.8: BatteryAlarmMask of battery source 3. */
                Battery3AlarmMask = 0x0075,
                /** ZCL 3.3.2.2.8: BatteryVoltageMinThreshold of battery source 3 (alarm code 0x30). */
                Battery3VoltageMinThreshold = 0x0076,
                /** ZCL 3.3.2.2.8: BatteryVoltageThreshold1 of battery source 3 (alarm code 0x31). */
                Battery3VoltageThreshold1 = 0x0077,
                /** ZCL 3.3.2.2.8: BatteryVoltageThreshold2 of battery source 3 (alarm code 0x32). */
                Battery3VoltageThreshold2 = 0x0078,
                /** ZCL 3.3.2.2.8: BatteryVoltageThreshold3 of battery source 3 (alarm code 0x33). */
                Battery3VoltageThreshold3 = 0x0079,
                /** ZCL 3.3.2.2.8: BatteryPercentageMinThreshold of battery source 3. */
                Battery3PercentageMinThreshold = 0x007A,
                /** ZCL 3.3.2.2.8: BatteryPercentageThreshold1 of battery source 3. */
                Battery3PercentageThreshold1 = 0x007B,
                /** ZCL 3.3.2.2.8: BatteryPercentageThreshold2 of battery source 3. */
                Battery3PercentageThreshold2 = 0x007C,
                /** ZCL 3.3.2.2.8: BatteryPercentageThreshold3 of battery source 3. */
                Battery3PercentageThreshold3 = 0x007D,
                /** ZCL 3.3.2.2.8: BatteryAlarmState of battery source 3. */
                Battery3AlarmState = 0x007E,
            }

            /** ZCL 3.3.2.2.2.1, Table 3-20: the bits of MainsAlarmMask. */
            [Flags]
            public enum MainsAlarmMask : byte {
                /** Bit 0: mains voltage too low (alarm code 0x00). */
                MainsVoltageTooLow = 0x01,
                /** Bit 1: mains voltage too high (alarm code 0x01). */
                MainsVoltageTooHigh = 0x02,
                /** Bit 2: mains power supply lost or unavailable: the device runs on battery (alarm code 0x3A). */
                MainsPowerSupplyLost = 0x04,
            }

            /** ZCL 3.3.2.2.4.2, Table 3-23: the values of BatterySize. */
            public enum BatterySize : byte {
                /** No battery. */ NoBattery = 0x00,
                /** Built in. */ BuiltIn = 0x01,
                /** Other. */ Other = 0x02,
                /** AA. */ Aa = 0x03,
                /** AAA. */ Aaa = 0x04,
                /** C. */ C = 0x05,
                /** D. */ D = 0x06,
                /** CR2 (IEC CR17355, ANSI 5046LC). */ Cr2 = 0x07,
                /** CR123A (IEC CR17345, ANSI 5018LC). */ Cr123a = 0x08,
                /** Unknown. */ Unknown = 0xFF,
            }

            /** ZCL 3.3.2.2.4.6, Table 3-24: the bits of BatteryAlarmMask. */
            [Flags]
            public enum BatteryAlarmMask : byte {
                /** Bit 0: battery too low to run the device (the min threshold). */
                BatteryTooLow = 0x01,
                /** Bit 1: alarm 1 (threshold 1). */
                BatteryAlarm1 = 0x02,
                /** Bit 2: alarm 2 (threshold 2). */
                BatteryAlarm2 = 0x04,
                /** Bit 3: alarm 3 (threshold 3). */
                BatteryAlarm3 = 0x08,
            }

            /** ZCL 3.3.2.2.2 and Table 3-25: the alarm codes this cluster puts in an alarm of the Alarms cluster. */
            public enum AlarmCode : byte {
                /** ZCL 3.3.2.2.2.2: mains voltage below MainsVoltageMinThreshold for the dwell trip point. */
                MainsVoltageTooLow = 0x00,
                /** ZCL 3.3.2.2.2.3: mains voltage above MainsVoltageMaxThreshold for the dwell trip point. */
                MainsVoltageTooHigh = 0x01,
                /** Battery source 1 reached its min threshold (voltage or percentage). */
                Battery1MinThreshold = 0x10,
                /** Battery source 1 reached threshold 1. */
                Battery1Threshold1 = 0x11,
                /** Battery source 1 reached threshold 2. */
                Battery1Threshold2 = 0x12,
                /** Battery source 1 reached threshold 3. */
                Battery1Threshold3 = 0x13,
                /** Battery source 2 reached its min threshold. */
                Battery2MinThreshold = 0x20,
                /** Battery source 2 reached threshold 1. */
                Battery2Threshold1 = 0x21,
                /** Battery source 2 reached threshold 2. */
                Battery2Threshold2 = 0x22,
                /** Battery source 2 reached threshold 3. */
                Battery2Threshold3 = 0x23,
                /** Battery source 3 reached its min threshold. */
                Battery3MinThreshold = 0x30,
                /** Battery source 3 reached threshold 1. */
                Battery3Threshold1 = 0x31,
                /** Battery source 3 reached threshold 2. */
                Battery3Threshold2 = 0x32,
                /** Battery source 3 reached threshold 3. */
                Battery3Threshold3 = 0x33,
                /** Mains power lost: the device runs on its battery. */
                MainsPowerLostOnBattery = 0x3A,
                /** No alarm is raised. */
                NoAlarm = 0xFF,
            }

            /** ZCL 3.3.2.2.4.11, Table 3-26: the bits of BatteryAlarmState, one per active alarm condition. */
            [Flags]
            public enum BatteryAlarmState : uint {
                /** Bit 0: source 1 below its min threshold. */
                Battery1MinThreshold = 0x0000_0001,
                /** Bit 1: source 1 below threshold 1. */
                Battery1Threshold1 = 0x0000_0002,
                /** Bit 2: source 1 below threshold 2. */
                Battery1Threshold2 = 0x0000_0004,
                /** Bit 3: source 1 below threshold 3. */
                Battery1Threshold3 = 0x0000_0008,
                /** Bit 10: source 2 below its min threshold. */
                Battery2MinThreshold = 0x0000_0400,
                /** Bit 11: source 2 below threshold 1. */
                Battery2Threshold1 = 0x0000_0800,
                /** Bit 12: source 2 below threshold 2. */
                Battery2Threshold2 = 0x0000_1000,
                /** Bit 13: source 2 below threshold 3. */
                Battery2Threshold3 = 0x0000_2000,
                /** Bit 20: source 3 below its min threshold. */
                Battery3MinThreshold = 0x0010_0000,
                /** Bit 21: source 3 below threshold 1. */
                Battery3Threshold1 = 0x0020_0000,
                /** Bit 22: source 3 below threshold 2. */
                Battery3Threshold2 = 0x0040_0000,
                /** Bit 23: source 3 below threshold 3. */
                Battery3Threshold3 = 0x0080_0000,
                /** Bit 30: mains power lost, the device runs on battery. */
                MainsPowerLost = 0x4000_0000,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PowerConfigurationServer` and sends the
        commands the server receives. The enums and constants of `PowerConfigurationServer` are also in its code (`_<@PowerConfigurationServer>`).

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
        struct PowerConfigurationClient : Host, _<@PowerConfigurationServer> {
        }

        /**
        The client and the server side of the PowerConfiguration cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PowerConfigurationLink : Connects<PowerConfigurationClient, PowerConfigurationServer> {
            /** The cluster has no commands of its own: its attributes are read, written and reported with the general commands. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            struct PowerConfigurationCluster { }
        }
    }
}
