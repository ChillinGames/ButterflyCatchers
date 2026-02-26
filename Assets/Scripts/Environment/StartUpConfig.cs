using UnityEngine;

public class StartUpConfig : MonoBehaviour
{
    public GameObject[] TurnOn;
    public GameObject[] TurnOff;
    void Start()
    {
        foreach (GameObject obj in TurnOn) if (obj != null) obj.SetActive(true);
        foreach (GameObject obj in TurnOff) if (obj != null) obj.SetActive(false);
    }

}
