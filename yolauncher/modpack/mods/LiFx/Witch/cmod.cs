/**
* <author>Warped ibun & Kurai Sereph</author>
* <email>lifxmod@gmail.com</email>
* <url>lifxmod.com</url>
* <credits>Christophe Roblin <christophe@roblin.no> modification to make it yolauncher server modpack and lifxcompatible</credits>
* <description>Witches from mmo introduced to Lif:YO using grouse</description>
* <license>GNU GENERAL PUBLIC LICENSE Version 3, 29 June 2007</license>
*/

if (!isObject(LiFxWitch))
{
    new ScriptObject(LiFxWitch)
    {
    };
}
package LiFxWitch
{
  function LiFxWitch::setup() {
    LiFx::registerCallback($LiFx::hooks::onDatablockLoad, RegisterCarryImages, LiFxWitch);
    LiFx::registerCallback($LiFx::hooks::onDatablockLoad, RegisterDatablock, LiFxWitch);
    LiFx::registerCallback($LiFx::hooks::onMaterialsLoad, RegisterMaterials, LiFxWitch);
  }
  // Movable object types' carried-object images, declared without ids so they stay out of
  // the client's shared 40-id range (976-1015). Generated: see carryImages.cs.
  function LiFxWitch::RegisterCarryImages()
  {
    LiFx::loadRecursivelyInFolder("yolauncher/modpack/mods/LiFx/Witch", "carryImages.cs");
  }

  function LiFxWitch::RegisterDatablock() {
      LiFx::loadRecursivelyInFolder("yolauncher/modpack/art/datablocks", "witch.cs");
  }
  function LiFxWitch::RegisterMaterials() {
    LiFx::loadRecursivelyInFolder("yolauncher/modpack", "materials.cs");
  }
};
activatePackage(LiFxWitch);
LiFx::registerCallback($LiFx::hooks::mods, setup, LiFxWitch);