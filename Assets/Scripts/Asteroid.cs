using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float damageAmount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager gm = GameManager.instance;

        if (gm != null)
        {
            if (gm.asteroidList != null)
            {
                gm.asteroidList.Add(this);

            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        // spawn spikes

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collided with: " + collision.gameObject.name);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damageAmount);
            Debug.Log(health.currentHealth);
            Destroy(gameObject);
        }
    }
}
