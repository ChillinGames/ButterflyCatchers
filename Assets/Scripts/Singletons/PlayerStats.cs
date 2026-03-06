using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour {
    private PlayerCharBase _charBase;
    [SerializeField] private PlayerRuntimeStats _currentStats = new PlayerRuntimeStats();

    public PlayerCharBase CharBase {
        get => _charBase;
        set {
            _charBase = value;
            if (_currentStats == null) _currentStats = new PlayerRuntimeStats();
            _currentStats.ResetFromBase(_charBase);
            ApplyMaxTestStats();
            GetComponentInChildren<PlayerObject>().LoadCharBase();
        }
    }

    public PlayerRuntimeStats CurrentStats => _currentStats;


    [NonSerialized] public float MAX_WALK_SPEED = 0.06f, MAX_RUN_SPEED = 0.06f, MIN_WALK_SPEED = 0.03f, MIN_RUN_SPEED = 0.03f;
    [NonSerialized] public int MAX_SWING_SPEED = 24, MIN_SWING_SPEED = 6;

    public PlayerScore uIScore;

    // public int maxHealth = 100;
    // public int currentHealth;
    // public int maxMana = 50;
    // public int currentMana;
    // public int strength = 10;
    // public int defense = 5;


    public int speed = 8;
    public int Money = 0;


    void OnEnable() {
        if (CharBase == null) GetComponentInChildren<MenuManager>().CharacterSelect(true);
        else if (_currentStats == null) _currentStats = new PlayerRuntimeStats();
    }

    public void ResetCurrentStatsToBase() {
        if (_currentStats == null) _currentStats = new PlayerRuntimeStats();
        _currentStats.ResetFromBase(_charBase);
        ApplyMaxTestStats();
        GetComponentInChildren<PlayerObject>().LoadCharBase();
    }

    public void ApplyUpgrade(PlayerRuntimeStats.eStatType statType, int amount) {
        if (_currentStats == null) _currentStats = new PlayerRuntimeStats();
        _currentStats.ApplyUpgrade(statType, amount);
        GetComponentInChildren<PlayerObject>().LoadCharBase();
    }

    public void AddMoney(int amount) {
        Money += amount;
        uIScore.UpdateText(Money.ToString());
    }
    public void ResetMoney() {
        Money = 0;
        uIScore.UpdateText(Money.ToString());
    }

    private void ApplyMaxTestStats() {
        if (_currentStats == null || _charBase == null) return;
        if (_charBase.characterName != Globals.eCharacterName.Max) return;

        _currentStats.run = 200;
        _currentStats.swing = 200; //UnityEngine.Random.Range(100, 201);
        _currentStats.range = 200; //UnityEngine.Random.Range(100, 201);
        _currentStats.aura = 200;
        _currentStats.luck = 200; //UnityEngine.Random.Range(0, 201);
    }


}
