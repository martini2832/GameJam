using UnityEngine;

public class NumberManager : MonoBehaviour
{
    [SerializeField] private int totalNumbers = 4;
    [SerializeField] private HintManager hintManager;

    private int foundNumbers = 0;

    public void CollectNumber()
    {
        foundNumbers++;
        Debug.Log("номерки: " + foundNumbers + "/" + totalNumbers);

        if (foundNumbers == totalNumbers)
        {
            if (hintManager != null)
            {
                hintManager.AllNumbersFound();
            }
        }
    }

    public bool HasAllNumbers()
    {
        Debug.Log("перевірка дверей: " + foundNumbers + "/" + totalNumbers);
        return foundNumbers == totalNumbers;
    }
}