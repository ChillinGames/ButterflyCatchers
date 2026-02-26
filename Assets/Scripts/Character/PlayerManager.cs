using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using System.Linq;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    // private List<PlayerInput> players = new List<PlayerInput>();

    [SerializeField] private Transform startingPoints;

    private PlayerInputManager playerInputManager;

    private void Awake()
    {
        Globals.Players = new List<GameObject>();
        Globals.PlayersMenuManagers = new List<MenuManager>();
        playerInputManager = FindFirstObjectByType<PlayerInputManager>();
    }

    private void OnEnable()
    {
        playerInputManager.onPlayerJoined += AddPlayer;
    }

    private void OnDisable()
    {
        playerInputManager.onPlayerJoined -= AddPlayer;
    }

    public void AddPlayer(PlayerInput player)
    {
        Globals.Players.Add(player.gameObject);
        int PlayerNumber = Globals.Players.Count;
        if (player.currentControlScheme == "Touch")
        {
            if (PlayerNumber > 1) return;
            SetUpOnScreenControl(player);
            playerInputManager.splitScreen = false;
            playerInputManager.DisableJoining();
        }
        Transform playerObj = player.transform.Find("PlayerObj");
        //set layers
        int currentLayerIndex = (int)Mathf.Log(Assets.i.PlayerLayers[PlayerNumber - 1].value, 2);
        playerObj.GetComponentInChildren<BoxCollider2D>().gameObject.layer = currentLayerIndex;
        SetLayerRecursively(player.GetComponentInChildren<StartUpConfig>().gameObject, currentLayerIndex);
        Camera cam = player.GetComponentInChildren<Camera>();
        CullOtherPlayerLayers(cam);
        CullFloorLayers(cam);
        //set up camera
        player.GetComponentInChildren<CinemachineCamera>().OutputChannel = (OutputChannels)PlayerNumber;
        player.GetComponentInChildren<CinemachineBrain>().ChannelMask = (OutputChannels)PlayerNumber;
        //level config
        if (PlayerNumber > 1) player.GetComponentInChildren<AudioListener>().enabled = false;
        Assets.i.StartingScene.SetActive(false);
        Assets.i._LevelManager.StartLevel(true);
        //set up player
        playerObj.position = startingPoints.position + (Vector3)Random.insideUnitCircle;
    }

    public void ResetPlayers()
    {
        foreach (GameObject player in Globals.Players)
        {
            Transform playerObj = player.GetComponentInChildren<Attack>().transform;
            playerObj.position = startingPoints.position + (Vector3)Random.insideUnitCircle;
            player.GetComponent<PlayerStats>().ResetMoney();
        }
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    private void CullOtherPlayerLayers(Camera cam)
    {
        List<LayerMask> OtherLayers = Assets.i.PlayerLayers.Where(item => item != Assets.i.PlayerLayers[Globals.Players.Count - 1]).ToList();
        foreach (LayerMask CurrLayer in OtherLayers)
        {
            int currentLayerIndex = (int)Mathf.Log(CurrLayer.value, 2);
            cam.cullingMask &= ~(1 << currentLayerIndex);
        }
    }
    private void CullFloorLayers(Camera cam)
    {
        foreach (LayerMask CurrLayer in Assets.i.ZoneLayers)
        {
            int currentLayerIndex = (int)Mathf.Log(CurrLayer.value, 2);
            cam.cullingMask &= ~(1 << currentLayerIndex);
        }
    }
    private void SetUpOnScreenControl(PlayerInput player)
    {
        Assets.i.MobileControls.SetActive(true);
        Attack attack = player.GetComponentInChildren<Attack>();
        MenuManager mm = player.GetComponentInChildren<MenuManager>();
        // Button[] buttons = GetComponentsInChildren<Button>();
        foreach (Button btn in Assets.i.MobileControls.GetComponentsInChildren<Button>())
        {
            if (btn.name == "ButtonAction") btn.onClick.AddListener(attack.AttackStart); ;
            // if (btn.name == "ButtonInteract") btnInteract = btn;
            if (btn.name == "ButtonSettings") btn.onClick.AddListener(mm.PauseGame);
        }
        OnScreenJoyStick joystick = Assets.i.MobileControls.GetComponentInChildren<OnScreenJoyStick>();
        MovementPlayer move = player.GetComponentInChildren<MovementPlayer>();
        joystick.Moving.AddListener(move.OnScreenMove);
    }
}

