// Zigbee Cluster Library revision 8, ColorControl: the ColorControl cluster as a project of its own, over the Zigbee
// core (ZigbeeCore.cs). See README.md at the root of the description.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** packs
        <see cref='ColorControlClient.ColorLoopSet'/>Ď                      44
        <see cref='ColorControlClient.EnhancedMoveHue'/>ċ                   41
        <see cref='ColorControlClient.EnhancedMoveToHue'/>Ċ                 40
        <see cref='ColorControlClient.EnhancedMoveToHueAndSaturation'/>č    43
        <see cref='ColorControlClient.EnhancedStepHue'/>Č                   42
        <see cref='ColorControlClient.MoveColor'/>ć                         37
        <see cref='ColorControlClient.MoveColorTemperature'/>Đ              46
        <see cref='ColorControlClient.MoveHue'/>Ā                           30
        <see cref='ColorControlClient.MoveSaturation'/>ă                    33
        <see cref='ColorControlClient.MoveToColor'/>Ć                       36
        <see cref='ColorControlClient.MoveToColorTemperature'/>ĉ            39
        <see cref='ColorControlClient.MoveToHue'/>ÿ                         29
        <see cref='ColorControlClient.MoveToHueAndSaturation'/>ą            35
        <see cref='ColorControlClient.MoveToSaturation'/>Ă                  32
        <see cref='ColorControlClient.StepColor'/>Ĉ                         38
        <see cref='ColorControlClient.StepColorTemperature'/>đ              47
        <see cref='ColorControlClient.StepHue'/>ā                           31
        <see cref='ColorControlClient.StepSaturation'/>Ą                    34
        <see cref='ColorControlClient.StopMoveStep'/>ď                      45
        <see cref='ColorControlServer.Attribute'/>ē
        <see cref='ColorControlServer.Cluster'/>Ē
        <see cref='ColorControlServer.ColorCapabilities'/>Ė
        <see cref='ColorControlServer.ColorLoopAction'/>ě
        <see cref='ColorControlServer.ColorLoopDirection'/>Ĝ
        <see cref='ColorControlServer.ColorLoopUpdateFlags'/>Ě
        <see cref='ColorControlServer.ColorMode'/>ĕ
        <see cref='ColorControlServer.Direction'/>ė
        <see cref='ColorControlServer.DriftCompensation'/>Ĕ
        <see cref='ColorControlServer.MoveMode'/>Ę
        <see cref='ColorControlServer.StepMode'/>ę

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
        <see cref='ZclColorControl'/>ƝłǳǜĎ ǏĮ

        hosts
        <see cref='ColorControlServer'/>ÿ
        <see cref='ColorControlClient'/>Ā

        connections
        <see cref='ColorControlLink'/>ÿ

        states
        <see cref='ColorControlLink.ColorControlCluster'/>ÿ
    */
    /**
    ZCL ColorControl. The two sides of the cluster are hosts: `ColorControlServer` holds the attributes and answers,
    `ColorControlClient` uses them; they talk over `ColorControlLink`. A device takes this project and runs the side it has.
    */
    public interface ZclColorControl : ZigbeeCore {
        /**
        ZCL 5.2: the colour of a light, as CIE 1931 x,y; optionally as colour temperature or as hue and
        saturation (HSV model). Brightness is not here: it belongs to the Level Control cluster. Every command
        is client to server; the server sends none of its own.
        ZCL 5.2.2.3.1: a command received while the On/Off cluster says off is ignored (see the ExecuteIfOff
        option). An active colour loop stops only by Color Loop Set with the deactivate action.
        ZCL 5.2.2.5: with the Scenes cluster, a scene stores CurrentX, CurrentY, EnhancedCurrentHue,
        CurrentSaturation, ColorLoopActive, ColorLoopDirection, ColorLoopTime and ColorTemperatureMireds, in this
        order (colour temperature is kept as x,y).
        ZCL 5.2.2.3.3: every command ends with `options_mask` and `options_override`. For each bit set in the
        mask, the bit of the override replaces the bit of the Options attribute while the command runs. Legacy
        devices may omit them; the defaults are 0.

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
        struct ColorControlServer : Host {

            /** ZCL 5.2.1.3. */
            public struct Cluster {
                public const ushort ID = 0x0300;
            }

            /**
            ZCL 5.2.2.2, Tables 5.3, 5.10, 5.11 and 5.12. Chromaticity values x and y are coded as value / 65536,
            0..0xFEFF. In the comments "Mn" means mandatory when bit n of ColorCapabilities is set; for the
            primaries, mandatory when NumberOfPrimaries is above the primary's index minus one.
            */
            public enum Attribute : ushort {
                /** uint8, read/reportable, default 0, M0, 0..0xFE. Hue = CurrentHue x 360 / 254 degrees; needs CurrentSaturation and ColorMode. */
                CurrentHue = 0x0000,
                /** uint8, read/reportable/scene, default 0, M0, 0..0xFE. Saturation = CurrentSaturation / 254; needs CurrentHue and ColorMode. */
                CurrentSaturation = 0x0001,
                /** uint16, read-only, default 0, optional, 0..0xFFFE. Tenths of a second until the running command completes. */
                RemainingTime = 0x0002,
                /** uint16, read/reportable/scene, default 0x616B (0.381), M3, 0..0xFEFF. CIE x of the current colour. */
                CurrentX = 0x0003,
                /** uint16, read/reportable/scene, default 0x607D (0.377), M3, 0..0xFEFF. CIE y of the current colour. */
                CurrentY = 0x0004,
                /** enum8 (DriftCompensation), read-only, optional, 0..4. How colour or intensity drift over time is compensated. */
                DriftCompensation = 0x0005,
                /** string, read-only, optional, up to 254 characters. The drift compensation in words. */
                CompensationText = 0x0006,
                /**
                uint16, read/reportable/scene, default 0x00FA (4000 K), M4, 0..0xFEFF. Colour temperature in mireds:
                kelvins = 1 000 000 / value. 0x0000: undefined; 0xFFFF: invalid. Needs ColorMode.
                */
                ColorTemperatureMireds = 0x0007,
                /** enum8 (ColorMode), read-only, default 1, mandatory, 0..2. Which attributes set the colour now; set by the commands, never written. */
                ColorMode = 0x0008,
                /** map8 (bit OPTION_EXECUTE_IF_OFF), read/write, default 0, mandatory. Default behaviour of the commands; changed during commissioning only. */
                Options = 0x000F,
                /** uint8, read-only, M, 0..6. How many colour primaries the device has; 0xFF: unknown. */
                NumberOfPrimaries = 0x0010,
                /** uint16, read-only, 0..0xFEFF. CIE x of primary 1. */
                Primary1X = 0x0011,
                /** uint16, read-only, 0..0xFEFF. CIE y of primary 1. */
                Primary1Y = 0x0012,
                /** uint8, read-only. Maximum intensity of primary 1 on the dimming curve of the Ballast Configuration cluster (5.3.4), the brightest primary being 0xFE; 0xFF: not available. */
                Primary1Intensity = 0x0013,
                /** uint16, read-only. CIE x of primary 2. */
                Primary2X = 0x0015,
                /** uint16, read-only. CIE y of primary 2. */
                Primary2Y = 0x0016,
                /** uint8, read-only. Intensity of primary 2, as Primary1Intensity. */
                Primary2Intensity = 0x0017,
                /** uint16, read-only. CIE x of primary 3. */
                Primary3X = 0x0019,
                /** uint16, read-only. CIE y of primary 3. */
                Primary3Y = 0x001A,
                /** uint8, read-only. Intensity of primary 3. */
                Primary3Intensity = 0x001B,
                /** uint16, read-only. CIE x of primary 4. */
                Primary4X = 0x0020,
                /** uint16, read-only. CIE y of primary 4. */
                Primary4Y = 0x0021,
                /** uint8, read-only. Intensity of primary 4. */
                Primary4Intensity = 0x0022,
                /** uint16, read-only. CIE x of primary 5. */
                Primary5X = 0x0024,
                /** uint16, read-only. CIE y of primary 5. */
                Primary5Y = 0x0025,
                /** uint8, read-only. Intensity of primary 5. */
                Primary5Intensity = 0x0026,
                /** uint16, read-only. CIE x of primary 6. */
                Primary6X = 0x0028,
                /** uint16, read-only. CIE y of primary 6. */
                Primary6Y = 0x0029,
                /** uint8, read-only. Intensity of primary 6. */
                Primary6Intensity = 0x002A,
                /** uint16, read/write, optional. CIE x of the current white point. */
                WhitePointX = 0x0030,
                /** uint16, read/write, optional. CIE y of the current white point. */
                WhitePointY = 0x0031,
                /** uint16, read/write, optional. CIE x of the red colour point (the red, green and blue points come all or none). */
                ColorPointRX = 0x0032,
                /** uint16, read/write, optional. CIE y of the red colour point. */
                ColorPointRY = 0x0033,
                /** uint8, read/write, optional. Relative intensity of the red point on the dimming curve, the brightest point being 0xFE; 0xFF: invalid. */
                ColorPointRIntensity = 0x0034,
                /** uint16, read/write, optional. CIE x of the green colour point. */
                ColorPointGX = 0x0036,
                /** uint16, read/write, optional. CIE y of the green colour point. */
                ColorPointGY = 0x0037,
                /** uint8, read/write, optional. Relative intensity of the green point. */
                ColorPointGIntensity = 0x0038,
                /** uint16, read/write, optional. CIE x of the blue colour point. */
                ColorPointBX = 0x003A,
                /** uint16, read/write, optional. CIE y of the blue colour point. */
                ColorPointBY = 0x003B,
                /** uint8, read/write, optional. Relative intensity of the blue point. */
                ColorPointBIntensity = 0x003C,
                /**
                uint16, read/scene, default 0, M1. 16-bit hue: the high octet indexes an implementation-specific
                table of x,y steps, the low octet interpolates linearly between them. CurrentHue still holds the
                0..254 hue derived from it.
                */
                EnhancedCurrentHue = 0x4000,
                /** enum8 (EnhancedColorMode), read-only, default 1, mandatory. As ColorMode, with value 3 for enhanced hue; ColorMode then says hue and saturation. */
                EnhancedColorMode = 0x4001,
                /** uint8, read/scene, default 0, M2. 1: the colour loop runs; 0: it does not. */
                ColorLoopActive = 0x4002,
                /** uint8 (ColorLoopDirection), read/scene, default 0, M2. 0: the loop decrements EnhancedCurrentHue; 1: it increments it. */
                ColorLoopDirection = 0x4003,
                /** uint16, read/scene, default 0x0019, M2. Seconds for one full loop over every EnhancedCurrentHue value. */
                ColorLoopTime = 0x4004,
                /** uint16, read-only, default 0x2300, M2. EnhancedCurrentHue the loop starts from. */
                ColorLoopStartEnhancedHue = 0x4005,
                /** uint16, read-only, default 0, M2. EnhancedCurrentHue before the loop started; restored when the loop stops. */
                ColorLoopStoredEnhancedHue = 0x4006,
                /** map16 (ColorCapabilities), read-only, default 0, mandatory, 0..0x001F. What the device supports; a set bit makes its attributes and commands mandatory. */
                ColorCapabilities = 0x400A,
                /** uint16, read-only, default 0, M4, 0..0xFEFF. The lowest mireds the hardware reaches (its highest colour temperature). */
                ColorTempPhysicalMinMireds = 0x400B,
                /** uint16, read-only, default 0xFEFF, M4, 0..0xFEFF. The highest mireds the hardware reaches (its lowest colour temperature). */
                ColorTempPhysicalMaxMireds = 0x400C,
                /**
                uint16, read-only, mandatory with ColorTemperatureMireds. When Level Control couples colour
                temperature to level (its CoupleColorTempToLevel option), the mireds that full level (0xFE) maps
                to; lower levels give higher mireds, as an incandescent bulb does.
                */
                CoupleColorTempToLevelMinMireds = 0x400D,
                /** uint16, read/write, mandatory with ColorTemperatureMireds, 0..0xFFEF. Colour temperature set at power-up (and colour mode set to temperature); 0xFFFF: keep the previous value. */
                StartUpColorTemperatureMireds = 0x4010,
            }

            /** ZCL 5.2.2.2.1.6, Table 5.4. */
            public enum DriftCompensation : byte {
                /** No compensation. */
                None = 0x00,
                /** Another or an unknown method. */
                OtherOrUnknown = 0x01,
                /** The temperature is monitored. */
                TemperatureMonitoring = 0x02,
                /** Luminance is measured optically and fed back. */
                OpticalLuminanceMonitoringAndFeedback = 0x03,
                /** Colour is measured optically and fed back. */
                OpticalColorMonitoringAndFeedback = 0x04,
            }

            /** ZCL 5.2.2.2.1.9 and 5.2.2.2.1.12, Tables 5.5 and 5.7: which attributes set the colour. ColorMode uses 0..2, EnhancedColorMode 0..3. */
            public enum ColorMode : byte {
                /** CurrentHue and CurrentSaturation. */
                HueAndSaturation = 0x00,
                /** CurrentX and CurrentY. */
                XY = 0x01,
                /** ColorTemperatureMireds. */
                ColorTemperature = 0x02,
                /** EnhancedCurrentHue and CurrentSaturation (EnhancedColorMode only). */
                EnhancedHueAndSaturation = 0x03,
            }

            /**
            ZCL 5.2.2.2.1.10, Table 5.6: the only defined bit of the Options bitmap (and of `options_mask` and
            `options_override`). Set: commands run even when the On/Off cluster of the endpoint is off. Other bits
            are reserved.
            */
            public const byte OPTION_EXECUTE_IF_OFF = 0x01;

            /** ZCL 5.2.2.2.1.18, Table 5.8: the ColorCapabilities bitmap. */
            [Flags]
            public enum ColorCapabilities : ushort {
                /** Hue and saturation: CurrentHue, CurrentSaturation; Move/Step to Hue and Saturation commands, Stop Move Step. */
                HueSaturation = 0x0001,
                /** Enhanced hue (needs hue/saturation): EnhancedCurrentHue and the Enhanced commands. */
                EnhancedHue = 0x0002,
                /** Colour loop (needs enhanced hue): the ColorLoop attributes and Color Loop Set. */
                ColorLoop = 0x0004,
                /** CIE x,y: CurrentX, CurrentY; Move to Color, Move Color, Step Color. */
                XY = 0x0008,
                /** Colour temperature: ColorTemperatureMireds, the physical limits and the colour temperature commands. */
                ColorTemperature = 0x0010,
            }

            /** ZCL 5.2.2.3.4.3, Table 5.14: which way round the hue circle Move to Hue goes. When both ways are equal, up is taken. */
            public enum Direction : byte {
                /** The shorter way (normal use). */
                ShortestDistance = 0x00,
                /** The longer way (rainbow effects). */
                LongestDistance = 0x01,
                /** Increasing hue. */
                Up = 0x02,
                /** Decreasing hue. */
                Down = 0x03,
            }

            /** ZCL 5.2.2.3.5.2, Table 5.15: the move mode of the Move commands; 0x02 is reserved. */
            public enum MoveMode : byte {
                /** Stop a move in progress; the rate is ignored. */
                Stop = 0x00,
                /** Increase. */
                Up = 0x01,
                /** Decrease. */
                Down = 0x03,
            }

            /** ZCL 5.2.2.3.6.2, Table 5.17: the step mode of the Step commands; 0x00 and 0x02 are reserved. */
            public enum StepMode : byte {
                /** Increase by one step. */
                Up = 0x01,
                /** Decrease by one step. */
                Down = 0x03,
            }

            /** ZCL 5.2.2.3.19.1, Figure 5-18: the Update Flags of Color Loop Set: which of its fields to apply. */
            [Flags]
            public enum ColorLoopUpdateFlags : byte {
                /** Apply the Action field. */
                UpdateAction = 0x01,
                /** Copy the Direction field into ColorLoopDirection. */
                UpdateDirection = 0x02,
                /** Copy the Time field into ColorLoopTime. */
                UpdateTime = 0x04,
                /** Copy the Start Hue field into ColorLoopStartEnhancedHue. */
                UpdateStartHue = 0x08,
            }

            /** ZCL 5.2.2.3.19.2, Table 5.25. */
            public enum ColorLoopAction : byte {
                /** Stop the loop (if running) and restore ColorLoopStoredEnhancedHue. */
                Deactivate = 0x00,
                /** Store the current hue and start the loop from ColorLoopStartEnhancedHue. */
                ActivateFromColorLoopStartEnhancedHue = 0x01,
                /** Store the current hue and start the loop from EnhancedCurrentHue. */
                ActivateFromEnhancedCurrentHue = 0x02,
            }

            /** ZCL 5.2.2.2.1.14 and 5.2.2.3.19.3, Table 5.26. */
            public enum ColorLoopDirection : byte {
                /** The hue decreases along the loop. */
                Decrement = 0x00,
                /** The hue increases along the loop. */
                Increment = 0x01,
            }
        }

        /**
        The client side of the cluster: it reads, writes and is told the attributes of `ColorControlServer` and sends the
        commands the server receives. The enums and constants of `ColorControlServer` are also in its code (`_<@ColorControlServer>`).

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
        struct ColorControlClient : Host, _<@ColorControlServer> {

            /** ZCL 5.2.2.3.4: move to a hue (and set ColorMode to hue/saturation), continuously, over the transition time. */
            public class MoveToHue {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x00;
                /** The target hue, 0..0xFE. */
                byte hue;
                /** Which way round the hue circle. */
                ColorControlServer.Direction direction;
                /** Tenths of a second the move takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3: the Options bits this command overrides. */
                byte options_mask;
                /** ZCL 5.2.2.3.3: the values of the overridden Options bits. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.5: move the hue up or down continuously, wrapping round; Stop also stops Move to Hue / Saturation commands. */
            public class MoveHue {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x01;
                /** Up, down or stop. */
                ColorControlServer.MoveMode move_mode;
                /** Hue units per second; 0 with up or down is refused with INVALID_FIELD; ignored with stop. */
                byte rate;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.6: change the hue by one step, wrapping round. */
            public class StepHue {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x02;
                /** Up or down. */
                ColorControlServer.StepMode step_mode;
                /** Hue units to add or subtract. */
                byte step_size;
                /** Tenths of a second the step takes (one octet here, unlike the other commands). */
                byte transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.7: move to a saturation, continuously, over the transition time. */
            public class MoveToSaturation {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x03;
                /** The target saturation, 0..0xFE. */
                byte saturation;
                /** Tenths of a second the move takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.8: move the saturation up or down continuously until its limit. */
            public class MoveSaturation {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x04;
                /** Up, down or stop. */
                ColorControlServer.MoveMode move_mode;
                /** Saturation units per second; 0 with up or down is refused with INVALID_FIELD. */
                byte rate;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.9: change the saturation by one step; nothing happens at the limit. */
            public class StepSaturation {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x05;
                /** Up or down. */
                ColorControlServer.StepMode step_mode;
                /** Saturation units to add or subtract. */
                byte step_size;
                /** Tenths of a second the step takes (one octet). */
                byte transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.10: move to a hue and a saturation together; the shortest path across the hue/saturation disk is recommended. */
            public class MoveToHueAndSaturation {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x06;
                /** The target hue. */
                byte hue;
                /** The target saturation. */
                byte saturation;
                /** Tenths of a second the move takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.11: move to a CIE x,y colour (ColorMode becomes x,y); a straight line in xyY is recommended. */
            public class MoveToColor {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x07;
                /** Target x, coded as x x 65536. */
                ushort color_x;
                /** Target y, coded as y x 65536. */
                ushort color_y;
                /** Tenths of a second the move takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.12: move x and y at given rates until the device cannot go further; both rates 0 stops any command of the cluster. */
            public class MoveColor {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x08;
                /** CurrentX units per second, signed. */
                short rate_x;
                /** CurrentY units per second, signed. */
                short rate_y;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.13: add a step to x and y; a step larger than 16 bits needs several commands. */
            public class StepColor {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x09;
                /** Change of CurrentX. */
                short step_x;
                /** Change of CurrentY. */
                short step_y;
                /** Tenths of a second the step takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.14: move along the black-body line to a colour temperature; an unreachable target is clipped and still answered SUCCESS. */
            public class MoveToColorTemperature {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x0A;
                /** Target colour temperature, mireds. */
                ushort color_temperature_mireds;
                /** Tenths of a second the move takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.15: move to a 16-bit enhanced hue (EnhancedColorMode becomes 3). */
            public class EnhancedMoveToHue {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x40;
                /** The target enhanced hue. */
                ushort enhanced_hue;
                /** Which way round the hue circle. */
                ColorControlServer.Direction direction;
                /** Tenths of a second the move takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.16: move the enhanced hue up or down continuously, wrapping round. */
            public class EnhancedMoveHue {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x41;
                /** Up, down or stop. */
                ColorControlServer.MoveMode move_mode;
                /** Enhanced hue units per second; 0 with up or down is refused with INVALID_FIELD. */
                ushort rate;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.17: change the enhanced hue by one step, wrapping round. */
            public class EnhancedStepHue {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x42;
                /** Up or down. */
                ColorControlServer.StepMode step_mode;
                /** Enhanced hue units to add or subtract. */
                ushort step_size;
                /** Tenths of a second the step takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.18: move to an enhanced hue and a saturation together. */
            public class EnhancedMoveToHueAndSaturation {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x43;
                /** The target enhanced hue. */
                ushort enhanced_hue;
                /** The target saturation. */
                byte saturation;
                /** Tenths of a second the move takes. */
                ushort transition_time;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.19: set up, start or stop the colour loop; the fields apply only where `update_flags` says so. */
            public class ColorLoopSet {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x44;
                /** Which of the following fields to apply. */
                ColorControlServer.ColorLoopUpdateFlags update_flags;
                /** What to do with the loop (with UpdateAction). */
                ColorControlServer.ColorLoopAction action;
                /** Loop direction (with UpdateDirection). */
                ColorControlServer.ColorLoopDirection direction;
                /** Seconds per full loop (with UpdateTime). */
                ushort time;
                /** Enhanced hue to start from (with UpdateStartHue). */
                ushort start_hue;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.20: stop any Move to, Move or Step command; hue and saturation stay where they are, RemainingTime becomes 0. A colour loop is not affected. */
            public class StopMoveStep {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x47;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.21: move the colour temperature up or down at a rate, within optional bounds. */
            public class MoveColorTemperature {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x4B;
                /** Up (more mireds, warmer), down (fewer mireds, cooler) or stop. */
                ColorControlServer.MoveMode move_mode;
                /** Mireds per second; 0 with up or down is refused with INVALID_FIELD. */
                ushort rate;
                /** Lowest mireds this move may reach (not below ColorTempPhysicalMinMireds); 0: the physical minimum. */
                ushort color_temperature_minimum_mireds;
                /** Highest mireds this move may reach (not above ColorTempPhysicalMaxMireds); 0: the physical maximum. */
                ushort color_temperature_maximum_mireds;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }

            /** ZCL 5.2.2.3.22: change the colour temperature by one step, within optional bounds. */
            public class StepColorTemperature {
                /** ZCL Table 5.13. */
                public const byte COMMAND_ID = 0x4C;
                /** Up (more mireds) or down. */
                ColorControlServer.StepMode step_mode;
                /** Mireds to add or subtract. */
                ushort step_size;
                /** Tenths of a second the step takes. */
                ushort transition_time;
                /** Lowest mireds this step may reach; 0: the physical minimum. */
                ushort color_temperature_minimum_mireds;
                /** Highest mireds this step may reach; 0: the physical maximum. */
                ushort color_temperature_maximum_mireds;
                /** ZCL 5.2.2.3.3. */
                byte options_mask;
                /** ZCL 5.2.2.3.3. */
                byte options_override;
            }
        }

        /**
        The client and the server side of the ColorControl cluster: the general commands of ZCL chapter 2 go both
        ways (the side that sends one is the direction ZCL writes in its frame control); the commands of the
        cluster go as the specification directs them.
        */
        interface ColorControlLink : Connects<ColorControlClient, ColorControlServer> {
            /** ZCL 5.2: Color Control. Every command goes from the client to the server; the server sends none. */
            [_____lr_____<ZclGeneralCommands>/*ÿ*/]
            [l____________<(ColorControlClient.MoveToHue, ColorControlClient.MoveHue, ColorControlClient.StepHue, ColorControlClient.MoveToSaturation, ColorControlClient.MoveSaturation, ColorControlClient.StepSaturation, ColorControlClient.MoveToHueAndSaturation, ColorControlClient.MoveToColor, ColorControlClient.MoveColor, ColorControlClient.StepColor, ColorControlClient.MoveToColorTemperature, ColorControlClient.EnhancedMoveToHue, ColorControlClient.EnhancedMoveHue, ColorControlClient.EnhancedStepHue, ColorControlClient.EnhancedMoveToHueAndSaturation, ColorControlClient.ColorLoopSet, ColorControlClient.StopMoveStep, ColorControlClient.MoveColorTemperature, ColorControlClient.StepColorTemperature)>/*Ā*/]
            struct ColorControlCluster { }
        }

        /** The commands of the cluster are addressed as the general commands are: endpoints, group, profile. */
        class ColorControlApsDelivery : Modify<ApsDelivery>, _<(ColorControlClient.MoveToHue, ColorControlClient.MoveHue, ColorControlClient.StepHue, ColorControlClient.MoveToSaturation, ColorControlClient.MoveSaturation, ColorControlClient.StepSaturation, ColorControlClient.MoveToHueAndSaturation, ColorControlClient.MoveToColor, ColorControlClient.MoveColor, ColorControlClient.StepColor, ColorControlClient.MoveToColorTemperature, ColorControlClient.EnhancedMoveToHue, ColorControlClient.EnhancedMoveHue, ColorControlClient.EnhancedStepHue, ColorControlClient.EnhancedMoveToHueAndSaturation, ColorControlClient.ColorLoopSet, ColorControlClient.StopMoveStep, ColorControlClient.MoveColorTemperature, ColorControlClient.StepColorTemperature)> { }

        /** The commands of the cluster carry the ZCL transaction sequence number, as the general commands do. */
        class ColorControlZclHeader : Modify<ZclHeader>, _<(ColorControlClient.MoveToHue, ColorControlClient.MoveHue, ColorControlClient.StepHue, ColorControlClient.MoveToSaturation, ColorControlClient.MoveSaturation, ColorControlClient.StepSaturation, ColorControlClient.MoveToHueAndSaturation, ColorControlClient.MoveToColor, ColorControlClient.MoveColor, ColorControlClient.StepColor, ColorControlClient.MoveToColorTemperature, ColorControlClient.EnhancedMoveToHue, ColorControlClient.EnhancedMoveHue, ColorControlClient.EnhancedStepHue, ColorControlClient.EnhancedMoveToHueAndSaturation, ColorControlClient.ColorLoopSet, ColorControlClient.StopMoveStep, ColorControlClient.MoveColorTemperature, ColorControlClient.StepColorTemperature)> { }
    }
}
