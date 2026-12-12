// A publish/subscribe broker of your own, for comparison with MQTT: devices publish, apps subscribe, the broker
// fans out. See README.md. Not a Zigbee project: it extends nothing.

using org.unirail.Meta;

namespace org.unirail.PubSub {
    /** packs
        <see cref='App.Subscribe'/>Ā                1
        <see cref='App.Unsubscribe'/>ā              2
        <see cref='AppToBroker.Subscriptions'/>Ă
        <see cref='Device.Reading'/>ÿ               0
    */
    /** project
        <see cref='PubSub'/>ċŨƨǝĎ

        hosts
        <see cref='Device'/>ÿ
        <see cref='Broker'/>Ā
        <see cref='App'/>ā

        connections
        <see cref='DeviceToBroker'/>ÿ
        <see cref='AppToBroker'/>Ā

        actors
        <see cref='AppToBroker.Subscription'/>Ā

        states
        <see cref='AppToBroker.Subscription.Live'/>Ā
        <see cref='AppToBroker.Subscription.Start'/>ÿ
        <see cref='DeviceToBroker.Publish'/>ÿ
    */
    /**
    Devices on microcontrollers publish readings to a broker; apps subscribe to the topics they want and get every
    reading of those topics. Everything a broker library would give is generated from this file: the packs, the
    subscription state machine, the group of subscribers per topic (`[Grouped]`), the broker's fan-out, which
    forwards the bytes it received without serializing them again (`Broadcaster`), sessions that
    outlive a lost link and guaranteed delivery (`[Resumable]`, `Resumable<HOST, PACKS>`). The AdHoc manual explains
    each of them: https://github.com/AdHoc-Protocol/AdHoc-protocol/blob/main/MANUAL.md.
    */
    public interface PubSub {
        /**
        A sensor or an actuator: firmware in C, on a bare microcontroller.

        <see cref='InC'/>+-
        */
        struct Device : Host {
            /** A value published under a topic. The broker forwards it, as it came, to every subscriber of the topic. */
            public class Reading {
                /** The topic: which device and which quantity. */
                ushort topic;
                /** The value, in the topic's own unit. */
                int    value;
            }
        }

        /**
        The broker: a server in C#.

        <see cref='InCS'/>+-
        */
        struct Broker : Host { }

        /**
        A subscriber: a dashboard in TypeScript, a service in Java.

        <see cref='InTS'/>+-
        <see cref='InJAVA'/>+-
        */
        struct App : Host {
            /** Subscribes to a topic: from now on the broker sends every `Device.Reading` of it. */
            public class Subscribe {
                ushort topic;
            }

            /** Ends the subscription. */
            public class Unsubscribe { }
        }

        /**
        A device and the broker: the device publishes. The session outlives a lost link for ten minutes.
        A device with room for a journal (at least a megabyte) can make every reading arrive once and in order,
        across lost links, with one line in this body: `interface Published : Resumable<Device, Device.Reading> { }`
        On a small chip the readings stay plain: the next reading replaces a lost one.
        */
        [Resumable(10 * 60)]
        interface DeviceToBroker : Connects<Device, Broker> {
            [l____________<Device.Reading>/*ÿ*/]
            struct Publish { }
        }

        /**
        An app and the broker: one subscription per topic, as many at once as the app needs. The session, with its
        subscriptions in their states, waits an hour for an app that lost its link, and the app's
        Subscribe and Unsubscribe arrive once and in order, across lost links. The fan-out of readings
        to subscribers is best effort: a subscriber whose queue is full misses a reading.
        */
        [Resumable(60 * 60)]
        interface AppToBroker : Connects<App, Broker> {
            /** The subscriptions are guaranteed: the broker never misses a Subscribe or an Unsubscribe. */
            interface Subscriptions : Resumable<App, (App.Subscribe, App.Unsubscribe)> {
                int resumable_megabytes => 1;
            }

            /**
            One subscription. The broker keeps the subscriptions of all apps in groups, one group per topic, and
            sends a reading to a group in one walk.
            */
            [Grouped]
            interface Subscription : Actor {
                int Actor.MaxActiveInstances => 64;

                [L____________<Live, App.Subscribe>/*ÿ*/]
                struct Start { }

                [____________r<Device.Reading>/*ÿ*/]
                [L____________<End, App.Unsubscribe>/*Ā*/]
                struct Live { }
            }
        }
    }
}
