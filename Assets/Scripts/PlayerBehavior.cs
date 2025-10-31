using System;
using System.Transactions;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerBehavior : MonoBehaviour
{
    [SerializeField] Animator sceneTransition;
    [SerializeField] private float trasitionTime;
    [SerializeField] private TMP_Text textScore;
    
    
    private float hInput;
    private float vInput;
    private Vector3 initialPosition;
    private Vector3 movementDirection;
    private int sceneIndex;
    
    [SerializeField] private float movementSpeed;

    private int coinCount;
    
    
    [SerializeField] private Transform teleportTo;
    [SerializeField] private Transform teleportBackTo;
    [SerializeField] private bool isTeleporting;
    [SerializeField] private float teleportTimer;
    [SerializeField] private float teleportCooldown;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        initialPosition = transform.position;
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovement();
        TeleportCooldown();
    }
    
    void PlayerMovement()
    {
        hInput = Input.GetAxisRaw("Horizontal");
        vInput = Input.GetAxisRaw("Vertical");
        
        movementDirection = new Vector3(hInput, vInput, 0 ).normalized;
        transform.Translate(movementDirection * (movementSpeed * Time.deltaTime), Space.World);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Coin"))
        {
            CollectCoins(other);
        }
        else if (other.gameObject.CompareTag("Trap"))
        {
            transform.position = initialPosition;
        }
        else if (other.gameObject.CompareTag("Green Zone"))
        {
            StartCoroutine(LoadLevel(sceneIndex + 1));
        }
        else if (other.gameObject.CompareTag("TeleportTo"))
        {
            TeleportPlayer(teleportTo);
        }
        else if (other.gameObject.CompareTag("TeleportBack"))
        {
            TeleportPlayer(teleportBackTo);
        }
    }

    private void TeleportPlayer(Transform teleportPosition)
    {
        if (!isTeleporting)
        {
            transform.position = teleportPosition.position;
            isTeleporting = true;
        }
    }

    private void TeleportCooldown()
    {
        if (isTeleporting)
        {
            teleportTimer += Time.deltaTime;
            if (teleportTimer >= teleportCooldown)
            {
                isTeleporting = false;
                teleportTimer = 0;
            }
        }
    }

     IEnumerator LoadLevel(int sceneIndex)
    {
        sceneTransition.SetTrigger("Start");
        yield return new WaitForSeconds(trasitionTime);
        SceneManager.LoadScene(sceneIndex);
    }

    

    private void CollectCoins(Collider2D other)
    {
        coinCount++;
        textScore.SetText("Score: " + coinCount);
        Destroy(other.gameObject);
    }
}
