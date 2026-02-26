using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AnimatorSingle : MonoBehaviour
{

    public Globals.eFX NameFX;
    public int ShowNumber;
    public Globals.eFrameRate FramesPerSecond = Globals.eFrameRate.Half;
    public int HoldOnLastFrame;

    private float _Updator;
    private int _FrameStep;
    private int _CurrentFrameIndex;


    private Sprite[] _FramesOneTime;
    private SpriteRenderer _SpriteRenderer;

    void Start()
    {
        _SpriteRenderer = GetComponent<SpriteRenderer>();
        _CurrentFrameIndex = 0;
        _FrameStep = (int)(Globals.FramesPerSecond / (int)FramesPerSecond);
        _Updator = Globals.CurrentFrame;
        switch (NameFX)
        {
            case Globals.eFX.Sparckle1:
                _FramesOneTime = Assets.i.Sparckle1;
                break;
            case Globals.eFX.Number:
                _FramesOneTime = LoadNumberSprite();
                break;
        }
        Update();
    }
    protected void Update()
    {
        if (Globals.CurrentFrame == _Updator)
        {
            _Updator += _FrameStep;
            if (_Updator > Globals.FramesPerSecond) _Updator -= Globals.FramesPerSecond;
            _CurrentFrameIndex++;

            if (_CurrentFrameIndex >= _FramesOneTime.Length - 1)
            {
                if (HoldOnLastFrame < 1) Destroy(gameObject);
                else HoldOnLastFrame--;
            }
            else _SpriteRenderer.sprite = _FramesOneTime[_CurrentFrameIndex];

        }
    }

    Sprite[] LoadNumberSprite()
    {
        Sprite[] numberSprites = Assets.i.SpritesNumbers;
        int spritesPerDigit = 11;
        int startIndex = ShowNumber * spritesPerDigit;
        Sprite[] digitSprites = new Sprite[spritesPerDigit];
        for (int i = 0; i < spritesPerDigit; i++) digitSprites[i] = numberSprites[startIndex + i];
        // Debug.Log(gameObject.name + " LoadNumberSprite startIndex " + startIndex);
        return digitSprites;
    }
}
