// An example device: a description of a product that takes the clusters it has. See README.md at the root.

using System;
using org.unirail.Meta;

namespace org.unirail.Zigbee {
    /** project
    	<see cref='DimmableLight'/>ǒƤǵǜĎ Ĺǳă Ɖǃă ēǃă ǻǂă Ǉǂă ƍǂă īǂă
    */
    /**
    A dimmable light: the stack (`Node`) and the server side of Basic, Identify, Groups, Scenes, On/Off and Level
    Control. Its firmware is generated from the hosts `Node`, `BasicServer`, `IdentifyServer`, `GroupsServer`,
    `ScenesServer`, `OnOffServer` and `LevelServer`; the client hosts of the same clusters are what a switch or a
    gateway generates (see `DimmerSwitch`). Only these clusters' packs, enums and constants reach the light.
    */
    public interface DimmableLight :
        ZclBasic,
        ZclIdentify,
        ZclGroups,
        ZclScenes,
        ZclOnOff,
        ZclLevel
    { }
}
