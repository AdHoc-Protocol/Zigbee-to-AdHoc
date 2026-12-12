// Zigbee Cluster Library revision 8, 3.6 Groups: the Groups cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='GroupsClient.AddGroup'/>ă                      33
        <see cref='GroupsClient.AddGroupIfIdentifying'/>Ĉ         38
        <see cref='GroupsClient.GetGroupMembership'/>ą            35
        <see cref='GroupsClient.RemoveAllGroups'/>ć               37
        <see cref='GroupsClient.RemoveGroup'/>Ć                   36
        <see cref='GroupsClient.ViewGroup'/>Ą                     34
        <see cref='GroupsServer.AddGroupResponse'/>ÿ              29
        <see cref='GroupsServer.Attribute'/>Ċ
        <see cref='GroupsServer.Cluster'/>ĉ
        <see cref='GroupsServer.GetGroupMembershipResponse'/>ā    31
        <see cref='GroupsServer.NameSupport'/>ċ
        <see cref='GroupsServer.RemoveGroupResponse'/>Ă           32
        <see cref='GroupsServer.ViewGroupResponse'/>Ā             30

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
        <see cref='ZclGroups'/>ǈłǳǜĎ ĥį

        hosts
        <see cref='GroupsServer'/>ÿ
        <see cref='GroupsClient'/>Ā

        connections
        <see cref='GroupsLink'/>ÿ

        states
        <see cref='GroupsLink.GroupsCluster'/>ÿ
    */
    /**
    ZCL 3.6 Groups. The two sides of the cluster are hosts: `GroupsServer` holds the attributes and answers,
    `GroupsClient` uses them; they talk over `GroupsLink`. A device takes this project and runs the side it has.
    */
    public interface ZclGroups : ZigbeeCore {
        /**
        ZCL 3.6, cluster 0x0004: manages the groups an endpoint belongs to (the APS group table), so one
        groupcast reaches every member. A group may carry a name.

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
        struct GroupsServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0004;
            }

            /** ZCL 3.6.2.2, Table 3-36: the server attribute, as a set of constants (AdHoc takes no enum of one member). */
            public struct Attribute {
                /** ZCL 3.6.2.2.1, map8 (`NameSupport`), read only, mandatory: whether group names are supported. */
                public const ushort NameSupport = 0x0000;
            }

            /** ZCL 3.6.2.2.1: the bits of NameSupport (and of the NameSupport attribute of Scenes). */
            public struct NameSupport {
                /** Bit 7: names are supported. */
                public const byte SUPPORTED = 0x80;
            }

            /** ZCL 3.6.2.4.1, command 0x00 (server to client): the result of Add Group. */
            public class AddGroupResponse {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.6.2.4.1: SUCCESS, DUPLICATE_EXISTS (already a member), INSUFFICIENT_SPACE or INVALID_VALUE. */
                ZclStatus status;
                /** The group of the request. */
                ushort    group_id;
            }

            /** ZCL 3.6.2.4.2, command 0x01 (server to client): the result of View Group. */
            public class ViewGroupResponse {
                public const byte COMMAND_ID = 0x01;
                /** ZCL 3.6.2.4.2: SUCCESS, NOT_FOUND or INVALID_VALUE. */
                ZclStatus        status;
                /** The group of the request. */
                ushort           group_id;
                /** ZCL 3.6.2.4.2: the name of the group; empty when names are not supported. */
                [D(+16)] string  group_name;
            }

            /** ZCL 3.6.2.4.3, command 0x02 (server to client): the result of Get Group Membership. */
            public class GetGroupMembershipResponse {
                public const byte COMMAND_ID = 0x02;
                /** ZCL 3.6.2.4.3: how many more groups the device can join: 0xFE that many or more, 0xFF unknown. */
                byte       capacity;
                /** ZCL 3.6.2.4.3: the groups of the request the endpoint belongs to, or all of its groups for an empty request. */
                ushort[,,] group_list;
            }

            /** ZCL 3.6.2.4.4, command 0x03 (server to client): the result of Remove Group. */
            public class RemoveGroupResponse {
                public const byte COMMAND_ID = 0x03;
                /** ZCL 3.6.2.4.4: SUCCESS, NOT_FOUND or INVALID_VALUE. */
                ZclStatus status;
                /** The group of the request. */
                ushort    group_id;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `GroupsServer` and sends the
        commands the server receives. The enums and constants of `GroupsServer` are also in its code (`_<@GroupsServer>`).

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
        struct GroupsClient : Host, _<@GroupsServer> {

            /** ZCL 3.6.2.3.2, command 0x00 (client to server): adds the endpoint to a group. */
            public class AddGroup {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.6.2.3.2: the group, 0x0001..0xFFF7. */
                ushort           group_id;
                /** ZCL 3.6.2.2.2: the name of the group, 0..16 characters, kept only when names are supported. */
                [D(+16)] string  group_name;
            }

            /** ZCL 3.6.2.3.3, command 0x01 (client to server): asks for the name of a group the endpoint belongs to. */
            public class ViewGroup {
                public const byte COMMAND_ID = 0x01;
                /** ZCL 3.6.2.3.3: the group. */
                ushort group_id;
            }

            /** ZCL 3.6.2.3.4, command 0x02 (client to server): asks which of the listed groups the endpoint belongs to; an empty list asks for all of them. */
            public class GetGroupMembership {
                public const byte COMMAND_ID = 0x02;
                /** ZCL 3.6.2.3.4: the groups to check. */
                ushort[,,] group_list;
            }

            /** ZCL 3.6.2.3.5, command 0x03 (client to server): removes the endpoint from a group, with the scenes of that group. */
            public class RemoveGroup {
                public const byte COMMAND_ID = 0x03;
                /** ZCL 3.6.2.3.5: the group. */
                ushort group_id;
            }

            /** ZCL 3.6.2.3.6, command 0x04 (client to server): removes the endpoint from every group, with their scenes. */
            public class RemoveAllGroups {
                public const byte COMMAND_ID = 0x04;
            }

            /** ZCL 3.6.2.3.7, command 0x05 (client to server): adds the endpoint to a group only while it is identifying (IdentifyTime above 0); no response. */
            public class AddGroupIfIdentifying {
                public const byte COMMAND_ID = 0x05;
                /** ZCL 3.6.2.3.7: the group. */
                ushort           group_id;
                /** ZCL 3.6.2.2.2: the name of the group, 0..16 characters. */
                [D(+16)] string  group_name;
            }
        }

        /**
        The client and the server side of the Groups cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface GroupsLink : Connects<GroupsClient, GroupsServer> {
            /** ZCL 3.6: the Groups cluster. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(GroupsClient.AddGroup, GroupsClient.ViewGroup, GroupsClient.GetGroupMembership, GroupsClient.RemoveGroup, GroupsClient.RemoveAllGroups, GroupsClient.AddGroupIfIdentifying)>/*ā*/]
            [____________r<(GroupsServer.AddGroupResponse, GroupsServer.ViewGroupResponse, GroupsServer.GetGroupMembershipResponse, GroupsServer.RemoveGroupResponse)>/*ÿ*/]
            struct GroupsCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class GroupsApsDelivery : Modify<ApsDelivery>, _<(GroupsClient.AddGroup, GroupsClient.ViewGroup, GroupsClient.GetGroupMembership, GroupsClient.RemoveGroup, GroupsClient.RemoveAllGroups, GroupsClient.AddGroupIfIdentifying, GroupsServer.AddGroupResponse, GroupsServer.ViewGroupResponse, GroupsServer.GetGroupMembershipResponse, GroupsServer.RemoveGroupResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class GroupsZclHeader : Modify<ZclHeader>, _<(GroupsClient.AddGroup, GroupsClient.ViewGroup, GroupsClient.GetGroupMembership, GroupsClient.RemoveGroup, GroupsClient.RemoveAllGroups, GroupsClient.AddGroupIfIdentifying, GroupsServer.AddGroupResponse, GroupsServer.ViewGroupResponse, GroupsServer.GetGroupMembershipResponse, GroupsServer.RemoveGroupResponse)> { }
    }
}
