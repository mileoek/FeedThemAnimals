using UnityEngine;

public class ProjectileMovement : MonoBehaviour
{
    
    public float speed = 30.0f; // Projectile movement speed

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    // void OnTriggerEnter(Collider other)
    // {
    //     Debug.Log("Hit " + other.gameObject.name);
 
        
    //         Destroy(gameObject);
        
    // }
    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > 45.0f)
        {
            Destroy(gameObject);
        }
        // if (Input.GetKeyDown(KeyCode.Space))
        // {
        //     isFired = true;
        // }
        // if (isFired)
        // {
        //     transform.Translate(Vector3.forward * Time.deltaTime * speed);
        // }
        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}
