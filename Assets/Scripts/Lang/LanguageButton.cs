using UnityEngine;
using UnityEngine.UI;

// one of the 3 language buttons in settings
public class LanguageButton : MonoBehaviour
{
    public string lang; // kz, ru or en
    public Image background;

    void OnEnable()
    {
        Loc.OnChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        Loc.OnChanged -= Refresh;
    }

    public void Click()
    {
        AudioManager.Play(Sfx.Click);
        Loc.SetLanguage(lang);
    }

    void Refresh()
    {
        SaveSystem.Get();
        // the chosen language is bright, the others are darker
        if (background != null)
            background.color = Loc.lang == lang ? Color.white : new Color(0.55f, 0.55f, 0.55f);
    }
}
