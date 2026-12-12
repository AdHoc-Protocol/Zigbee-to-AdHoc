// Zigbee Cluster Library revision 8: SmartEnergyUnits, value sets several clusters share. A library: it has no host;
// the clusters that use it extend it. See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='TariffType'/>ÿ
        <see cref='UnitOfMeasure'/>Ā
    */
    /** project
        <see cref='ZclSmartEnergyUnits'/>ǵłǳǜĎ ſį
    */
    /**
    ZCL 10: the tariff types and units of measure the Smart Energy clusters share.
    */
    public interface ZclSmartEnergyUnits : ZigbeeCore {

        /** ZCL 10.2.2.4.1 and Table 10-37: the tariff type, the low nibble of the Tariff Type fields (the high nibble is reserved). */
        public enum TariffType : byte {
            /** A tariff for energy delivered to the premises. */
            Delivered = 0x0,
            /** A tariff for energy received from the premises (generation meters use this one). */
            Received = 0x1,
            /** One tariff for both directions. */
            DeliveredAndReceived = 0x2,
        }

        /** ZCL 10.4.2.2.4.1, Table 10-72: units of measure. 0x00..0x0D carry values in pure binary, 0x80..0x8D the same units in BCD. Used by Metering, Price and Prepayment. */
        public enum UnitOfMeasure : byte {
            /** kWh and kW, binary. */
            KilowattHoursBinary = 0x00,
            /** Cubic metres and m3/h, binary. */
            CubicMetersBinary = 0x01,
            /** Cubic feet and ft3/h, binary. */
            CubicFeetBinary = 0x02,
            /** Hundreds of cubic feet (ccf) and ccf/h, binary. */
            CentumCubicFeetBinary = 0x03,
            /** US gallons and US gal/h, binary. */
            UsGallonsBinary = 0x04,
            /** Imperial gallons and imperial gal/h, binary. */
            ImperialGallonsBinary = 0x05,
            /** BTU and BTU/h, binary. */
            BtuBinary = 0x06,
            /** Litres and l/h, binary. */
            LitersBinary = 0x07,
            /** kPa gauge, binary. */
            KilopascalGaugeBinary = 0x08,
            /** kPa absolute, binary. */
            KilopascalAbsoluteBinary = 0x09,
            /** Thousands of cubic feet (mcf) and mcf/h, binary. */
            MilleCubicFeetBinary = 0x0A,
            /** No unit, binary. */
            UnitlessBinary = 0x0B,
            /** MJ and MJ/s, binary. */
            MegajoulesBinary = 0x0C,
            /** kVar and kVarh, binary. */
            KilovarBinary = 0x0D,
            /** kWh and kW, BCD. */
            KilowattHoursBcd = 0x80,
            /** Cubic metres and m3/h, BCD. */
            CubicMetersBcd = 0x81,
            /** Cubic feet and ft3/h, BCD. */
            CubicFeetBcd = 0x82,
            /** Hundreds of cubic feet and ccf/h, BCD. */
            CentumCubicFeetBcd = 0x83,
            /** US gallons and US gal/h, BCD. */
            UsGallonsBcd = 0x84,
            /** Imperial gallons and imperial gal/h, BCD. */
            ImperialGallonsBcd = 0x85,
            /** BTU and BTU/h, BCD. */
            BtuBcd = 0x86,
            /** Litres and l/h, BCD. */
            LitersBcd = 0x87,
            /** kPa gauge, BCD. */
            KilopascalGaugeBcd = 0x88,
            /** kPa absolute, BCD. */
            KilopascalAbsoluteBcd = 0x89,
            /** Thousands of cubic feet and mcf/h, BCD. */
            MilleCubicFeetBcd = 0x8A,
            /** No unit, BCD. */
            UnitlessBcd = 0x8B,
            /** MJ and MJ/s, BCD. */
            MegajoulesBcd = 0x8C,
            /** kVar and kVarh, BCD. */
            KilovarBcd = 0x8D,
        }
    }
}
