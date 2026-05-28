using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractableObject : MonoBehaviour, IInteractable
{
    // reference ke scriptnya
    [SerializeField] private Outline outlineScript;

    void Start() {
        // Pastikan di awal game outline dalam kondisi mati
        if(outlineScript != null) outlineScript.ToggleOutline(false); 
    }

    // Pemicu dari collider IsTrigger milik Player
    void OnTriggerEnter(Collider other) {
        if (other.CompareTag("Player") && outlineScript != null) {
            Debug.Log($"apakah masuk sini : {other.tag}");
            // kalau yang masuk ke collider player maka nyalakan outline
            outlineScript.ToggleOutline(true); // Nyalakan outline (Glow)
        }
    }

    void OnTriggerExit(Collider other) {
        if (other.CompareTag("Player") && outlineScript != null) {
            // kalau player pergi maka matikan outline
            outlineScript.ToggleOutline(false); // Matikan outline
        }
    }

    public void Interact() {
        // Logika ketika objek di-klik/tap
        Debug.Log("Menginteraksi objek: " + gameObject.name);
    }
}
