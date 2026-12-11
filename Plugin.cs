using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace VeilSight
{
    [BepInPlugin("com.sherrifpowpow.veilsight", "VeilSight", BuildVersion.Value)]
    [BepInDependency("com.sptushonka.core")]
    [BepInDependency(SainCompat.SainGuid, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInProcess("EscapeFromTarkov.exe")]
    public sealed class Plugin : BasePlugin
    {
        internal static new ManualLogSource Log { get; private set; }

        public override void Load()
        {
            Log = base.Log;
            ModConfig.Bind(Config);
            var sampler = new ExposureSampler();
            var meter = new ExposureMeter();
            PluginRunner.Start(this, update: () => { sampler.Update(); meter.Update(); }, onGui: meter.OnGUI);
            new VisibilityGate().Enable();
            new ShotPatch().Enable();
            Log.LogInfo($"[VeilSight] v{BuildVersion.Value} loaded.");
        }
    }
}
