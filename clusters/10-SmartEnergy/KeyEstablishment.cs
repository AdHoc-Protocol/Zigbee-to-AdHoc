// Zigbee Cluster Library revision 8, ZCL 10.7 Key Establishment: the KeyEstablishment cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='KeyEstablishmentClient.ConfirmKeyDataRequest'/>ą               35
        <see cref='KeyEstablishmentClient.EphemeralDataRequest'/>Ą                34
        <see cref='KeyEstablishmentClient.InitiateKeyEstablishmentRequest'/>ă     33
        <see cref='KeyEstablishmentClient.TerminateKeyEstablishment'/>Ć           36
        <see cref='KeyEstablishmentServer.Cluster'/>ć
        <see cref='KeyEstablishmentServer.ConfirmKeyDataResponse'/>ā              31
        <see cref='KeyEstablishmentServer.EphemeralDataResponse'/>Ā               30
        <see cref='KeyEstablishmentServer.InitiateKeyEstablishmentResponse'/>ÿ    29
        <see cref='KeyEstablishmentServer.KeyEstablishmentSuite'/>Ĉ
        <see cref='KeyEstablishmentServer.TerminateKeyEstablishment'/>Ă           32
        <see cref='KeyEstablishmentServer.TerminateStatus'/>ĉ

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
        <see cref='ZclKeyEstablishment'/>ǫłǳǜĎ ūį

        hosts
        <see cref='KeyEstablishmentServer'/>ÿ
        <see cref='KeyEstablishmentClient'/>Ā

        connections
        <see cref='KeyEstablishmentLink'/>ÿ

        states
        <see cref='KeyEstablishmentLink.KeyEstablishmentCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.7 Key Establishment. The two sides of the cluster are hosts: `KeyEstablishmentServer` holds the attributes and answers,
    `KeyEstablishmentClient` uses them; they talk over `KeyEstablishmentLink`. A device takes this project and runs the side it has.
    */
    public interface ZclKeyEstablishment : ZigbeeCore {
        /**
        ZCL 10.7: the Key Establishment cluster. Two devices authenticate each other with ECC implicit certificates
        and agree an application link key by certificate-based key establishment (CBKE). The initiator is the
        client, the responder the server. Crypto suite 1 uses 48-octet certificates and 22-octet ephemeral keys,
        suite 2 uses 74-octet certificates and 37-octet ephemeral keys. The exchange is: Initiate Key Establishment,
        Ephemeral Data, Confirm Key, each a request and a response; either side may end it with Terminate Key
        Establishment.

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
        struct KeyEstablishmentServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0800;
            }

            /** ZCL 10.7.4.2.1 and 10.7.5.2.1, the only attribute of the server and of the client: KeyEstablishmentSuite, enum16 (a map of `KeyEstablishmentSuite` bits), read only, default 0x0000, mandatory; the suites the device supports. */
            public const ushort ATTRIBUTE_KEY_ESTABLISHMENT_SUITE = 0x0000;

            /** ZCL 10.7.4.2.1, Table 10-133: the key establishment suites, as bits of a 16-bit map. */
            [Flags]
            public enum KeyEstablishmentSuite : ushort {
                /** Certificate-based key establishment, crypto suite 1 (sect163k1). */
                CryptoSuite1 = 0x0001,
                /** Certificate-based key establishment, crypto suite 2 (sect283k1). */
                CryptoSuite2 = 0x0002,
            }

            /** ZCL 10.7.4.2.1.1.4, Table 10-135: why key establishment was terminated. */
            public enum TerminateStatus : byte {
                /** The issuer of the partner's certificate is unknown. */
                UnknownIssuer = 0x01,
                /** The key could not be confirmed. */
                BadKeyConfirm = 0x02,
                /** A bad message was received (bad data, out of sequence, bad format). */
                BadMessage = 0x03,
                /** No resources to run key establishment now (see `wait_time`). */
                NoResources = 0x04,
                /** The requested suite is not supported. */
                UnsupportedSuite = 0x05,
                /** The certificate is invalid or uses unsupported parameters. */
                InvalidCertificate = 0x06,
            }

            #region ZCL 10.7.5.3: commands the responder (server) sends.

            /** ZCL 10.7.5.3.1: accepts key establishment. */
            public class InitiateKeyEstablishmentResponse {
                public const byte COMMAND_ID = 0x00;
                /** The suite accepted, one bit set. */
                KeyEstablishmentSuite requested_key_establishment_suite;
                /** Approximate seconds the responder needs to produce its ephemeral data. */
                byte ephemeral_data_generate_time;
                /** Approximate seconds the responder needs to produce the key confirmation. */
                byte confirm_key_generate_time;
                /** The responder's implicit certificate: 48 octets (suite 1) or 74 octets (suite 2). */
                [D(74)] Binary[,] identity;
            }

            /** ZCL 10.7.5.3.2: the responder's ephemeral public key. */
            public class EphemeralDataResponse {
                public const byte COMMAND_ID = 0x01;
                /** The ephemeral public key QEV: 22 octets (suite 1) or 37 octets (suite 2). */
                [D(37)] Binary[,] ephemeral_data;
            }

            /** ZCL 10.7.5.3.3: the responder's key confirmation. */
            public class ConfirmKeyDataResponse {
                public const byte COMMAND_ID = 0x02;
                /** MACV, the 16-octet message authentication code of 10.7.6.2. */
                [D(16)] Binary[] secure_message_authentication_code;
            }

            /** ZCL 10.7.5.3.4: the responder ends the exchange. */
            public class TerminateKeyEstablishment {
                public const byte COMMAND_ID = 0x03;
                /** Why. */
                TerminateStatus status_code;
                /** Minimum seconds the partner waits before trying again, 0..254. */
                [MinMax(0, 0xFE)] byte wait_time;
                /** The suites the sender supports (its KeyEstablishmentSuite attribute). */
                KeyEstablishmentSuite key_establishment_suite;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `KeyEstablishmentServer` and sends the
        commands the server receives. The enums and constants of `KeyEstablishmentServer` are also in its code (`_<@KeyEstablishmentServer>`).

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
        struct KeyEstablishmentClient : Host, _<@KeyEstablishmentServer> {

            #region ZCL 10.7.4.2.1.1: commands the initiator (client) sends.

            /** ZCL 10.7.4.2.1.1.1: starts key establishment. */
            public class InitiateKeyEstablishmentRequest {
                public const byte COMMAND_ID = 0x00;
                /** The one suite requested. */
                KeyEstablishmentServer.KeyEstablishmentSuite key_establishment_suite;
                /** Approximate seconds the initiator needs to produce its ephemeral data. */
                byte ephemeral_data_generate_time;
                /** Approximate seconds the initiator needs to produce the key confirmation. */
                byte confirm_key_generate_time;
                /** The initiator's implicit certificate: 48 octets (suite 1) or 74 octets (suite 2). */
                [D(74)] Binary[,] identity;
            }

            /** ZCL 10.7.4.2.1.1.2: the initiator's ephemeral public key. */
            public class EphemeralDataRequest {
                public const byte COMMAND_ID = 0x01;
                /** The ephemeral public key QEU: 22 octets (suite 1) or 37 octets (suite 2). */
                [D(37)] Binary[,] ephemeral_data;
            }

            /** ZCL 10.7.4.2.1.1.3: the initiator's key confirmation. */
            public class ConfirmKeyDataRequest {
                public const byte COMMAND_ID = 0x02;
                /** MACU, the 16-octet message authentication code of 10.7.6.2. */
                [D(16)] Binary[] secure_message_authentication_code;
            }

            /** ZCL 10.7.4.2.1.1.4: the initiator ends the exchange. */
            public class TerminateKeyEstablishment {
                public const byte COMMAND_ID = 0x03;
                /** Why. */
                KeyEstablishmentServer.TerminateStatus status_code;
                /** Minimum seconds the partner waits before trying again, 0..254. */
                [MinMax(0, 0xFE)] byte wait_time;
                /** The suites the sender supports (its KeyEstablishmentSuite attribute). */
                KeyEstablishmentServer.KeyEstablishmentSuite key_establishment_suite;
            }
            #endregion
        }

        /**
        The client and the server side of the KeyEstablishment cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface KeyEstablishmentLink : Connects<KeyEstablishmentClient, KeyEstablishmentServer> {
            /** ZCL 10.7: the Key Establishment cluster; left is the initiator (client), right the responder (server). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(KeyEstablishmentClient.InitiateKeyEstablishmentRequest, KeyEstablishmentClient.EphemeralDataRequest, KeyEstablishmentClient.ConfirmKeyDataRequest, KeyEstablishmentClient.TerminateKeyEstablishment)>/*ā*/]
            [____________r<(KeyEstablishmentServer.InitiateKeyEstablishmentResponse, KeyEstablishmentServer.EphemeralDataResponse, KeyEstablishmentServer.ConfirmKeyDataResponse, KeyEstablishmentServer.TerminateKeyEstablishment)>/*ÿ*/]
            struct KeyEstablishmentCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class KeyEstablishmentApsDelivery : Modify<ApsDelivery>, _<(KeyEstablishmentClient.InitiateKeyEstablishmentRequest, KeyEstablishmentClient.EphemeralDataRequest, KeyEstablishmentClient.ConfirmKeyDataRequest, KeyEstablishmentClient.TerminateKeyEstablishment, KeyEstablishmentServer.InitiateKeyEstablishmentResponse, KeyEstablishmentServer.EphemeralDataResponse, KeyEstablishmentServer.ConfirmKeyDataResponse, KeyEstablishmentServer.TerminateKeyEstablishment)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class KeyEstablishmentZclHeader : Modify<ZclHeader>, _<(KeyEstablishmentClient.InitiateKeyEstablishmentRequest, KeyEstablishmentClient.EphemeralDataRequest, KeyEstablishmentClient.ConfirmKeyDataRequest, KeyEstablishmentClient.TerminateKeyEstablishment, KeyEstablishmentServer.InitiateKeyEstablishmentResponse, KeyEstablishmentServer.EphemeralDataResponse, KeyEstablishmentServer.ConfirmKeyDataResponse, KeyEstablishmentServer.TerminateKeyEstablishment)> { }
    }
}
