using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Spawner : MonoBehaviour
{
    public GameObject Bomb;
    public GameObject[] enemyPrefabs;
    public GameObject[] powerUpPrefabs;
    public BoxCollider spawnArea;
    private float timer = 0f;
    public float difficultyIncreaseInterval = 10.0f;
    public float spawnInterval = 2.0f;
    public float PowerUpSpawneInterval = 10.0f;
    private Vector3 pos;

    IEnumerator BombSpawner()
    {

        while (true)
        {
            pos = transform.position;
            pos.x = Random.Range(19, -19);
            pos.y = 3;
            Instantiate(Bomb, pos, transform.rotation);
            yield return new WaitForSeconds(5f);
        }
    }
    IEnumerator TargetSpawner()
    {

        while (true)
        {
            pos = transform.position;
            pos.x = Random.Range(19, -19);
            pos.y = 1;
            int index = Random.Range(0, enemyPrefabs.Length);
            Instantiate(enemyPrefabs[index], pos, transform.rotation);
            yield return new WaitForSeconds(spawnInterval);
        }
    }
    IEnumerator PowerUpSpawner()
    {

        while (true)
        {
            pos = transform.position;
            pos.x = Random.Range(17, -17);
            pos.y = 5;
            int index = Random.Range(0, powerUpPrefabs.Length);
            Instantiate(powerUpPrefabs[index], pos, transform.rotation);
            yield return new WaitForSeconds(PowerUpSpawneInterval);
        }
    }
    void Start()
    {
        spawnArea = GetComponent<BoxCollider>();
        StartCoroutine(TargetSpawner());
        StartCoroutine(PowerUpSpawner());
        StartCoroutine(BombSpawner());

    }
    void IncreaseDifficulty()
    {
        if (spawnInterval > 0.3f)
        {
            spawnInterval -= 0.2f;
        }
        if (PowerUpSpawneInterval < 40f)
        {
            PowerUpSpawneInterval += 5f;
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



    }
}
