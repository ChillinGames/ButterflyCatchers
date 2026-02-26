using UnityEngine;

[CreateAssetMenu(fileName = "PlayerCharBase", menuName = "Scriptable Objects/PlayerCharBase")]
public class PlayerCharBase : ScriptableObject
{
    [Header("Identity")]
    public Globals.eCharacterName characterName;
    public string profession;
    public Sprite characterImage;

    [Header("Base Stats (0–100%)")]
    [Range(0, 100)] public int run;
    [Range(0, 100)] public int swing;
    [Range(0, 100)] public int range;
    [Range(0, 100)] public int aura;
    [Range(0, 100)] public int luck;
    [Range(6, 24)] public int test;


}
