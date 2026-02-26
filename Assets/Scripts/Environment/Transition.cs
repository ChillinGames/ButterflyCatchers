using UnityEngine;

public class ChangeFloor : MonoBehaviour
{

    public GameObject[] TurnOn;
    public GameObject[] TurnOff;
    public LayerMask EnterLayer;
    public Transform MoveHere;
    public bool RestoreOnExit;



    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            GameObject playerObj = other.transform.parent.gameObject;
            //move player
            if (MoveHere != null) playerObj.transform.position = MoveHere.position;
            //make them disapear for other players
            int LayerIndex = (int)Mathf.Log(EnterLayer.value, 2);
            playerObj.layer = LayerIndex;
            Camera cam = playerObj.transform.parent.GetComponentInChildren<Camera>();
            Globals.CullZoneLayers(cam, EnterLayer);
            //toggle enviroment
            if (TurnOn != null || TurnOn.Length == 0) toggle(TurnOn, true);
            if (TurnOff != null || TurnOff.Length == 0) toggle(TurnOff, false);
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (RestoreOnExit && other.gameObject.CompareTag("Player"))
        {
            if (TurnOn != null || TurnOn.Length == 0) toggle(TurnOn, false);
            if (TurnOff != null || TurnOff.Length == 0) toggle(TurnOff, true);
            GameObject playerObj = other.transform.parent.gameObject;
            playerObj.layer = 0;
            Camera cam = playerObj.transform.parent.GetComponentInChildren<Camera>();
            Globals.CullZoneLayers(cam, 0);
        }
    }
    void toggle(GameObject[] objs, bool TurnOn)
    {
        foreach (GameObject obj in objs) if (obj != null) obj.SetActive(TurnOn);
    }
}
