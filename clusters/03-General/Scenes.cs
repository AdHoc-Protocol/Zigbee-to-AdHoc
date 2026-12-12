// Zigbee Cluster Library revision 8, 3.7 Scenes: the Scenes cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ScenesClient.AddScene'/>ĉ                      38
        <see cref='ScenesClient.CopyScene'/>Ē                     47
        <see cref='ScenesClient.EnhancedAddScene'/>Đ              45
        <see cref='ScenesClient.EnhancedViewScene'/>đ             46
        <see cref='ScenesClient.GetSceneMembership'/>ď            44
        <see cref='ScenesClient.RecallScene'/>Ď                   43
        <see cref='ScenesClient.RemoveAllScenes'/>Č               41
        <see cref='ScenesClient.RemoveScene'/>ċ                   40
        <see cref='ScenesClient.StoreScene'/>č                    42
        <see cref='ScenesClient.ViewScene'/>Ċ                     39
        <see cref='ScenesServer.AddSceneResponse'/>Ā              29
        <see cref='ScenesServer.Attribute'/>Ĕ
        <see cref='ScenesServer.Cluster'/>ē
        <see cref='ScenesServer.CopySceneResponse'/>Ĉ             37
        <see cref='ScenesServer.EnhancedAddSceneResponse'/>Ć      35
        <see cref='ScenesServer.EnhancedViewSceneResponse'/>ć     36
        <see cref='ScenesServer.ExtensionFieldSet'/>ÿ
        <see cref='ScenesServer.GetSceneMembershipResponse'/>ą    34
        <see cref='ScenesServer.RemoveAllScenesResponse'/>ă       32
        <see cref='ScenesServer.RemoveSceneResponse'/>Ă           31
        <see cref='ScenesServer.StoreSceneResponse'/>Ą            33
        <see cref='ScenesServer.ViewSceneResponse'/>ā             30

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
        <see cref='ZclScenes'/>ļŃǳǜĎ čİ

        hosts
        <see cref='ScenesServer'/>ÿ
        <see cref='ScenesClient'/>Ā

        connections
        <see cref='ScenesLink'/>ÿ

        states
        <see cref='ScenesLink.ScenesCluster'/>ÿ
    */
    /**
    ZCL 3.7 Scenes. The two sides of the cluster are hosts: `ScenesServer` holds the attributes and answers,
    `ScenesClient` uses them; they talk over `ScenesLink`. A device takes this project and runs the side it has.
    */
    public interface ZclScenes : ZigbeeCore {
        /**
        ZCL 3.7, cluster 0x0005: stores and recalls scenes: sets of attribute values of the other clusters on the
        endpoint (on/off, level, color...), each named by a group and a scene identifier. Without a profile
        setting, a device holds up to 16 scenes (3.7.2.3.2).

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
        struct ScenesServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0005;
            }

            /** ZCL 3.7.2.2, Table 3-40: the server attributes (the Scene Management Information set). */
            public enum Attribute : ushort {
                /** ZCL 3.7.2.2.1.1, uint8, read only, mandatory: the number of scenes in the scene table. */
                SceneCount = 0x0000,
                /** ZCL 3.7.2.2.1.2, uint8, read only, mandatory: the scene last invoked. */
                CurrentScene = 0x0001,
                /** ZCL 3.7.2.2.1.3, uint16, read only, mandatory: the group of the scene last invoked, 0 when it belongs to no group. */
                CurrentGroup = 0x0002,
                /** ZCL 3.7.2.2.1.4, bool, read only, mandatory: true while the state of the device matches CurrentScene and CurrentGroup. */
                SceneValid = 0x0003,
                /** ZCL 3.7.2.2.1.5, map8 (bit 7 as `Groups.NameSupport`), read only, mandatory: whether scene names are supported. */
                NameSupport = 0x0004,
                /** ZCL 3.7.2.2.1.6, EUI64, read only: the device that last changed the scene table. */
                LastConfiguredBy = 0x0005,
            }

            /**
            ZCL 3.7.2.3, Table 3-41: an extension field set of a scene: the attributes another cluster of the
            endpoint stores in it. Which attributes, and their order, are given by the scene table extensions of
            that cluster; the values follow one another with no data type identifiers, so they stay octets here.
            */
            public class ExtensionFieldSet {
                /** ZCL 3.7.2.3: the cluster the values belong to. */
                ushort      cluster_id;
                /** ZCL 3.7.2.3: the attribute values, in the order and layout of the cluster's scene table extensions. */
                Binary[,,]  attribute_values;
            }

            /** ZCL 3.7.2.5.1, command 0x00 (server to client): the result of Add Scene. */
            public class AddSceneResponse {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.7.2.5.1: SUCCESS, INSUFFICIENT_SPACE or INVALID_FIELD (the group is not in the group table). */
                ZclStatus status;
                /** The group of the request. */
                ushort    group_id;
                /** The scene of the request. */
                byte      scene_id;
            }

            /** ZCL 3.7.2.5.2, command 0x01 (server to client): the result of View Scene. */
            public class ViewSceneResponse {
                public const byte COMMAND_ID = 0x01;
                /** ZCL 3.7.2.5.2: SUCCESS, INVALID_FIELD or NOT_FOUND. */
                ZclStatus              status;
                /** The group of the request. */
                ushort                 group_id;
                /** The scene of the request. */
                byte                   scene_id;
                /** ZCL 3.7.2.5.2: on SUCCESS only: the transition time in seconds. */
                ushort?                transition_time;
                /** ZCL 3.7.2.5.2: on SUCCESS only: the name of the scene. */
                [D(+16)] string?       scene_name;
                /** ZCL 3.7.2.5.2: on SUCCESS only: the stored values. */
                ExtensionFieldSet[,,]  extension_field_sets;
            }

            /** ZCL 3.7.2.5.3, command 0x02 (server to client): the result of Remove Scene. */
            public class RemoveSceneResponse {
                public const byte COMMAND_ID = 0x02;
                /** ZCL 3.7.2.5.3: SUCCESS, INVALID_FIELD or NOT_FOUND. */
                ZclStatus status;
                /** The group of the request. */
                ushort    group_id;
                /** The scene of the request. */
                byte      scene_id;
            }

            /** ZCL 3.7.2.5.4, command 0x03 (server to client): the result of Remove All Scenes. */
            public class RemoveAllScenesResponse {
                public const byte COMMAND_ID = 0x03;
                /** ZCL 3.7.2.5.4: SUCCESS or INVALID_FIELD. */
                ZclStatus status;
                /** The group of the request. */
                ushort    group_id;
            }

            /** ZCL 3.7.2.5.5, command 0x04 (server to client): the result of Store Scene. */
            public class StoreSceneResponse {
                public const byte COMMAND_ID = 0x04;
                /** ZCL 3.7.2.5.5: SUCCESS, INSUFFICIENT_SPACE or INVALID_FIELD. */
                ZclStatus status;
                /** The group of the request. */
                ushort    group_id;
                /** The scene of the request. */
                byte      scene_id;
            }

            /** ZCL 3.7.2.5.6, command 0x06 (server to client): the result of Get Scene Membership. */
            public class GetSceneMembershipResponse {
                public const byte COMMAND_ID = 0x06;
                /** ZCL 3.7.2.5.6: SUCCESS or INVALID_FIELD. */
                ZclStatus status;
                /** ZCL 3.7.2.5.6: how many more scenes the table can hold: 0xFE that many or more, 0xFF unknown. */
                byte      capacity;
                /** The group of the request. */
                ushort    group_id;
                /** ZCL 3.7.2.5.6: on SUCCESS only: the scenes of the group. */
                byte[,,]  scene_list;
            }

            /** ZCL 3.7.2.5.7, command 0x40 (server to client): the result of Enhanced Add Scene. */
            public class EnhancedAddSceneResponse {
                public const byte COMMAND_ID = 0x40;
                /** As in Add Scene Response. */
                ZclStatus status;
                /** The group of the request. */
                ushort    group_id;
                /** The scene of the request. */
                byte      scene_id;
            }

            /** ZCL 3.7.2.5.8, command 0x41 (server to client): the result of Enhanced View Scene, with the transition time in tenths of a second. */
            public class EnhancedViewSceneResponse {
                public const byte COMMAND_ID = 0x41;
                /** As in View Scene Response. */
                ZclStatus              status;
                /** The group of the request. */
                ushort                 group_id;
                /** The scene of the request. */
                byte                   scene_id;
                /** On SUCCESS only: the transition time in tenths of a second. */
                ushort?                transition_time;
                /** On SUCCESS only: the name of the scene. */
                [D(+16)] string?       scene_name;
                /** On SUCCESS only: the stored values. */
                ExtensionFieldSet[,,]  extension_field_sets;
            }

            /** ZCL 3.7.2.5.9, command 0x42 (server to client): the result of Copy Scene. */
            public class CopySceneResponse {
                public const byte COMMAND_ID = 0x42;
                /** ZCL 3.7.2.5.9, Table 3-44: SUCCESS, INVALID_FIELD (a group is not in the group table) or INSUFFICIENT_SPACE. */
                ZclStatus status;
                /** The source group of the request. */
                ushort    group_id_from;
                /** The source scene of the request. */
                byte      scene_id_from;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ScenesServer` and sends the
        commands the server receives. The enums and constants of `ScenesServer` are also in its code (`_<@ScenesServer>`).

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
        struct ScenesClient : Host, _<@ScenesServer> {

            /** ZCL 3.7.2.4.2, command 0x00 (client to server): adds a scene, with its transition time in seconds. */
            public class AddScene {
                public const byte COMMAND_ID = 0x00;
                /** ZCL 3.7.2.4.2: the group of the scene, 0x0000..0xFFF7 (0: no group). */
                ushort                 group_id;
                /** ZCL 3.7.2.4.2: the scene, unique within the group. */
                byte                   scene_id;
                /** ZCL 3.7.2.4.2: the time to move to the scene, in seconds. */
                ushort                 transition_time;
                /** ZCL 3.7.2.3.1: the name of the scene, 0..16 characters, dropped when names are not supported. */
                [D(+16)] string        scene_name;
                /** ZCL 3.7.2.4.2: the values of the other clusters the scene sets. */
                ScenesServer.ExtensionFieldSet[,,]  extension_field_sets;
            }

            /** ZCL 3.7.2.4.3, command 0x01 (client to server): asks for the content of a scene. */
            public class ViewScene {
                public const byte COMMAND_ID = 0x01;
                /** ZCL 3.7.2.4.3: the group of the scene. */
                ushort group_id;
                /** ZCL 3.7.2.4.3: the scene. */
                byte   scene_id;
            }

            /** ZCL 3.7.2.4.4, command 0x02 (client to server): removes a scene. */
            public class RemoveScene {
                public const byte COMMAND_ID = 0x02;
                /** ZCL 3.7.2.4.4: the group of the scene. */
                ushort group_id;
                /** ZCL 3.7.2.4.4: the scene. */
                byte   scene_id;
            }

            /** ZCL 3.7.2.4.5, command 0x03 (client to server): removes every scene of a group. */
            public class RemoveAllScenes {
                public const byte COMMAND_ID = 0x03;
                /** ZCL 3.7.2.4.5: the group. */
                ushort group_id;
            }

            /** ZCL 3.7.2.4.6, command 0x04 (client to server): stores the current state of the endpoint as a scene, creating or replacing it. */
            public class StoreScene {
                public const byte COMMAND_ID = 0x04;
                /** ZCL 3.7.2.4.6: the group of the scene. */
                ushort group_id;
                /** ZCL 3.7.2.4.6: the scene. */
                byte   scene_id;
            }

            /** ZCL 3.7.2.4.7, command 0x05 (client to server): moves the endpoint to a stored scene. */
            public class RecallScene {
                public const byte COMMAND_ID = 0x05;
                /** ZCL 3.7.2.4.7: the group of the scene. */
                ushort  group_id;
                /** ZCL 3.7.2.4.7: the scene. */
                byte    scene_id;
                /** ZCL 3.7.2.4.7: optional: a transition time in tenths of a second that replaces the stored one; absent or 0xFFFF keeps the stored one. */
                ushort? transition_time;
            }

            /** ZCL 3.7.2.4.8, command 0x06 (client to server): asks which scenes of a group the endpoint holds. */
            public class GetSceneMembership {
                public const byte COMMAND_ID = 0x06;
                /** ZCL 3.7.2.4.8: the group. */
                ushort group_id;
            }

            /** ZCL 3.7.2.4.9, command 0x40 (client to server): as Add Scene, with the transition time in tenths of a second. */
            public class EnhancedAddScene {
                public const byte COMMAND_ID = 0x40;
                /** ZCL 3.7.2.4.9: the group of the scene. */
                ushort                 group_id;
                /** ZCL 3.7.2.4.9: the scene. */
                byte                   scene_id;
                /** ZCL 3.7.2.4.9: the time to move to the scene, in tenths of a second. */
                ushort                 transition_time;
                /** ZCL 3.7.2.3.1: the name of the scene, 0..16 characters. */
                [D(+16)] string        scene_name;
                /** ZCL 3.7.2.4.9: the values of the other clusters the scene sets. */
                ScenesServer.ExtensionFieldSet[,,]  extension_field_sets;
            }

            /** ZCL 3.7.2.4.10, command 0x41 (client to server): as View Scene; the answer gives the transition time in tenths of a second. */
            public class EnhancedViewScene {
                public const byte COMMAND_ID = 0x41;
                /** ZCL 3.7.2.4.10: the group of the scene. */
                ushort group_id;
                /** ZCL 3.7.2.4.10: the scene. */
                byte   scene_id;
            }

            /** ZCL 3.7.2.4.11, command 0x42 (client to server): copies a scene, or every scene of a group, to another group or scene. */
            public class CopyScene {
                public const byte COMMAND_ID = 0x42;
                /** ZCL 3.7.2.4.11.1, Figure 3-27: bit 0 of the mode field: copy every scene of the source group; the scene identifiers of the command are then ignored. */
                bool     copy_all_scenes;
                /** ZCL 3.7.2.4.11.2: the source group. */
                ushort   group_id_from;
                /** ZCL 3.7.2.4.11.3: the source scene. */
                byte     scene_id_from;
                /** ZCL 3.7.2.4.11.4: the destination group. */
                ushort   group_id_to;
                /** ZCL 3.7.2.4.11.5: the destination scene. */
                byte     scene_id_to;
            }
        }

        /**
        The client and the server side of the Scenes cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ScenesLink : Connects<ScenesClient, ScenesServer> {
            /** ZCL 3.7: the Scenes cluster. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(ScenesClient.AddScene, ScenesClient.ViewScene, ScenesClient.RemoveScene, ScenesClient.RemoveAllScenes, ScenesClient.StoreScene, ScenesClient.RecallScene, ScenesClient.GetSceneMembership, ScenesClient.EnhancedAddScene, ScenesClient.EnhancedViewScene, ScenesClient.CopyScene)>/*ā*/]
            [____________r<(ScenesServer.AddSceneResponse, ScenesServer.ViewSceneResponse, ScenesServer.RemoveSceneResponse, ScenesServer.RemoveAllScenesResponse, ScenesServer.StoreSceneResponse, ScenesServer.GetSceneMembershipResponse, ScenesServer.EnhancedAddSceneResponse, ScenesServer.EnhancedViewSceneResponse, ScenesServer.CopySceneResponse)>/*ÿ*/]
            struct ScenesCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ScenesApsDelivery : Modify<ApsDelivery>, _<(ScenesClient.AddScene, ScenesClient.ViewScene, ScenesClient.RemoveScene, ScenesClient.RemoveAllScenes, ScenesClient.StoreScene, ScenesClient.RecallScene, ScenesClient.GetSceneMembership, ScenesClient.EnhancedAddScene, ScenesClient.EnhancedViewScene, ScenesClient.CopyScene, ScenesServer.AddSceneResponse, ScenesServer.ViewSceneResponse, ScenesServer.RemoveSceneResponse, ScenesServer.RemoveAllScenesResponse, ScenesServer.StoreSceneResponse, ScenesServer.GetSceneMembershipResponse, ScenesServer.EnhancedAddSceneResponse, ScenesServer.EnhancedViewSceneResponse, ScenesServer.CopySceneResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ScenesZclHeader : Modify<ZclHeader>, _<(ScenesClient.AddScene, ScenesClient.ViewScene, ScenesClient.RemoveScene, ScenesClient.RemoveAllScenes, ScenesClient.StoreScene, ScenesClient.RecallScene, ScenesClient.GetSceneMembership, ScenesClient.EnhancedAddScene, ScenesClient.EnhancedViewScene, ScenesClient.CopyScene, ScenesServer.AddSceneResponse, ScenesServer.ViewSceneResponse, ScenesServer.RemoveSceneResponse, ScenesServer.RemoveAllScenesResponse, ScenesServer.StoreSceneResponse, ScenesServer.GetSceneMembershipResponse, ScenesServer.EnhancedAddSceneResponse, ScenesServer.EnhancedViewSceneResponse, ScenesServer.CopySceneResponse)> { }
    }
}
