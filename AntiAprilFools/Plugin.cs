using BepInEx;

namespace AntiAprilFools;

    [BepInPlugin(Constants.Guid, Constants.Name, Constants.Version)]
    public class Plugin : BaseUnityPlugin
    {
        private void Start()
        {
            HarmonyPatches.ApplyHarmonyPatches();
            
            GorillaTagger.OnPlayerSpawned(() =>
                                          {
                                              AprilFoolsGravityFX[] gravityFxManagerThingies = FindObjectsOfType<AprilFoolsGravityFX>();

                                              foreach (AprilFoolsGravityFX gravityFxManager in gravityFxManagerThingies)
                                                  gravityFxManager.Destroy();
                                          });
        }
    }