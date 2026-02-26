using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(AnimatorButterfly))]
public class EnemyButterfly : Enemy
{
    private ButterflyStats _BStats;
    private MovementButterfly _BMovement;
    private SpriteRenderer _SRenderer;

    public void Init(Globals.eButterflyName BType)
    {
        currentHealth = maxHealth;
        _BStats = Globals.FetchButterflyStats(BType);
        Score = _BStats.Score;
        _SRenderer = GetComponent<SpriteRenderer>();
        _SRenderer.material = _BStats.SpriteMaterial;
        _BMovement = GetComponent<MovementButterfly>();
        _BMovement.WalkSpeed *= _BStats.SpeedMod;
        _BMovement.RunSpeed *= _BStats.SpeedMod;
        _BMovement.AIType = _BStats.AIType;
        if (_BStats.Particles)
        {
            if (transform.childCount > 1) Debug.Log(gameObject.name + " has more children then expected");
            Transform child = gameObject.transform.GetChild(0);
            child.gameObject.SetActive(true);
        }
        AnimatorButterfly anim = GetComponent<AnimatorButterfly>();
        anim.SetSprites(BType);
        // anim.RestartFrames();
    }


    // protected override void Death()
    // {
    //     GameObject ScoreObj = Instantiate(Assets.i.ScoreAnimation, transform.position, Quaternion.identity);
    //     ScoreObj.SetActive(true);
    //     AnimatorSingle ScoreAnim = ScoreObj.GetComponent<AnimatorSingle>();
    //     ScoreAnim.ShowNumber = _BStats.Score;
    //     Destroy(gameObject);
    // }

    protected override void Death()
    {
        _BMovement.enabled = false;
        _SRenderer.enabled = false;
        StartCoroutine(PlayScoreAnimations());
    }

    private IEnumerator PlayScoreAnimations()
    {
        float WaitTime = .3f;
        float DistanceApart = .7f;
        int HoldTime = 12; HoldTime -= 9;
        Vector2 position = transform.position;
        List<int> digits = _BStats.Score.ToString()
                                        .Select(c => int.Parse(c.ToString()))
                                        .ToList();
        yield return InstantiateScoreAnimation(10, position += Vector2.left * DistanceApart);// start with +
        yield return new WaitForSeconds(WaitTime);
        foreach (int digit in digits)
        {
            position += Vector2.right * DistanceApart;
            yield return InstantiateScoreAnimation(digit, position);
            yield return new WaitForSeconds(WaitTime);
        }
        StartCoroutine(DestroyAfterRoutine((digits.Count + 1) * .5f));
    }
    private IEnumerator DestroyAfterRoutine(float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(gameObject);
    }

    private IEnumerator InstantiateScoreAnimation(int number, Vector2 position)
    {
        GameObject scoreObj = Instantiate(Assets.i.ScoreAnimation, position, Quaternion.identity);
        scoreObj.SetActive(true);
        AnimatorSingle scoreAnim = scoreObj.GetComponent<AnimatorSingle>();
        scoreAnim.ShowNumber = number;
        scoreAnim.HoldOnLastFrame = 10000; //parent will distroy
        scoreAnim.transform.SetParent(transform);
        yield break;
    }

}
