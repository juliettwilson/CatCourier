using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishDoor : MonoBehaviour
{
    public float waitBeforeNext = 2.5f;
    bool done = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!done && other.GetComponent<PlayerController>() != null)
        {
            done = true;
            GameUI ui = FindFirstObjectByType<GameUI>();
            ui.ShowDelivered(PlayerHealth.tries);
            AudioManager.Play(Sfx.Win);
            Juice.Win(transform.position);

            // save right after the level
            SaveSystem.CompleteLevel(SaveSystem.selectedLevel, ui.fish);
            StartCoroutine(GoNext());
        }
    }

    IEnumerator GoNext()
    {
        yield return new WaitForSecondsRealtime(waitBeforeNext);
        PlayerHealth.tries = 1;
        if (SaveSystem.selectedLevel < 2)
        {
            SaveSystem.selectedLevel++;
            // interstitial only here, between levels (AdsManager checks the 3 minutes)
            AdsManager.Get().ShowInterstitialBetweenLevels(() => SceneManager.LoadScene("Game"));
        }
        else
        {
            SceneManager.LoadScene("MainMenu"); // last level done
        }
    }
}
