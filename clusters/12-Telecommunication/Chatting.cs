// Zigbee Cluster Library revision 8, Chatting: the Chatting cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ChattingClient.ChatMessage'/>Đ                   43
        <see cref='ChattingClient.GetNodeInformationRequest'/>đ     44
        <see cref='ChattingClient.JoinChatRequest'/>ċ               38
        <see cref='ChattingClient.LeaveChatRequest'/>Č              39
        <see cref='ChattingClient.SearchChatRequest'/>č             40
        <see cref='ChattingClient.StartChatRequest'/>ď              42
        <see cref='ChattingClient.SwitchChairmanResponse'/>Ď        41
        <see cref='ChattingServer.Attribute'/>ē
        <see cref='ChattingServer.ChatNodeInformation'/>Ċ
        <see cref='ChattingServer.ChatRoom'/>ĉ
        <see cref='ChattingServer.ChatUser'/>Ĉ
        <see cref='ChattingServer.Cluster'/>Ē
        <see cref='ChattingServer.GetNodeInformationResponse'/>ć    37
        <see cref='ChattingServer.JoinChatResponse'/>Ā              30
        <see cref='ChattingServer.SearchChatResponse'/>ă            33
        <see cref='ChattingServer.StartChatResponse'/>ÿ             29
        <see cref='ChattingServer.SwitchChairmanConfirm'/>ą         35
        <see cref='ChattingServer.SwitchChairmanNotification'/>Ć    36
        <see cref='ChattingServer.SwitchChairmanRequest'/>Ą         34
        <see cref='ChattingServer.UserJoined'/>Ă                    32
        <see cref='ChattingServer.UserLeft'/>ā                      31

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
        <see cref='ZclChatting'/>ƙłǳǜĎ ǇĮ

        hosts
        <see cref='ChattingServer'/>ÿ
        <see cref='ChattingClient'/>Ā

        connections
        <see cref='ChattingLink'/>ÿ

        states
        <see cref='ChattingLink.ChattingCluster'/>ÿ
    */
    /**
    ZCL Chatting. The two sides of the cluster are hosts: `ChattingServer` holds the attributes and answers,
    `ChattingClient` uses them; they talk over `ChattingLink`. A device takes this project and runs the side it has.
    */
    public interface ZclChatting : ZigbeeCore {
        /**
        ZCL 12.2.7 to 12.2.9: Chatting, chat rooms among Zigbee devices. The server manages the rooms; the
        device that starts a room becomes its chairman, which keeps the room's member table and can hand the role
        over. Users are identified by a U_ID, rooms by a C_ID.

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
        struct ChattingServer : Host {

            /** ZCL 12.2.7.4: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0905;
            }

            /** ZCL 12.2.8.2, Tables 12-13 and 12-14: the attributes of the server. */
            public enum Attribute : ushort {
                /** User related set. uint16, read only: the unique ID of the user in the chat session; 0xFFFF: not set. Mandatory. */
                UId = 0x0000,
                /** string, read only: the user's display name. Mandatory. */
                Nickname = 0x0001,
                /** Chat session related set. uint16, read only: the chat room ID; 0xFFFF: not set. Mandatory. */
                CId = 0x0010,
                /** string, read only: the name (topic) of the chat room. Mandatory. */
                Name = 0x0011,
                /** bool, read only: whether the server lets users add chat rooms. Optional. */
                EnableAddChat = 0x0012,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            #region ZCL 12.2.8.4, Table 12-16: commands the server (or the chairman) sends.

            /** ZCL 12.2.8.4.1: the answer to Start Chat Request; on success the server forms the room, becomes its chairman and gives its C_ID. Optional. */
            public class StartChatResponse {
                public const byte COMMAND_ID = 0x00;
                /** SUCCESS, or why not (FAILURE when EnableAddChat is false). */
                ZclStatus status;
                /** The new room; only on success. */
                ushort? c_id;
            }

            /** ZCL 12.2.8.4.2: the answer to Join Chat Request, with the members on success. Mandatory. */
            public class JoinChatResponse {
                public const byte COMMAND_ID = 0x01;
                /** SUCCESS, or why not. */
                ZclStatus status;
                /** The room. */
                ushort c_id;
                /** The members of the room. */
                ChatUser[,,] users;
            }

            /** ZCL 12.2.8.4.3: tells the room that a member left. Mandatory. */
            public class UserLeft {
                public const byte COMMAND_ID = 0x02;
                /** The room. */
                ushort c_id;
                /** The member. */
                ushort u_id;
                /** The member's display name. */
                string nickname;
            }

            /** ZCL 12.2.8.4.4: tells the room that a member joined. Mandatory. */
            public class UserJoined {
                public const byte COMMAND_ID = 0x03;
                /** The room. */
                ushort c_id;
                /** The member. */
                ushort u_id;
                /** The member's display name. */
                string nickname;
            }

            /** ZCL 12.2.8.4.5: the rooms the server keeps. Mandatory. */
            public class SearchChatResponse {
                public const byte COMMAND_ID = 0x04;
                /** Options bit 0: set when the server does NOT let users add chat rooms. */
                bool adding_chat_rooms_not_permitted;
                /** The rooms; empty when there is none. */
                ChatRoom[,,] rooms;
            }

            /** ZCL 12.2.8.4.6: the chairman asks a member to take over its role (before leaving). Optional. */
            public class SwitchChairmanRequest {
                public const byte COMMAND_ID = 0x05;
                /** The room. */
                ushort c_id;
            }

            /** ZCL 12.2.8.4.7: the old chairman hands the member table over to the new one (unicast to it). Optional. */
            public class SwitchChairmanConfirm {
                public const byte COMMAND_ID = 0x06;
                /** The room. */
                ushort c_id;
                /** The members. */
                ChatNodeInformation[,,] nodes;
            }

            /** ZCL 12.2.8.4.8: tells the members who the new chairman is. Optional. */
            public class SwitchChairmanNotification {
                public const byte COMMAND_ID = 0x07;
                /** The room. */
                ushort c_id;
                /** The new chairman. */
                ushort u_id;
                /** Its network address. */
                ushort address;
                /** Its endpoint. */
                byte endpoint;
            }

            /** ZCL 12.2.8.4.9: the answer to Get Node Information Request; address and endpoint only on success. Optional. */
            public class GetNodeInformationResponse {
                public const byte COMMAND_ID = 0x08;
                /** SUCCESS, or why not. */
                ZclStatus status;
                /** The room. */
                ushort c_id;
                /** The member. */
                ushort u_id;
                /** Its network address. */
                ushort? address;
                /** Its endpoint. */
                byte? endpoint;
                /** Its display name. */
                string nickname;
            }
            #endregion

            /** ZCL 12.2.8.4.2, Figure 12-44: one member in a Join Chat Response. */
            public class ChatUser {
                /** The member. */
                ushort u_id;
                /** Its display name. */
                string nickname;
            }

            /** ZCL 12.2.8.4.5, Figure 12-47: one chat room in a Search Chat Response. */
            public class ChatRoom {
                /** The room. */
                ushort c_id;
                /** Its name (topic). */
                string name;
            }

            /** ZCL 12.2.8.4.7, Figure 12-50: one member in a Switch Chairman Confirm. */
            public class ChatNodeInformation {
                /** The member. */
                ushort u_id;
                /** Its network address. */
                ushort address;
                /** Its endpoint. */
                byte endpoint;
                /** Its display name. */
                string nickname;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ChattingServer` and sends the
        commands the server receives. The enums and constants of `ChattingServer` are also in its code (`_<@ChattingServer>`).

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
        struct ChattingClient : Host, _<@ChattingServer> {

            #region ZCL 12.2.8.3, Table 12-15: commands the server (or the chairman) receives.

            /** ZCL 12.2.8.3.1: join a chat room. Answered by Join Chat Response. Mandatory. */
            public class JoinChatRequest {
                public const byte COMMAND_ID = 0x00;
                /** The joining user. */
                ushort u_id;
                /** The user's display name, unique in the room. */
                string nickname;
                /** The room. */
                ushort c_id;
            }

            /** ZCL 12.2.8.3.2: leave a chat room. Mandatory. */
            public class LeaveChatRequest {
                public const byte COMMAND_ID = 0x01;
                /** The room. */
                ushort c_id;
                /** The leaving user. */
                ushort u_id;
            }

            /** ZCL 12.2.8.3.3: ask which chat rooms exist. Answered by Search Chat Response. Mandatory. */
            public class SearchChatRequest {
                public const byte COMMAND_ID = 0x02;
            }

            /** ZCL 12.2.8.3.4: a member accepts to become the new chairman (answer to Switch Chairman Request). Optional. */
            public class SwitchChairmanResponse {
                public const byte COMMAND_ID = 0x03;
                /** The room. */
                ushort c_id;
                /** The member accepting. */
                ushort u_id;
            }

            /** ZCL 12.2.8.3.5: create a chat room on a topic; unicast to the server. Answered by Start Chat Response. Optional. */
            public class StartChatRequest {
                public const byte COMMAND_ID = 0x04;
                /** The topic of the room. */
                string name;
                /** The requesting user. */
                ushort u_id;
                /** The requester's display name. */
                string nickname;
            }

            /**
            ZCL 12.2.8.3.6: a chat message: multicast to the room, or for a private message unicast to the
            chairman (who forwards it) or straight to the destination when its address is known. Mandatory.
            */
            public class ChatMessage {
                public const byte COMMAND_ID = 0x05;
                /** The destination user; 0xFFFF: the whole room. */
                ushort destination_u_id;
                /** The sender. */
                ushort source_u_id;
                /** The room. */
                ushort c_id;
                /** The sender's display name. */
                string nickname;
                /** The message. */
                string message;
            }

            /** ZCL 12.2.8.3.7: ask the chairman for the address of a member (for private messages). Answered by Get Node Information Response. Optional. */
            public class GetNodeInformationRequest {
                public const byte COMMAND_ID = 0x06;
                /** The room. */
                ushort c_id;
                /** The member asked about. */
                ushort u_id;
            }
            #endregion
        }

        /**
        The client and the server side of the Chatting cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ChattingLink : Connects<ChattingClient, ChattingServer> {
            /** ZCL 12.2.7: Chatting. Left = a user (client), right = the chat server or chairman. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(ChattingClient.JoinChatRequest, ChattingClient.LeaveChatRequest, ChattingClient.SearchChatRequest, ChattingClient.SwitchChairmanResponse, ChattingClient.StartChatRequest, ChattingClient.ChatMessage, ChattingClient.GetNodeInformationRequest)>/*ā*/]
            [____________r<(ChattingServer.StartChatResponse, ChattingServer.JoinChatResponse, ChattingServer.UserLeft, ChattingServer.UserJoined, ChattingServer.SearchChatResponse, ChattingServer.SwitchChairmanRequest, ChattingServer.SwitchChairmanConfirm, ChattingServer.SwitchChairmanNotification, ChattingServer.GetNodeInformationResponse)>/*ÿ*/]
            struct ChattingCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ChattingApsDelivery : Modify<ApsDelivery>, _<(ChattingClient.JoinChatRequest, ChattingClient.LeaveChatRequest, ChattingClient.SearchChatRequest, ChattingClient.SwitchChairmanResponse, ChattingClient.StartChatRequest, ChattingClient.ChatMessage, ChattingClient.GetNodeInformationRequest, ChattingServer.StartChatResponse, ChattingServer.JoinChatResponse, ChattingServer.UserLeft, ChattingServer.UserJoined, ChattingServer.SearchChatResponse, ChattingServer.SwitchChairmanRequest, ChattingServer.SwitchChairmanConfirm, ChattingServer.SwitchChairmanNotification, ChattingServer.GetNodeInformationResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ChattingZclHeader : Modify<ZclHeader>, _<(ChattingClient.JoinChatRequest, ChattingClient.LeaveChatRequest, ChattingClient.SearchChatRequest, ChattingClient.SwitchChairmanResponse, ChattingClient.StartChatRequest, ChattingClient.ChatMessage, ChattingClient.GetNodeInformationRequest, ChattingServer.StartChatResponse, ChattingServer.JoinChatResponse, ChattingServer.UserLeft, ChattingServer.UserJoined, ChattingServer.SearchChatResponse, ChattingServer.SwitchChairmanRequest, ChattingServer.SwitchChairmanConfirm, ChattingServer.SwitchChairmanNotification, ChattingServer.GetNodeInformationResponse)> { }
    }
}
