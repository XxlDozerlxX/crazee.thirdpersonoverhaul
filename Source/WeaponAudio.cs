using System;
using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;

namespace crazee.thirdpersonoverhaul;

// Only change the perspective the local sound system reads. Player.PointOfView
// remains third person for cameras, animation, rendering and gameplay.
internal sealed class LocalWeaponAudioPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(BaseSoundPlayer.PlayerBridge).GetProperty(nameof(BaseSoundPlayer.PlayerBridge.PointOfView)).GetGetMethod();

    [PatchPostfix]
    private static void Postfix(BaseSoundPlayer.PlayerBridge __instance, ref EPointOfView __result)
    {
        var active = Plugin.Active;
        if (active?.Third != true || __result != EPointOfView.ThirdPerson) return;
        try
        {
            var owner = __instance._player;
            if (owner && owner == active.Player && owner.IsYourPlayer && !owner._isDeadAlready)
                __result = EPointOfView.FirstPerson;
        }
        catch (Exception error)
        {
            if (!warned) Plugin.Logger.LogWarning("Keeping original weapon audio. " + error.Message);
            warned = true;
        }
    }

    private static bool warned;
}

internal sealed partial class Controller
{
    private bool audioPending;

    // Swapping while already in third person can initialize the audio component
    // several frames after the firearm. Refresh once when the bridge is ready.
    private void RefreshWeaponAudio()
    {
        try
        {
            if (!gun || gun != Player.HandsController) return;
            var sound = gun.WeaponSoundPlayer;
            if (!sound || !sound._initialized || sound.playersBridge == null) return;
            audioPending = false;
            sound.UpdateMixerGroup();
            if (!sound.IsFirstPersonView)
                Plugin.Logger.LogWarning("Local weapon still reports third-person audio after mixer refresh.");
            else Trace("Local weapon audio uses first-person playback.");
        }
        catch (Exception error)
        {
            audioPending = false;
            Plugin.Logger.LogWarning("Weapon audio refresh skipped. " + error);
        }
    }
}
