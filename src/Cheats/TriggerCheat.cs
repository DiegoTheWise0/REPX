using REPX.Data;
using REPX.Extensions;
using REPX.Helpers;
using REPX.Reflection.Game.Enemys;
using REPX.Reflection.Game.Player;
using UnityEngine;

namespace REPX.Cheats;

internal static class TriggerCheat
{
    private static MonoBehaviour[] Monos => EnemyDirector.instance.enemiesSpawned
        .Select(ep => (MonoBehaviour)ep)
        .Concat(GameDirector.instance.PlayerList)
        .Concat(MonoHelper.CatchedPhysGrabObjects).ToArray();

    private static MonoBehaviour? triggerObject;

    internal static void GetMonoTrigger()
    {
        triggerObject = null;

        if (SemiFunc.IsMainMenu() || SemiFunc.RunIsLobbyMenu()) return;

        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;

        float defaultMaxAngle = 1.2f;
        float closestAngle = float.MaxValue;
        MonoBehaviour? closestMono = null;

        foreach (var mono in Monos)
        {
            if (mono == null) continue;

            Vector3 pos = Vector3.zero;
            float currentMaxAngle = defaultMaxAngle;

            void SetAngleFromRigidBody(Rigidbody rb)
            {
                if (rb != null)
                {
                    float massFactor = Mathf.Clamp(rb.mass, 0.1f, 10f) / 10f;
                    float velocityFactor = Mathf.Clamp(rb.velocity.magnitude, 0f, 10f) / 10f;
                    currentMaxAngle = defaultMaxAngle * (1f + massFactor + velocityFactor);
                }
            }

            if (mono is PlayerAvatar playerA)
            {
                if (playerA.isLocal_Get()) continue;

                float targetYOffset = playerA.GetComponent<PlayerVisionTarget>().TargetPosition_Get();
                Vector3 targetPosition = playerA.transform.position + new Vector3(0f, targetYOffset, 0f);
                pos = Vector3.Lerp(playerA.transform.position, targetPosition, 0.65f);

                SetAngleFromRigidBody(playerA.rb_Get());
            }
            else if (mono is EnemyParent enemy)
            {
                var e = enemy.Enemy_Get();
                pos = e.CenterTransform.position;
                SetAngleFromRigidBody(e.Rigidbody_Get().rb_Get());
            }
            else if (mono is PhysGrabObject grabObject)
            {
                pos = grabObject.centerPoint;
                SetAngleFromRigidBody(grabObject.rb);
            }
            else
            {
                pos = mono.transform.position;
            }

            if (currentMaxAngle < 0.5f)
            {
                currentMaxAngle = 0.5f;
            }

            Vector3 screenPoint = mainCamera.WorldToViewportPoint(pos);

            if (screenPoint.z > 0 &&
                screenPoint.x > 0 && screenPoint.x < 1 &&
                screenPoint.y > 0 && screenPoint.y < 1)
            {
                Vector2 viewportCenter = new(0.5f, 0.5f);
                Vector2 objectPos = new(screenPoint.x, screenPoint.y);
                float angle = Vector2.Angle(viewportCenter, objectPos);

                if (angle < currentMaxAngle && angle < closestAngle)
                {
                    closestAngle = angle;
                    closestMono = mono;
                }
            }
        }

        triggerObject = closestMono;
        Trigger();
    }

    private static void Trigger()
    {
        if (!Input.GetKeyDown(KeyCode.Mouse2)) return;

        if (triggerObject is EnemyParent enemy)
        {
        }

        if (triggerObject is PlayerAvatar player)
        {
            switch (Settings.Instance.SettingsData.i_PlayerTriggerAction)
            {
                case 1: // Kill Player
                    {
                        if (player.deadSet_Get()) return;
                        player.PlayerDeath(-1);
                    }
                    break;
                case 2: // Ragdoll Player
                    {
                        player.tumble.TumbleSet(true, false);
                    }
                    break;
            }
        }

        if (triggerObject is PhysGrabObject grabObject)
        {
            switch (Settings.Instance.SettingsData.i_ObjectTriggerAction)
            {
                case 1: // Despawn Object
                    {
                        grabObject.Despawn();
                    }
                    break;
            }
        }
    }
}