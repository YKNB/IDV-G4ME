using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;

public class PlayerLifeController : MonoBehaviour
{
    // Déclarations de variables sérialisées pour l'inspecteur Unity
    [SerializeField] private float size;  // Taille du joueur
    [SerializeField] private float hitInvincibilityDurationSeconds;  // Durée d'invincibilité après avoir été touché
    [SerializeField] private float invincibananeDurationSeconds;  // Durée d'invincibilité après avoir obtenu un objet spécifique

    // Variables pour le clignotement du sprite
    public float spriteBlinkingTimer = 0.0f;
    public float spriteBlinkingMiniDuration = 0.3f;
    private bool isInvincible = false;  // Indique si le joueur est actuellement invincible
    private int lives = 1;  // Nombre de vies du joueur

    // Références à d'autres composants et objets
    private Animator animat;  // Animator du joueur
    private Transform transfm;  // Transform du joueur
    private PlayerMovementController pmc;  // Contrôleur de mouvement du joueur
    private SpriteRenderer sprite;  // Renderer du sprite du joueur
    private PlayerModel modelpl;  // Modèle du joueur

    // Initialisation au démarrage du jeu
    private void Start()
    {
        animat = GetComponent<Animator>();
        transfm = GetComponent<Transform>();
        pmc = GetComponent<PlayerMovementController>();
        transfm.localScale = new Vector3(size, size, size);
        sprite = GetComponent<SpriteRenderer>();
        modelpl = pmc.model;
    }

    // Mise à jour à chaque image
    private void Update()
    {
        if (isInvincible)
        {
            Blink();  // Appel de la fonction de clignotement si le joueur est invincible
        }
    }

    // Gestion des collisions avec d'autres objets
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Gestion des collisions avec différents types d'objets
        if (collision.gameObject.CompareTag("Melon"))
        {
            lives += 1;
            Destroy(collision.gameObject);
            transfm.localScale = new Vector3(size, (float)(size * 1.4), size);
        }
        if (collision.gameObject.CompareTag("Invincibanane"))
        {
            Destroy(collision.gameObject);
            StartCoroutine(BecomeTemporarilyInvincible(invincibananeDurationSeconds));
        }

        if (collision.gameObject.CompareTag("Trap") || collision.gameObject.CompareTag("Rino") ||
            collision.gameObject.CompareTag("Bat") || collision.gameObject.CompareTag("Trunk"))
        {
            LoseHealth();
        }
    }

    // Fonction appelée lorsque le joueur perd de la vie
    public void LoseHealth()
    {
        if (isInvincible)
        {
            return;
        }
        lives -= 1;
        if (lives == 0)
        {
            Die();
            return;
        }
        else
        {
            transfm.localScale = new Vector3(size, size, size);
        }
        StartCoroutine(BecomeTemporarilyInvincible(hitInvincibilityDurationSeconds));
    }

    // Coroutine pour rendre temporairement le joueur invincible
    public IEnumerator BecomeTemporarilyInvincible(float invincibilityDurationSeconds)
    {
        if (!isInvincible)
        {
            isInvincible = true;
            yield return new WaitForSeconds(invincibilityDurationSeconds);
            isInvincible = false;
            Color ColorToAdjust = sprite.material.color;
            ColorToAdjust.a = 1f;
            sprite.material.color = ColorToAdjust;
        }
    }

    // Fonction appelée lorsque le joueur meurt
    private void Die()
    {
        PlayerPrefs.SetInt("Coin", 0);
        modelpl.JumpForce = 0;
        modelpl.MovementSpeed = 0;
        animat.SetTrigger("death");
    }

    // Fonction pour redémarrer le niveau
    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Fonction pour gérer le clignotement du sprite
    private void Blink()
    {
        Color ColorToAdjust = sprite.material.color;
        if (isInvincible)
        {
            spriteBlinkingTimer += Time.deltaTime;
            if (spriteBlinkingTimer >= spriteBlinkingMiniDuration)
            {
                spriteBlinkingTimer = 0.0f;
                if (ColorToAdjust.a == 1f)
                {
                    ColorToAdjust.a = 0.5f;
                    sprite.material.color = ColorToAdjust;
                }
                else
                {
                    ColorToAdjust.a = 1f;
                    sprite.material.color = ColorToAdjust;
                }
            }
        }
    }
}
