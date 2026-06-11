using UnityEngine;

public class GozTakipLimitli : MonoBehaviour
{
    public Transform oyuncu;
    public Vector3 donmeOfseti = Vector3.zero;

    [Header("Limit Ayarı")]
    [Tooltip("Gözün merkezden (başlangıç yönünden) sapabileceği maksimum açı.")]
    public float maxAci = 45f;

    private Quaternion baslangicYerelRotasyonu;

    void Start()
    {
        // Oyun başladığındaki yönü, gözün "dinlenme/merkez" konumu olarak kaydet
        baslangicYerelRotasyonu = transform.localRotation;
    }

    void Update()
    {
        if (oyuncu != null)
        {
            // 1. Hedef yönünü bul ve ofseti uygula
            Vector3 yon = oyuncu.position - transform.position;
            Quaternion hedefDunyaRotasyonu = Quaternion.LookRotation(yon) * Quaternion.Euler(donmeOfseti);

            // 2. Göz bir karaktere veya duvara bağlıysa (parent'ı varsa) rotasyonun bozulmaması için yerele çevir
            Quaternion parentRotasyonu = transform.parent != null ? transform.parent.rotation : Quaternion.identity;
            Quaternion hedefYerelRotasyon = Quaternion.Inverse(parentRotasyonu) * hedefDunyaRotasyonu;

            // 3. Başlangıç yerel rotasyonundan, hedefe doğru dön ama "maxAci" sınırını geçme
            transform.localRotation = Quaternion.RotateTowards(baslangicYerelRotasyonu, hedefYerelRotasyon, maxAci);
        }
    }
}