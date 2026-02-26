using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Globals {

    public static Vector2 OnScreenStickMove;
    public static int FramesPerSecond = 12;
    public static int CurrentFrame;

    public static float GameLengthMinutes;
    // public static int CurrentGameLength;

    public static List<EnemySpawner> EnemySpawners = new List<EnemySpawner>();
    public static List<GameObject> ActiveEnemies = new List<GameObject>();

    //------------------STATS-----------------------------------------------------------------


    public static ButterflyStats FetchButterflyStats(eButterflyName BName) {
        return Assets.i.Stats_Butterfly.FirstOrDefault(p => p.Type == BName);
    }

    //--------------PLAYER---------------------------------------------------------------------

    public static List<MenuManager> PlayersMenuManagers;
    public static List<GameObject> Players;
    public static void CullZoneLayers(Camera cam, LayerMask currZone) {
        foreach (LayerMask CurrLayer in Assets.i.ZoneLayers) {
            int currentLayerIndex = (int)Mathf.Log(CurrLayer.value, 2);
            cam.cullingMask &= ~(1 << currentLayerIndex);
        }
        if (currZone != 0) {
            int currentZoneIndex = (int)Mathf.Log(currZone.value, 2);
            cam.cullingMask |= 1 << currentZoneIndex;
        }
    }
    public static LayerMask PlayerLayerMasks() {
        LayerMask players = 0;
        foreach (LayerMask mask in Assets.i.PlayerLayers) {
            players |= mask;
        }
        return players;
    }
    public static eGameState GameState;

    //-----------------------------------------------------------------------------------
    public enum eGameState {
        NA,
        Intro,
        InGame,
        Pause,
        Tally
    }
    public enum eCharacterAnimation {
        Idle,
        Walk,
        Run,
        Attack
    }
    public enum eCharacterName {
        NA,
        Ellie,
        Arthur,
        Max
    }
    public enum eButterflyName {
        NA,
        Monarch,
        Morpho,
        Pink
    }

    public enum eFlowerName {
        NA,
        Rose,
        Tulip,
        Sunflower,
        Daisy,
        Lily,
        Dahlia,
        Lavender,
        Iris
    }

    public enum eFX {
        NA,
        Sparckle1,
        Number
    }
    public enum eFrameRate {
        NA = 0,
        Max = 24,
        Fast = 18,
        Half = 12,
        Slow = 6,
        Slower = 4,
        Slowest = 2
    }
    public enum eTileType {
        NA,
        Grass,
        Dirt
    }
    public enum eAIType {
        NA,
        PollenatorScatter,
        PollenatorFear
    }


}
