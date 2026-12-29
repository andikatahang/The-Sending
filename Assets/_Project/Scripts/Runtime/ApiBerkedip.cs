using UnityEngine;

namespace TheSending.Runtime
{
    // Nyala obor berkedip; waktu tanpa skala supaya tetap hidup saat jeda.
    public class ApiBerkedip : MonoBehaviour
    {
        [SerializeField] Light lampu;
        [SerializeField] ParticleSystem nyala;   // opsional: padam bersama lampu (obor diturunkan di sidang Malam 6)
        [SerializeField] float dasar = 1.5f, kuat = 0.4f, laju = 9f;

        float acak;

        void Awake() => acak = Random.value * 100f;

        void Update()
        {
            if (lampu == null) return;
            if (nyala != null) nyala.gameObject.SetActive(lampu.enabled);
            lampu.intensity = dasar + (Mathf.PerlinNoise(Time.unscaledTime * laju, acak) - 0.5f) * 2f * kuat;
        }
    }
}
