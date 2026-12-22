using UnityEngine;
using TMPro;

public class HintManager : MonoBehaviour
{
    [SerializeField] private TMP_Text hintText;

    private void Start()
    {
        ShowHint("find 4 numbers");
    }

    public void ShowHint(string text)
    {
        hintText.text = text;
    }

    public void AllNumbersFound()
    {
        ShowHint("grab the key");
    }

    public void FinalKeyFound()
    {
        ShowHint("escape");
    }
}