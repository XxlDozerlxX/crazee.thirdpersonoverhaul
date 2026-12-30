using System;
using System.Reflection;
using EFT;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace crazee.thirdpersonoverhaul;

internal static class LocalHearing
{
    internal static void Enable()
    {
        EnablePatch(new ListenerPosePatch());
        EnablePatch(new MovementBankPatch());
        EnablePatch(new LocalSourcePatch());
    }

    private static void EnablePatch(ModulePatch patch)
    {
        try { patch.Enable(); }
        catch (Exception error) { Plugin.Logger.LogWarning(patch.GetType().Name + " unavailable. " + error); }
    }

    internal static Player Owner
    {
        get
        {
            var active = Plugin.Active;
            if (active?.Third != true) return null;
            var p = active.Player;
            return p && p.IsYourPlayer && !p._isDeadAlready ? p : null;
        }
    }

    internal static void WarnOnce(ref bool warned, Exception error)
    {
        if (!warned) Plugin.Logger.LogWarning("Local hearing override skipped. " + error);
        warned = true;
    }
}

internal sealed class ListenerPosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() =>
        typeof(AudioListenerConsistencyManager).GetMethod(nameof(AudioListenerConsistencyManager.Update));

    private static bool warned;
    [PatchPostfix]
    private static void Postfix(AudioListenerConsistencyManager __instance)
    {
        try
        {
            var owner = LocalHearing.Owner;
            if (!owner || !__instance._target || !MonoBehaviourSingleton<BetterAudio>.Instantiated) return;
            var audio = MonoBehaviourSingleton<BetterAudio>.Instance;
            if (!audio || audio.ListenerPlayer != owner) return;
            var listener = __instance.Transform;
            if (!listener || listener != __instance.transform || listener == __instance._target) return;
            Plugin.Active.PositionListener(listener);
        }
        catch (Exception error) { LocalHearing.WarnOnce(ref warned, error); }
    }
}

internal sealed partial class Controller
{
    private bool listenerReported;

    // The game's listener follows its normal target again on the next native Update.
    // Never reparent the listener or move the player, eye or render camera.
    internal void PositionListener(Transform listener)
    {
        if (!cameraInitialized || !mainViewCamera || listener == mainViewCamera.transform ||
            listener == Player.transform || listener == Player.CameraPosition ||
            mainViewCamera.transform.IsChildOf(listener) || Player.transform.IsChildOf(listener)) return;
        var head = Player.PlayerBones?.Head?.Original;
        if (!head || head == listener || head.IsChildOf(listener)) return;
        var target = Player.CameraPosition;
        var position = head.position;
        if (target && target != mainViewCamera.transform)
        {
            var native = target == eye
                ? (target.parent ? target.parent.TransformPoint(eyeLocalPosition) : eyeLocalPosition)
                : target.position;
            // Some camera controllers leave the previous shoulder pose on the eye.
            if ((native - position).sqrMagnitude < .09f) position = native;
        }
        listener.SetPositionAndRotation(position, ViewRotation);
        if (!listenerReported)
        {
            listenerReported = true;
            Plugin.Logger.LogInfo("Third-person hearing follows the local character at head level.");
        }
    }
}

internal sealed class MovementBankPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => typeof(SoundBank).GetMethod(nameof(SoundBank.Play));
    private static bool warned;

    [PatchPrefix]
    private static void Prefix(BetterSource __0, ref float __2, ref float __4, ref bool __5)
    {
        try
        {
            var p = LocalHearing.Owner;
            if (!p || !__0 || (__0 != p.NestedStepSoundSource && __0 != p._gearSource)) return;
            if (!MonoBehaviourSingleton<BetterAudio>.Instantiated ||
                MonoBehaviourSingleton<BetterAudio>.Instance.ListenerPlayer != p) return;
            // Player.Distance is zero for first-person sounds. Preserve speed blends.
            if (__4 == __2) __4 = 0f;
            __2 = 0f;
            __5 = true;
        }
        catch (Exception error) { LocalHearing.WarnOnce(ref warned, error); }
    }
}

internal sealed class LocalSourcePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod() => typeof(BetterSource).GetMethod(nameof(BetterSource.Play));
    private static bool warned;

    [PatchPrefix]
    private static void Prefix(BetterSource __instance, ref bool __4)
    {
        try
        {
            var p = LocalHearing.Owner;
            if (!p || !__instance || !MonoBehaviourSingleton<BetterAudio>.Instantiated) return;
            bool voice = __instance == p._speechSource;
            if (!voice && __instance != p.NestedStepSoundSource && __instance != p._gearSource) return;
            var audio = MonoBehaviourSingleton<BetterAudio>.Instance;
            if (!audio || audio.ListenerPlayer != p) return;
            var mixer = voice ? (p.Muffled ? audio.SelfSpeechReverb : audio.ClientPlayerSpeechMixer)
                              : audio.ClientPlayerMovementMixer;
            if (mixer && __instance.MixerGroup != mixer) __instance.SetMixerGroup(mixer);
            __instance.EnableSpatialization = false;
            __instance.HrtfIntensity = 0f;
            if (voice) __instance.DirectivityIntensity = 0f;
            __4 = true;
        }
        catch (Exception error) { LocalHearing.WarnOnce(ref warned, error); }
    }
}
