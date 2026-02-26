using System;
using UnityEngine;

public class AnimatorPlayer : AnimatorBase {

    public Globals.eCharacterName PlayerName;
    public void RefreshFrames() => ChildStart();

    public void ApplyWalkSpeed01(float run01) {
        FrameSpeed_Walk = Mathf.RoundToInt(Mathf.Lerp(MIN_FPS, MAX_FPS, Mathf.Clamp01(run01)));
    }

    public void ApplyAttackSpeed01(float swing01) {
        FrameSpeed_Attack = Mathf.RoundToInt(Mathf.Lerp(MIN_FPS, MAX_FPS, Mathf.Clamp01(swing01)));
    }

    public void ApplyRange01(float range01) {
        float rangeScale = Mathf.Lerp(0.6f, 3f, Mathf.Clamp01(range01));
        SetRangeScale(rangeScale);
    }

    protected override void ChildStart() {
        PlayerCharBase cb = GetComponentInParent<PlayerStats>().CharBase;
        if (cb != null) {
            PlayerName = cb.characterName;
            _FramesIdle = Assets.i.GetCharacterSprites(PlayerName, Globals.eCharacterAnimation.Idle);
            _FramesWalk = Assets.i.GetCharacterSprites(PlayerName, Globals.eCharacterAnimation.Walk);
            _FramesRun = Assets.i.GetCharacterSprites(PlayerName, Globals.eCharacterAnimation.Run);
            _FramesAttack = Assets.i.GetCharacterSprites(PlayerName, Globals.eCharacterAnimation.Attack);
            _FramesNet = Assets.i.framesAttack_Net;
            // FramesPerSecond = Globals.eFrameRate.Max; //frames are controled by CharBase stats
        }
    }


    protected override void ChildUpdate() {
        // If we're attacking and have attack frames, ensure tick rate matches attack speed
        if (_Attack != null && _Attack.IsAttacking && _FramesAttack.Length > 0) {
            // AttackFrameSpeed is frames-per-second for attack animation; use it as Hz
            ChangeTickHz(FrameSpeed_Attack);
        }
        else ChangeTickHz(FrameSpeed_Walk); // reset to default tick rate when not attacking

        // AttackFrameSpeed = GetComponentInParent<PlayerStats>().CharBase.swing;
    }

}
