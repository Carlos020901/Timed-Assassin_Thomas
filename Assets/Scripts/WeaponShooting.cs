
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponShooting : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform bulletSpawnPoint;

    [Header("Shooting Settings")]
    public float fireCooldown = 0.5f;

    [Header("Sound Settings")]
    public AudioClip shootingSound;
    [Range(0f, 1f)]
    public float shootingVolume = 0.5f;

    private float nextFireTime = 0f;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (Time.time < nextFireTime)
            return;

        if (bulletPrefab == null || bulletSpawnPoint == null)
        {
            Debug.LogError("Bullet Prefab or Spawn Point is missing!");
            return;
        }

        nextFireTime = Time.time + fireCooldown;

        Instantiate(
            bulletPrefab,
            bulletSpawnPoint.position,
            bulletSpawnPoint.rotation
        );

        if (shootingSound != null)
        {
            audioSource.PlayOneShot(
                shootingSound,
                shootingVolume
            );
        }

        Debug.Log("Bullet fired!");
    }
}
