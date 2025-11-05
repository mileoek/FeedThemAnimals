using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using System;
public class PlayerController : MonoBehaviour
{
    private bool isDragging = false;
    private Vector3 touchStartPos;
    public float xRange = 20.0f;
    public float horizontalInput;
    public float playerSpeed = 1.0f;
    public GameObject projectilePrefab;
    public float fireRate = 0.2f;
    private float nextFireTime = 0.0f;
    public int SpeedPowerUpCount = 0;
    public int SlowMotionPowerUpCount = 0;
    public int NukePowerUpCount = 0;
    public TextMeshProUGUI SpeedBoostCount;
    public TextMeshProUGUI SlowMotionBoostCount;
    public TextMeshProUGUI NukeBoostCount;
    public float moveSpeed = 0.1f;
    public float touchSensitivity = 0.05f;
    public GameObject speedEffect;
    public GameObject slowMotionEffect;
    public GameObject slowMoCooldownEffect;
    public GameObject speedCooldownEffect;
    public GameObject slowMoIcon;
    public GameObject speedIcon;
    public bool isSpeedActive = false;
    public bool isSlowMotionActive = false;
    public AudioSource PowerUpSound;



    void Start()
    {


    }
    public void SpeedPowerUp()
    {
        if (SpeedPowerUpCount > 0)
        {
            PowerUpSound.Play();
            SpeedPowerUpCount--;
            SpeedBoostCount.color = Color.white;
            SpeedBoostCount.text = SpeedPowerUpCount.ToString();
            fireRate /= 2;
            StartCoroutine(SpeedPowerUpDuration());
        }

    }
    public void SlowMotionPowerUp()
    {
        if (SlowMotionPowerUpCount > 0)
        {
            SlowMotionBoostCount.color = Color.white;
            PowerUpSound.Play();
            SlowMotionPowerUpCount--;
            SlowMotionBoostCount.text = SlowMotionPowerUpCount.ToString();
            Time.timeScale = 0.5f;
            playerSpeed *= 2;

            StartCoroutine(SlowMotionDuration());
        }

    }
    public void NukePowerUp()
    {
        if (NukePowerUpCount > 0)
        {
            PowerUpSound.Play();
            NukePowerUpCount--;
            NukeBoostCount.color = Color.white;
            NukeBoostCount.text = NukePowerUpCount.ToString();
            GameObject[] enemies = GameObject.FindGameObjectsWithTag("Target");
            foreach (GameObject enemy in enemies)
            {
                if (enemy != null)
                {

                    TargetMechanics enemyScript = enemy.GetComponent<TargetMechanics>();

                    enemyScript.OnHit();
                }
            }

        }

    }
    IEnumerator SlowMotionDuration()
    {
        if (isSlowMotionActive)
            yield break; // stop immediately if already active
        isSlowMotionActive = true;
        slowMoIcon.SetActive(false);
        slowMoCooldownEffect.SetActive(true);
        slowMotionEffect.SetActive(true);
        Debug.Log("Slow Motion Activated");
        yield return new WaitForSeconds(5);
        Debug.Log("Slow Motion Deactivated");

        playerSpeed /= 2;
        Time.timeScale = 1;
        slowMotionEffect.SetActive(false);
        slowMoCooldownEffect.SetActive(false);
        slowMoIcon.SetActive(true);
        isSlowMotionActive = false;
    }
    IEnumerator SpeedPowerUpDuration()
    {
        if (isSpeedActive)
            yield break; // stop immediately if already active

        isSpeedActive = true;
        speedIcon.SetActive(false);
        speedCooldownEffect.SetActive(true);
        speedEffect.SetActive(true);
        Debug.Log("Speed Power-Up Activated");
        yield return new WaitForSeconds(5);
        Debug.Log("Speed Power-Up Deactivated");
        fireRate *= 2;
        speedEffect.SetActive(false);
        speedCooldownEffect.SetActive(false);
        speedIcon.SetActive(true);
        isSpeedActive = false;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("SpeedPower"))
        {
            PowerUpSound.Play();
            if (SpeedPowerUpCount < 3)
            {
                SpeedPowerUpCount++;
                SpeedBoostCount.color = Color.white;
                SpeedBoostCount.text = SpeedPowerUpCount.ToString();

            }
            // fireRate /= 2;
            if (SpeedPowerUpCount == 3)
            {
                // if (!isSpeedActive)
                // {
                //     SpeedPowerUp();
                // }
                SpeedBoostCount.text = "Full";
                SpeedBoostCount.color = Color.red;

            }
            Destroy(other.gameObject);
            // StartCoroutine(SpeedPowerUpDuration());
        }
        if (other.gameObject.CompareTag("NukePower"))
        {
            //GameObject[] enemies = GameObject.FindGameObjectsWithTag("Target");
            // foreach (GameObject enemy in enemies)
            // {
            //     Destroy(enemy);
            // }
            PowerUpSound.Play();
            if (NukePowerUpCount < 3)
            {
                NukeBoostCount.color = Color.white;
                NukeBoostCount.text = (NukePowerUpCount + 1).ToString();
                NukePowerUpCount++;
                Destroy(other.gameObject);
            }
            if (NukePowerUpCount == 3)
            {
                NukeBoostCount.text = "Full";
                NukeBoostCount.color = Color.red;
            }

        }
        if (other.gameObject.CompareTag("SlowMotionPower"))
        {
            // Time.timeScale = 0.5f;
            // playerSpeed *= 2; 
            // fireRate /= 2;

            if (SlowMotionPowerUpCount < 3)
            {
                PowerUpSound.Play();
                SlowMotionPowerUpCount++;
                SlowMotionBoostCount.color = Color.white;
                SlowMotionBoostCount.text = SlowMotionPowerUpCount.ToString();
                Destroy(other.gameObject);
            }
            if (SlowMotionPowerUpCount == 3)
            {
                PowerUpSound.Play();
                // if (!isSlowMotionActive)
                // {
                //     SlowMotionPowerUp();
                // }
                SlowMotionBoostCount.text = "Full";
                SlowMotionBoostCount.color = Color.red;
            }

            // StartCoroutine(SlowMotionDuration());
        }

    }
    private void ClampPosition()
    {
        float clampedX = Mathf.Clamp(transform.position.x, -xRange, xRange);
        transform.position = new Vector3(clampedX, transform.position.y, transform.position.z);
    }
    private void HandleTouchMovement()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    touchStartPos = touch.position;
                    isDragging = true;
                    break;

                case TouchPhase.Moved:
                    if (isDragging)
                    {
                        float deltaX = touch.deltaPosition.x * moveSpeed * Time.deltaTime * 9f;
                        transform.Translate(Vector3.right * deltaX);
                        ClampPosition();
                    }
                    break;

                case TouchPhase.Ended:
                    isDragging = false;
                    break;
            }
        }
#if UNITY_EDITOR
        // Optional: allow mouse drag in editor
        if (Input.GetMouseButtonDown(0))
        {
            touchStartPos = Input.mousePosition;
            isDragging = true;
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            float deltaX = (Input.mousePosition.x - touchStartPos.x) * moveSpeed  * Time.deltaTime* 20f;
            transform.Translate(Vector3.right * deltaX);
            ClampPosition();
            touchStartPos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
#endif
    }
    private void MovePlayer()
    {
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * playerSpeed);

        // Keep the player within bounds
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }
    }
    public Vector3 yon;
    private void Update()
    {
        yon = transform.rotation.eulerAngles;
        if (Time.time >= nextFireTime)
        {
            yon.x = 0;
            Instantiate(projectilePrefab, transform.position, Quaternion.Euler(yon));
            nextFireTime = Time.time + fireRate; // schedule next shot

        }
        // #if UNITY_EDITOR || UNITY_STANDALONE
        //     horizontalInput = Input.GetAxis("Horizontal");
        // #else
        //     if (Input.touchCount > 0)
        //     {
        //         Touch touch = Input.GetTouch(0);
        //         if (touch.phase == TouchPhase.Began)
        //             touchStartPos = touch.position;

        //         if (touch.phase == TouchPhase.Moved)
        //         {
        //             float deltaX = (touch.position.x - touchStartPos.x) * touchSensitivity;
        //             horizontalInput = Mathf.Clamp(deltaX, -1f, 1f);
        //         }

        //         if (touch.phase == TouchPhase.Ended)
        //             horizontalInput = 0f;
        //     }
        // #endif

        //     MovePlayer();




        HandleTouchMovement();


    }

    private void Instantiate(GameObject projectilePrefab, Vector3 position, Vector3 yon)
    {
        throw new NotImplementedException();
    }
}
