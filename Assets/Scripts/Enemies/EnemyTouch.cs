using UnityEngine;

// when the cat touches an enemy: jump on top = enemy is gone, from the side = cat gets hurt
public class EnemyTouch : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth hp = other.GetComponent<PlayerHealth>();
        if (hp == null) return;

        Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
        bool fromAbove = rb.linearVelocity.y < -0.1f && other.transform.position.y > transform.position.y + 0.3f;

        if (fromAbove)
        {
            float bounce = other.GetComponent<PlayerController>().stats.stompBounce;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, bounce);
            AudioManager.Play(Sfx.EnemyDefeat);
            Juice.EnemyDefeat(transform.position);
            CameraFollow.Shake(0.1f, 0.12f);
            Juice.HitStop(0.05f);
            HitFlash flash = GetComponentInParent<HitFlash>();
            if (flash != null) flash.Flash();
            GetComponent<Collider2D>().enabled = false;
            Destroy(gameObject, 0.1f); // a moment to see the white flash
        }
        else
        {
            hp.TakeHit(transform.position);
        }
    }
}
