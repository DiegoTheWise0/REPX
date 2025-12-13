using REPX.Data;
using REPX.Helpers;
using REPX.Reflection.Game.Director;
using REPX.Reflection.Game.Enemys;
using REPX.Reflection.Game.Objects;
using REPX.Reflection.Game.Player;
using UnityEngine;

namespace REPX.Cheats;

internal static class EspCheat
{
    internal static void RenderEsp()
    {
        if (!Settings.Instance.SettingsData.b_Esp) return;
        if (Camera.main == null) return;

        try
        {
            RenderPlayers();
            RenderEnemies();
            RenderItems();
            RenderObjects();
        }
        catch (Exception ex)
        {
            Log.LogError(ex);
        }
    }

    private static void RenderPlayers()
    {
        if (!Settings.Instance.SettingsData.b_PlayerEsp) return;
        if (GameDirector.instance == null) return;

        foreach (var playerA in GameDirector.instance.PlayerList)
        {
            if (playerA == null || playerA.isLocal_Get() || playerA.deadSet_Get()) continue;

            float targetYOffset = playerA.GetComponent<PlayerVisionTarget>().TargetPosition_Get();
            Vector3 targetPosition = playerA.transform.position + new Vector3(0f, targetYOffset, 0f);

            float sizeX = 1f;
            float sizeY = 2.5f;
            if (playerA.isCrouching_Get())
            {
                sizeY = 1.5f;
            }
            else if (playerA.isCrawling_Get() || playerA.isTumbling_Get() || playerA.isSliding_Get())
            {
                sizeY = 1f;
            }

            var colorDark = Settings.Instance.SettingsData.c_PlayerEspColor * 0.6f;

            RenderEspElement(
                Vector3.Lerp(playerA.transform.position, targetPosition, 0.65f),
                (sizeX, sizeY),
                Settings.Instance.SettingsData.b_PlayerNameEsp ? playerA.playerName_Get() : string.Empty,
                !playerA.voiceChat_Get().isTalking_Get() ? colorDark : Settings.Instance.SettingsData.c_PlayerEspColor,
                float.MaxValue,
                Settings.Instance.SettingsData.b_Tracer
            );
        }
    }

    private static void RenderEnemies()
    {
        if (!Settings.Instance.SettingsData.b_EnemyEsp) return;
        if (EnemyDirector.instance == null) return;

        foreach (var enemyP in EnemyDirector.instance.enemiesSpawned)
        {
            if (enemyP == null) continue;
            var enemy = enemyP.Enemy_Get();
            if (enemy.Health_Get().dead_Get()) continue;


            RenderEspElement(
                enemy.CenterTransform.position,
                (1f, 1f),
                Settings.Instance.SettingsData.b_EnemyNameEsp ? enemyP.enemyName : string.Empty,
                Settings.Instance.SettingsData.c_EnemyEspColor,
                Settings.Instance.SettingsData.f_EspRange,
                Settings.Instance.SettingsData.b_Tracer
            );
        }
    }

    private static void RenderItems()
    {
        if (!Settings.Instance.SettingsData.b_ItemEsp) return;
        if (SemiFunc.RunIsLobby()) return;

        foreach (var item in MonoHelper.CatchedPhysGrabObjects)
        {
            if (item == null) continue;
            if (!item.isValuable_Get() && !item.isCart_Get()) continue;

            RenderEspElement(
                item.centerPoint,
                (1f, 1f),
                Settings.Instance.SettingsData.b_ItemNameEsp ? item.name.Replace("(Clone)", "") : string.Empty,
                Settings.Instance.SettingsData.c_ItemEspColor,
                Settings.Instance.SettingsData.f_EspRange,
                Settings.Instance.SettingsData.b_Tracer
            );
        }
    }

    private static void RenderObjects()
    {
        int index = 0;
        foreach (GameObject gameObject in RoundDirector.instance.extractionPointList_Get())
        {
            index++;
            if (gameObject == null) continue;
            // var point = gameObject.GetComponent<ExtractionPoint>();

            RenderEspElement(
                gameObject.transform.position,
                (5f, 1.5f),
                $"Extraction Point ({index})",
                Color.white,
                Settings.Instance.SettingsData.f_EspRange
            );
        }
    }

    private static void RenderEspElement(Vector3 worldPos, (float x, float y) size, string name, Color color, float Range = float.MaxValue, bool tracer = false)
    {
        var cam = Camera.main;
        Vector3 viewportPos = cam.WorldToViewportPoint(worldPos);

        float distance = Mathf.Round(Vector3.Distance(worldPos, cam.transform.parent.position));
        if (viewportPos.z < 0 || distance > Range) return;

        Vector2 screenPos = new(
            viewportPos.x * Screen.width,
            (1 - viewportPos.y) * Screen.height
        );

        // Base box size (scales with distance)
        float baseBoxSize = Mathf.Clamp(1000f / distance, 10f, 50f);

        // Apply size multiplier (e.g., for width/height adjustments)
        float boxWidth = baseBoxSize * size.x;
        float boxHeight = baseBoxSize * size.y;

        bool isInView = viewportPos.x >= 0 && viewportPos.x <= 1 && viewportPos.y >= 0 && viewportPos.y <= 1;

        if (isInView)
        {
            // Calculate the top-left corner to keep the box centered on screenPos
            Vector2 boxTopLeft = new(
                screenPos.x - (boxWidth * 0.5f),  // Center horizontally
                screenPos.y - (boxHeight * 0.5f)  // Center vertically
            );

            // Draw the box
            Render.Box(
                boxTopLeft,
                new Vector2(boxWidth, boxHeight),
                2f,
                color
            );

            // Draw the name label (above the box)
            if (!string.IsNullOrEmpty(name))
            {
                Render.String(
                    GUI.skin.label,
                    screenPos.x,  // Centered horizontally
                    screenPos.y - (boxHeight * 0.5f) - 20f,  // Place above the box
                    200f, 20f,
                    name,
                    Color.white,
                    true
                );
            }
        }

        if (tracer)
        {
            Vector2 screenCenter = new(Screen.width / 2f, Screen.height / 2f);
            Vector2 tracerEndPos = isInView ? screenPos : new Vector2(
                Mathf.Clamp(viewportPos.x * Screen.width, 0, Screen.width),
                Mathf.Clamp((1 - viewportPos.y) * Screen.height, 0, Screen.height)
            );
            Render.Line(screenCenter, tracerEndPos, 1f, color);
        }
    }

    private static Vector2 WorldToScreenPoint(Vector3 worldPos, Matrix4x4 matrix)
    {
        Vector4 clipPos = matrix * new Vector4(worldPos.x, worldPos.y, worldPos.z, 1f);
        if (clipPos.w <= 0.1f) return new Vector2(float.NaN, float.NaN);

        Vector3 ndc = new Vector3(
            clipPos.x / clipPos.w,
            clipPos.y / clipPos.w,
            clipPos.z / clipPos.w
        );

        return new Vector2(
            (ndc.x + 1f) * 0.5f * Screen.width,
            (1f - (ndc.y + 1f) * 0.5f) * Screen.height
        );
    }
}