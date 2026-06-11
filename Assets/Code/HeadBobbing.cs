using UnityEngine;

public class KameraYurumeEfekti : MonoBehaviour
{
    [Header("Yürüme Efekti Ayarları")]
    public float sarsintiHizi = 14f;
    public float sarsintiMiktari = 0.05f;

    [Header("Ses Kaynakları (Audio Sources)")]
    public AudioSource ahsapAudioSource;
    public AudioSource haliAudioSource;

    [Header("Ses Dosyaları (Klipler)")]
    public AudioClip ahsapKlipi;
    public AudioClip haliKlipi;

    private AudioSource aktifAudioSource;
    private AudioClip aktifKlip;
    private float baslangicY;
    private float timer = 0f;
    private bool adimAtildi = false;

    void Start()
    {
        baslangicY = transform.localPosition.y;

        // Başlangıç ayarı
        aktifAudioSource = ahsapAudioSource;
        aktifKlip = ahsapKlipi;
    }

    void Update()
    {
        float hareket = Mathf.Abs(Input.GetAxis("Horizontal")) + Mathf.Abs(Input.GetAxis("Vertical"));

        if (hareket > 0.1f)
        {
            timer += Time.deltaTime * sarsintiHizi;
            float sinDegeri = Mathf.Sin(timer);

            transform.localPosition = new Vector3(
                transform.localPosition.x,
                baslangicY + sinDegeri * sarsintiMiktari,
                transform.localPosition.z);

            if (sinDegeri < -0.9f && !adimAtildi)
            {
                if (aktifAudioSource != null && aktifKlip != null)
                {
                    aktifAudioSource.pitch = Random.Range(0.9f, 1.1f);
                    aktifAudioSource.PlayOneShot(aktifKlip);
                }
                adimAtildi = true;
            }
            else if (sinDegeri > 0f)
            {
                adimAtildi = false;
            }
        }
        else
        {
            timer = 0f;
            transform.localPosition = new Vector3(
                transform.localPosition.x,
                Mathf.Lerp(transform.localPosition.y, baslangicY, Time.deltaTime * sarsintiHizi),
                transform.localPosition.z);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ahsap"))
        {
            aktifAudioSource = ahsapAudioSource;
            aktifKlip = ahsapKlipi;

            // Halı sesini anında tamamen keser
            if (haliAudioSource != null) haliAudioSource.Stop();
        }
        else if (other.CompareTag("Hali"))
        {
            aktifAudioSource = haliAudioSource;
            aktifKlip = haliKlipi;

            // Ahşap sesini anında tamamen keser
            if (ahsapAudioSource != null) ahsapAudioSource.Stop();
        }
    }
}