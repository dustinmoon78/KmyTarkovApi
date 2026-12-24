using BepInEx;
using BepInEx.Unity.IL2CPP;

namespace KmyTarkovUtils
{
    //The dependency on SPT makes an await that starts on the main thread also resume there
    [BepInPlugin("com.kmyuhkyuk.kmytarkovutils", "KmyTarkovUtils", "3.0.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class KmyTarkovUtilsPlugin : BasePlugin
    {
        public override void Load()
        {
        }
    }
}
