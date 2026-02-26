using UnityEngine;

public class AnimatorButterfly : AnimatorBase {
    // protected override void ChildStart()    {    }
    public void SetSprites(Globals.eButterflyName NameButterfly) {
        switch (NameButterfly) {
            case Globals.eButterflyName.Monarch:
                _FramesIdle = Assets.i.framesIdle_Monarch;
                break;
            case Globals.eButterflyName.Morpho:
                _FramesIdle = Assets.i.framesIdle_Morpho;
                break;
            case Globals.eButterflyName.Pink:
                _FramesIdle = Assets.i.framesIdle_Pink;
                break;
        }
    }
    protected override void ChildUpdate() {
        Vector2 vecMovement = _Movement.GetMovement();
        float targetHz = (vecMovement.x != 0 || vecMovement.y != 0) ? 6f : 1f;
        ChangeTickHz(targetHz);
    }
}

