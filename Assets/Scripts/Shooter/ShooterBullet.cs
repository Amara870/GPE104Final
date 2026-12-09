using UnityEngine;

public class ShooterBullet : Shooter
{
    public GameObject bulletPrefab;

    public Transform bulletSpawnPoint;

    public GameObject spikePrefab;

    public Transform spikeSpawner;

    public AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        InvokeRepeating(nameof(Spike), 0f, 5f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Shoot()
    {
        if(audioSource != null)
        {
            audioSource.Play();
        }
        Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);

        if (spikePrefab == null || spikeSpawner == null)
        {
            Debug.LogWarning("Projectile prefab is missing");
        }
    }

    public override void Spike()
    {
        if (audioSource != null)
        {
            audioSource.Play();
        }
        Instantiate(spikePrefab, spikeSpawner.position, spikeSpawner.rotation);
        if (bulletPrefab == null || bulletSpawnPoint == null)
        {
            Debug.LogWarning("Projectile prefab is missing");
        }
        
    }
}
