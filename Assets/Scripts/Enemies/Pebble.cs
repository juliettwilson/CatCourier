using UnityEngine;

public class Pebble : MonoBehaviour
{
    public Vector2 velocity;
    public PebblePool pool; // set by the pool
    float lifeLeft;
    bool active;

    public void Throw(Vector2 vel, float lifeTime)
    {
        velocity = vel;
        lifeLeft = lifeTime;
        active = true;
    }

    void Update()
    {
        transform.position += (Vector3)velocity * Time.deltaTime;
        transform.Rotate(0, 0, 360f * Time.deltaTime);

        lifeLeft -= Time.deltaTime;
        if (lifeLeft <= 0) Back(); // flew too long
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth hp = other.GetComponent<PlayerHealth>();
        if (hp != null)
        {
            hp.TakeHit(transform.position);
            Back();
        }
        else if (!other.isTrigger)
        {
            Back(); // hit a wall or roof
        }
    }

    // back to the pool instead of Destroy
    void Back()
    {
        if (!active) return; // so it is not released two times
        active = false;
        pool.Give(this);
    }
}
