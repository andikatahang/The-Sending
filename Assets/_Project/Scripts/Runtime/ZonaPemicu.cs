using System;
using UnityEngine;

namespace TheSending.Runtime
{
    // Zona (collider trigger) yang memberi tahu setiap kali pemain masuk. Pelanggan yang menentukan apa yang terjadi
    // dan menjaga supaya hanya sekali. Tidak terpicu saat gim dijeda (fisika berhenti).
    [RequireComponent(typeof(Collider))]
    public class ZonaPemicu : MonoBehaviour
    {
        public event Action Masuk;

        // Pemain (kolidernya) bersentuhan dengan zona sekarang, dicek tiap frame oleh pelanggan: juga benar jika pemain
        // sudah berdiri di dalam sebelum pemicu dibuka. Kotak AABB cukup: zona tidak diputar.
        public bool Berisi(PemainGerak pemain)
        {
            var kp = pemain != null ? pemain.GetComponent<Collider>() : null;
            return kp != null && kp.enabled && isActiveAndEnabled && GetComponent<Collider>().bounds.Intersects(kp.bounds);
        }

        void OnTriggerEnter(Collider lain)
        {
            if (lain.GetComponent<PemainGerak>() != null) Masuk?.Invoke();
        }
    }
}
