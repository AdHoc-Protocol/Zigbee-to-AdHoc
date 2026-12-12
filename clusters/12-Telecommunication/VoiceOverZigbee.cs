// Zigbee Cluster Library revision 8, VoiceOverZigbee: the VoiceOverZigbee cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='VoiceOverZigbeeClient.ControlResponse'/>ą                35
        <see cref='VoiceOverZigbeeClient.EstablishmentRequest'/>Ă           32
        <see cref='VoiceOverZigbeeClient.VoiceTransmission'/>ă              33
        <see cref='VoiceOverZigbeeClient.VoiceTransmissionCompletion'/>Ą    34
        <see cref='VoiceOverZigbeeServer.AckNak'/>Ď
        <see cref='VoiceOverZigbeeServer.Attribute'/>ć
        <see cref='VoiceOverZigbeeServer.Cluster'/>Ć
        <see cref='VoiceOverZigbeeServer.CodecRate'/>Ċ
        <see cref='VoiceOverZigbeeServer.CodecType'/>Ĉ
        <see cref='VoiceOverZigbeeServer.CompressionType'/>ċ
        <see cref='VoiceOverZigbeeServer.Control'/>ā                        31
        <see cref='VoiceOverZigbeeServer.ControlType'/>Đ
        <see cref='VoiceOverZigbeeServer.EstablishmentResponse'/>ÿ          29
        <see cref='VoiceOverZigbeeServer.OptionFlags'/>Č
        <see cref='VoiceOverZigbeeServer.SamplingFrequency'/>ĉ
        <see cref='VoiceOverZigbeeServer.ServiceType'/>č
        <see cref='VoiceOverZigbeeServer.VoiceError'/>ď
        <see cref='VoiceOverZigbeeServer.VoiceTransmissionResponse'/>Ā      30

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
        <see cref='ZclVoiceOverZigbee'/>ŕŃǳǜĎ Ŀİ

        hosts
        <see cref='VoiceOverZigbeeServer'/>ÿ
        <see cref='VoiceOverZigbeeClient'/>Ā

        connections
        <see cref='VoiceOverZigbeeLink'/>ÿ

        states
        <see cref='VoiceOverZigbeeLink.VoiceOverZigbeeCluster'/>ÿ
    */
    /**
    ZCL VoiceOverZigbee. The two sides of the cluster are hosts: `VoiceOverZigbeeServer` holds the attributes and answers,
    `VoiceOverZigbeeClient` uses them; they talk over `VoiceOverZigbeeLink`. A device takes this project and runs the side it has.
    */
    public interface ZclVoiceOverZigbee : ZigbeeCore {
        /**
        ZCL 12.3: Voice over Zigbee, voice between two devices: a person to a person, or a person to a device
        (a spoken command). The source asks the destination for a connection with a codec; voice data follow,
        numbered by the ZCL transaction sequence number so the destination can detect losses and reorder; large
        data may use the Partition cluster.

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
        struct VoiceOverZigbeeServer : Host {

            /** ZCL 12.3.2.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0904;
            }

            /** ZCL 12.3.3.2, Table 12-18: the attributes of the server. */
            public enum Attribute : ushort {
                /** enum8 `CodecType`, read/write: the default codec. Mandatory. */
                CodecType = 0x0000,
                /** enum8 `SamplingFrequency`, read/write: the sampling frequency. Mandatory. */
                SamplingFrequency = 0x0001,
                /** enum8 `CodecRate`, read/write: the codec rate. Mandatory. */
                CodecRate = 0x0002,
                /** uint8: tenths of a second without a response after which an establishment is dropped. Mandatory. */
                EstablishmentTimeout = 0x0003,
                /** enum8 `CodecType`, read/write: an additional codec the device supports. Optional. */
                CodecTypeSub1 = 0x0004,
                /** enum8 `CodecType`, read/write: an additional codec the device supports. Optional. */
                CodecTypeSub2 = 0x0005,
                /** enum8 `CodecType`, read/write: an additional codec the device supports. Optional. */
                CodecTypeSub3 = 0x0006,
                /** enum8 `CompressionType`: the compression of the voice data. Optional. */
                CompressionType = 0x0007,
                /** The compression rate; its meaning depends on the compression type. Optional. */
                CompressionRate = 0x0008,
                /** map8 `OptionFlags`, read/write: optional functions. Optional. */
                OptionFlags = 0x0009,
                /** uint8, read/write: the voice loudness threshold of the transmission. Optional. */
                Threshold = 0x000A,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 12.3.3.2.1.1: the voice codecs. */
            public enum CodecType : byte {
                /** ITU-T G.711, PCM. */
                G711Pcm = 0x01,
                /** ITU-T G.726, ADPCM. */
                G726Adpcm = 0x02,
                /** CELP, the codec of CDMA mobile systems. */
                Celp = 0x03,
                /** AMR, the 3GPP adaptive multi-rate codec. */
                Amr = 0x04,
            }

            /** ZCL 12.3.3.2.1.2: the sampling frequencies (8 kHz for PCM, ADPCM and CELP; 3.5 or 7 kHz for AMR). */
            public enum SamplingFrequency : byte {
                /** 8 kHz. */
                Sf8K = 0x01,
                /** 7 kHz. */
                Sf7K = 0x02,
                /** 3.5 kHz. */
                Sf3p5K = 0x03,
            }

            /** ZCL 12.3.3.2.1.3: the codec rates, in kbit/s. */
            public enum CodecRate : byte {
                /** 64 kbit/s (PCM). */
                Cr64K = 0x01,
                /** 40 kbit/s (ADPCM). */
                Cr40K = 0x02,
                /** 32 kbit/s (ADPCM). */
                Cr32K = 0x03,
                /** 24 kbit/s (ADPCM). */
                Cr24K = 0x04,
                /** 16 kbit/s (ADPCM). */
                Cr16K = 0x05,
                /** 8 kbit/s (CELP). */
                Cr8K = 0x06,
                /** 6.3 kbit/s. */
                Cr6p3K = 0x07,
                /** 5.3 kbit/s (CELP). */
                Cr5p3K = 0x08,
                /** AMR narrow band. */
                CrAmrNb = 0x09,
                /** AMR wide band. */
                CrAmrWb = 0x0A,
            }

            /** ZCL 12.3.3.2.1.6: the compression of PCM data. */
            public enum CompressionType : byte {
                /** A-law (Europe). */
                ALaw = 0x01,
                /** mu-law (USA, Japan). */
                ULaw = 0x02,
            }

            /** ZCL 12.3.3.2.1.8, Figure 12-54: optional functions. */
            [Flags]
            public enum OptionFlags : byte {
                /** Bit 0: the occupancy sensor is active. */
                Occupancy = 0x01,
                /** Bit 1: packet loss concealment is on. */
                PacketLossConcealment = 0x02,
                /** Bit 2: voice activity detection (telling silence from speech) is on. */
                VoiceActivityDetection = 0x04,
            }

            /** ZCL 12.3.3.3.1: the kind of voice service. */
            public enum ServiceType : byte {
                /** Between people. */
                HumanToHuman = 0x00,
                /** A person controlling a device by voice. */
                HumanToDevice = 0x01,
            }

            /** ZCL 12.3.3.3.4 and 12.3.3.4.2: acknowledgement values. */
            public enum AckNak : byte {
                /** Negative acknowledgement. */
                Nak = 0x00,
                /** Acknowledgement. */
                Ack = 0x01,
            }

            /** ZCL 12.3.3.4.1, Table 12-21: why voice data could not be processed. */
            public enum VoiceError : byte {
                /** The voice data could not be decoded. */
                FailureToDecode = 0x00,
                /** The voice data came out of order. */
                WrongOrder = 0x01,
            }

            /** ZCL 12.3.3.4.3: what the destination asks of the source. */
            public enum ControlType : byte {
                /** Start sending voice data. */
                Play = 0x01,
                /** Stop sending voice data. */
                Stop = 0x02,
                /** End the connection. */
                Disconnect = 0x03,
            }

            #region ZCL 12.3.3.4, Table 12-20: commands the destination of the voice (server) sends.

            /**
            ZCL 12.3.3.4.2: the answer to Establishment Request. A Nak for an unsupported codec carries a codec
            the destination supports; the source may ask again with it. Mandatory.
            */
            public class EstablishmentResponse {
                public const byte COMMAND_ID = 0x00;
                /** Ack or Nak. */
                AckNak ack_nak;
                /** With a Nak: the codec to use instead. */
                CodecType? codec_type;
            }

            /** ZCL 12.3.3.4.1: reports an error in received voice data. Mandatory. */
            public class VoiceTransmissionResponse {
                public const byte COMMAND_ID = 0x01;
                /** The ZCL transaction sequence number of the voice data in error. */
                byte sequence_number;
                /** The error. */
                VoiceError error_flag;
            }

            /** ZCL 12.3.3.4.3: the destination controls the source (walkie-talkie, radio listening). Optional. */
            public class Control {
                public const byte COMMAND_ID = 0x02;
                /** Play, stop or disconnect. */
                ControlType control_type;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `VoiceOverZigbeeServer` and sends the
        commands the server receives. The enums and constants of `VoiceOverZigbeeServer` are also in its code (`_<@VoiceOverZigbeeServer>`).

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
        struct VoiceOverZigbeeClient : Host, _<@VoiceOverZigbeeServer> {

            #region ZCL 12.3.3.3, Table 12-19: commands the destination of the voice (server) receives.

            /**
            ZCL 12.3.3.3.1: the source asks for a voice connection. Over the air a flag octet says which of
            the optional fields follow; here they are nullable. Answered by Establishment Response. Mandatory.
            */
            public class EstablishmentRequest {
                public const byte COMMAND_ID = 0x00;
                /** The codec. */
                VoiceOverZigbeeServer.CodecType codec_type;
                /** The sampling frequency. */
                VoiceOverZigbeeServer.SamplingFrequency sampling_frequency;
                /** The codec rate. */
                VoiceOverZigbeeServer.CodecRate codec_rate;
                /** The kind of service. */
                VoiceOverZigbeeServer.ServiceType service_type;
                /** An additional codec the source supports (flag bit 0). */
                VoiceOverZigbeeServer.CodecType? codec_type_sub1;
                /** An additional codec the source supports (flag bit 1). */
                VoiceOverZigbeeServer.CodecType? codec_type_sub2;
                /** An additional codec the source supports (flag bit 2). */
                VoiceOverZigbeeServer.CodecType? codec_type_sub3;
                /** The compression (flag bit 3, with compression_rate). */
                VoiceOverZigbeeServer.CompressionType? compression_type;
                /** The compression rate (flag bit 3). */
                byte? compression_rate;
            }

            /** ZCL 12.3.3.3.2: voice data. Mandatory. */
            public class VoiceTransmission {
                public const byte COMMAND_ID = 0x01;
                /** The encoded voice. */
                [D(65535)] Binary[,,] voice_data;
            }

            /** ZCL 12.3.3.3.3: the source has sent all its voice data. The figure gives no named field. Optional. */
            public class VoiceTransmissionCompletion {
                public const byte COMMAND_ID = 0x02;
            }

            /** ZCL 12.3.3.3.4: the source answers a Control command. Optional. */
            public class ControlResponse {
                public const byte COMMAND_ID = 0x03;
                /** Ack or Nak. */
                VoiceOverZigbeeServer.AckNak ack_nak;
            }
            #endregion
        }

        /**
        The client and the server side of the VoiceOverZigbee cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface VoiceOverZigbeeLink : Connects<VoiceOverZigbeeClient, VoiceOverZigbeeServer> {
            /** ZCL 12.3: Voice over Zigbee. Left = the voice source (client), right = the voice destination (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(VoiceOverZigbeeClient.EstablishmentRequest, VoiceOverZigbeeClient.VoiceTransmission, VoiceOverZigbeeClient.VoiceTransmissionCompletion, VoiceOverZigbeeClient.ControlResponse)>/*ā*/]
            [____________r<(VoiceOverZigbeeServer.EstablishmentResponse, VoiceOverZigbeeServer.VoiceTransmissionResponse, VoiceOverZigbeeServer.Control)>/*ÿ*/]
            struct VoiceOverZigbeeCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class VoiceOverZigbeeApsDelivery : Modify<ApsDelivery>, _<(VoiceOverZigbeeClient.EstablishmentRequest, VoiceOverZigbeeClient.VoiceTransmission, VoiceOverZigbeeClient.VoiceTransmissionCompletion, VoiceOverZigbeeClient.ControlResponse, VoiceOverZigbeeServer.EstablishmentResponse, VoiceOverZigbeeServer.VoiceTransmissionResponse, VoiceOverZigbeeServer.Control)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class VoiceOverZigbeeZclHeader : Modify<ZclHeader>, _<(VoiceOverZigbeeClient.EstablishmentRequest, VoiceOverZigbeeClient.VoiceTransmission, VoiceOverZigbeeClient.VoiceTransmissionCompletion, VoiceOverZigbeeClient.ControlResponse, VoiceOverZigbeeServer.EstablishmentResponse, VoiceOverZigbeeServer.VoiceTransmissionResponse, VoiceOverZigbeeServer.Control)> { }
    }
}
