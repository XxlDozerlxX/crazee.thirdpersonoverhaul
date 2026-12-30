using UnityEngine;

namespace crazee.thirdpersonoverhaul;

internal sealed partial class Controller
{
    private int coverMask;
    private bool markerFailed;
    private int muzzleFrame = -1;
    private Vector3 muzzleWorld, muzzleViewport;

    internal void CaptureMuzzle(Camera camera)
    {
        if (markerFailed || !ShoulderAds || !CenteredFire || settings.ObstructionRange.Value <= 0f) return;
        try
        {
            muzzleFrame = -1;
            if (!gun || gun != Player.HandsController) return;
            var muzzle = gun.CurrentFireport?.Original;
            if (!muzzle) return;
            // Sample the rendered weapon and camera together before the game restores either pose.
            muzzleWorld = muzzle.position;
            muzzleViewport = camera.WorldToViewportPoint(muzzleWorld);
            muzzleFrame = Time.frameCount;
        }
        catch (System.Exception error)
        {
            markerFailed = true;
            Plugin.Logger.LogWarning("Muzzle projection unavailable. " + error);
        }
    }

    private static int LayerBit(string name)
    {
        int index = LayerMask.NameToLayer(name);
        return index < 0 ? 0 : 1 << index;
    }

    // Return true only if the center X replaced the normal crosshair this repaint.
    public bool DrawObstruction()
    {
        if (markerFailed || !ShoulderAds || !CenteredFire) return false;
        float range = settings.ObstructionRange.Value;
        if (range <= 0f) return false;
        try
        {
            if (Event.current.type != EventType.Repaint || !mainViewCamera ||
                cameraFrame != Time.frameCount || !Player || Player._isDeadAlready ||
                !gun || gun != Player.HandsController || Player.IsInventoryOpened || !MouseCaptured) return false;
            if (muzzleFrame != Time.frameCount) CaptureMuzzle(mainViewCamera);
            if (muzzleFrame != Time.frameCount) return false;

            // Follow the centered shot without consuming random spread or firing a shot.
            var origin = muzzleWorld;
            var path = CenterTarget() - origin;
            float length = path.magnitude;
            if (length <= .025f || Vector3.Dot(path, viewRotation * Vector3.forward) <= .01f) return false;
            // Leave a small tolerance at the aimed surface so aiming at a wall is silent.
            if (!Physics.Raycast(origin, path / length, out var hit, Mathf.Min(range, length - .025f),
                coverMask, QueryTriggerInteraction.Ignore) || !hit.collider ||
                hit.collider.transform.IsChildOf(Player.transform)) return false;

            float angle = 45f + (Time.unscaledTime % 4f) * 90f;
            var point = muzzleViewport;
            if (point.z > mainViewCamera.nearClipPlane && point.x >= 0 && point.x <= 1 &&
                point.y >= 0 && point.y <= 1)
                DrawSpinningX(new Vector2(point.x * Screen.width, (1f - point.y) * Screen.height), angle);

            if (!settings.ObstructionCrosshair.Value || !ShowCrosshair) return false;
            DrawSpinningX(new Vector2(Screen.width * .5f, Screen.height * .5f), angle);
            return true;
        }
        catch (System.Exception error)
        {
            // An overlay failure must not disable the camera or the rest of the mod.
            markerFailed = true;
            Plugin.Logger.LogWarning("Obstruction marker disabled for this controller. " + error);
            return false;
        }
    }

    private static void DrawSpinningX(Vector2 center, float angle)
    {
        var savedMatrix = GUI.matrix;
        var savedColor = GUI.color;
        try
        {
            GUIUtility.RotateAroundPivot(angle, center);
            float scale = Mathf.Max(1f, Screen.height / 1080f);
            GUI.color = new Color(0, 0, 0, .85f);
            DrawMarkerBars(center, 10f * scale, 2f * scale);
            GUI.color = Color.white;
            DrawMarkerBars(center, 9f * scale, scale);
        }
        finally
        {
            GUI.matrix = savedMatrix;
            GUI.color = savedColor;
        }
    }

    private static void DrawMarkerBars(Vector2 p, float radius, float halfWidth)
    {
        GUI.DrawTexture(new Rect(p.x - radius, p.y - halfWidth, radius * 2, halfWidth * 2), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(p.x - halfWidth, p.y - radius, halfWidth * 2, radius * 2), Texture2D.whiteTexture);
    }
}
