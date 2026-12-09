using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 5f;
    public float offsetY = 1.5f;
    public float minX = 6f;
    public float minY = 1.5f;

    static float shakeTime;
    static float shakeStrength;
    Vector3 followPos; // camera place without the shake

    void Start()
    {
        followPos = transform.position;
    }

    // call this on strong hits
    public static void Shake(float time, float strength)
    {
        if (!Juice.effectsOn) return;
        shakeTime = time;
        shakeStrength = strength;
    }

    void LateUpdate()
    {
        float x = Mathf.Max(target.position.x + 3f, minX);
        float y = Mathf.Max(target.position.y + offsetY, minY);
        Vector3 newPos = new Vector3(x, y, -10f);
        followPos = Vector3.Lerp(followPos, newPos, smooth * Time.deltaTime);

        Vector3 shake = Vector3.zero;
        if (shakeTime > 0)
        {
            shakeTime -= Time.unscaledDeltaTime; // shakes also during hit stop
            shake = (Vector3)Random.insideUnitCircle * shakeStrength;
        }
        transform.position = followPos + shake;
    }
}
