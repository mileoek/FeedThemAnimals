using UnityEngine;

public class PowerUpController : MonoBehaviour
{
    public float speed = 8.0f;
    private float timer = 0f;
    public float difficultyIncreaseInterval = 20f;
    void Start()
    {
        transform.Translate(Vector3.up * 2.0f);
        transform.Rotate(Vector3.right * -90);
    }

    void OnTriggerEnter(Collider other)
    {

    }
    void IncreaseDifficulty()
    {
        if (speed < 20f)
        {
            speed += 1.0f;
        }
    }
    // Update is called once per frame
    void Update()
    {
timer += Time.deltaTime;
        if (timer >= difficultyIncreaseInterval)
        {
            timer = 0f;
            IncreaseDifficulty();
        }
        transform.Translate(Vector3.down * Time.deltaTime * speed);

    }
}
