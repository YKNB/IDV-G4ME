using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Timer pour détruire la balle après un certain temps
    private float timer;

    // Méthode appelée à chaque frame
    void Update()
    {
        // Incrémentation du timer
        timer += Time.deltaTime;

        // Destruction de la balle si le timer dépasse 2 secondes
        if (timer > 2)
        {
            Destroy(gameObject);
        }
    }

    // Méthode appelée lorsqu'un autre collider entre en contact avec celui de la balle
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Vérification si l'objet entrant est le joueur
        if (other.gameObject.CompareTag("Player"))
        {
            // Appel de la méthode LoseHealth du contrôleur de vie du joueur
            other.gameObject.GetComponent<PlayerLifeController>().LoseHealth();

            // Destruction de la balle
            Destroy(gameObject);
        }
    }
}
