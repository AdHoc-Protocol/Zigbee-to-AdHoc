// Zigbee Cluster Library revision 8, ZCL 10.10 Device Management: the DeviceManagement cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='DeviceManagementClient.ClientAttribute'/>Ĕ
        <see cref='DeviceManagementClient.GetChangeOfSupplier'/>Ĉ           37
        <see cref='DeviceManagementClient.GetChangeOfTenancy'/>ć            36
        <see cref='DeviceManagementClient.GetCin'/>Č                        41
        <see cref='DeviceManagementClient.GetSiteId'/>Ċ                     39
        <see cref='DeviceManagementClient.ReportEventConfiguration'/>ċ      40
        <see cref='DeviceManagementClient.RequestNewPassword'/>ĉ            38
        <see cref='DeviceManagementServer.Attribute'/>Ď
        <see cref='DeviceManagementServer.Cluster'/>č
        <see cref='DeviceManagementServer.ConfigurationControl'/>Ē
        <see cref='DeviceManagementServer.EventConfiguration'/>ē
        <see cref='DeviceManagementServer.EventConfigurationEntry'/>ÿ
        <see cref='DeviceManagementServer.GetEventConfiguration'/>ą         34
        <see cref='DeviceManagementServer.PasswordType'/>đ
        <see cref='DeviceManagementServer.ProposedChangeControl'/>ď
        <see cref='DeviceManagementServer.PublishChangeOfSupplier'/>ā       30
        <see cref='DeviceManagementServer.PublishChangeOfTenancy'/>Ā        29
        <see cref='DeviceManagementServer.RequestNewPasswordResponse'/>Ă    31
        <see cref='DeviceManagementServer.SetEventConfiguration'/>Ą         33
        <see cref='DeviceManagementServer.UpdateCin'/>Ć                     35
        <see cref='DeviceManagementServer.UpdateSiteId'/>ă                  32
        <see cref='DeviceManagementServer.WanStatus'/>Đ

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
        <see cref='ZclDeviceManagement'/>ƭłǳǜĎ ǯĮ

        hosts
        <see cref='DeviceManagementServer'/>ÿ
        <see cref='DeviceManagementClient'/>Ā

        connections
        <see cref='DeviceManagementLink'/>ÿ

        states
        <see cref='DeviceManagementLink.DeviceManagementCluster'/>ÿ
    */
    /**
    ZCL ZCL 10.10 Device Management. The two sides of the cluster are hosts: `DeviceManagementServer` holds the attributes and answers,
    `DeviceManagementClient` uses them; they talk over `DeviceManagementLink`. A device takes this project and runs the side it has.
    */
    public interface ZclDeviceManagement : ZigbeeCore {
        /**
        ZCL 10.10: the Device Management cluster. The ESI (server) tells the devices of the premises about changes of
        tenancy, supplier, site id and customer id number, hands out passwords, and configures which events each
        device logs and reports. The client attributes select, per event, how the device handles it.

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
        struct DeviceManagementServer : Host {

            public struct Cluster {
                public const ushort ID = 0x0708;
            }

            /** ZCL 10.10.2.2: the attributes of the Device Management server. */
            public enum Attribute : ushort {
                /** ZCL 10.10.2.2.1, Supplier Control: uint32 0x00000000 to 0xFFFFFFFF R 0x00000000 O. */
                ProviderID = 0x0100,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 17 Octets R - O. */
                ProviderName = 0x0101,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 20 Octets R - O. */
                ProviderContactDetails = 0x0102,
                /** ZCL 10.10.2.2.1, Supplier Control: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ProposedProviderID = 0x0110,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 17 Octets R - O. */
                ProposedProviderName = 0x0111,
                /** ZCL 10.10.2.2.1, Supplier Control: UTC 0x00000000 to 0xFFFFFFFF R - O. */
                ProposedProviderChangeDateTime = 0x0112,
                /** ZCL 10.10.2.2.1, Supplier Control: map32 0x00000000 - 0xffffffff R - O. */
                ProposedProviderChangeControl = 0x0113,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 20 Octets R - O. */
                ProposedProviderContactDetails = 0x0114,
                /** ZCL 10.10.2.2.1, Supplier Control: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedProviderID = 0x0120,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 17 Octets R - O. */
                ReceivedProviderName = 0x0121,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 20 Octets R - O. */
                ReceivedProviderContactDetails = 0x0122,
                /** ZCL 10.10.2.2.1, Supplier Control: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedProposedProviderID = 0x0130,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 17 Octets R - O. */
                ReceivedProposedProviderName = 0x0131,
                /** ZCL 10.10.2.2.1, Supplier Control: UTC 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedProposedProviderChangeDateTime = 0x0132,
                /** ZCL 10.10.2.2.1, Supplier Control: map32 0x00000000 - 0xffffffff R - O. */
                ReceivedProposedProviderChangeControl = 0x0133,
                /** ZCL 10.10.2.2.1, Supplier Control: octstr 1 to 20 Octets R - O. */
                ReceivedProposedProviderContactDetails = 0x0134,
                /** ZCL 10.10.2.2.2, Tenancy Control: UTC R - O. */
                ChangeofTenancyUpdateDateTime = 0x0200,
                /** ZCL 10.10.2.2.2, Tenancy Control: map32 0x00000000 - 0xffffffff R - O. */
                ProposedTenancyChangeControl = 0x0201,
                /** ZCL 10.10.2.2.3, Backhaul Control: enum8 0x00 to 0xFF R - O. */
                WANStatus = 0x0300,
                /** ZCL 10.10.2.2.4, HAN Control: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                LowMediumThreshold = 0x0400,
                /** ZCL 10.10.2.2.4, HAN Control: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                MediumHighThreshold = 0x0401,
            }

            /** ZCL 10.10.2.2.1.7, Table 10-180: what a change of supplier or tenancy does to the stored data. Bits 11..12 carry the meter contactor state after the change (Table 10-181). */
            [Flags]
            public enum ProposedChangeControl : uint {
                /** Take a snapshot before the change. */
                PreSnapshots = 1u << 0,
                /** Take a snapshot after the change. */
                PostSnapshots = 1u << 1,
                /** Reset the credit registers. */
                ResetCreditRegister = 1u << 2,
                /** Reset the debt registers. */
                ResetDebitRegister = 1u << 3,
                /** Reset the billing periods. */
                ResetBillingPeriod = 1u << 4,
                /** Reset the tariff. */
                ClearTariffPlan = 1u << 5,
                /** Reset the standing charge. */
                ClearStandingCharge = 1u << 6,
                /** Stop publishing historical load profile data to the HAN. */
                BlockHistoricalLoadProfileInformation = 1u << 7,
                /** Clear historical load profile data from all devices. */
                ClearHistoricalLoadProfileInformation = 1u << 8,
                /** Remove all consumer data from displays. */
                ClearIhdDataConsumer = 1u << 9,
                /** Remove all supplier data from displays. */
                ClearIhdDataSupplier = 1u << 10,
                /** Meter contactor state, low bit. */
                MeterContactorStateBit0 = 1u << 11,
                /** Meter contactor state, high bit. */
                MeterContactorStateBit1 = 1u << 12,
                /** Clear the transaction logs of all devices. */
                ClearTransactionLog = 1u << 13,
                /** Reset the prepayment registers. */
                ClearPrepaymentData = 1u << 14,
            }

            /** ZCL 10.10.2.2.3.1, Table 10-184: the WANStatus attribute. */
            public enum WanStatus : byte {
                /** The WAN connection is not available. */
                NotAvailable = 0x00,
                /** The WAN connection is available. */
                Available = 0x01,
            }

            /** ZCL 10.10.2.4.3, Table 10-188: which password. */
            public enum PasswordType : byte {
                /** Password 1: the service menu. */
                Password1 = 0x01,
                /** Password 2: the consumer menu. */
                Password2 = 0x02,
                /** Password 3, use to be decided. */
                Password3 = 0x03,
                /** Password 4, use to be decided. */
                Password4 = 0x04,
            }

            /** ZCL 10.10.2.4.5, Table 10-189: which events a SetEventConfiguration addresses. */
            public enum ConfigurationControl : byte {
                /** A list of event ids. */
                ApplyByList = 0x00,
                /** An event group. */
                ApplyByEventGroup = 0x01,
                /** A log. */
                ApplyByLogType = 0x02,
                /** Every event whose configuration equals a value. */
                ApplyByConfigurationMatch = 0x03,
            }

            /**
            ZCL 10.10.3.2.2.1, Table 10-193: the configuration of one event. Bits 0..2 are where it is logged (0 not
            logged, 1 tamper log, 2 fault log, 3 general event log, 4 security event log, 5 network event log); the
            members below name the other bits.
            */
            [Flags]
            public enum EventConfiguration : byte {
                /** Push the event to the WAN. */
                PushToWan = 1 << 3,
                /** Push the event to the HAN. */
                PushToHan = 1 << 4,
                /** Raise a Zigbee alarm. */
                RaiseZigbeeAlarm = 1 << 5,
                /** Raise a physical (audible or visible) alarm. */
                RaisePhysicalAlarm = 1 << 6,
            }

            /** ZCL 10.10.2.3.5, Figure 10-176: the configuration of one event. */
            public class EventConfigurationEntry {
                /** The event. */
                ushort event_id;
                /** Its configuration (bits 0..2 the log, see `EventConfiguration`). */
                byte event_configuration;
            }

            #region ZCL 10.10.2.4: commands the Device Management server sends.

            /** ZCL 10.10.2.4.1: a change of tenancy. */
            public class PublishChangeOfTenancy {
                public const byte COMMAND_ID = 0x00;
                /** The commodity provider. */
                uint provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** Low nibble `TariffType`. */
                byte tariff_type;
                /** When the change happens. */
                UtcTime implementation_date_time;
                /** What to do with stored data. */
                ProposedChangeControl proposed_tenancy_change_control;
            }

            /** ZCL 10.10.2.4.2: a change of supplier. */
            public class PublishChangeOfSupplier {
                public const byte COMMAND_ID = 0x01;
                /** The current commodity provider. */
                uint current_provider_id;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** Low nibble `TariffType`. */
                byte tariff_type;
                /** The new provider. */
                uint proposed_provider_id;
                /** When the change happens. */
                UtcTime provider_change_implementation_time;
                /** What to do with stored data. */
                ProposedChangeControl provider_change_control;
                /** The new provider's name, up to 15 characters. */
                [D(+15)] string proposed_provider_name;
                /** The new provider's contact details, up to 19 characters. */
                [D(+19)] string proposed_provider_contact_details;
            }

            /** ZCL 10.10.2.4.3: a new password. */
            public class RequestNewPasswordResponse {
                public const byte COMMAND_ID = 0x02;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the password applies. */
                UtcTime implementation_date_time;
                /** Minutes the password stays valid; 0 means until changed. */
                ushort duration_in_minutes;
                /** Which password. */
                PasswordType password_type;
                /** The password, up to 10 octets. */
                [D(+10)] string password;
            }

            /** ZCL 10.10.2.4.4: a new site id. */
            public class UpdateSiteId {
                public const byte COMMAND_ID = 0x03;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the site id applies. */
                UtcTime site_id_time;
                /** The commodity provider. */
                uint provider_id;
                /** The site id, up to 32 characters. */
                [D(+32)] string site_id;
            }

            /** ZCL 10.10.2.4.5: sets the configuration of a set of events. Exactly one of the selectors is present, as `configuration_control` says. */
            public class SetEventConfiguration {
                public const byte COMMAND_ID = 0x04;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the configuration applies. */
                UtcTime start_date_time;
                /** The configuration to apply. */
                byte event_configuration;
                /** How the events are selected. */
                ConfigurationControl configuration_control;
                /** Apply by list (Figure 10-182): the event ids. */
                [D(255)] ushort[,,] event_ids;
                /** Apply by event group (Figure 10-183): the group. */
                ushort? event_group_id;
                /** Apply by log type (Figure 10-184): the log (bits 0..2 of `EventConfiguration`). */
                byte? log_id;
                /** Apply by configuration match (Figure 10-185): every event whose configuration equals this value. */
                byte? configuration_value_match;
            }

            /** ZCL 10.10.2.4.6: asks for the configuration of an event. */
            public class GetEventConfiguration {
                public const byte COMMAND_ID = 0x05;
                /** The event; 0xFFFF asks for all events, an event group id (the last id of each group) for every event of the group. */
                ushort event_id;
            }

            /** ZCL 10.10.2.4.7: a new customer id number. */
            public class UpdateCin {
                public const byte COMMAND_ID = 0x06;
                /** Issuer event id: newer information carries a larger value. */
                uint issuer_event_id;
                /** When the number applies. */
                UtcTime cin_implementation_time;
                /** The commodity provider. */
                uint provider_id;
                /** The customer id number, up to 24 characters. */
                [D(+24)] string customer_id_number;
            }
            #endregion
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `DeviceManagementServer` and sends the
        commands the server receives. The enums and constants of `DeviceManagementServer` are also in its code (`_<@DeviceManagementServer>`).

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
        struct DeviceManagementClient : Host, _<@DeviceManagementServer> {

            /** ZCL 10.10.3.2: the attributes of the Device Management client: the supplier ids and one event configuration (`EventConfiguration` bits) per event id. */
            public enum ClientAttribute : ushort {
                /** ZCL 10.10.3.2.1, Supplier: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ProviderID = 0x0000,
                /** ZCL 10.10.3.2.1, Supplier: uint32 0x00000000 to 0xFFFFFFFF R - O. */
                ReceivedProviderID = 0x0010,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                TOUTariffActivation = 0x0100,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                BlockTariffActivated = 0x0101,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                BlockTOUTariffActivated = 0x0102,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                SingleTariffRateActivated = 0x0103,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                AsychronousBillingOccurred = 0x0104,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                SynchronousBillingOccurred = 0x0105,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                TariffNotSupported = 0x0106,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PriceClusterNotFound = 0x0107,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                CurrencyChangePassiveActivated = 0x0108,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                CurrencyChangePassiveUpdated = 0x0109,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PriceMatrixPassiveActivated = 0x010A,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PriceMatrixPassiveUpdated = 0x010B,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                TariffChangePassiveActivated = 0x010C,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                TariffChangedPassiveUpdated = 0x010D,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceReceived = 0x01B0,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceActioned = 0x01B1,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceCancelled = 0x01B2,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceRejected = 0x01B3,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTariffInformationReceived = 0x01B4,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTariffInformationActioned = 0x01B5,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTariffInformationCancelled = 0x01B6,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTariffInformationRejected = 0x01B7,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceMatrixReceived = 0x01B8,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceMatrixActioned = 0x01B9,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceMatrixCancelled = 0x01BA,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishPriceMatrixRejected = 0x01BB,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockThresholdsReceived = 0x01BC,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockThresholdsActioned = 0x01BD,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockThresholdsCancelled = 0x01BE,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockThresholdsRejected = 0x01BF,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalorificValueReceived = 0x01C0,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalorificValueActioned = 0x01C1,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalorificValueCancelled = 0x01C2,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalorificValueRejected = 0x01C3,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConversionFactorReceived = 0x01C4,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConversionFactorActioned = 0x01C5,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConversionFactorCancelled = 0x01C6,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConversionFactorRejected = 0x01C7,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCO2ValueReceived = 0x01C8,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCO2ValueActioned = 0x01C9,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCO2ValueCancelled = 0x01CA,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCO2ValueRejected = 0x01CB,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCPPEventReceived = 0x01CC,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCPPEventActioned = 0x01CD,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCPPEventCancelled = 0x01CE,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCPPEventRejected = 0x01CF,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTierLabelsReceived = 0x01D0,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTierLabelsActioned = 0x01D1,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTierLabelsCancelled = 0x01D2,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishTierLabelsRejected = 0x01D3,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBillingPeriodReceived = 0x01D4,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBillingPeriodActioned = 0x01D5,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBillingPeriodCancelled = 0x01D6,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBillingPeriodRejected = 0x01D7,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConsolidatedBillReceived = 0x01D8,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConsolidatedBillActioned = 0x01D9,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConsolidatedBillCancelled = 0x01DA,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishConsolidatedBillRejected = 0x01DB,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockPeriodReceived = 0x01DC,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockPeriodActioned = 0x01DD,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockPeriodCancelled = 0x01DE,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishBlockPeriodRejected = 0x01DF,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCreditPaymentInfoReceived = 0x01E0,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCreditPaymentInfoActioned = 0x01E1,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCreditPaymentInfoCancelled = 0x01E2,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCreditPaymentInfoRejected = 0x01E3,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCurrencyConversionReceived = 0x01E4,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCurrencyConversionActioned = 0x01E5,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCurrencyConversionCancelled = 0x01E6,
                /** ZCL 10.10.3.2.2, Price Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCurrencyConversionRejected = 0x01E7,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                CheckMeter = 0x0200,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LowBattery = 0x0201,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TamperDetect = 0x0202,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SupplyStatus = 0x0203,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SupplyQuality = 0x0204,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LeakDetect = 0x0205,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ServiceDisconnect = 0x0206,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ReverseFlow = 0x0207,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeterCoverRemoved = 0x0208,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeterCoverClosed = 0x0209,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                StrongMagneticField = 0x020A,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                NoStrongMagneticField = 0x020B,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                BatteryFailure = 0x020C,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ProgramMemoryError = 0x020D,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                RAMError = 0x020E,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                NVMemoryError = 0x020F,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LowVoltageL1 = 0x0210,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                HighVoltageL1 = 0x0211,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LowVoltageL2 = 0x0212,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                HighVoltageL2 = 0x0213,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LowVoltageL3 = 0x0214,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                HighVoltageL3 = 0x0215,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                OverCurrentL1 = 0x0216,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                OverCurrentL2 = 0x0217,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                OverCurrentL3 = 0x0218,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FrequencyTooLowL1 = 0x0219,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FrequencyTooHighL1 = 0x021A,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FrequencyTooLowL2 = 0x021B,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FrequencyTooHighL2 = 0x021C,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FrequencyTooLowL3 = 0x021D,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FrequencyTooHighL3 = 0x021E,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GroundFault = 0x021F,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ElectricTamperDetect = 0x0220,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                IncorrectPolarity = 0x0221,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                CurrentNoVoltage = 0x0222,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                UnderVoltage = 0x0223,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                OverVoltage = 0x0224,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                NormalVoltage = 0x0225,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PFBelowThreshold = 0x0226,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PFAboveThreshold = 0x0227,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TerminalCoverRemoved = 0x0228,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TerminalCoverClosed = 0x0229,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                BurstDetect = 0x0230,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PressureTooLow = 0x0231,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PressureTooHigh = 0x0232,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FlowSensorCommunicationError = 0x0233,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FlowSensorMeasurementFault = 0x0234,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FlowSensorReverseFlow = 0x0235,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                Flowsensorairdetect = 0x0236,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PipeEmpty = 0x0237,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                InletTemperatureSensorFault = 0x0250,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                OutletTemperatureSensorFault = 0x0251,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ReverseFlow0260 = 0x0260,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TiltTamper = 0x0261,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                BatteryCoverRemoved = 0x0262,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                BatteryCoverClosed = 0x0263,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ExcessFlow = 0x0264,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TiltTamperEnded = 0x0265,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeasurementSystemError = 0x0270,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                WatchdogError = 0x0271,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SupplyDisconnectFailure = 0x0272,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SupplyConnectFailure = 0x0273,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeasurementSoftwareChanged = 0x0274,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                DSTenabled = 0x0275,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                DSTdisabled = 0x0276,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ClockAdjBackward = 0x0277,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ClockAdjForward = 0x0278,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ClockInvalid = 0x0279,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                CommunicationErrorHAN = 0x027A,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                CommunicationOKHAN = 0x027B,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeterFraudAttempt = 0x027C,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PowerLoss = 0x027D,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                UnusualHANTraffic = 0x027E,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                UnexpectedClockChange = 0x027F,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                CommsUsingUnauthenticatedComponent = 0x0280,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ErrorRegClear = 0x0281,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                AlarmRegClear = 0x0282,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                UnexpectedHWReset = 0x0283,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                UnexpectedProgramExecution = 0x0284,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LimitThresholdExceeded = 0x0285,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LimitThresholdOK = 0x0286,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LimitThresholdChanged = 0x0287,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MaximumDemandExceeded = 0x0288,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ProfileCleared = 0x0289,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LoadProfileCleared = 0x028A,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                BatteryWarning = 0x028B,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                WrongSignature = 0x028C,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                NoSignature = 0x028D,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SignatureNotValid = 0x028E,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                UnauthorisedActionfromHAN = 0x028F,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FastPollingStart = 0x0290,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                FastPollingEnd = 0x0291,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeterReportingIntervalChanged = 0x0292,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                DisconnecttoLoadLimit = 0x0293,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeterSupplyStatusRegisterChanged = 0x0294,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MeterAlarmStatusRegisterChanged = 0x0295,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ExtendedMeterAlarmStatusRegisterChanged = 0x0296,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                DataAccessViaLocalPort = 0x0297,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ConfigureMirrorSuccess = 0x0298,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ConfigureMirrorFailure = 0x0299,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ConfigureNotificationFlagSchemeSuccess = 0x029A,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ConfigureNotificationFlagSchemeFailure = 0x029B,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ConfigureNotificationFlagsSuccess = 0x029C,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ConfigureNotificationFlagsFailure = 0x029D,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                StayAwakeRequestHAN = 0x029E,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                StayAwakeRequestWAN = 0x029F,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificA = 0x02B0,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificB = 0x02B1,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificC = 0x02B2,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificD = 0x02B3,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificE = 0x02B4,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificF = 0x02B5,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificG = 0x02B6,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificH = 0x02B7,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManufacturerSpecificI = 0x02B8,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetProfileCommandReceived = 0x02C0,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetProfileCommandActioned = 0x02C1,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetProfileCommandCancelled = 0x02C2,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetProfileCommandRejected = 0x02C3,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                RequestMirrorResponseCommandReceived = 0x02C4,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                RequestMirrorResponseCommandActioned = 0x02C5,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                RequestMirrorResponseCommandCancelled = 0x02C6,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                RequestMirrorResponseCommandRejected = 0x02C7,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorRemovedCommandReceived = 0x02C8,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorRemovedCommandActioned = 0x02C9,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorRemovedCommandCancelled = 0x02CA,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorRemovedCommandRejected = 0x02CB,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSnapshotCommandReceived = 0x02CC,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSnapshotCommandActioned = 0x02CD,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSnapshotCommandCancelled = 0x02CE,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSnapshotCommandRejected = 0x02CF,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TakeSnapshotCommandReceived = 0x02D0,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TakeSnapshotCommandActioned = 0x02D1,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TakeSnapshotCommandCancelled = 0x02D2,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                TakeSnapshotCommandRejected = 0x02D3,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorReportAttributeResponseCommandReceived = 0x02D4,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorReportAttributeResponseCommandActioned = 0x02D5,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorReportAttributeResponseCommandCancelled = 0x02D6,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                MirrorReportAttributeResponseCommandRejected = 0x02D7,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ScheduleSnapshotCommandReceived = 0x02D8,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ScheduleSnapshotCommandActioned = 0x02D9,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ScheduleSnapshotCommandCancelled = 0x02DA,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ScheduleSnapshotCommandRejected = 0x02DB,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                StartSamplingCommandReceived = 0x02DC,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                StartSamplingCommandActioned = 0x02DD,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                StartSamplingCommandCancelled = 0x02DE,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                StartSamplingCommandRejected = 0x02DF,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSampledDataCommandReceived = 0x02E0,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSampledDataCommandActioned = 0x02E1,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSampledDataCommandCancelled = 0x02E2,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSampledDataCommandRejected = 0x02E3,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SupplyON = 0x02E4,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SupplyARMED = 0x02E5,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                SupplyOFF = 0x02E6,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                DisconnectedduetoTamperDetected = 0x02E7,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManualDisconnect = 0x02E8,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ManualConnect = 0x02E9,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                RemoteDisconnection = 0x02EA,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                RemoteConnect = 0x02EB,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LocalDisconnection = 0x02EC,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LocalConnect = 0x02ED,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeSupplyReceived = 0x02EE,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeSupplyActioned = 0x02EF,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeSupplyCancelled = 0x02F0,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeSupplyRejected = 0x02F1,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LocalChangeSupplyReceived = 0x02F2,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LocalChangeSupplyActioned = 0x02F3,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LocalChangeSupplyCancelled = 0x02F4,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                LocalChangeSupplyRejected = 0x02F5,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishUncontrolledFlowThresholdReceived = 0x02F6,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishUncontrolledFlowThresholdActioned = 0x02F7,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishUncontrolledFlowThresholdCancelled = 0x02F8,
                /** ZCL 10.10.3.2.3, Metering Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishUncontrolledFlowThresholdRejected = 0x02F9,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                MessageConfirmationSent = 0x0300,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                DisplayMessageReceived = 0x03C0,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                DisplayMessageActioned = 0x03C1,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                DisplayMessageCancelled = 0x03C2,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                DisplayMessageRejected = 0x03C3,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                CancelMessageReceived = 0x03C4,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                CancelMessageActioned = 0x03C5,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                CancelMessageCancelled = 0x03C6,
                /** ZCL 10.10.3.2.4, Messaging Event Configuration: map8 0x00 to 0xFF R - O. */
                CancelMessageRejected = 0x03C7,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                LowCredit = 0x0400,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                NoCreditZeroCredit = 0x0401,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                CreditExhausted = 0x0402,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                EmergencyCreditEnabled = 0x0403,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                EmergencyCreditExhausted = 0x0404,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                IHDLowCreditWarning = 0x0405,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                PhysicalAttackonthePrepayMeter = 0x0420,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ElectronicAttackonthePrepayMeter = 0x0421,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                DiscountApplied = 0x0422,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                CreditAdjustment = 0x0423,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                CreditAdjustFail = 0x0424,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                DebtAdjustment = 0x0425,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                DebtAdjustFail = 0x0426,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ModeChange = 0x0427,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                TopupCodeError = 0x0428,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                TopupAlreadyUsed = 0x0429,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                TopupCodeInvalid = 0x042A,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                TopupAcceptedviaRemote = 0x042B,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                TopupAcceptedviaManualEntry = 0x042C,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                FriendlyCreditInUse = 0x042D,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                FriendlyCreditPeriodEndWarning = 0x042E,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                FriendlyCreditPeriodEnd = 0x042F,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ErrorRegClear0430 = 0x0430,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                AlarmRegClear0431 = 0x0431,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                PrepayClusterNotFound = 0x0432,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                TopupValueTooLarge = 0x0433,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ModeCredit2Prepay = 0x0441,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ModePrepay2Credit = 0x0442,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ModeDefault = 0x0443,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SelectAvailableEmergencyCreditReceived = 0x04C0,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SelectAvailableEmergencyCreditActioned = 0x04C1,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SelectAvailableEmergencyCreditCancelled = 0x04C2,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SelectAvailableEmergencyCreditRejected = 0x04C3,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeDebtReceived = 0x04C4,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeDebtActioned = 0x04C5,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeDebtCancelled = 0x04C6,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangeDebtRejected = 0x04C7,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                EmergencyCreditSetupReceived = 0x04C8,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                EmergencyCreditSetupActioned = 0x04C9,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                EmergencyCreditSetupCancelled = 0x04CA,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                EmergencyCreditSetupRejected = 0x04CB,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ConsumerTopupReceived = 0x04CC,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ConsumerTopupActioned = 0x04CD,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ConsumerTopupCancelled = 0x04CE,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ConsumerTopupRejected = 0x04CF,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                CreditAdjustmentReceived = 0x04D0,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                CreditAdjustmentActioned = 0x04D1,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                CreditAdjustmentCancelled = 0x04D2,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                CreditAdjustmentRejected = 0x04D3,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangePaymentModeReceived = 0x04D4,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangePaymentModeActioned = 0x04D5,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangePaymentModeCancelled = 0x04D6,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                ChangePaymentModeRejected = 0x04D7,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetPrepaySnapshotReceived = 0x04D8,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetPrepaySnapshotActioned = 0x04D9,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetPrepaySnapshotCancelled = 0x04DA,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetPrepaySnapshotRejected = 0x04DB,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetTopupLogReceived = 0x04DC,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetTopupLogActioned = 0x04DD,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetTopupLogCancelled = 0x04DE,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetTopupLogRejected = 0x04DF,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetLowCreditWarningLevelReceived = 0x04E0,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetLowCreditWarningLevelActioned = 0x04E1,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetLowCreditWarningLevelCancelled = 0x04E2,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetLowCreditWarningLevelRejected = 0x04E3,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetDebtRepayLogReceived = 0x04E4,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetDebtRepayLogActioned = 0x04E5,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetDebtRepayLogCancelled = 0x04E6,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                GetDebtRepayLogRejected = 0x04E7,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetMaximumCreditLimitReceived = 0x04E8,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetMaximumCreditLimitActioned = 0x04E9,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetMaximumCreditLimitCancelled = 0x04EA,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetMaximumCreditLimitRejected = 0x04EB,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetOverallDebtCapReceived = 0x04EC,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetOverallDebtCapActioned = 0x04ED,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetOverallDebtCapCancelled = 0x04EE,
                /** ZCL 10.10.3.2.5, Prepayment Event Configuration: map8 0x00 to 0xFF R - O. */
                SetOverallDebtCapRejected = 0x04EF,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                CalendarClusterNotFound = 0x0500,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                CalendarChangePassiveActivated = 0x0501,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                CalendarChangePassiveUpdated = 0x0502,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalendarReceived = 0x05C0,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalendarActioned = 0x05C1,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalendarCancelled = 0x05C2,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishCalendarRejected = 0x05C3,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishDayProfileReceived = 0x05C4,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishDayProfileActioned = 0x05C5,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishDayProfileCancelled = 0x05C6,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishDayProfileRejected = 0x05C7,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishWeekProfileReceived = 0x05C8,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishWeekProfileActioned = 0x05C9,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishWeekProfileCancelled = 0x05CA,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishWeekProfileRejected = 0x05CB,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSeasonsReceived = 0x05CC,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSeasonsActioned = 0x05CD,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSeasonsCancelled = 0x05CE,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSeasonsRejected = 0x05CF,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSpecialDaysReceived = 0x05D0,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSpecialDaysActioned = 0x05D1,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSpecialDaysCancelled = 0x05D2,
                /** ZCL 10.10.3.2.6, Calendar Event Configuration: map8 0x00 to 0xFF R - O. */
                PublishSpecialDaysRejected = 0x05D3,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                Password1Change = 0x0600,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                Password2Change = 0x0601,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                Password3Change = 0x0602,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                Password4Change = 0x0603,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                EventLogCleared = 0x0604,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ZigbeeAPSTimeout = 0x0610,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ZigbeeIEEETransmissionFailureOverThreshold = 0x0611,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ZigbeeIEEEFrameCheckSequenceThreshold = 0x0612,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ErrorCertificate = 0x0613,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ErrorSignature = 0x0614,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ErrorProgramStorage = 0x0615,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoTReceived = 0x06C0,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoTActioned = 0x06C1,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoTCancelled = 0x06C2,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoTRejected = 0x06C3,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoSReceived = 0x06C4,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoSActioned = 0x06C5,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoSCancelled = 0x06C6,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                PublishCoSRejected = 0x06C7,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ChangePasswordReceived = 0x06C8,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ChangepasswordActioned = 0x06C9,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ChangePasswordCancelled = 0x06CA,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                ChangePasswordRejected = 0x06CB,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                SetEventConfigurationReceived = 0x06CC,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                SetEventConfigurationActioned = 0x06CD,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                SetEventConfigurationCancelled = 0x06CE,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                SetEventConfigurationRejected = 0x06CF,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateSiteIDReceived = 0x06D0,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateSiteIDActioned = 0x06D1,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateSiteIDCancelled = 0x06D2,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateSiteIDRejected = 0x06D3,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateCINReceived = 0x06D4,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateCINActioned = 0x06D5,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateCINCancelled = 0x06D6,
                /** ZCL 10.10.3.2.7, Device Management Event Configuration Attribute: map8 0x00 to 0xFF R - O. */
                UpdateCINRejected = 0x06D7,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                TunnelingClusterNotFound = 0x0700,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                UnsupportedProtocol = 0x0701,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                IncorrectProtocol = 0x0702,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                RequestTunnelCommandReceived = 0x07C0,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                RequestTunnelCommandRejected = 0x07C1,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                RequestTunnelCommandGenerated = 0x07C2,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                CloseTunnelCommandReceived = 0x07C3,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                CloseTunnelCommandRejected = 0x07C4,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                CloseTunnelCommandGenerated = 0x07C5,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                TransferDataCommandReceived = 0x07C6,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                TransferDataCommandRejected = 0x07C7,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                TransferDataCommandGenerated = 0x07C8,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                TransferDataErrorCommandReceived = 0x07C9,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                TransferDataErrorCommandRejected = 0x07CA,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                TransferDataErrorCommandGenerated = 0x07CB,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                AckTransferDataCommandReceived = 0x07CC,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                AckTransferDataCommandRejected = 0x07CD,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                AckTransferDataCommandGenerated = 0x07CE,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                ReadyDataCommandReceived = 0x07CF,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                ReadyDataCommandRejected = 0x07D0,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                ReadyDataCommandGenerated = 0x07D1,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSupportedTunnelProtocolsCommandReceived = 0x07D2,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSupportedTunnelProtocolsCommandRejected = 0x07D3,
                /** ZCL 10.10.3.2.8, Tunnel Event Configuration: map8 0x00 to 0xFF R - O. */
                GetSupportedTunnelProtocolsCommandGenerated = 0x07D4,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                FirmwareReadyForActivation = 0x0800,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                FirmwareActivated = 0x0801,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                FirmwareActivationFailure = 0x0802,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                PatchReadyForActivation = 0x0803,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                PatchActivated = 0x0804,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                PatchFailure = 0x0805,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                ImageNotifyCommandReceived = 0x08C0,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                ImageNotifyCommandRejected = 0x08C1,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                QueryNextImageRequestGenerated = 0x08C2,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                QueryNextImageResponseReceived = 0x08C3,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                QueryNextImageResponseRejected = 0x08C4,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                ImageBlockRequestGenerated = 0x08C5,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                ImagePageRequestGenerated = 0x08C6,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                ImageBlockResponseReceived = 0x08C7,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                ImageBlockResponseRejected = 0x08C8,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                UpgradeEndRequestGenerated = 0x08C9,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                UpgradeEndResponseReceived = 0x08CA,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                UpgradeEndResponseRejected = 0x08CB,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                QuerySpecificFileRequestGenerated = 0x08CC,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                QuerySpecificFileResponseReceived = 0x08CD,
                /** ZCL 10.10.3.2.9, OTA Event Configuration: map8 0x00 to 0xFF R - O. */
                QuerySpecificFileResponseRejected = 0x08CE,
            }

            #region ZCL 10.10.2.3: commands the Device Management client sends.

            /** ZCL 10.10.2.3.1: asks for a pending change of tenancy. No payload. */
            public class GetChangeOfTenancy {
                public const byte COMMAND_ID = 0x00;
            }

            /** ZCL 10.10.2.3.2: asks for a pending change of supplier. No payload. */
            public class GetChangeOfSupplier {
                public const byte COMMAND_ID = 0x01;
            }

            /** ZCL 10.10.2.3.3: asks for a new password. */
            public class RequestNewPassword {
                public const byte COMMAND_ID = 0x02;
                /** Which password. */
                DeviceManagementServer.PasswordType password_type;
            }

            /** ZCL 10.10.2.3.4: asks for a pending change of site id. No payload. */
            public class GetSiteId {
                public const byte COMMAND_ID = 0x03;
            }

            /** ZCL 10.10.2.3.5: the client reports its event configuration, possibly over several commands (answer to GetEventConfiguration). */
            public class ReportEventConfiguration {
                public const byte COMMAND_ID = 0x04;
                /** The index of this command, from 0. */
                byte command_index;
                /** How many commands carry the report. */
                byte total_commands;
                /** The events and their configuration. */
                [D(255)] DeviceManagementServer.EventConfigurationEntry[,,] event_configurations;
            }

            /** ZCL 10.10.2.3.6: asks for a pending change of customer id number. No payload. */
            public class GetCin {
                public const byte COMMAND_ID = 0x05;
            }
            #endregion
        }

        /**
        The client and the server side of the DeviceManagement cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface DeviceManagementLink : Connects<DeviceManagementClient, DeviceManagementServer> {
            /** ZCL 10.10: the Device Management cluster; left is the client, right the server (the ESI). */
            [_____lr_____<ZclGeneralCommands>/*Ā*/]
            [l____________<(DeviceManagementClient.GetChangeOfTenancy, DeviceManagementClient.GetChangeOfSupplier, DeviceManagementClient.RequestNewPassword, DeviceManagementClient.GetSiteId, DeviceManagementClient.ReportEventConfiguration, DeviceManagementClient.GetCin)>/*ā*/]
            [____________r<(DeviceManagementServer.PublishChangeOfTenancy, DeviceManagementServer.PublishChangeOfSupplier, DeviceManagementServer.RequestNewPasswordResponse, DeviceManagementServer.UpdateSiteId, DeviceManagementServer.SetEventConfiguration, DeviceManagementServer.GetEventConfiguration, DeviceManagementServer.UpdateCin)>/*ÿ*/]
            struct DeviceManagementCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class DeviceManagementApsDelivery : Modify<ApsDelivery>, _<(DeviceManagementClient.GetChangeOfTenancy, DeviceManagementClient.GetChangeOfSupplier, DeviceManagementClient.RequestNewPassword, DeviceManagementClient.GetSiteId, DeviceManagementClient.ReportEventConfiguration, DeviceManagementClient.GetCin, DeviceManagementServer.PublishChangeOfTenancy, DeviceManagementServer.PublishChangeOfSupplier, DeviceManagementServer.RequestNewPasswordResponse, DeviceManagementServer.UpdateSiteId, DeviceManagementServer.SetEventConfiguration, DeviceManagementServer.GetEventConfiguration, DeviceManagementServer.UpdateCin)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class DeviceManagementZclHeader : Modify<ZclHeader>, _<(DeviceManagementClient.GetChangeOfTenancy, DeviceManagementClient.GetChangeOfSupplier, DeviceManagementClient.RequestNewPassword, DeviceManagementClient.GetSiteId, DeviceManagementClient.ReportEventConfiguration, DeviceManagementClient.GetCin, DeviceManagementServer.PublishChangeOfTenancy, DeviceManagementServer.PublishChangeOfSupplier, DeviceManagementServer.RequestNewPasswordResponse, DeviceManagementServer.UpdateSiteId, DeviceManagementServer.SetEventConfiguration, DeviceManagementServer.GetEventConfiguration, DeviceManagementServer.UpdateCin)> { }
    }
}
