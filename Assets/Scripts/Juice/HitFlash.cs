using System.Collections;
using UnityEngine;

// white flash on a sprite, uses the HitFlash Shader Graph (property _FlashColor)
public class HitFlash : MonoBehaviour
{
    public float flashTime = 0.12f;
    SpriteRenderer sr;
    MaterialPropertyBlock block; // no new material on every hit
    static Material flashMaterial;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        block = new MaterialPropertyBlock();
        if (flashMaterial == null) flashMaterial = Resources.Load<Material>("HitFlash");
        sr.sharedMaterial = flashMaterial;
    }

    public void Flash()
    {
        if (!Juice.effectsOn) return;
        StopAllCoroutines();
        StartCoroutine(FlashRoutine());
    }

    IEnumerator FlashRoutine()
    {
        float t = 0;
        while (t < flashTime)
        {
            float k = 1f - t / flashTime; // 1 -> 0
            SetFlash(new Color(k, k, k, 0));
            t += Time.unscaledDeltaTime; // works during hit stop too
            yield return null;
        }
        SetFlash(Color.black);
    }

    void SetFlash(Color c)
    {
        sr.GetPropertyBlock(block);
        block.SetColor("_FlashColor", c);
        sr.SetPropertyBlock(block);
    }
}
