using UnityEngine;
using TMPro;

public class ListTester : MonoBehaviour
{
    public TMP_InputField inputField;
    public TMP_Text listDisplay;

    private ISimpleList<string> myList = new SimpleList<string>();

    public void AddItem()
    {
        if (!string.IsNullOrEmpty(inputField.text))
        {
            myList.Add(inputField.text.Trim());
            RefreshDisplay();
            inputField.text = "";
        }
    }

    public void AddRangeItems()
    {
        myList.AddRange(myList.ToArray());
        RefreshDisplay();
    }

    public void RemoveItem()
    {
        bool removed = myList.Remove(""); // El parámetro se ignora dentro del método Remove
        if (!removed)
        {
            Debug.LogWarning("No hay elementos para eliminar.");
        }
        RefreshDisplay();
    }


    public void ClearList()
    {
        myList.Clear();
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        listDisplay.text = "Contenido: " + myList.ToString();
    }
}
