using UnityEngine;

public class BatController : MonoBehaviour
{
    // Modèle de la chauve-souris
    private BatModel model;

    // Vue de la chauve-souris
    private BatView view;

    // Point de départ initial de la chauve-souris
    [SerializeField] private Transform startingPoint;

    // Transform du joueur
    [SerializeField] private Transform playerTransform;

    // Distance à partir de laquelle la chauve-souris commence à poursuivre le joueur
    [SerializeField] private float chaseDistance;

    // Distance à partir de laquelle la chauve-souris devient consciente du joueur
    [SerializeField] private float awareDistance;

    // Méthode appelée au démarrage
    private void Start()
    {
        // Initialisation du modèle avec les valeurs spécifiées
        model = new BatModel(3f, startingPoint, playerTransform, chaseDistance, awareDistance);

        // Initialisation de la vue de la chauve-souris
        view = GetComponent<BatView>();
    }

    // Méthode appelée à chaque frame
    private void Update()
    {
        // Gestion des entrées utilisateur et mise à jour du modèle
        // Exemple : 
        if (Vector2.Distance(transform.position, model.PlayerTransform.position) < model.AwareDistance)
        {
            model.Aware = true;
        }
        // ... Autres conditions de mise à jour du modèle

        // Gestion du comportement de la chauve-souris en fonction de son état
        if (model.IsChasing)
        {
            Chase();
        }
        else
        {
            ReturnStartPoint();
        }

        // Mise à jour de la vue en fonction du modèle
        view.UpdateAnimationState(GetBatState());
    }

    // Méthode de poursuite du joueur
    private void Chase()
    {
        transform.position = Vector3.MoveTowards(transform.position, model.PlayerTransform.position, model.MoveSpeed * Time.deltaTime);

        // Ajustement de l'échelle en fonction de la direction de déplacement
        if (transform.position.x > model.PlayerTransform.position.x)
        {
            transform.localScale = new Vector3(3, 3, 3);
        }
        if (transform.position.x < model.PlayerTransform.position.x)
        {
            transform.localScale = new Vector3(-3, 3, 3);
        }
    }

    // Méthode de retour au point de départ
    private void ReturnStartPoint()
    {
        transform.position = Vector2.MoveTowards(transform.position, model.StartingPoint.position, model.MoveSpeed * Time.deltaTime);

        // Ajustement de l'échelle en fonction de la direction de déplacement
        if (transform.position.x > model.StartingPoint.position.x)
        {
            transform.localScale = new Vector3(3, 3, 3);
        }
        if (transform.position.x < model.StartingPoint.position.x)
        {
            transform.localScale = new Vector3(-3, 3, 3);
        }
    }

    // Méthode pour obtenir l'état actuel du mouvement de la chauve-souris
    private BatMovementState GetBatState()
    {
        if (!model.IsAtStart && model.Aware && model.IsChasing)
        {
            return BatMovementState.Flying;
        }
        else if (!model.IsAtStart && !model.Aware && !model.IsChasing)
        {
            return BatMovementState.Flying;
        }
        else if (model.Aware && !model.IsChasing && model.IsAtStart)
        {
            return BatMovementState.Aware;
        }
        else if (!model.Aware && model.IsAtStart && !model.IsChasing)
        {
            return BatMovementState.GoBack;
        }
        else
        {
            return BatMovementState.Idle;
        }
    }
}
