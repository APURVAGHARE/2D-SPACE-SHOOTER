using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyControl : MonoBehaviour
{
    GameObject scoreUITextGO; // Reference to the text UI game object
    public GameObject ExplosionGO; // this is our explosion prefab

    float speed; // for the enemy speed

    
    void Start()
    {
        speed = 2f; // set speed
        scoreUITextGO = GameObject.FindGameObjectWithTag("ScoreTextTag");
    }

    
    void Update()
    {
        // Get the enemy's current position
        Vector2 position = transform.position;

        // Compute the enemy new position
        position = new Vector2(position.x, position.y - speed * Time.deltaTime);

        // Update the enemy position
        transform.position = position;

        // Check if the enemy went outside the screen
        Vector2 min = Camera.main.ViewportToWorldPoint(new Vector2(0, 0));
        if (transform.position.y < min.y)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.tag == "PlayerShipTag" || col.tag == "PlayerBulletTag")
        {
            // Increment the enemies shot down count in PlayerControl
            if (col.tag == "PlayerBulletTag")
            {
                GameObject player = GameObject.Find("PlayerGO"); // Update to your player object name
                PlayerControl playerControl = player.GetComponent<PlayerControl>();
                playerControl.IncrementEnemiesShot(); // Increment the shot count
            }

            PlayExplosion();

            // Add 100 points to the score
            scoreUITextGO.GetComponent<GameScore>().Score += 100;
            Destroy(gameObject);
        }
    }

    void PlayExplosion()
    {
        GameObject explosion = (GameObject)Instantiate(ExplosionGO);
        explosion.transform.position = transform.position;
    }
}

