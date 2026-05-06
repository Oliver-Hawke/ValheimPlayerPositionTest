using BepInEx;
using UnityEngine;

[BepInPlugin("com.oliver.positionmod", "Position Mod", "1.0.0")]
public class PositionMod : BaseUnityPlugin
{
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 2f)
        {
            timer = 0f;

            if (Player.m_localPlayer != null)
            {
                var pos = Player.m_localPlayer.transform.position;
                Logger.LogInfo($"POS -> X:{pos.x} Y:{pos.y} Z:{pos.z}");
            }
        }
    }
}
