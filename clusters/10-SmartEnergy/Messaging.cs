// Zigbee Cluster Library revision 8, ZCL 10.5 Messaging: the Messaging cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='MessagingClient.GetLastMessage'/>ă                33
        <see cref='MessagingClient.GetMessageCancellation'/>ą        35
        <see cref='MessagingClient.MessageConfirmation'/>Ą           34
        <see cref='MessagingServer.CancelAllMessages'/>Ă             32
        <see cref='MessagingServer.CancelMessage'/>Ā                 30
        <see cref='MessagingServer.Cluster'/>Ć
        <see cref='MessagingServer.DisplayMessage'/>ÿ                29
        <see cref='MessagingServer.DisplayProtectedMessage'/>ā       31
        <see cref='MessagingServer.MessageConfirmationControl'/>Ĉ
        <see cref='MessagingServer.MessageControl'/>ć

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
        <see cref='ZclMessaging'/>ǱłǳǜĎ ŷį

        hosts
        <see cref='MessagingServer'/>ÿ
        <see cref='MessagingClient'/>Ā

        connections
        <see cref='MessagingLink'/>ÿ

        states
        <see cref='MessagingLink.MessagingCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.5 Messaging. The two sides of the cluster are hosts: `MessagingServer` holds the attributes and answers,
    `MessagingClient` uses them; they talk over `MessagingLink`. A device takes this project and runs the side it has.
    */
    public interface ZclMessaging : ZigbeeCore {
        /**
        ZCL 10.5: the Messaging cluster. The ESI (server) sends text messages to displays (clients), which may confirm them. Neither side has attributes.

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
        struct MessagingServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0703;
            }

            /**
            ZCL 10.5.2.3.1.1.1, Table 10-120: the Message Control field. Bits 0..1 the transmission (0 normal; 1 and 2,
            which also used Inter-PAN, are deprecated), bits 2..3 the importance, bit 5 enhanced confirmation required,
            bit 7 confirmation required.
            */
            [Flags]
            public enum MessageControl : byte {
                /** Deprecated: also send the message by Inter-PAN. */
                NormalAndInterPan = 0x01,
                /** Deprecated: send the message by Inter-PAN only. */
                InterPanOnly = 0x02,
                /** Importance bits 2..3 = 1: medium. */
                ImportanceMedium = 0x04,
                /** Importance bits 2..3 = 2: high. */
                ImportanceHigh = 0x08,
                /** Importance bits 2..3 = 3: critical (both bits). */
                ImportanceCritical = 0x0C,
                /** An enhanced confirmation (with a yes/no answer and text) is required. */
                EnhancedConfirmationRequired = 0x20,
                /** A Message Confirmation is required. */
                ConfirmationRequired = 0x80,
            }

            /** ZCL 10.5.3.3.2, Table 10-123: the answer of an enhanced confirmation. */
            [Flags]
            public enum MessageConfirmationControl : byte {
                /** The answer is no. */
                No = 0x01,
                /** The answer is yes. */
                Yes = 0x02,
            }

            #region ZCL 10.5.2.3: commands the Messaging server sends.

            /** ZCL 10.5.2.3.1: shows a message. */
            public class DisplayMessage {
                public const byte COMMAND_ID = 0x00;
                /** The message, unique per sender. */
                uint message_id;
                /** How it is sent and how important it is. */
                MessageControl message_control;
                /** When to show it; 0 means now. */
                UtcTime start_time;
                /** Minutes to show it; 0xFFFF means until changed. */
                ushort duration_in_minutes;
                /** The text, UTF-8. */
                string message;
                /** ZCL Table 10-121, Extended Message Control: bit 0 set when the message was already confirmed on another display of the premises; bits 1..7 reserved. */
                byte? extended_message_control;
            }

            /** ZCL 10.5.2.3.2: removes a message. */
            public class CancelMessage {
                public const byte COMMAND_ID = 0x01;
                /** The message to remove. */
                uint message_id;
                /** Its control field. */
                MessageControl message_control;
            }

            /** ZCL 10.5.2.3.3: as Display Message, for a message protected by a PIN or similar. */
            public class DisplayProtectedMessage {
                public const byte COMMAND_ID = 0x02;
                /** The message, unique per sender. */
                uint message_id;
                /** How it is sent and how important it is. */
                MessageControl message_control;
                /** When to show it; 0 means now. */
                UtcTime start_time;
                /** Minutes to show it; 0xFFFF means until changed. */
                ushort duration_in_minutes;
                /** The text, UTF-8. */
                string message;
                /** ZCL Table 10-121, Extended Message Control: bit 0 set when the message was already confirmed on another display of the premises; bits 1..7 reserved. */
                byte? extended_message_control;
            }

            /** ZCL 10.5.2.3.4: removes every message. */
            public class CancelAllMessages {
                public const byte COMMAND_ID = 0x03;
                /** When to remove them; 0 means now. */
                UtcTime implementation_date_time;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `MessagingServer` and sends the
        commands the server receives. The enums and constants of `MessagingServer` are also in its code (`_<@MessagingServer>`).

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
        struct MessagingClient : Host, _<@MessagingServer> {

            #region ZCL 10.5.3.3: commands the Messaging client sends.

            /** ZCL 10.5.3.3.1: asks for the last message sent. No payload. */
            public class GetLastMessage {
                public const byte COMMAND_ID = 0x00;
            }

            /** ZCL 10.5.3.3.2: confirms a message that asked for it. */
            public class MessageConfirmation {
                public const byte COMMAND_ID = 0x01;
                /** The message confirmed. */
                uint message_id;
                /** When it was confirmed. */
                UtcTime confirmation_time;
                /** The yes/no answer of an enhanced confirmation. */
                MessagingServer.MessageConfirmationControl? message_confirmation_control;
                /** Text returned with an enhanced confirmation, up to 20 characters. */
                [D(+20)] string? message_confirmation_response;
            }

            /** ZCL 10.5.3.3.3: asks for the cancellations made since a time. */
            public class GetMessageCancellation {
                public const byte COMMAND_ID = 0x02;
                /** The earliest implementation time of the CancelAllMessages commands wanted. */
                UtcTime earliest_implementation_time;
            }
            #endregion
        }

        /**
        The client and the server side of the Messaging cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface MessagingLink : Connects<MessagingClient, MessagingServer> {
            /** ZCL 10.5: the Messaging cluster; left is the client (a display), right the server (the ESI). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(MessagingClient.GetLastMessage, MessagingClient.MessageConfirmation, MessagingClient.GetMessageCancellation)>/*ā*/]
            [____________r<(MessagingServer.DisplayMessage, MessagingServer.CancelMessage, MessagingServer.DisplayProtectedMessage, MessagingServer.CancelAllMessages)>/*ÿ*/]
            struct MessagingCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class MessagingApsDelivery : Modify<ApsDelivery>, _<(MessagingClient.GetLastMessage, MessagingClient.MessageConfirmation, MessagingClient.GetMessageCancellation, MessagingServer.DisplayMessage, MessagingServer.CancelMessage, MessagingServer.DisplayProtectedMessage, MessagingServer.CancelAllMessages)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class MessagingZclHeader : Modify<ZclHeader>, _<(MessagingClient.GetLastMessage, MessagingClient.MessageConfirmation, MessagingClient.GetMessageCancellation, MessagingServer.DisplayMessage, MessagingServer.CancelMessage, MessagingServer.DisplayProtectedMessage, MessagingServer.CancelAllMessages)> { }
    }
}
