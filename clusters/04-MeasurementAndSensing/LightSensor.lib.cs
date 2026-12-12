// Zigbee Cluster Library revision 8: LightSensor, value sets several clusters share. A library: it has no host;
// the clusters that use it extend it. See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='LightSensorType'/>ÿ
    */
    /** project
        <see cref='ZclLightSensor'/>ǠłǳǜĎ ŕį
    */
    /**
    ZCL 4.2 and 4.3: the light sensor types the two illuminance clusters share.
    */
    public interface ZclLightSensor : ZigbeeCore {

        /** ZCL 4.2.2.2.5 and 4.3.2.3.2, Tables 4-6 and 4-10: what kind of light sensor the device has. */
        public enum LightSensorType : byte {
            /** A photodiode. */
            Photodiode = 0x00,
            /** A CMOS sensor. */
            Cmos = 0x01,
            /** 0x40..0xFE are for manufacturer-specific sensor kinds; this is the first of them. */
            ManufacturerSpecificFirst = 0x40,
            /** The kind is not known. */
            Unknown = 0xFF,
        }
    }
}
