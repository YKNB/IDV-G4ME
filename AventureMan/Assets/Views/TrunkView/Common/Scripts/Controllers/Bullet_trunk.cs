using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet_trunk : MonoBehaviour
{
    // Rigidbody pour le mouvement de la balle
    public Rigidbody2D rb;

    // Vitesse de la balle
    public float bullet_speed;

    // Timer pour détruire la balle après un certain temps
    private float timer;

    // Booléen indiquant la direction de la balle
    public bool facingLeft = true;

    // Méthode appelée à chaque frame
    void Update()
    {
        // Augmentation du temps écoulé
        timer += Time.deltaTime;

        // Déplacement de la balle en fonction de la direction
        if (facingLeft)
        {
            rb.velocity = Vector2.left * bullet_speed;
        }
        else
        {
            rb.velocity = Vector2.right * bullet_speed;
        }

        // Destruction de la balle après 2 secondes
        if (timer > 2)
        {
            Destroy(gameObject);
        }
    }

    // Méthode appelée lorsqu'une collision se produit
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Vérification de la collision avec le joueur
        if (other.gameObject.CompareTag("Player"))
        {
            // Réduction de la vie du joueur et destruction de la balle
            other.gameObject.GetComponent<PlayerLifeController>().LoseHealth();
            Destroy(gameObject);
        }
    }
}
