// Zigbee Cluster Library revision 8, OtaUpgrade: the OtaUpgrade cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='OtaUpgradeClient.ImageBlockRequest'/>Ĉ                  35
        <see cref='OtaUpgradeClient.ImagePageRequest'/>ĉ                   36
        <see cref='OtaUpgradeClient.QueryDeviceSpecificFileRequest'/>ċ     38
        <see cref='OtaUpgradeClient.QueryNextImageRequest'/>ć              34
        <see cref='OtaUpgradeClient.UpgradeEndRequest'/>Ċ                  37
        <see cref='OtaUpgradeServer.Attribute'/>č
        <see cref='OtaUpgradeServer.Cluster'/>Č
        <see cref='OtaUpgradeServer.HeaderFieldControl'/>Ĕ
        <see cref='OtaUpgradeServer.ImageBlockResponse'/>ā                 31
        <see cref='OtaUpgradeServer.ImageNotify'/>ÿ                        29
        <see cref='OtaUpgradeServer.ImageNotifyPayloadType'/>đ
        <see cref='OtaUpgradeServer.ImageTypes'/>ē
        <see cref='OtaUpgradeServer.ImageUpgradeStatus'/>Ď
        <see cref='OtaUpgradeServer.OtaFile'/>Ē
        <see cref='OtaUpgradeServer.OtaFileHeader'/>Ć
        <see cref='OtaUpgradeServer.OtaImageBlock'/>Ą
        <see cref='OtaUpgradeServer.OtaWaitForData'/>ą
        <see cref='OtaUpgradeServer.QueryDeviceSpecificFileResponse'/>ă    33
        <see cref='OtaUpgradeServer.QueryNextImageResponse'/>Ā             30
        <see cref='OtaUpgradeServer.SecurityCredentialVersion'/>Ė
        <see cref='OtaUpgradeServer.TagId'/>ė
        <see cref='OtaUpgradeServer.UpgradeActivationPolicy'/>ď
        <see cref='OtaUpgradeServer.UpgradeEndResponse'/>Ă                 32
        <see cref='OtaUpgradeServer.UpgradeTimeoutPolicy'/>Đ
        <see cref='OtaUpgradeServer.ZigbeeStackVersion'/>ĕ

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
        <see cref='ZclOtaUpgrade'/>ĎŃǳǜĎ Ʊį

        hosts
        <see cref='OtaUpgradeServer'/>ÿ
        <see cref='OtaUpgradeClient'/>Ā

        connections
        <see cref='OtaUpgradeLink'/>ÿ

        states
        <see cref='OtaUpgradeLink.OtaUpgradeCluster'/>ÿ
    */
    /**
    ZCL OtaUpgrade. The two sides of the cluster are hosts: `OtaUpgradeServer` holds the attributes and answers,
    `OtaUpgradeClient` uses them; they talk over `OtaUpgradeLink`. A device takes this project and runs the side it has.
    */
    public interface ZclOtaUpgrade : ZigbeeCore {
        /**
        ZCL 11.3 to 11.13: the OTA Upgrade cluster. A client discovers a server (11.8), asks it for a newer
        image (Query Next Image), downloads it in blocks (Image Block / Image Page requests), tells the server
        it is done (Upgrade End Request) and switches to the new image when the server says (Upgrade End
        Response). Times (current time, upgrade time, request time) are UTC seconds; a current time of zero
        makes the other time an offset from now (11.11.4).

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
        struct OtaUpgradeServer : Host {

            /** ZCL 11.3.1.3: the cluster identifier. */
            public struct Cluster {
                public const ushort ID = 0x0019;
            }

            /** ZCL 11.10, Table 11-10: the attributes; they are on the client (the device upgraded). */
            public enum Attribute : ushort {
                /** EUI64, read only, default all ones (no server yet): the IEEE address of the upgrade server found by discovery. Mandatory. */
                UpgradeServerId = 0x0000,
                /** uint32, read only, default 0xFFFFFFFF: the offset in the file of the download in progress; lets the server see how far the client is. Optional. */
                FileOffset = 0x0001,
                /** uint32, read only, default 0xFFFFFFFF: the file version of the running image. Optional. */
                CurrentFileVersion = 0x0002,
                /** uint16, read only, default 0xFFFF: the Zigbee stack version of the running image. Optional. */
                CurrentZigBeeStackVersion = 0x0003,
                /** uint32, read only, default 0xFFFFFFFF: the file version of the image being or already downloaded. Optional. */
                DownloadedFileVersion = 0x0004,
                /** uint16, read only, default 0xFFFF: the Zigbee stack version of the image being or already downloaded. Optional. */
                DownloadedZigBeeStackVersion = 0x0005,
                /** enum8 `ImageUpgradeStatus`, read only, default Normal: where the client is in the upgrade process. Mandatory. */
                ImageUpgradeStatus = 0x0006,
                /** uint16, read only: the manufacturer code of the client. Optional. */
                ManufacturerId = 0x0007,
                /** uint16, read only: the image type being downloaded, 0xFFFF when none. Optional. */
                ImageTypeId = 0x0008,
                /** uint16, read only, default 0: milliseconds the client waits between two Image Block Requests; the server may slow the client down with it (rate limiting, 11.15.3). Optional. */
                MinimumBlockPeriod = 0x0009,
                /** uint32, read only: a value the manufacturer computes from the running image, to tell images with the same version apart. Optional. */
                ImageStamp = 0x000A,
                /** enum8 `UpgradeActivationPolicy`, read only, default 0: who decides when the new image runs. Optional. */
                UpgradeActivationPolicy = 0x000B,
                /** enum8 `UpgradeTimeoutPolicy`, read only, default 0: what the client does when the server never tells it to upgrade. Optional. */
                UpgradeTimeoutPolicy = 0x000C,
                /** ZCL 2.3.4.5.1: the global attribute every cluster has, the revision of the cluster the device implements (uint16, read only). */
                ClusterRevision = 0xFFFD,
            }

            /** ZCL 11.10.7, Table 11-11: the states of the upgrade process on the client. */
            public enum ImageUpgradeStatus : byte {
                /** No download in progress; also the state after a failed upgrade. */
                Normal = 0x00,
                /** Downloading the image. */
                DownloadInProgress = 0x01,
                /** The whole image is downloaded and verified. */
                DownloadComplete = 0x02,
                /** Waiting for the server to say when to upgrade. */
                WaitingToUpgrade = 0x03,
                /** Counting down to the upgrade time the server gave. */
                CountDown = 0x04,
                /** Waiting for more images (several files make one upgrade, 11.14). */
                WaitForMore = 0x05,
                /** Waiting for an event outside the cluster to start the upgrade. */
                WaitingToUpgradeViaExternalEvent = 0x06,
            }

            /** ZCL 11.10.12, Table 11-12: who activates a downloaded image. */
            public enum UpgradeActivationPolicy : byte {
                /** The client follows the server's Upgrade End Response. */
                OtaServerActivationAllowed = 0x00,
                /** Activation happens out of band (by a user, another cluster...). */
                OutOfBandActivationOnly = 0x01,
            }

            /** ZCL 11.10.13, Table 11-13: what the client does when the server does not answer its Upgrade End Request. */
            public enum UpgradeTimeoutPolicy : byte {
                /** After the timeout and the retries, apply the upgrade anyway. */
                ApplyUpgradeAfterTimeout = 0x00,
                /** Do not apply the upgrade. */
                DoNotApplyUpgradeAfterTimeout = 0x01,
            }

            /** ZCL 11.13.3.2.1, Table 11-18: how much an Image Notify says. Here it follows from which of its optional fields are present. */
            public enum ImageNotifyPayloadType : byte {
                /** Query jitter only. */
                QueryJitter = 0x00,
                /** Query jitter and manufacturer code. */
                QueryJitterManufacturerCode = 0x01,
                /** Query jitter, manufacturer code and image type. */
                QueryJitterManufacturerCodeImageType = 0x02,
                /** Query jitter, manufacturer code, image type and new file version. */
                QueryJitterManufacturerCodeImageTypeFileVersion = 0x03,
            }

            #region ZCL 11.13.1, Table 11-16: commands the server sends.

            /**
            ZCL 11.13.3: tells clients a new image is available, so they ask without waiting for their next
            periodic query. Unicast or broadcast; a client that matches the fields given asks only if a random
            number 1..100 is not above the query jitter. Over the air a payload type octet says how many of the
            optional fields follow; here they are nullable, filled in order. Optional.
            */
            public class ImageNotify {
                public const byte COMMAND_ID = 0x00;
                /** 1..100: the chance, in percent, that a client receiving the notification queries the server. */
                [MinMax(1, 100)] byte query_jitter;
                /** The manufacturer the image is for. */
                ushort? manufacturer_code;
                /** The image type. */
                ushort? image_type;
                /** The file version of the new image. */
                uint? new_file_version;
            }

            /**
            ZCL 11.13.5: the answer to Query Next Image Request: SUCCESS with the image to download,
            NO_IMAGE_AVAILABLE or NOT_AUTHORIZED. The image fields are present only on SUCCESS. Mandatory.
            */
            public class QueryNextImageResponse {
                public const byte COMMAND_ID = 0x02;
                /** The answer. */
                ZclStatus status;
                /** The manufacturer code of the image. */
                ushort? manufacturer_code;
                /** The image type. */
                ushort? image_type;
                /** The file version of the image. */
                uint? file_version;
                /** The size of the whole file, header included, in octets. */
                uint? image_size;
            }

            /**
            ZCL 11.13.8: the answer to Image Block Request (or one of the answers to Image Page Request).
            SUCCESS carries data; WAIT_FOR_DATA asks the client to come back later; ABORT stops the download.
            Mandatory.
            */
            public class ImageBlockResponse {
                public const byte COMMAND_ID = 0x05;
                /** SUCCESS, WAIT_FOR_DATA or ABORT. */
                ZclStatus status;
                /** The data, with status SUCCESS (Figure 11-15). */
                OtaImageBlock? image_block;
                /** When to ask again, with status WAIT_FOR_DATA (Figure 11-16). */
                OtaWaitForData? wait_for_data;
            }

            /** ZCL 11.13.9.6: tells the client when to switch to the downloaded image. A file version of 0xFFFFFFFF addresses every client of the manufacturer and image type. Mandatory. */
            public class UpgradeEndResponse {
                public const byte COMMAND_ID = 0x07;
                /** The manufacturer code of the image. */
                ushort manufacturer_code;
                /** The image type. */
                ushort image_type;
                /** The file version to activate. */
                uint file_version;
                /** The server's UTC time, or 0 to make upgrade_time an offset in seconds. */
                uint current_time;
                /** When to upgrade; 0xFFFFFFFF: wait, the server will send another Upgrade End Response. */
                uint upgrade_time;
            }

            /** ZCL 11.13.11: the answer to Query Device Specific File Request; the file fields are present only on SUCCESS. Optional. */
            public class QueryDeviceSpecificFileResponse {
                public const byte COMMAND_ID = 0x09;
                /** SUCCESS, NO_IMAGE_AVAILABLE or NOT_AUTHORIZED. */
                ZclStatus status;
                /** The manufacturer code of the file. */
                ushort? manufacturer_code;
                /** The image type of the file. */
                ushort? image_type;
                /** The file version. */
                uint? file_version;
                /** The size of the file in octets. */
                uint? image_size;
            }
            #endregion

            /** ZCL 11.4.2: constants of the OTA upgrade file header. */
            public struct OtaFile {
                /** ZCL 11.4.2.1: the value of the first four octets of every OTA upgrade file. */
                public const uint FILE_IDENTIFIER = 0x0BEEF11E;
                /** ZCL 11.4.2.2: the header version this revision defines: major version 1 (high octet), minor version 0 (low octet). */
                public const ushort HEADER_VERSION = 0x0100;
                /** ZCL 11.4.2.9: the length of the manufacturer's header string, in octets. */
                public const byte HEADER_STRING_LENGTH = 32;
            }

            /** ZCL 11.4.2.6, Table 11-4: image type values with a defined meaning; 0x0000..0xFFBF are manufacturer specific. */
            public struct ImageTypes {
                /** The client's security credentials. */
                public const ushort CLIENT_SECURITY_CREDENTIALS = 0xFFC0;
                /** The client's configuration. */
                public const ushort CLIENT_CONFIGURATION = 0xFFC1;
                /** A server log. */
                public const ushort SERVER_LOG = 0xFFC2;
                /** A picture. */
                public const ushort PICTURE = 0xFFC3;
                /** Any image type (used in Image Notify). */
                public const ushort WILD_CARD = 0xFFFF;
            }

            /** ZCL 11.4.2.4, Table 11-3: the field control bits of the OTA header: which optional fields follow. */
            [Flags]
            public enum HeaderFieldControl : ushort {
                /** Bit 0: the security credential version is present. */
                SecurityCredentialVersionPresent = 0x0001,
                /** Bit 1: the file is device specific: the upgrade file destination is present. */
                DeviceSpecificFile = 0x0002,
                /** Bit 2: the minimum and maximum hardware versions are present. */
                HardwareVersionsPresent = 0x0004,
            }

            /** ZCL 11.4.2.8, Table 11-6: the Zigbee stack an image is built for. */
            public enum ZigbeeStackVersion : ushort {
                /** ZigBee 2006. */
                ZigBee2006 = 0x0000,
                /** ZigBee 2007. */
                ZigBee2007 = 0x0001,
                /** ZigBee PRO. */
                ZigBeePro = 0x0002,
                /** ZigBee IP. */
                ZigBeeIp = 0x0003,
            }

            /** ZCL 11.4.2.11, Table 11-7: the security credential version an image needs (the Smart Energy version). */
            public enum SecurityCredentialVersion : byte {
                /** SE 1.0. */
                Se10 = 0x00,
                /** SE 1.1. */
                Se11 = 0x01,
                /** SE 2.0. */
                Se20 = 0x02,
                /** SE 1.2. */
                Se12 = 0x03,
            }

            /** ZCL 11.4.4, Table 11-9: the tags of the sub-elements of an OTA file; 0xF000..0xFFFF are manufacturer specific. */
            public enum TagId : ushort {
                /** The image itself. */
                UpgradeImage = 0x0000,
                /** ECDSA signature, crypto suite 1 (11.4.6): the signer's IEEE address and a 42-octet signature. */
                EcdsaSignatureSuite1 = 0x0001,
                /** ECDSA signing certificate, crypto suite 1 (11.4.7): a 48-octet certificate. */
                EcdsaSigningCertificateSuite1 = 0x0002,
                /** Image integrity code (11.4.8): a 16-octet hash, for unsigned images. */
                ImageIntegrityCode = 0x0003,
                /** Picture data. */
                PictureData = 0x0004,
                /** ECDSA signature, crypto suite 2 (11.4.9): the signer's IEEE address and a 72-octet signature. */
                EcdsaSignatureSuite2 = 0x0005,
                /** ECDSA signing certificate, crypto suite 2 (11.4.10): a 74-octet certificate. */
                EcdsaSigningCertificateSuite2 = 0x0006,
            }

            /** ZCL 11.13.8.1, Figure 11-15: the data of an Image Block Response with status SUCCESS. */
            public class OtaImageBlock {
                /** The manufacturer code of the image. */
                ushort manufacturer_code;
                /** The image type. */
                ushort image_type;
                /** The file version. */
                uint file_version;
                /** The offset in the file of the first data octet. */
                uint file_offset;
                /** The data, at most the maximum data size the client asked for (a count octet over the air). */
                [D(255)] Binary[,,] image_data;
            }

            /** ZCL 11.13.8.1, Figure 11-16: the content of an Image Block Response with status WAIT_FOR_DATA. */
            public class OtaWaitForData {
                /** The server's UTC time, or 0 to make request_time an offset in seconds. */
                uint current_time;
                /** When the client should ask again. */
                uint request_time;
                /** The MinimumBlockPeriod, in milliseconds, the client must use from now on (rate limiting). */
                ushort minimum_block_period;
            }

            /**
            ZCL 11.4.2, Table 11-2: the header of an OTA upgrade file, which the image download carries first. The
            file identifier, header version and header length are format details, not fields here; the field
            control bits are the presence of the nullable fields.
            */
            public class OtaFileHeader {
                /** The header version: `OtaFile.HEADER_VERSION`. */
                ushort header_version;
                /** The manufacturer of the image. */
                ushort manufacturer_code;
                /** The image type (manufacturer specific, or one of `ImageTypes`). */
                ushort image_type;
                /** The file version; the manufacturer chooses the format (Table 11-5 recommends application and stack release and build numbers). */
                uint file_version;
                /** The Zigbee stack the image is built for. */
                ZigbeeStackVersion zigbee_stack_version;
                /** A manufacturer-specific text, 32 octets. */
                [D(+32)] string header_string;
                /** The size of the whole file, header included, in octets. */
                uint total_image_size;
                /** The security credential version the image needs. */
                SecurityCredentialVersion? security_credential_version;
                /** For a device-specific file: the IEEE address of the device it is for. */
                IeeeAddress? upgrade_file_destination;
                /** The earliest hardware the image runs on (high octet version, low octet revision); present with maximum_hardware_version. */
                ushort? minimum_hardware_version;
                /** The latest hardware the image runs on. */
                ushort? maximum_hardware_version;
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `OtaUpgradeServer` and sends the
        commands the server receives. The enums and constants of `OtaUpgradeServer` are also in its code (`_<@OtaUpgradeServer>`).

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
        struct OtaUpgradeClient : Host, _<@OtaUpgradeServer> {

            #region ZCL 11.13.1, Table 11-16: commands the client sends. The responses of the server carry ZclStatus values of Table 11-17.

            /** ZCL 11.13.4: is there a newer image for me? Answered by Query Next Image Response. Mandatory. */
            public class QueryNextImageRequest {
                public const byte COMMAND_ID = 0x01;
                /** The manufacturer code of the client. */
                ushort manufacturer_code;
                /** The image type the client asks about. */
                ushort image_type;
                /** The file version the client runs. */
                uint current_file_version;
                /** The hardware version of the client (high octet version, low octet revision); field control bit 0. */
                ushort? hardware_version;
            }

            /** ZCL 11.13.6: asks for the data at an offset of the file. Answered by Image Block Response. Mandatory. */
            public class ImageBlockRequest {
                public const byte COMMAND_ID = 0x03;
                /** The manufacturer code of the image. */
                ushort manufacturer_code;
                /** The image type. */
                ushort image_type;
                /** The file version being downloaded. */
                uint file_version;
                /** The offset in the file of the data asked for. */
                uint file_offset;
                /** The most data octets the client takes in one response. */
                byte maximum_data_size;
                /** The client's IEEE address, sent when it asks for a device-specific file; field control bit 0. */
                IeeeAddress? request_node_address;
                /** The client's current MinimumBlockPeriod, in milliseconds; field control bit 1. */
                ushort? minimum_block_period;
            }

            /**
            ZCL 11.13.7: asks for a page of data: the server answers with several Image Block Responses in a
            row, without a request for each. Optional.
            */
            public class ImagePageRequest {
                public const byte COMMAND_ID = 0x04;
                /** The manufacturer code of the image. */
                ushort manufacturer_code;
                /** The image type. */
                ushort image_type;
                /** The file version being downloaded. */
                uint file_version;
                /** The offset in the file of the page. */
                uint file_offset;
                /** The most data octets in one Image Block Response. */
                byte maximum_data_size;
                /** The octets the page covers. */
                ushort page_size;
                /** Milliseconds the server waits between two Image Block Responses of the page. */
                ushort response_spacing;
                /** The client's IEEE address, for a device-specific file; field control bit 0. */
                IeeeAddress? request_node_address;
            }

            /** ZCL 11.13.9: the download ended: SUCCESS (image verified), INVALID_IMAGE, REQUIRE_MORE_IMAGE or ABORT. Mandatory. */
            public class UpgradeEndRequest {
                public const byte COMMAND_ID = 0x06;
                /** The result of the download. */
                ZclStatus status;
                /** The manufacturer code of the image. */
                ushort manufacturer_code;
                /** The image type. */
                ushort image_type;
                /** The file version downloaded. */
                uint file_version;
            }

            /** ZCL 11.13.10: asks for a file meant only for this device (security credentials, configuration, logs). Optional. */
            public class QueryDeviceSpecificFileRequest {
                public const byte COMMAND_ID = 0x08;
                /** The IEEE address of the device the file is for. */
                IeeeAddress request_node_address;
                /** The manufacturer code. */
                ushort manufacturer_code;
                /** The image type of the file (0xFFC0..0xFFFE). */
                ushort image_type;
                /** The file version the client has. */
                uint file_version;
                /** The Zigbee stack version the client runs. */
                OtaUpgradeServer.ZigbeeStackVersion current_zigbee_stack_version;
            }
            #endregion
        }

        /**
        The client and the server side of the OtaUpgrade cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface OtaUpgradeLink : Connects<OtaUpgradeClient, OtaUpgradeServer> {
            /** ZCL 11.3: OTA Upgrade. Left = the device upgraded (client), right = the upgrade server. */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(OtaUpgradeClient.QueryNextImageRequest, OtaUpgradeClient.ImageBlockRequest, OtaUpgradeClient.ImagePageRequest, OtaUpgradeClient.UpgradeEndRequest, OtaUpgradeClient.QueryDeviceSpecificFileRequest)>/*ā*/]
            [____________r<(OtaUpgradeServer.ImageNotify, OtaUpgradeServer.QueryNextImageResponse, OtaUpgradeServer.ImageBlockResponse, OtaUpgradeServer.UpgradeEndResponse, OtaUpgradeServer.QueryDeviceSpecificFileResponse)>/*ÿ*/]
            struct OtaUpgradeCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class OtaUpgradeApsDelivery : Modify<ApsDelivery>, _<(OtaUpgradeClient.QueryNextImageRequest, OtaUpgradeClient.ImageBlockRequest, OtaUpgradeClient.ImagePageRequest, OtaUpgradeClient.UpgradeEndRequest, OtaUpgradeClient.QueryDeviceSpecificFileRequest, OtaUpgradeServer.ImageNotify, OtaUpgradeServer.QueryNextImageResponse, OtaUpgradeServer.ImageBlockResponse, OtaUpgradeServer.UpgradeEndResponse, OtaUpgradeServer.QueryDeviceSpecificFileResponse)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class OtaUpgradeZclHeader : Modify<ZclHeader>, _<(OtaUpgradeClient.QueryNextImageRequest, OtaUpgradeClient.ImageBlockRequest, OtaUpgradeClient.ImagePageRequest, OtaUpgradeClient.UpgradeEndRequest, OtaUpgradeClient.QueryDeviceSpecificFileRequest, OtaUpgradeServer.ImageNotify, OtaUpgradeServer.QueryNextImageResponse, OtaUpgradeServer.ImageBlockResponse, OtaUpgradeServer.UpgradeEndResponse, OtaUpgradeServer.QueryDeviceSpecificFileResponse)> { }
    }
}
