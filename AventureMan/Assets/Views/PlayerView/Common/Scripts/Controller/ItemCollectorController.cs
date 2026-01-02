using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class ItemCollectorController : MonoBehaviour
{
    // Déclarations de variables sérialisées pour l'inspecteur Unity
    [SerializeField] private Text coinText;  // Texte affichant le nombre de pièces collectées
    [SerializeField] private Text maxCoinText;  // Texte affichant le nombre maximum de pièces collectées
    [SerializeField] private float msAddedPotion;  // Vitesse ajoutée par la potion de vitesse
    [SerializeField] private float msPotionDuration;  // Durée de la potion de vitesse
    [SerializeField] private float jumpForceAddedPotion;  // Force de saut ajoutée par la potion de saut
    [SerializeField] private float jumpPotionDuration;  // Durée de la potion de saut
    private PlayerMovementController plm;  // Contrôleur de mouvement du joueur

    // Initialisation au démarrage du jeu
    private void Start()
    {
        // Initialisation des valeurs si elles n'existent pas dans les PlayerPrefs
        if (!PlayerPrefs.HasKey("Coin"))
        {
            PlayerPrefs.SetInt("Coin", 0);
        }
        if (!PlayerPrefs.HasKey("maxCoins"))
        {
            PlayerPrefs.SetInt("maxCoins", 0);
        }

        // Mise à jour de la valeur maximale de pièces collectées
        if (PlayerPrefs.GetInt("Coin") > PlayerPrefs.GetInt("maxCoins"))
        {
            PlayerPrefs.SetInt("maxCoins", PlayerPrefs.GetInt("Coin"));
        }

        // Mise à jour des textes affichant les pièces collectées et le maximum de pièces collectées
        maxCoinText.text = ":" + PlayerPrefs.GetInt("maxCoins");
        coinText.text = ":" + PlayerPrefs.GetInt("Coin");

        // Référence au contrôleur de mouvement du joueur
        plm = GetComponent<PlayerMovementController>();
    }

    // Mise à jour à chaque image
    private void Update()
    {
        // Peut être utilisé pour des mises à jour périodiques, s'il y a lieu
    }

    // Gestion des collisions avec d'autres objets
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Gestion des collisions avec différents types d'objets
        if (collision.gameObject.CompareTag("Piecerise"))
        {
            // Collecte d'une pièce de cerise
            Destroy(collision.gameObject);
            PlayerPrefs.SetInt("Coin", PlayerPrefs.GetInt("Coin") + 1);
            coinText.text = ":" + PlayerPrefs.GetInt("Coin");
        }

        if (collision.gameObject.CompareTag("Kiwitesse"))
        {
            // Collecte d'une potion de vitesse
            Destroy(collision.gameObject);
            plm.model.MovementSpeedInit += msAddedPotion;
            plm.model.MovementSpeed += msAddedPotion;
            StartCoroutine(BecomeTemporarilyFast());
        }

        if (collision.gameObject.CompareTag("Jumpomme"))
        {
            // Collecte d'une potion de saut
            Destroy(collision.gameObject);
            plm.model.JumpForceInit += jumpForceAddedPotion;
            plm.model.JumpForce += jumpForceAddedPotion;
            StartCoroutine(BecomeTemporarilyJumper());
        }
    }

    // Coroutine pour rendre temporairement le joueur plus rapide
    private IEnumerator BecomeTemporarilyFast()
    {
        yield return new WaitForSeconds(msPotionDuration);
        plm.model.MovementSpeedInit -= msAddedPotion;
        plm.model.MovementSpeed -= msAddedPotion;
    }

    // Coroutine pour rendre temporairement le joueur capable de sauter plus haut
    private IEnumerator BecomeTemporarilyJumper()
    {
        yield return new WaitForSeconds(jumpPotionDuration);
        plm.model.JumpForceInit -= jumpForceAddedPotion;
        plm.model.JumpForce -= jumpForceAddedPotion;
    }
}
