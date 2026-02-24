using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour
{
    public GameObject GameManagerGO; // reference to our game manager
    public GameObject PlayerBulletGo; // this is our player's bullet prefab
    public GameObject bulletPosition01;
    public GameObject bulletPosition02;

    public GameObject ExplosionGO; // this is our explosion prefab

    // Reference to the lives UI text
    public Text LivesUIText;

    // Reference to the UI Panel for life increment message
    public GameObject LifeIncrementMessagePanel;

    public int lives; // current player lives
    public float speed;

    int enemiesShotDown = 0; // Counter for enemies shot down

    public void Init()
    {
        lives = 3; // Initialize lives to 3 
        // update the lives UI Text
        LivesUIText.text = lives.ToString();

        // Reset the player position to the center of the screen
        transform.position = new Vector2(0, 0);

        // set this player game object to active
        gameObject.SetActive(true);
        
        // Hide the life increment panel on initialization
        LifeIncrementMessagePanel.SetActive(false);
    }

    
    void Update()
    {
        // fire bullets when the spacebar is pressed
        if (Input.GetKeyDown("space"))
        {
            // play the laser sound effect
            GetComponent<AudioSource>().Play();
            // instantiate the first bullet
            GameObject bullet01 = (GameObject)Instantiate(PlayerBulletGo);
            bullet01.transform.position = bulletPosition01.transform.position; // set the bullet initial position

            // instantiate the second bullet
            GameObject bullet02 = (GameObject)Instantiate(PlayerBulletGo);
            bullet02.transform.position = bulletPosition02.transform.position; // set the bullet initial position
        }
        
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        // compute and normalize direction vector
        Vector2 direction = new Vector2(x, y).normalized;

        // move the player
        Move(direction);
    }

    void Move(Vector2 direction)
    {
        // Find the screen limits for the player's movement
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0)); // bottom-left
        Vector2 max = Camera.main.ViewportToWorldPoint(new Vector2(1, 1)); // top-right

        max.x -= 0.225f; // adjust for player sprite width
        min.x += 0.225f; // adjust for player sprite width
        max.y -= 0.285f; // adjust for player sprite height
        min.y += 0.285f; // adjust for player sprite height

        // Get the player's current position
        Vector2 pos = transform.position;

        // Calculate the new position
        pos += direction * speed * Time.deltaTime;

        // Clamp the position to stay within the screen
        pos.x = Mathf.Clamp(pos.x, min.x, max.x);
        pos.y = Mathf.Clamp(pos.y, min.y, max.y);

        // Update the player's position
        transform.position = pos;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        // Detect collision of the player ship with an enemy ship or bullet
        if ((col.tag == "EnemyShipTag") || (col.tag == "EnemyBulletTag"))
        {
            PlayExplosion();

            lives--; // Decrease lives on collision
            LivesUIText.text = lives.ToString();

            if (lives <= 0) // if the player is dead
            {
                // Change game manager state to game over state
                GameManagerGO.GetComponent<GameManager>().SetGameManagerState(GameManager.GameManagerState.GameOver);
                // hide the player's ship
                gameObject.SetActive(false);
            }
        }
    }

    // Function to instantiate explosion
    void PlayExplosion()
    {
        GameObject explosion = (GameObject)Instantiate(ExplosionGO);
        explosion.transform.position = transform.position;
    }

    // Function to increment enemies shot down
    public void IncrementEnemiesShot()
    {
        enemiesShotDown++;
        if (enemiesShotDown >= 10)
        {
            lives++; // Increase lives
            LivesUIText.text = lives.ToString(); // Update UI
            enemiesShotDown = 0; // Reset counter

            // Show the life increment message
            StartCoroutine(ShowLifeIncrementMessage());
        }
    }

    // Coroutine to show the life increment message for 2 seconds
    IEnumerator ShowLifeIncrementMessage()
    {
        LifeIncrementMessagePanel.SetActive(true); // Show the panel
        yield return new WaitForSeconds(2f); // Wait for 2 seconds
        LifeIncrementMessagePanel.SetActive(false); // Hide the panel
    }
}
