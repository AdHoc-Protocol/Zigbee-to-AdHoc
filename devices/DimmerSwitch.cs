// An example device: a description of a product that takes the clusters it has. See README.md at the root.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** project
    	<see cref='DimmerSwitch'/>ǘƤǵǜĎ Ņǳă ƕǃă ćǃă Ǔǂă ƙǂă Ɓǂă
    */
    /**
    A battery dimmer switch: the stack (`Node`, as an end device), the server side of Basic, Identify and Power
    Configuration (the switch reports its battery), and the client side of On/Off and Level Control (it sends the
    commands a `DimmableLight` receives). Its firmware is generated from the hosts `Node`, `BasicServer`,
    `IdentifyServer`, `PowerConfigurationServer`, `OnOffClient` and `LevelClient`.
    */
    public interface DimmerSwitch :
        ZclBasic,
        ZclIdentify,
        ZclPowerConfiguration,
        ZclOnOff,
        ZclLevel
    { }
}
