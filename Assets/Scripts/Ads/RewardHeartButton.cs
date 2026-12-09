using UnityEngine;
using UnityEngine.UI;

// button in the pause panel: watch an ad and get +1 heart back
public class RewardHeartButton : MonoBehaviour
{
    public PlayerHealth player;
    public PauseMenu pauseMenu;
    Button button;

    void OnEnable()
    {
        button = GetComponent<Button>();
    }

    void Update()
    {
        // only when a heart is missing and the ad is loaded
        bool canUse = player.hearts < player.MaxHearts() && AdsManager.Get().RewardedReady();
        button.interactable = canUse;
    }

    public void Click()
    {
        AudioManager.Play(Sfx.Click);
        AdsManager.Get().ShowRewarded(() =>
        {
            player.AddHeart();
            pauseMenu.Resume();
        });
    }
}
