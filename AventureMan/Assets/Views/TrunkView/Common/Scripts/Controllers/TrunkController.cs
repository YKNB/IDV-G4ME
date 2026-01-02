using UnityEngine;

public class TrunkController : MonoBehaviour
{
    // Déclaration des membres de classe
    private TrunkModel model;
    private TrunkView view;
    private float timer;
    private bool patrol = true;

    // Déclaration des variables sérialisées (exposées dans l'inspecteur Unity)
    [SerializeField] private Bullet_trunk Bt;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float moveSpeed;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float awareDistance;
    [SerializeField] private bool isFacingLeft;
    [SerializeField] private int patrolDestination;
    private GameObject trunk_projectileInst;
    [SerializeField] private GameObject Bullet_trunk;
    [SerializeField] private Transform trunk_projectileSpawnPoint;

    // Méthode appelée lors du démarrage de l'objet
    private void Start()
    {
        // Initialisation du modèle et de la vue
        model = new TrunkModel(playerTransform, awareDistance, isFacingLeft, moveSpeed);
        view = GetComponent<TrunkView>();
    }

    // Méthode appelée à chaque frame
    private void Update()
    {
        // Incrémentation du timer
        timer += Time.deltaTime;

        // Vérification si le joueur est présent
        if (model.PlayerTransform == null)
        {
            return;
        }

        // Mise à jour de l'état d'animation
        UpdateAnimationState();
    }

    // Méthode pour mettre à jour l'état d'animation du Trunk
    private void UpdateAnimationState()
    {
        // Gestion du mouvement de patrouille
        if (patrol)
        {
            if (patrolDestination == 0)
            {
                // Déplacement vers le premier point de patrouille
                transform.position = Vector2.MoveTowards(transform.position, patrolPoints[0].position, model.MoveSpeed * Time.deltaTime);
                if (Vector2.Distance(transform.position, patrolPoints[0].position) < .2f)
                {
                    // Changement de direction et de point de patrouille
                    transform.localScale = new Vector3(-3, 3, 3);
                    patrolDestination = 1;
                    model.IsFacingLeft = false;
                }
            }
            if (patrolDestination == 1)
            {
                // Déplacement vers le deuxième point de patrouille
                transform.position = Vector2.MoveTowards(transform.position, patrolPoints[1].position, model.MoveSpeed * Time.deltaTime);
                if (Vector2.Distance(transform.position, patrolPoints[1].position) < .2f)
                {
                    // Changement de direction et de point de patrouille
                    transform.localScale = new Vector3(3, 3, 3);
                    patrolDestination = 0;
                    model.IsFacingLeft = true;
                }
            }
        }

        // Gestion de la détection du joueur
        if (Vector2.Distance(transform.position, model.PlayerTransform.position) < model.AwareDistance)
        {
            model.Aware = true;
            patrol = false;
        }

        // Gestion de la perte de détection du joueur
        if (Vector2.Distance(transform.position, model.PlayerTransform.position) > model.AwareDistance)
        {
            model.Aware = false;
            patrol = true;

            // Correction de la direction si en patrouille
            if (patrolDestination == 0 && model.IsFacingLeft == false)
            {
                transform.localScale = new Vector3(3, 3, 3);
                model.IsFacingLeft = true;
            }
            if (patrolDestination == 1 && model.IsFacingLeft == true)
            {
                transform.localScale = new Vector3(-3, 3, 3);
                model.IsFacingLeft = false;
            }
        }

        // Gestion de l'attaque si le joueur est détecté
        if (model.Aware)
        {
            Flip();
            if (timer > 1)
            {
                timer = 0;
                Attack();
            }
        }

        // Mise à jour de l'état d'animation
        view.UpdateAnimationState(getTrunkState());
    }

    // Méthode pour changer la direction
    private void Flip()
    {
        if (transform.position.x > model.PlayerTransform.position.x)
        {
            transform.localScale = new Vector3(3, 3, 3);
            model.IsFacingLeft = true;
            Bt.facingLeft = true;
        }
        if (transform.position.x < model.PlayerTransform.position.x)
        {
            transform.localScale = new Vector3(-3, 3, 3);
            model.IsFacingLeft = false;
            Bt.facingLeft = false;
        }
    }

    // Méthode pour lancer une attaque
    private void Attack()
    {
        trunk_projectileInst = Instantiate(Bullet_trunk, trunk_projectileSpawnPoint.position, trunk_projectileSpawnPoint.rotation);
    }

    // Méthode pour obtenir l'état du Trunk
    private TrunkMovementState getTrunkState()
    {
        if (!model.Aware)
        {
            return TrunkMovementState.Run;
        }
        else if (model.Aware)
        {
            return TrunkMovementState.Attack;
        }
        else
        {
            return TrunkMovementState.Idle;
        }
    }
}
