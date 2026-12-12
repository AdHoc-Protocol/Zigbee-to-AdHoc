// Zigbee Cluster Library revision 8, Partition: the Partition cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='PartitionClient.ReadHandshakeParam'/>Ą            32
        <see cref='PartitionClient.TransferPartitionedFrame'/>ă      31
        <see cref='PartitionClient.WriteHandshakeParam'/>ą           33
        <see cref='PartitionServer.Attribute'/>ć
        <see cref='PartitionServer.Cluster'/>Ć
        <see cref='PartitionServer.MultipleAck'/>ÿ                   29
        <see cref='PartitionServer.PartitionReadRecord'/>Ă
        <see cref='PartitionServer.PartitionWriteRecord'/>ā
        <see cref='PartitionServer.ReadHandshakeParamResponse'/>Ā    30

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
        <see cref='ZclPartition'/>đŃǳǜĎ Ʒį

        hosts
        <see cref='PartitionServer'/>ÿ
        <see cref='PartitionClient'/>Ā

        connections
        <see cref='PartitionLink'/>ÿ

        states
        <see cref='PartitionLink.PartitionCluster'/>ÿ
    */
    /**
    ZCL Partition. The two sides of the cluster are hosts: `PartitionServer` holds the attributes and answers,
    `PartitionClient` uses them; they talk over `PartitionLink`. A device takes this project and runs the side it has.
    */
    public interface ZclPartition : ZigbeeCore {
        /**
        ZCL 9.6: Partition, a way to send a frame larger than APS fragmentation allows: the frame is cut into
        blocks of `PartitionedFrameSize` octets, sent one by one with Transfer Partitioned Frame and acknowledged
        in groups of `NumberOfAckFrame` blocks by Multiple ACK, which also lists the blocks missing. A handshake
        (Read/Write Handshake Param) first agrees on the parameters for the cluster whose frame is partitioned;
        the ZCL transaction number of that frame ties the blocks together. The commands are unicast only.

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
        struct PartitionServer : Host {

            /** ZCL 9.6.2.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0016;
            }

            /** ZCL 9.6.3.2, Table 9-29: the attributes of the server: the parameters of a partitioned transfer. */
            public enum Attribute : ushort {
                /** uint16, read only, default 0x0500: the largest frame (ZCL header and payload) the device can receive, in multiples of PartitionedFrameSize. Mandatory. */
                MaximumIncomingTransferSize = 0x0000,
                /** uint16, read only, default 0x0500: the largest frame the device can send, in multiples of PartitionedFrameSize. Mandatory. */
                MaximumOutgoingTransferSize = 0x0001,
                /** uint8, read/write, default 0x50 (80 octets): the size of one block. Spelled PartionedFrameSize in the table. Mandatory. */
                PartitionedFrameSize = 0x0002,
                /** uint16, read/write, default 0x0500: the size of the large frame, in multiples of PartitionedFrameSize; the last block is padded with zeros. Mandatory. */
                LargeFrameSize = 0x0003,
                /** uint8, read/write, default 0x64: blocks received before a Multiple ACK is due; 0 means no acknowledgement at all (blocks follow each other every InterframeDelay). Mandatory. */
                NumberOfAckFrame = 0x0004,
                /** uint16, read only: milliseconds the receiver waits after the last expected block before sending Multiple ACK; by default derived from apsAckWaitDuration, InterframeDelay and NumberOfAckFrame. Mandatory. */
                NackTimeout = 0x0005,
                /** uint8, read/write, default apsInterframeDelay (10 ms without APS fragmentation): milliseconds between two blocks; 0 is not allowed. Mandatory. */
                InterframeDelay = 0x0006,
                /** uint8, read only, default 3: how many times the sender repeats a group of blocks that got no Multiple ACK in SenderTimeout. Mandatory. */
                NumberOfSendRetries = 0x0007,
                /** uint16, read only: how long the sender waits for a Multiple ACK before repeating; by default derived from apsAckWaitDuration, InterframeDelay and NumberOfAckFrame. Mandatory. */
                SenderTimeout = 0x0008,
                /** uint16, read only: how long the receiver waits for the next block before giving the transfer up; by default derived from the other timing attributes. Mandatory. */
                ReceiverTimeout = 0x0009,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            #region ZCL 9.6.3.4, Table 9-31: commands the server sends.

            /**
            ZCL 9.6.3.4.1: acknowledges a group of blocks. No NACK id: every block arrived and the sender goes
            on with the next group; otherwise the sender repeats the blocks listed. Over the air the options
            octet says whether ids take one octet or two. Mandatory.
            */
            public class MultipleAck {
                public const byte COMMAND_ID = 0x00;
                /** The index of the first block of the group acknowledged. */
                ushort first_frame_id;
                /** The indexes (partition indicators) of the blocks still missing after NackTimeout. */
                ushort[,,] nack_ids;
            }

            /** ZCL 9.6.3.4.2: the answer to Read Handshake Param. Mandatory. */
            public class ReadHandshakeParamResponse {
                public const byte COMMAND_ID = 0x01;
                /** The cluster whose frame will be partitioned. */
                ushort partitioned_cluster_id;
                /** One record per attribute asked, as in the Read Attributes Response of ZCL 2.5.2. */
                PartitionReadRecord[,,] read_records;
            }
            #endregion

            /** ZCL 9.6.3.3.3, Figure 9-12: one attribute value of a Write Handshake Param command (the record of ZCL 2.5.3). */
            public class PartitionWriteRecord {
                /** The Partition attribute. */
                ushort attribute_id;
                /** The ZCL data type of the value (ZCL 2.6.2). */
                byte attribute_data_type;
                /** The value, encoded as its data type says. */
                [D(255)] Binary[,,] attribute_data;
            }

            /** ZCL 9.6.3.4.2, Figure 9-16: one attribute of a Read Handshake Param Response (the record of ZCL 2.5.2). */
            public class PartitionReadRecord {
                /** The Partition attribute. */
                ushort attribute_id;
                /** SUCCESS, or why the attribute could not be read. */
                ZclStatus status;
                /** The ZCL data type of the value (ZCL 2.6.2); only on success. */
                byte? attribute_data_type;
                /** The value, encoded as its data type says; only on success. */
                [D(255)] Binary[,,] attribute_data;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `PartitionServer` and sends the
        commands the server receives. The enums and constants of `PartitionServer` are also in its code (`_<@PartitionServer>`).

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
        struct PartitionClient : Host, _<@PartitionServer> {

            #region ZCL 9.6.3.3, Table 9-30: commands the server receives.

            /**
            ZCL 9.6.3.3.1: one block of the large frame. Over the air the options octet says whether this is
            the first block of a group and whether the partition indicator takes one octet or two. Mandatory.
            */
            public class TransferPartitionedFrame {
                public const byte COMMAND_ID = 0x00;
                /** Options bit 0: this block starts a group of NumberOfAckFrame blocks. */
                bool first_block;
                /** In the first block: the total number of blocks; in the others: the index of the block, from 1. One or two octets over the air (options bit 1). */
                ushort partition_indicator;
                /** The block. */
                [D(255)] Binary[,,] partitioned_frame;
            }

            /** ZCL 9.6.3.3.2: read the partition parameters to use for a frame of the given cluster. Answered by Read Handshake Param Response. Mandatory. */
            public class ReadHandshakeParam {
                public const byte COMMAND_ID = 0x01;
                /** The cluster whose frame will be partitioned. */
                ushort partitioned_cluster_id;
                /** The Partition attributes to read. */
                ushort[,,] attribute_ids;
            }

            /** ZCL 9.6.3.3.3: set the partition parameters for a frame of the given cluster; this registers the transfer. Mandatory. */
            public class WriteHandshakeParam {
                public const byte COMMAND_ID = 0x02;
                /** The cluster whose frame will be partitioned. */
                ushort partitioned_cluster_id;
                /** The attribute values to write, as in the Write Attributes command of ZCL 2.5.3. */
                PartitionServer.PartitionWriteRecord[,,] write_records;
            }
            #endregion
        }

        /**
        The client and the server side of the Partition cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface PartitionLink : Connects<PartitionClient, PartitionServer> {
            /** ZCL 9.6: Partition. Left = client (the sender of the large frame), right = server. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(PartitionClient.TransferPartitionedFrame, PartitionClient.ReadHandshakeParam, PartitionClient.WriteHandshakeParam)>/*ā*/]
            [____________r<(PartitionServer.MultipleAck, PartitionServer.ReadHandshakeParamResponse)>/*ÿ*/]
            struct PartitionCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class PartitionApsDelivery : Modify<ApsDelivery>, _<(PartitionClient.TransferPartitionedFrame, PartitionClient.ReadHandshakeParam, PartitionClient.WriteHandshakeParam, PartitionServer.MultipleAck, PartitionServer.ReadHandshakeParamResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class PartitionZclHeader : Modify<ZclHeader>, _<(PartitionClient.TransferPartitionedFrame, PartitionClient.ReadHandshakeParam, PartitionClient.WriteHandshakeParam, PartitionServer.MultipleAck, PartitionServer.ReadHandshakeParamResponse)> { }
    }
}
