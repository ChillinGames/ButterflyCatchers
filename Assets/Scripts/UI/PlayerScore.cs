using TMPro;
using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    TMP_Text Textbox;
    public void UpdateText(string text)
    {
        if (Textbox == null) Textbox = GetComponent<TMP_Text>();
        Textbox.text = text;
    }
}
