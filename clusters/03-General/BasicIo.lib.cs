// Zigbee Cluster Library revision 8: BasicIo, value sets several clusters share. A library: it has no host;
// the clusters that use it extend it. See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ApplicationGroup'/>Ą
        <see cref='ApplicationType'/>ă
        <see cref='BacnetEventState'/>ą
        <see cref='BacnetEventTransitions'/>ć
        <see cref='BacnetLimitEnable'/>Ĉ
        <see cref='BacnetNotifyType'/>Ć
        <see cref='BasicIoAttribute'/>ÿ
        <see cref='Polarity'/>Ă
        <see cref='Reliability'/>ā
        <see cref='StatusFlags'/>Ā
    */
    /** project
        <see cref='ZclBasicIo'/>ŸłǳǜĎ ƅĮ
    */
    /**
    ZCL 3.14 and 9.4: the attributes and value sets the Analog, Binary and Multistate Input, Output and Value
    clusters share, with the BACnet value sets of their extended attribute sets.
    */
    public interface ZclBasicIo : ZigbeeCore {

        /**
        ZCL 3.14.11: the attribute identifiers shared by the nine Input, Output and Value clusters (Analog,
        Binary, Multistate), taken from BACnet objects. Each cluster supports the subset its own table lists.
        */
        public enum BasicIoAttribute : ushort {
            /** ZCL 3.14.11.12, string, read/write: the text of the active state of a binary value. */
            ActiveText = 0x0004,
            /** ZCL 3.14.11.18, array of strings, read/write: a text for each state of a multistate value. */
            StateText = 0x000E,
            /** ZCL 3.14.11.4, string, read/write: a description of the value or of the physical device. */
            Description = 0x001C,
            /** ZCL 3.14.11.13, string, read/write: the text of the inactive state of a binary value. */
            InactiveText = 0x002E,
            /** ZCL 3.14.11.5, single, read/write: the highest reliable PresentValue. */
            MaxPresentValue = 0x0041,
            /** ZCL 3.14.11.14, uint32, read/write: the shortest time, in seconds, a binary output stays inactive once it became so. */
            MinimumOffTime = 0x0042,
            /** ZCL 3.14.11.15, uint32, read/write: the shortest time, in seconds, a binary output stays active once it became so. */
            MinimumOnTime = 0x0043,
            /** ZCL 3.14.11.8, single, read/write: the lowest reliable PresentValue. */
            MinPresentValue = 0x0045,
            /** ZCL 3.14.11.17, uint16 1..0xFFFF, read/write: the number of states of a multistate value. */
            NumberOfStates = 0x004A,
            /** ZCL 3.14.11.1, bool, read/write, mandatory, default false: true detaches PresentValue from the physical point, so it can be written for tests. */
            OutOfService = 0x0051,
            /** ZCL 3.14.11.16, enum8 (`Polarity`), read only: how the physical state maps to a binary PresentValue. */
            Polarity = 0x0054,
            /** ZCL 3.14.11.2, mandatory, reportable: the value: single (analog), bool (binary) or uint16 (multistate). */
            PresentValue = 0x0055,
            /** ZCL 3.14.11.6, array of 16 structures (bool valid, value), read/write: the commanded values by priority, 1 the highest; outputs and values only. */
            PriorityArray = 0x0057,
            /** ZCL 3.14.11.9, enum8 (`Reliability`), read/write, default 0: whether PresentValue is reliable and, if not, why. */
            Reliability = 0x0067,
            /** ZCL 3.14.11.7, read/write: the value PresentValue takes when every entry of PriorityArray is released. */
            RelinquishDefault = 0x0068,
            /** ZCL 3.14.11.11, single, read/write: the smallest change of an analog PresentValue that the device can tell. */
            Resolution = 0x006A,
            /** ZCL 3.14.11.3, map8 (`StatusFlags`), read only, reportable, mandatory: the general health of the value. */
            StatusFlags = 0x006F,
            /** ZCL 3.14.11.10, enum16, read only (a vendor may allow writes): the unit of an analog PresentValue, a BACnet engineering unit (Clause 21 of BACnet) 0x0000..0x00FE, 0x00FF other, 0x0100..0xFFFF proprietary. */
            EngineeringUnits = 0x0075,
            /** ZCL 3.14.11.19, uint32 (`ApplicationType`), read only: what the cluster is used for. */
            ApplicationType = 0x0100,
        }

        /** ZCL 3.14.11.3: the bits of StatusFlags. */
        [Flags]
        public enum StatusFlags : byte {
            /** Bit 0, IN ALARM: an event state other than normal (only when a cluster with an event state is on the endpoint). */
            InAlarm = 0x01,
            /** Bit 1, FAULT: Reliability is present and is not NoFaultDetected. */
            Fault = 0x02,
            /** Bit 2, OVERRIDDEN: something local to the device overrides the value or the physical point. */
            Overridden = 0x04,
            /** Bit 3, OUT OF SERVICE: OutOfService is true. */
            OutOfService = 0x08,
        }

        /** ZCL 3.14.11.9: the values of Reliability. */
        public enum Reliability : byte {
            /** No fault detected. */
            NoFaultDetected = 0,
            /** No sensor (input clusters only). */
            NoSensor = 1,
            /** Over range. */
            OverRange = 2,
            /** Under range. */
            UnderRange = 3,
            /** Open loop. */
            OpenLoop = 4,
            /** Shorted loop. */
            ShortedLoop = 5,
            /** No output (input clusters only). */
            NoOutput = 6,
            /** Unreliable for another reason. */
            UnreliableOther = 7,
            /** Process error. */
            ProcessError = 8,
            /** Multi-state fault (multistate clusters only). */
            MultiStateFault = 9,
            /** Configuration error. */
            ConfigurationError = 10,
        }

        /** ZCL 3.14.11.16: the values of Polarity. */
        public enum Polarity : byte {
            /** An active PresentValue is the active (on) state of the physical point. */
            Normal = 0,
            /** An active PresentValue is the inactive (off) state of the physical point. */
            Reverse = 1,
        }

        /**
        ZCL 3.14.11.19: the parts of the ApplicationType attribute: bits 24-31 the group (the cluster, see
        `ApplicationGroup`), bits 16-23 the type (for analog clusters the physical quantity, Type 0xFF other;
        for binary and multistate clusters the application domain), bits 0-15 the index, the precise use. The
        index tables of 3.14.11.19 (Tables 3-87..3-128) are not repeated here.
        */
        public struct ApplicationType {
            /** Bits 24-31: the group. */
            public const uint GROUP_MASK = 0xFF00_0000;
            /** Bits 16-23: the type. */
            public const uint TYPE_MASK = 0x00FF_0000;
            /** Bits 0-15: the index. */
            public const uint INDEX_MASK = 0x0000_FFFF;
            /** Analog types (3.14.11.19.1..3): temperature in °C. */
            public const byte TYPE_TEMPERATURE = 0x00;
            /** Analog input and output types: relative humidity in %. */
            public const byte TYPE_RELATIVE_HUMIDITY = 0x01;
            /** Analog input and output types: pressure in Pa. */
            public const byte TYPE_PRESSURE = 0x02;
            /** Analog input and output types: flow in l/s. */
            public const byte TYPE_FLOW = 0x03;
            /** Analog input and output types: percentage. */
            public const byte TYPE_PERCENTAGE = 0x04;
            /** Analog input and output types: parts per million. */
            public const byte TYPE_PPM = 0x05;
            /** Analog input and output types: rotational speed in RPM. */
            public const byte TYPE_ROTATIONAL_SPEED = 0x06;
            /** Analog input and output types: current in A. */
            public const byte TYPE_CURRENT = 0x07;
            /** Analog input and output types: frequency in Hz. */
            public const byte TYPE_FREQUENCY = 0x08;
            /** Analog input and output types: power in W. */
            public const byte TYPE_POWER_WATTS = 0x09;
            /** Analog input and output types: power in kW. */
            public const byte TYPE_POWER_KILOWATTS = 0x0A;
            /** Analog input and output types: energy in kWh. */
            public const byte TYPE_ENERGY = 0x0B;
            /** Analog input and output types: count, no unit. */
            public const byte TYPE_COUNT = 0x0C;
            /** Analog input and output types: enthalpy in kJ/kg. */
            public const byte TYPE_ENTHALPY = 0x0D;
            /** Analog input and output types: time in seconds. */
            public const byte TYPE_TIME = 0x0E;
            /** Binary and multistate types: application domain HVAC. */
            public const byte DOMAIN_HVAC = 0x00;
            /** Binary input and output types: application domain security. */
            public const byte DOMAIN_SECURITY = 0x01;
            /** Any cluster: other. */
            public const byte TYPE_OTHER = 0xFF;
        }

        /** ZCL 3.14.11.19.1..9: the group part of ApplicationType for each cluster. */
        public enum ApplicationGroup : byte {
            /** Analog Input. */ AnalogInput = 0x00,
            /** Analog Output. */ AnalogOutput = 0x01,
            /** Analog Value. */ AnalogValue = 0x02,
            /** Binary Input. */ BinaryInput = 0x03,
            /** Binary Output. */ BinaryOutput = 0x04,
            /** Binary Value. */ BinaryValue = 0x05,
            /** Multistate Input. */ MultistateInput = 0x0D,
            /** Multistate Output. */ MultistateOutput = 0x0E,
            /** Multistate Value. */ MultistateValue = 0x13,
        }

        /** ZCL 9.4.21.8: the event state of a BACnet object with intrinsic reporting. */
        public enum BacnetEventState : byte {
            /** No event. */
            Normal = 0,
            /** A fault. */
            Fault = 1,
            /** Off normal. */
            OffNormal = 2,
            /** Above the high limit. */
            HighLimit = 3,
            /** Below the low limit. */
            LowLimit = 4,
        }

        /** ZCL 9.4.21.12: how a BACnet object notifies. */
        public enum BacnetNotifyType : byte {
            /** Notifications are events. */
            Events = 0,
            /** Notifications are alarms. */
            Alarms = 1,
        }

        /** ZCL 9.4.21.1 and 9.4.21.7: the three event transitions, as the bits of AckedTransitions and EventEnable. */
        [Flags]
        public enum BacnetEventTransitions : byte {
            /** Bit 0: TO-OFFNORMAL. */
            ToOffNormal = 0x01,
            /** Bit 1: TO-FAULT. */
            ToFault = 0x02,
            /** Bit 2: TO-NORMAL. */
            ToNormal = 0x04,
        }

        /** ZCL 9.4.21.10: the LimitEnable bits. */
        [Flags]
        public enum BacnetLimitEnable : byte {
            /** Bit 0: report low-limit off-normal and return-to-normal events. */
            LowLimit = 0x01,
            /** Bit 1: report high-limit off-normal and return-to-normal events. */
            HighLimit = 0x02,
        }
    }
}
