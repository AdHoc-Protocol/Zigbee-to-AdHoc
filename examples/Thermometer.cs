// The AdHoc way, for comparison with devices/TemperatureSensor.cs: a description made for one product, a battery
// thermometer that reports to a hub. See README.md. Not a Zigbee project: it extends nothing.

using org.unirail.Meta;

namespace org.unirail.Thermometer {
    /** packs
        <see cref='Hub.Interval'/>Ā      1
        <see cref='Sensor.Reading'/>ÿ    0
    */
    /** project
        <see cref='Thermometer'/>ėǭƜǝĎ

        hosts
        <see cref='Sensor'/>ÿ
        <see cref='Hub'/>Ā

        connections
        <see cref='Link'/>ÿ

        states
        <see cref='Link.Live'/>ÿ
    */
    /**
    A battery thermometer and the hub it reports to. Only what this product does is described: the thermometer
    sends its temperature, the hub sets how often. No attribute identifiers, no data type tags, no discovery: both
    sides are generated from this file, so each knows the other's packs in advance.
    */
    public interface Thermometer {
        /**
        The thermometer: firmware in C.

        <see cref='InC'/>+-
        */
        struct Sensor : Host {
            /** The measured temperature, in hundredths of a degree Celsius, -40.00..+125.00. */
            public class Reading {
                [MinMax(-4_000, 12_500)] short centi_celsius;
            }
        }

        /**
        The hub: one host, generated in C#, Java and TypeScript. Keep the languages your gateway, service or app
        uses. Every language reads and writes the same bytes, so each of them understands the thermometer in C.

        <see cref='InCS'/>+-
        <see cref='InJAVA'/>+-
        <see cref='InTS'/>+-
        */
        struct Hub : Host {
            /** How often the thermometer sends a Reading, in seconds. */
            public class Interval {
                [MinMax(10, 3_600)] ushort seconds;
            }
        }

        /** The radio link between the thermometer and the hub. */
        interface Link : Connects<Sensor, Hub> {
            [l____________<Sensor.Reading>/*Ā*/]
            [____________r<Hub.Interval>/*ÿ*/]
            struct Live { }
        }
    }
}
