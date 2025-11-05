using UnityEngine;
using TMPro;
public class TargetMechanics : MonoBehaviour

{
    public GameObject replacementTarget;
    public float speed = 10.0f;

    public float difficultyIncreaseInterval = 10f;
    public int scoreValue = 0;


    void Start()
    {


    }
    public void OnHit()
    {
        Destroy(gameObject);
        Instantiate(replacementTarget, transform.position, transform.rotation);
    }
    void OnTriggerEnter(Collider other)
    {
        GameObject gameManager = GameObject.FindGameObjectWithTag("GameManager");

        if (other.gameObject.tag == "Projectile")
        {

            gameManager.GetComponent<GameManeger>().AddScore(10);
            gameManager.GetComponent<GameManeger>().PlayHitSound();

            Destroy(other.gameObject);
            OnHit();

        }
        if (other.gameObject.tag == "FinishLine")
        {
            gameManager.GetComponent<GameManeger>().EndTheGame();

            //and stop the game




        }
    }
    public void IncreaseDifficulty()
    {
        if (speed < 30f)
        {
            speed += 3.0f;
        }
    }
    // Update is called once per frame
    void Update()
    {

        transform.Translate(Vector3.forward * Time.deltaTime * speed);
    }
}
