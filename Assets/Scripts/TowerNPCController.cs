using UnityEngine;

public class TowerNPCController : MonoBehaviour {

    public GameObject bullet;
    public Transform anima;       // Punto en la punta del cañón (sale hacia anima.up)
    public GameObject player;      // Objetivo al que apunta la torreta
    public Transform ejeTorreta;  // Pieza que gira horizontalmente (su eje -Z apunta hacia el cañón)

    public float speed = 15.0f;
    public float rotSpeed = 5.0f;
    public float fireDelay = 2f;

    private float timer;

    void Update() {
        if (player == null || ejeTorreta == null) return;

        // 1. Girar ejeTorreta en horizontal hacia player usando su eje -Z como frente
        Vector3 dir = player.transform.position - ejeTorreta.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.0001f) {
            Quaternion lookRotation = Quaternion.LookRotation(dir.normalized);
            Quaternion targetRot = lookRotation * Quaternion.Euler(0f, 90f, 0f);
            ejeTorreta.rotation = Quaternion.Slerp(ejeTorreta.rotation, targetRot, rotSpeed * Time.deltaTime);
        }

        // 2. Disparar cada fireDelay segundos desde anima
        timer -= Time.deltaTime;
        if (timer <= 0f) {
            Shoot();
            timer = fireDelay;
        }
    }

    void Shoot() {
        if (bullet == null || anima == null) return;

        GameObject shell = Instantiate(bullet, anima.position, anima.rotation);
        Rigidbody rb = shell.GetComponent<Rigidbody>();
        if (rb != null) {
            rb.linearVelocity = anima.up * speed;
        }
    }
}