using System.Collections;
using UnityEngine;

public class LightFlickerHDRP : MonoBehaviour
{
    [Header("Işık Ayarları")]
    public Light targetLight;
    [Tooltip("HDRP için lümen/lüks değeri (örn: 1000)")]
    public float normalIntensity = 1000f;
    public float flickerIntensity = 0f;

    [Header("Emission Ayarları")]
    [Tooltip("Emissive map/color titremesi aktif olsun mu?")]
    public bool emissiveFlickerAktif = true; // İstediğin kutucuk
    public Renderer targetRenderer;
    public int materialIndex = 0;
    [Tooltip("HDRP Lit materyalleri için standart emission property ismi")]
    public string emissionProperty = "_EmissiveColor";

    [Header("Zamanlama (Arada Bir Titreme)")]
    public Vector2 normalDurmaSuresi = new Vector2(1f, 5f);
    public Vector2 flickerHizi = new Vector2(0.02f, 0.08f);
    public int minFlickerSayisi = 2;
    public int maxFlickerSayisi = 6;

    private Material mat;
    private Color baseEmissionColor;

    void Start()
    {
        if (targetLight == null)
            targetLight = GetComponent<Light>();

        if (targetRenderer != null && emissiveFlickerAktif)
        {
            mat = targetRenderer.materials[materialIndex];

            // HDRP'de emission'ın dinamik güncellenebilmesi için keyword'ü açıyoruz
            mat.EnableKeyword("_EMISSION");

            if (mat.HasProperty(emissionProperty))
            {
                baseEmissionColor = mat.GetColor(emissionProperty);
            }
        }

        StartCoroutine(FlickerRoutine());
    }

    IEnumerator FlickerRoutine()
    {
        while (true)
        {
            SetLightState(normalIntensity);
            yield return new WaitForSeconds(Random.Range(normalDurmaSuresi.x, normalDurmaSuresi.y));

            int flickerCount = Random.Range(minFlickerSayisi, maxFlickerSayisi);
            for (int i = 0; i < flickerCount; i++)
            {
                SetLightState(flickerIntensity);
                yield return new WaitForSeconds(Random.Range(flickerHizi.x, flickerHizi.y));

                SetLightState(normalIntensity);
                yield return new WaitForSeconds(Random.Range(flickerHizi.x, flickerHizi.y));
            }
        }
    }

    void SetLightState(float currentIntensity)
    {
        if (targetLight != null)
            targetLight.intensity = currentIntensity;

        if (emissiveFlickerAktif && mat != null)
        {
            float multiplier = (normalIntensity > 0) ? (currentIntensity / normalIntensity) : 0;
            // Çarpanı baz renk ile çarpıp emissive map'in şiddetini düşürüp artırıyoruz
            mat.SetColor(emissionProperty, baseEmissionColor * multiplier);
        }
    }
}