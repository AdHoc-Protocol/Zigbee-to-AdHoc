// An example device: a description of a product that takes the clusters it has. See README.md at the root.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** project
    	<see cref='TemperatureSensor'/>ƵƤǵǜĎ ÿǳă ŏǃă ǁǂă Ļǂă ǟǁă
    */
    /**
    A battery temperature sensor: the stack (`Node`) and the server side of Basic, Identify, Power Configuration and
    Temperature Measurement. Temperature Measurement has no commands of its own: a gateway, running the client hosts
    of these clusters, reads the attributes or receives their reports with the general commands of ZCL chapter 2.
    */
    public interface TemperatureSensor :
        ZclBasic,
        ZclIdentify,
        ZclPowerConfiguration,
        ZclTemperatureMeasurement
    { }
}
