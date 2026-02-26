using System;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class Assets : MonoBehaviour {
    private static Assets _i;
    public static Assets i { get { return _i; } }

    private void Awake() {
        _i = this;
        Globals.CurrentFrame = 0;
        _TileManager = GetComponent<TileManager>();
        _LevelManager = GetComponent<LevelManager>();
        if (Globals.FramesPerSecond > 0) {
            _globalFrameUnsubscribe = SubscribeHz(() => {
                Globals.CurrentFrame++;
                if (Globals.CurrentFrame > Globals.FramesPerSecond) Globals.CurrentFrame = 0;
            }, Globals.FramesPerSecond);
        }
    }

    // Per-hertz subscriber system
    private class HzSubscriber { public Action callback; public float hz; public float accum; }
    private readonly List<HzSubscriber> _hzSubscribers = new List<HzSubscriber>();

    // Subscribe to receive callbacks at `hz` times per second. Returns an unsubscribe Action.
    public Action SubscribeHz(Action callback, float hz) {
        if (callback == null) return null;
        var s = new HzSubscriber { callback = callback, hz = hz, accum = 0f };
        _hzSubscribers.Add(s);
        return () => { _hzSubscribers.Remove(s); };
    }

    private Action _globalFrameUnsubscribe;

    private void Update() {
        float dt = Time.deltaTime;
        if (_hzSubscribers.Count == 0) return;

        var copy = _hzSubscribers.ToArray();
        foreach (var s in copy) {
            if (s == null || s.callback == null || s.hz <= 0f) continue;
            s.accum += s.hz * dt;
            while (s.accum >= 1f) {
                s.accum -= 1f;
                try { s.callback(); }
                catch (Exception ex) { Debug.Log(gameObject.name + " HzSubscriber callback threw: " + ex); }
            }
        }
    }

    private void OnDisable() {
        try { _globalFrameUnsubscribe?.Invoke(); }
        catch (Exception ex) { Debug.Log(gameObject.name + " _globalFrameUnsubscribe.Invoke threw: " + ex); }
        _globalFrameUnsubscribe = null;
    }


    [HideInInspector] public TileManager _TileManager;
    [HideInInspector] public LevelManager _LevelManager;
    public PlayerManager _PlayerManager;




    //-----------------------------------------------------------------------------------
    public List<ButterflyStats> Stats_Butterfly;
    public List<PlayerCharBase> Stats_Characters;

    //-----------------------------------------------------------------------------------
    public GameObject StartingScene;
    public GameObject MobileControls;

    public List<LayerMask> PlayerLayers;
    public List<LayerMask> ZoneLayers;

    [Header("Prefab")]
    public GameObject ScoreAnimation;

    [Header("Materials")]
    public Material Mat_SpriteDefault;
    public Material Mat_ButterflyGlow;

    [Header("PlayerSprites")]
    public Sprite[] framesAttack_Net;
    [Header("Ellie")]
    public Sprite[] framesIdle_Ellie;
    public Sprite[] framesWalk_Ellie;
    public Sprite[] framesRun_Ellie;
    public Sprite[] framesAttack_Ellie;

    [Header("Arthur")]
    public Sprite[] framesIdle_Arthur;
    public Sprite[] framesWalk_Arthur;
    public Sprite[] framesRun_Arthur;
    public Sprite[] framesAttack_Arthur;

    [Header("Max")]
    public Sprite[] framesIdle_Max;
    public Sprite[] framesWalk_Max;
    public Sprite[] framesRun_Max;
    public Sprite[] framesAttack_Max;


    [Header("Butterfly")]
    public Sprite[] framesIdle_Monarch;
    public Sprite[] framesIdle_Morpho;
    public Sprite[] framesIdle_Pink;


    [Header("Flower")]
    public Sprite Rose;
    public Sprite Tulip;
    public Sprite Sunflower;
    public Sprite Daisy;
    public Sprite Lily;
    public Sprite Dahlia;
    public Sprite Lavender;
    public Sprite Iris;

    [Header("UI")]
    public Slider UILevelTimerSlider;
    public RectTransform UIGreenBarFill;
    public RectTransform UIRedBarFill;

    [Header("FXs")]
    public Sprite[] Sparckle1;
    public Sprite[] SpritesNumbers;

    public Sprite[] GetCharacterSprites(Globals.eCharacterName name, Globals.eCharacterAnimation anim) {

        switch (name) {
            case Globals.eCharacterName.Ellie:
                switch (anim) {
                    case Globals.eCharacterAnimation.Walk:
                        return framesWalk_Ellie;
                    case Globals.eCharacterAnimation.Run:
                        return framesRun_Ellie;
                    case Globals.eCharacterAnimation.Attack:
                        return framesAttack_Ellie;

                    default:
                        return framesIdle_Ellie;
                }
            case Globals.eCharacterName.Arthur:
                switch (anim) {
                    case Globals.eCharacterAnimation.Walk:
                        return framesWalk_Arthur;
                    case Globals.eCharacterAnimation.Run:
                        return framesRun_Arthur;
                    case Globals.eCharacterAnimation.Attack:
                        return framesAttack_Arthur;

                    default:
                        return framesIdle_Arthur;
                }
            case Globals.eCharacterName.Max:
                switch (anim) {
                    case Globals.eCharacterAnimation.Walk:
                        return framesWalk_Max;
                    case Globals.eCharacterAnimation.Run:
                        return framesRun_Max;
                    case Globals.eCharacterAnimation.Attack:
                        return framesAttack_Max;

                    default:
                        return framesIdle_Max;
                }
            default:
                return framesIdle_Ellie;
        }
    }
}
