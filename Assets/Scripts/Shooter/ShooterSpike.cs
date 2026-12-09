/* using UnityEngine;


public class ShooterSpike : Shooter
{
    public GameObject spikePrefab;

    public Transform spikeSpawner;

    public AudioSource audioSource;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Shoot()
    {
        // not implemented
    }

    public override void Spike()
    {
        if(audioSource != null)
        {
            audioSource.Play();
        }
        Instantiate(spikePrefab, spikeSpawner.position, spikeSpawner.rotation);
    }
}

*/