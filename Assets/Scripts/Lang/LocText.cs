using UnityEngine;
using UnityEngine.UI;

// put this on a Text, write the key, the text changes with the language
[RequireComponent(typeof(Text))]
public class LocText : MonoBehaviour
{
    public string key;
    public string prefix = ""; // for "1\n" on the level buttons

    void OnEnable()
    {
        Loc.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        Loc.OnChanged -= Refresh;
    }

    public void Refresh()
    {
        SaveSystem.Get(); // loads the save, so Loc.lang is the saved language
        GetComponent<Text>().text = prefix + Loc.Get(key);
    }
}
