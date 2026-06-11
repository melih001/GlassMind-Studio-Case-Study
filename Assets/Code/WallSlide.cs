using System.Collections;
using UnityEngine;

// Bu script'in çalışması için bir Collider (Trigger) bileşeni gereklidir.
[RequireComponent(typeof(Collider))]
public class WallDoorController : MonoBehaviour
{
    [Header("Duvar Ayarları")]
    [Tooltip("Kayacak olan duvar objesinin Transform'u. Eğer script bu duvarın üzerindeyse boş bırakın.")]
    public Transform wallTransform;
    [Tooltip("Duvarın açılma süresi (saniye).")]
    public float moveDuration = 1.0f;
    [Tooltip("Duvarın açıldığında sola ne kadar kaysın? (X ekseninde eksi bir değer sola kaydırır)")]
    public Vector3 moveOffset = new Vector3(-2.0f, 0, 0); // Varsayılan: 2 birim sola

    [Header("Işık Ayarları")]
    [Tooltip("Kapanacak olan ışık kaynağı.")]
    public Light lightSource;
    [Tooltip("Işığın tamamen sönme süresi (saniye). Yarım saniye için 0.5f yapın.")]
    public float fadeDuration = 0.5f;

    [Header("Oyuncu Kontrolü")]
    [Tooltip(" Trigger'ı tetikleyebilecek objenin Tag'i.")]
    public string playerTag = "Player";

    private Vector3 originalPosition;
    private Vector3 finalPosition;
    private float initialLightIntensity;
    private bool isOpen = false;
    private Coroutine currentMoveCoroutine;
    private Coroutine currentFadeCoroutine;

    private void Start()
    {
        // Eğer wallTransform editörden atanmadıysa, scriptin bağlı olduğu objeyi kullan.
        if (wallTransform == null)
        {
            wallTransform = transform;
        }

        // Orijinal pozisyonu ve hesaplanan final pozisyonunu kaydet.
        originalPosition = wallTransform.position;
        finalPosition = originalPosition + moveOffset;

        // Işık kaynağının başlangıç yoğunluğunu kaydet.
        if (lightSource != null)
        {
            initialLightIntensity = lightSource.intensity;
        }

        // Scriptin bağlı olduğu Collider'ın Trigger olduğundan emin ol.
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Gelen objenin 'Player' tag'ine sahip olup olmadığını ve kapının kapalı olduğunu kontrol et.
        if (other.CompareTag(playerTag) && !isOpen)
        {
            StartOpening();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Oyuncu trigger alanından çıktığında kapıyı kapat. (İsteğe bağlı, istenmezse bu metot silinebilir)
        if (other.CompareTag(playerTag) && isOpen)
        {
            StartClosing();
        }
    }

    private void StartOpening()
    {
        isOpen = true;

        // Devam eden hareket varsa iptal et.
        if (currentMoveCoroutine != null) StopCoroutine(currentMoveCoroutine);
        currentMoveCoroutine = StartCoroutine(MoveWall(finalPosition, moveDuration));

        // Işığı söndürme işlemini başlat.
        if (currentFadeCoroutine != null) StopCoroutine(currentFadeCoroutine);
        if (lightSource != null)
        {
            currentFadeCoroutine = StartCoroutine(FadeLight(0, fadeDuration));
        }
    }

    private void StartClosing()
    {
        isOpen = false;

        // Devam eden hareket varsa iptal et.
        if (currentMoveCoroutine != null) StopCoroutine(currentMoveCoroutine);
        currentMoveCoroutine = StartCoroutine(MoveWall(originalPosition, moveDuration));

        // Kapı kapanırken ışığı geri açmak (İsteğe bağlı, istenmezse FadeLight satırları silinebilir)
        /*
        if (currentFadeCoroutine != null) StopCoroutine(currentFadeCoroutine);
        if (lightSource != null)
        {
            currentFadeCoroutine = StartCoroutine(FadeLight(initialLightIntensity, fadeDuration));
        }
        */
    }

    private IEnumerator MoveWall(Vector3 targetPosition, float duration)
    {
        float elapsedTime = 0;
        Vector3 startingPosition = wallTransform.position;

        while (elapsedTime < duration)
        {
            // Zaman içinde pürüzsüz bir hareket (Lerp) sağlar.
            wallTransform.position = Vector3.Lerp(startingPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null; // Bir sonraki kareye kadar bekle.
        }

        wallTransform.position = targetPosition; // Tam hedef pozisyonuna sabitle.
    }

    private IEnumerator FadeLight(float targetIntensity, float duration)
    {
        float elapsedTime = 0;
        float startingIntensity = lightSource.intensity;

        while (elapsedTime < duration)
        {
            // Zaman içinde ışık yoğunluğunu pürüzsüzce (Lerp) değiştirir.
            lightSource.intensity = Mathf.Lerp(startingIntensity, targetIntensity, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null; // Bir sonraki kareye kadar bekle.
        }

        lightSource.intensity = targetIntensity; // Tam hedef yoğunluğuna sabitle.
    }
}