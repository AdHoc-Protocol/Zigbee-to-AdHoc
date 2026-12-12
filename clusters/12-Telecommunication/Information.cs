// Zigbee Cluster Library revision 8, Information: the Information cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='InformationClient.ConfigureDeliveryEnable'/>Ē          43
        <see cref='InformationClient.ConfigureNodeDescription'/>đ         42
        <see cref='InformationClient.ConfigurePushInformationTimer'/>ē    44
        <see cref='InformationClient.ConfigureSetRootId'/>Ĕ               45
        <see cref='InformationClient.Delete'/>Đ                           41
        <see cref='InformationClient.PushInformationResponse'/>Č          37
        <see cref='InformationClient.RequestInformation'/>ċ               36
        <see cref='InformationClient.RequestPreferenceResponse'/>Ď        39
        <see cref='InformationClient.SendPreference'/>č                   38
        <see cref='InformationClient.Update'/>ď                           40
        <see cref='InformationServer.AccessControl'/>Ě
        <see cref='InformationServer.Attribute'/>Ė
        <see cref='InformationServer.Cluster'/>ĕ
        <see cref='InformationServer.ContentDataTypes'/>Ę
        <see cref='InformationServer.DeleteResponse'/>ą                   35
        <see cref='InformationServer.InformationContent'/>ĉ
        <see cref='InformationServer.InformationNotification'/>Ć
        <see cref='InformationServer.InformationOctetString'/>Ĉ
        <see cref='InformationServer.InformationPreference'/>ć
        <see cref='InformationServer.InformationResult'/>Ċ
        <see cref='InformationServer.InquiryId'/>ė
        <see cref='InformationServer.PreferenceType'/>ę
        <see cref='InformationServer.PushInformation'/>Ā                  30
        <see cref='InformationServer.RequestInformationResponse'/>ÿ       29
        <see cref='InformationServer.RequestPreferenceConfirmation'/>ă    33
        <see cref='InformationServer.SendPreferenceResponse'/>ā           31
        <see cref='InformationServer.ServerRequestPreference'/>Ă          32
        <see cref='InformationServer.UpdateOptions'/>ě
        <see cref='InformationServer.UpdateResponse'/>Ą                   34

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
        <see cref='ZclInformation'/>ǣłǳǜĎ śį

        hosts
        <see cref='InformationServer'/>ÿ
        <see cref='InformationClient'/>Ā

        connections
        <see cref='InformationLink'/>ÿ

        states
        <see cref='InformationLink.InformationCluster'/>ÿ
    */
    /**
    ZCL Information. The two sides of the cluster are hosts: `InformationServer` holds the attributes and answers,
    `InformationClient` uses them; they talk over `InformationLink`. A device takes this project and runs the side it has.
    */
    public interface ZclInformation : ZigbeeCore {
        /**
        ZCL 12.2: Information, content (titles, text, octet data, RSS feeds) organized as a tree of numbered
        contents, delivered by an information node (IN, the server) to mobile terminals (MT, clients) on request
        or pushed. An access point (AP) behind the IN updates the contents with Update and Delete, and may ask
        the IN to forward or redirect requests to it. Users' preferences can be sent to the server or pulled by
        it. Large contents may use the Partition cluster.
        Status feedback fields carry ZclStatus values, plus cluster-specific ones the chapter names
        (REQUEST_DENIED, INDICATION_REDIRECTION_TO_AP, PREFERENCE_IGNORED, MULTIPLE_REQUEST_NOT_ALLOWED); only
        PREFERENCE_IGNORED has a value in the specification (`STATUS_PREFERENCE_IGNORED`).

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
        struct InformationServer : Host {

            /** ZCL 12.2.3.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0900;
            }

            /** ZCL 12.2.4.4.3: the status feedback a server returns when it does not support the preference type it got. */
            public const byte STATUS_PREFERENCE_IGNORED = 0x74;

            /** ZCL 12.2.4.2, Tables 12-4 and 12-5: the attributes of the server. */
            public enum Attribute : ushort {
                /** Node information set. string, read only: a description of the information node. Mandatory. */
                NodeDescription = 0x0000,
                /** bool, read only: whether the delivery service runs; while false, operation commands are refused with REQUEST_DENIED. Mandatory. */
                DeliveryEnable = 0x0001,
                /** uint32, read only: the interval of the push service. Optional. */
                PushInformationTimer = 0x0002,
                /** bool, read only: whether the configuration commands must come over a link-key-secured link; others are refused with NOT_AUTHORIZED. Mandatory. */
                EnableSecureConfiguration = 0x0003,
                /** Contents information set. uint16, read only: how many contents the node holds. Optional. */
                NumberOfContents = 0x0010,
                /** uint16, read only: the content ID of the root of the content tree; 0xFFFF: not set yet. Optional. */
                ContentRootId = 0x0011,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 12.2.4.3.1, Table 12-7: what a Request Information asks for. */
            public enum InquiryId : byte {
                /** One content, by its ID. Mandatory. */
                RequestByContentId = 0x00,
                /** Several contents, by their IDs. */
                RequestByMultipleIds = 0x01,
                /** Every content. */
                RequestAll = 0x02,
                /** The contents under a start ID, down to a depth; loops of links are not repeated. */
                RequestByDepth = 0x03,
            }

            /** ZCL 12.2.4.3.1, Table 12-8: the kinds of content data, as bits. With other bits, Title asks for titles too; alone, for titles only. */
            [Flags]
            public enum ContentDataTypes : byte {
                /** Bit 0: title string. */
                Title = 0x01,
                /** Bit 1: long octet string. */
                OctetString = 0x02,
                /** Bit 2: long character string. */
                CharacterString = 0x04,
                /** Bit 3: RSS feed. */
                RssFeed = 0x08,
            }

            /** ZCL 12.2.4.3.3, Table 12-9: the format of a preference. 0x8000..0xFFFB are vendor-specific formats. */
            public enum PreferenceType : ushort {
                /** A list of content IDs. Every device supports it. */
                MultipleContentIds = 0x0000,
                /** A list of octet strings. */
                MultipleOctetStrings = 0x0001,
            }

            /** ZCL 12.2.4.3.5.1, Table 12-10: what a client needs to access the updated contents. */
            public enum AccessControl : byte {
                /** Free access. */
                FreeToAccess = 0x00,
                /** The client must establish a link key with the node; the contents are encrypted with it. */
                LinkKeyEstablishmentBased = 0x01,
                /** The client must complete the billing procedure first. */
                BillingBased = 0x02,
                /** A method the application defines. */
                VendorSpecific = 0xFF,
            }

            /** ZCL 12.2.4.3.5.2, Figure 12-16: the options of an Update. Forward and Redirection together are refused with INVALID_FIELD. */
            [Flags]
            public enum UpdateOptions : byte {
                /** Bit 0: the node acts as a proxy: requests for these contents go on to the AP and the answers come back. */
                Forward = 0x01,
                /** Bit 1: requests for these contents are answered with INDICATION_REDIRECTION_TO_AP, so the client turns to the AP itself. */
                Redirection = 0x02,
                /** Bit 2: contents the node already holds are overwritten; without it, the update fails for them. */
                OverwriteUpdate = 0x04,
            }

            #region ZCL 12.2.4.4, Table 12-11: commands the information node (server) sends.

            /** ZCL 12.2.4.4.1: the answer to Request Information: one status per content, with the content or, on error, only its ID. Mandatory. */
            public class RequestInformationResponse {
                public const byte COMMAND_ID = 0x00;
                /** The results. */
                InformationResult[,,] results;
            }

            /** ZCL 12.2.4.4.2: pushes contents to clients unasked. Mandatory. */
            public class PushInformation {
                public const byte COMMAND_ID = 0x01;
                /** The contents. */
                InformationContent[,,] contents;
            }

            /** ZCL 12.2.4.4.3: the result of a Send Preference: one status per preference item, or a single SUCCESS (or PREFERENCE_IGNORED) for all. Optional. */
            public class SendPreferenceResponse {
                public const byte COMMAND_ID = 0x02;
                /** The statuses. */
                byte[,,] status_feedbacks;
            }

            /** ZCL 12.2.4.4.4: the server asks the client for the user's preference. Answered by Request Preference Response. Optional. */
            public class ServerRequestPreference {
                public const byte COMMAND_ID = 0x03;
            }

            /** ZCL 12.2.4.4.5: the result of a Request Preference Response, as in Send Preference Response. Optional. */
            public class RequestPreferenceConfirmation {
                public const byte COMMAND_ID = 0x04;
                /** The statuses. */
                byte[,,] status_feedbacks;
            }

            /** ZCL 12.2.4.4.6: the result of an Update, one status per content. Optional. */
            public class UpdateResponse {
                public const byte COMMAND_ID = 0x05;
                /** The statuses. */
                InformationNotification[,,] notifications;
            }

            /** ZCL 12.2.4.4.7: the result of a Delete, one status per content. Optional. */
            public class DeleteResponse {
                public const byte COMMAND_ID = 0x06;
                /** The statuses. */
                InformationNotification[,,] notifications;
            }
            #endregion

            /** ZCL 12.2.4.3.2 and 12.2.4.4.6, Figures 12-10 and 12-28: the status of one content. */
            public class InformationNotification {
                /** The content. */
                ushort content_id;
                /** Its status: a ZclStatus value or a cluster-specific one (Information). */
                byte status_feedback;
            }

            /** ZCL 12.2.4.3.3, Figures 12-11..12-13: a user preference of the Information cluster. Vendor-specific formats are not described. */
            public class InformationPreference {
                /** The format of the preference. */
                InformationServer.PreferenceType preference_type;
                /** With MultipleContentIds: the contents the user prefers. */
                ushort[,,] content_ids;
                /** With MultipleOctetStrings: the preference data items. */
                InformationOctetString[,,] octet_strings;
            }

            /** ZCL 12.2.4.3.3, Figure 12-13: one preference data item, 1..256 octets. */
            public class InformationOctetString {
                /** The data. */
                [D(256)] Binary[,,] data;
            }

            /**
            ZCL 12.2.6.1, Figure 12-30: one content of the Information cluster. Which data parts are present follows
            the data type bits: the title with Title, and the content with one of the other bits.
            */
            public class InformationContent {
                /** The content ID; the service provider numbers the contents. */
                ushort content_id;
                /** The kinds of data present. */
                InformationServer.ContentDataTypes data_type;
                /** The title (a long character string). */
                [D(+65535)] string? title;
                /** Long octet string content. */
                [D(65535)] Binary[,,] octet_data;
                /** Long character string content. */
                [D(+65535)] string? character_data;
                /** RSS feed content; the feed itself says its character set (often UTF-8). */
                [D(65535)] Binary[,,] rss_feed;
                /** The IDs of the child contents. */
                ushort[,,] child_ids;
            }

            /** ZCL 12.2.4.4.1, Figure 12-25: one result of a Request Information Response. */
            public class InformationResult {
                /** SUCCESS, or why the content is not given. */
                byte status_feedback;
                /** The content, on success. */
                InformationContent? content;
                /** On error: the ID of the content that failed. */
                ushort? content_id;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `InformationServer` and sends the
        commands the server receives. The enums and constants of `InformationServer` are also in its code (`_<@InformationServer>`).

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
        struct InformationClient : Host, _<@InformationServer> {

            #region ZCL 12.2.4.3, Table 12-6: commands the information node (server) receives.

            /**
            ZCL 12.2.4.3.1: asks for contents. The payload depends on the inquiry: one content ID, several
            content IDs, nothing (all), or a start ID and a depth. Answered by Request Information Response.
            Mandatory.
            */
            public class RequestInformation {
                public const byte COMMAND_ID = 0x00;
                /** What is asked for. */
                InformationServer.InquiryId inquiry_id;
                /** The kinds of data wanted. */
                InformationServer.ContentDataTypes data_type_id;
                /** The content ID (by ID), the content IDs (multiple IDs) or the start ID (by depth); empty for all. */
                ushort[,,] content_ids;
                /** By depth only: how many levels of children to follow from the start ID; 0: the start content alone. */
                byte? depth;
            }

            /** ZCL 12.2.4.3.2: the client confirms what it got from a unicast Push Information (never after a broadcast). Mandatory. */
            public class PushInformationResponse {
                public const byte COMMAND_ID = 0x01;
                /** One status per pushed content. */
                InformationServer.InformationNotification[,,] notifications;
            }

            /** ZCL 12.2.4.3.3: the client sends the user's preference; the server may adapt contents to it. Answered by Send Preference Response. Optional. */
            public class SendPreference {
                public const byte COMMAND_ID = 0x02;
                /** The preference. */
                InformationServer.InformationPreference preference;
            }

            /** ZCL 12.2.4.3.4: the answer of the client to Server Request Preference. Optional. */
            public class RequestPreferenceResponse {
                public const byte COMMAND_ID = 0x03;
                /** SUCCESS, or why there is no preference (ZclStatus values or REQUEST_DENIED). */
                byte status_feedback;
                /** The preference. */
                InformationServer.InformationPreference preference;
            }

            /** ZCL 12.2.4.3.5: the access point stores contents in the node; the options apply to every content carried. Answered by Update Response. Optional. */
            public class Update {
                public const byte COMMAND_ID = 0x04;
                /** What clients need to access the contents. */
                InformationServer.AccessControl access_control;
                /** Forwarding, redirection and overwrite. */
                InformationServer.UpdateOptions options;
                /** The contents. */
                InformationServer.InformationContent[,,] contents;
            }

            /** ZCL 12.2.4.3.6: the access point deletes contents from the node. Answered by Delete Response. Optional. */
            public class Delete {
                public const byte COMMAND_ID = 0x05;
                /** Deletion option bit 0 (ZCL 12.2.4.3.6.1): delete the whole sub-tree under each content listed, not only the content. */
                bool recursive;
                /** The contents to delete. */
                ushort[,,] content_ids;
            }

            /** ZCL 12.2.4.3.7: sets the NodeDescription attribute. Acknowledged by Default Response. Optional. */
            public class ConfigureNodeDescription {
                public const byte COMMAND_ID = 0x06;
                /** The new description. */
                string description;
            }

            /** ZCL 12.2.4.3.8: starts or stops the delivery service (DeliveryEnable); configuration commands are still accepted while it is stopped. Optional. */
            public class ConfigureDeliveryEnable {
                public const byte COMMAND_ID = 0x07;
                /** The new value of DeliveryEnable. */
                bool enable;
            }

            /** ZCL 12.2.4.3.9: sets the PushInformationTimer attribute. Optional. */
            public class ConfigurePushInformationTimer {
                public const byte COMMAND_ID = 0x08;
                /** The new value. */
                uint timer;
            }

            /** ZCL 12.2.4.3.10: sets the root of the content tree (ContentRootId). Optional. */
            public class ConfigureSetRootId {
                public const byte COMMAND_ID = 0x09;
                /** The content ID of the new root. */
                ushort root_id;
            }
            #endregion
        }

        /**
        The client and the server side of the Information cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface InformationLink : Connects<InformationClient, InformationServer> {
            /** ZCL 12.2: Information. Left = the mobile terminal or access point (client), right = the information node (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(InformationClient.RequestInformation, InformationClient.PushInformationResponse, InformationClient.SendPreference, InformationClient.RequestPreferenceResponse, InformationClient.Update, InformationClient.Delete, InformationClient.ConfigureNodeDescription, InformationClient.ConfigureDeliveryEnable, InformationClient.ConfigurePushInformationTimer, InformationClient.ConfigureSetRootId)>/*ā*/]
            [____________r<(InformationServer.RequestInformationResponse, InformationServer.PushInformation, InformationServer.SendPreferenceResponse, InformationServer.ServerRequestPreference, InformationServer.RequestPreferenceConfirmation, InformationServer.UpdateResponse, InformationServer.DeleteResponse)>/*ÿ*/]
            struct InformationCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class InformationApsDelivery : Modify<ApsDelivery>, _<(InformationClient.RequestInformation, InformationClient.PushInformationResponse, InformationClient.SendPreference, InformationClient.RequestPreferenceResponse, InformationClient.Update, InformationClient.Delete, InformationClient.ConfigureNodeDescription, InformationClient.ConfigureDeliveryEnable, InformationClient.ConfigurePushInformationTimer, InformationClient.ConfigureSetRootId, InformationServer.RequestInformationResponse, InformationServer.PushInformation, InformationServer.SendPreferenceResponse, InformationServer.ServerRequestPreference, InformationServer.RequestPreferenceConfirmation, InformationServer.UpdateResponse, InformationServer.DeleteResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class InformationZclHeader : Modify<ZclHeader>, _<(InformationClient.RequestInformation, InformationClient.PushInformationResponse, InformationClient.SendPreference, InformationClient.RequestPreferenceResponse, InformationClient.Update, InformationClient.Delete, InformationClient.ConfigureNodeDescription, InformationClient.ConfigureDeliveryEnable, InformationClient.ConfigurePushInformationTimer, InformationClient.ConfigureSetRootId, InformationServer.RequestInformationResponse, InformationServer.PushInformation, InformationServer.SendPreferenceResponse, InformationServer.ServerRequestPreference, InformationServer.RequestPreferenceConfirmation, InformationServer.UpdateResponse, InformationServer.DeleteResponse)> { }
    }
}
