using UnityEngine;

public class OdaSesiKontrol : MonoBehaviour
{
    AudioSource[] odaSesleri; // Birden fazla ses için dizi oluşturduk

    void Start()
    {
        // GetComponents (Sonunda 's' var) ile tüm Audio Source'ları bulur
        odaSesleri = GetComponents<AudioSource>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Listedeki tüm sesleri sırayla oynat
            foreach (AudioSource ses in odaSesleri)
            {
                ses.Play();
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Listedeki tüm sesleri sırayla durdur
            foreach (AudioSource ses in odaSesleri)
            {
                ses.Stop();
            }
        }
    }
}