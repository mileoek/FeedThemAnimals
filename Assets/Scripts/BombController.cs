using UnityEngine;

public class BombController : MonoBehaviour
{
    private float speed = 8f;

    void Start()
    {
        transform.rotation = Quaternion.Euler(90f, transform.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);    
    }

    private void OnTriggerEnter(Collider other)
    {GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");
        if (other.CompareTag("Player"))
        {
            // Implement logic for when the bomb hits the player
            Debug.Log("Bomb hit the player!");
            gameManager.GetComponent<GameManeger>().EndTheGame();

        }
        else if (other.CompareTag("FinishLine"))
        {
            // Implement logic for when the bomb hits the ground

            Destroy(gameObject);
        }
    }
    
    public void IncreaseDifficulty()
    {
        speed += 1f;
    }
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * speed);
    }
}
