using System;
using UnityEngine;

[Serializable]
public class PlayerRuntimeStats {
    public const int BASE_STAT_MAX = 100;
    public const int UPGRADE_STAT_MAX = 200;

    public int run;
    public int swing;
    public int range;
    public int aura;
    public int luck;

    public enum eStatType {
        Run,
        Swing,
        Range,
        Aura,
        Luck
    }

    public void ResetFromBase(PlayerCharBase charBase) {
        if (charBase == null) {
            run = 0;
            swing = 0;
            range = 0;
            aura = 0;
            luck = 0;
            return;
        }

        run = ClampBase(charBase.run);
        swing = ClampBase(charBase.swing);
        range = ClampBase(charBase.range);
        aura = ClampBase(charBase.aura);
        luck = ClampBase(charBase.luck);
    }

    public void ApplyUpgrade(eStatType statType, int amount) {
        switch (statType) {
            case eStatType.Run:
                run = ClampUpgraded(run + amount);
                break;
            case eStatType.Swing:
                swing = ClampUpgraded(swing + amount);
                break;
            case eStatType.Range:
                range = ClampUpgraded(range + amount);
                break;
            case eStatType.Aura:
                aura = ClampUpgraded(aura + amount);
                break;
            case eStatType.Luck:
                luck = ClampUpgraded(luck + amount);
                break;
        }
    }

    public float Run01() => Mathf.Clamp01(run / (float)UPGRADE_STAT_MAX);
    public float Swing01() => Mathf.Clamp01(swing / (float)UPGRADE_STAT_MAX);
    public float Range01() => Mathf.Clamp01(range / (float)UPGRADE_STAT_MAX);
    public float Aura01() => Mathf.Clamp01(aura / (float)UPGRADE_STAT_MAX);
    public float Luck01() => Mathf.Clamp01(luck / (float)UPGRADE_STAT_MAX);

    private static int ClampBase(int value) => Mathf.Clamp(value, 0, BASE_STAT_MAX);
    private static int ClampUpgraded(int value) => Mathf.Clamp(value, 0, UPGRADE_STAT_MAX);
}