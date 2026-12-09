using UnityEngine;
using UnityEngine.Pool;

// pool for the crow pebbles: we reuse old pebbles instead of Instantiate/Destroy every throw
public class PebblePool : MonoBehaviour
{
    public static PebblePool instance;

    public bool usePool = true; // turn off in the inspector to see GC Alloc "before" in the Profiler
    GameObject prefab;
    ObjectPool<Pebble> pool;

    // the first crow makes the pool (one pool for all crows in the level)
    public static PebblePool Get(GameObject pebblePrefab)
    {
        if (instance == null)
        {
            instance = new GameObject("PebblePool").AddComponent<PebblePool>();
            instance.prefab = pebblePrefab;
            instance.pool = new ObjectPool<Pebble>(
                instance.CreatePebble,
                p => p.gameObject.SetActive(true),   // take from pool
                p => p.gameObject.SetActive(false),  // give back to pool
                p => Destroy(p.gameObject),          // too many in pool
                false, 10, 30);
        }
        return instance;
    }

    Pebble CreatePebble()
    {
        GameObject go = Instantiate(prefab, transform);
        Pebble p = go.GetComponent<Pebble>();
        p.pool = this;
        return p;
    }

    public Pebble Take(Vector3 position)
    {
        Pebble p;
        if (usePool)
            p = pool.Get();
        else
        {
            p = Instantiate(prefab).GetComponent<Pebble>(); // old way, for the "before" test
            p.pool = this;
        }
        p.transform.position = position;
        return p;
    }

    public void Give(Pebble p)
    {
        if (usePool)
            pool.Release(p);
        else
            Destroy(p.gameObject);
    }
}
