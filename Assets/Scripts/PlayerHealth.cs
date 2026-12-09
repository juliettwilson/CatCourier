using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public static int tries = 1; // static so it stays after restart

    public int hearts;
    public GameUI ui;

    PlayerStats stats;
    Vector3 startPos;
    bool invincible = false;
    SpriteRenderer sr;

    void Start()
    {
        stats = GetComponent<PlayerController>().stats;
        hearts = stats.maxHearts;
        startPos = transform.position;
        sr = GetComponent<SpriteRenderer>();
        ui.UpdateHearts(hearts);
        ui.ShowTries(tries);
    }

    void Update()
    {
        // fell down between the roofs
        if (transform.position.y < stats.fallY)
        {
            AudioManager.Play(Sfx.Fall);
            CameraFollow.Shake(0.15f, 0.15f);
            LoseHeart();
            Respawn();
        }
    }

    // put the cat back on the middle of the last roof
    void Respawn()
    {
        Collider2D roof = GetComponent<PlayerController>().lastGround;
        if (roof != null)
            transform.position = new Vector3(roof.bounds.center.x, roof.bounds.max.y + 0.1f, 0);
        else
            transform.position = startPos;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        StartCoroutine(Blink());
    }

    // enemy or pebble hit the cat
    public void TakeHit(Vector3 fromPos)
    {
        if (invincible) return;
        AudioManager.Play(Sfx.Hit);
        // juice: particles, white flash, shake and a tiny freeze
        Juice.Hit(transform.position + Vector3.up * 0.4f);
        GetComponent<HitFlash>().Flash();
        CameraFollow.Shake(0.2f, 0.25f);
        Juice.HitStop(0.06f);
        LoseHeart();
        float side = transform.position.x < fromPos.x ? -1 : 1;
        GetComponent<PlayerController>().Knockback(new Vector2(stats.knockback.x * side, stats.knockback.y));
        StartCoroutine(Blink());
    }

    public int MaxHearts()
    {
        return stats.maxHearts;
    }

    // bonus from the rewarded ad
    public void AddHeart()
    {
        if (hearts < stats.maxHearts) hearts++;
        ui.UpdateHearts(hearts);
    }

    void LoseHeart()
    {
        hearts--;
        ui.UpdateHearts(hearts);
        if (hearts <= 0) GameOver();
    }

    public void GameOver()
    {
        AudioManager.Play(Sfx.Lose); // the AudioManager stays, so the sound plays after reload too
        tries++;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator Blink()
    {
        invincible = true;
        float t = 0;
        while (t < stats.invincibleTime)
        {
            sr.color = new Color(1, 1, 1, 0.3f);
            yield return new WaitForSeconds(0.1f);
            sr.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            t += 0.2f;
        }
        invincible = false;
    }
}
