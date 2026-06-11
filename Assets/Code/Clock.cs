using System;
using UnityEngine;

public class MinimalClock : MonoBehaviour
{
    [Tooltip("Saniye çubuğunun Transform bileşenini buraya atayın.")]
    public Transform secondHand;

    [Tooltip("Çubuk akıcı dönsün istiyorsanız işaretleyin, aksi halde tık tık atar.")]
    public bool smoothSweep = false;

    void Update()
    {
        if (secondHand == null) return;

        DateTime now = DateTime.Now;
        float seconds = now.Second;

        // Akıcı dönüş için milisaniyeleri de hesaba katıyoruz
        if (smoothSweep)
        {
            seconds += now.Millisecond / 1000f;
        }

        // 60 saniye = 360 derece -> 1 saniye = 6 derece
        // Saat yönünde (Z ekseninde eksi yöne) döndürüyoruz
        secondHand.localRotation = Quaternion.Euler(0f, 0f, -seconds * 6f);
    }
}