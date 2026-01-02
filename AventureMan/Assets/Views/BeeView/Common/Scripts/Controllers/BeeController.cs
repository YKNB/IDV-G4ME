using UnityEngine;

public class BeeController : MonoBehaviour
{
    // Modèle de l'abeille
    private BeeModel model;

    // Vue de l'abeille
    private BeeView view;

    // Transform du joueur
    [SerializeField] private Transform playerTransform;

    // Distance verticale à maintenir par rapport au joueur
    [SerializeField] public float yDistanceToPlayer;

    // Vitesse horizontale de l'abeille
    [SerializeField] public float xSpeed;

    // Vitesse verticale de l'abeille
    [SerializeField] public float ySpeed;

    // Distance à partir de laquelle l'abeille commence à poursuivre le joueur
    [SerializeField] public float chaseDistance;

    // Projectile de l'abeille
    public GameObject bullet;

    // Point de spawn du projectile de l'abeille
    public Transform bee_projectileSpawnPoint;

    // Instance du projectile de l'abeille
    private GameObject bee_projectileInst;

    // Timer pour contrôler la fréquence d'attaque
    private float timer;

    // Méthode appelée au démarrage
    private void Start()
    {
        // Initialisation du modèle de l'abeille avec les valeurs spécifiées
        model = new BeeModel(playerTransform, yDistanceToPlayer, chaseDistance, ySpeed, xSpeed);

        // Initialisation de la vue de l'abeille
        view = GetComponent<BeeView>();
    }

    // Méthode appelée à chaque frame
    void Update()
    {
        // Incrémentation du timer
        timer += Time.deltaTime;

        // Vérification de la distance par rapport au joueur pour déterminer si l'abeille doit poursuivre
        if (Vector2.Distance(transform.position, playerTransform.position) < chaseDistance)
        {
            model.isChasing = true;
        }
        if (Vector2.Distance(transform.position, playerTransform.position) > chaseDistance)
        {
            model.isChasing = false;
        }

        // Poursuite du joueur et attaque si la distance le permet
        if (model.isChasing)
        {
            Chase();
            if (timer > 1)
            {
                timer = 0;
                Attack();
            }
        }

        // Mise à jour de la vue en fonction du modèle
        view.UpdateAnimationState(GetBeeState());
    }

    // Méthode de poursuite du joueur
    private void Chase()
    {
        // Déplacement vers la position du joueur en maintenant une distance verticale spécifiée
        transform.position = Vector2.MoveTowards(transform.position, new Vector2(playerTransform.position.x, playerTransform.position.y), xSpeed * Time.deltaTime);

        // Ajustement vertical pour maintenir la distance spécifiée
        if (transform.position.y - playerTransform.position.y < yDistanceToPlayer)
        {
            transform.position += Vector3.up * ySpeed * Time.deltaTime;
        }
        else if (transform.position.y - playerTransform.position.y > yDistanceToPlayer)
        {
            transform.position += Vector3.down * ySpeed * Time.deltaTime;
        }

        // Ajustement de l'échelle en fonction de la direction de déplacement
        if (transform.position.x > playerTransform.position.x)
        {
            transform.localScale = new Vector3(3, 3, 3);
        }
        if (transform.position.x < playerTransform.position.x)
        {
            transform.localScale = new Vector3(-3, 3, 3);
        }
    }

    // Méthode d'attaque
    private void Attack()
    {
        // Instanciation du projectile à partir du point de spawn
        bee_projectileInst = Instantiate(bullet, bee_projectileSpawnPoint.position, transform.rotation);
    }

    // Méthode pour obtenir l'état actuel du mouvement de l'abeille
    private BeeMovementState GetBeeState()
    {
        if (!model.isChasing)
        {
            return BeeMovementState.Idle;
        }
        else
        {
            return BeeMovementState.Attack;
        }
    }
}
