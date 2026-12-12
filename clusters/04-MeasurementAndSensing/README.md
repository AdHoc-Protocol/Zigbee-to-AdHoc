# ZCL 04-MeasurementAndSensing

ZCL chapter 4: clusters that measure a physical quantity and report it. Except Electrical Measurement they
have no commands of their own: a client reads the attributes or configures reporting with the general
commands of chapter 2, and the server reports with Report Attributes.

ZCL 4.1.3, common to every cluster here with MeasuredValue, MinMeasuredValue and MaxMeasuredValue: when the
limits are known, MaxMeasuredValue is above MinMeasuredValue and MeasuredValue lies between them. Tolerance,
in the units of MeasuredValue, is how far the true value may be from MeasuredValue in either direction.

Clusters: `IlluminanceMeasurement`, `IlluminanceLevelSensing`, `TemperatureMeasurement`, `PressureMeasurement`, `FlowMeasurement`, `WaterContentMeasurement`, `OccupancySensing`, `ElectricalMeasurement`, `ElectricalConductivityMeasurement`, `PhMeasurement`, `WindSpeedMeasurement`, `ConcentrationMeasurement`

Libraries (projects with no host, extended by the clusters that use them): `ZclLightSensor` (LightSensor.lib.cs)
