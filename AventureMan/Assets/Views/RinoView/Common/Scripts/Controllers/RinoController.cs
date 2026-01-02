using UnityEngine;

public class RinoController : MonoBehaviour
{
    // Modèle et vue associés au rhinocéros
    private RinoModel model;
    private RinoView view;

    // Points de patrouille du rhinocéros
    [SerializeField] private Transform[] patrolPoints;

    // Méthode appelée au démarrage de l'objet
    private void Start()
    {
        // Initialisation du modèle avec la vitesse de déplacement et les points de patrouille
        model = new RinoModel(4f, patrolPoints);

        // Récupération de la vue attachée à cet objet
        view = GetComponent<RinoView>();
    }

    // Méthode appelée à chaque frame
    public void Update()
    {
        // Vérification de la destination de patrouille actuelle
        if (model.patrolDestination == 0)
        {
            // Déplacement vers le premier point de patrouille
            transform.position = Vector2.MoveTowards(transform.position, model.PatrolPoints[0].position, model.MoveSpeed * Time.deltaTime);

            // Vérification de la proximité du premier point de patrouille
            if (Vector2.Distance(transform.position, model.PatrolPoints[0].position) < 0.2f)
            {
                // Inversion de la direction (flip) et passage à la prochaine destination de patrouille
                Flip();
                model.patrolDestination = 1;
            }
        }

        // Vérification de la destination de patrouille actuelle
        if (model.patrolDestination == 1)
        {
            // Déplacement vers le deuxième point de patrouille
            transform.position = Vector2.MoveTowards(transform.position, model.PatrolPoints[1].position, model.MoveSpeed * Time.deltaTime);

            // Vérification de la proximité du deuxième point de patrouille
            if (Vector2.Distance(transform.position, model.PatrolPoints[1].position) < 0.2f)
            {
                // Inversion de la direction (flip) et passage à la prochaine destination de patrouille
                Flip();
                model.patrolDestination = 0;
            }
        }
    }

    // Méthode pour inverser la direction (flip) de l'objet
    private void Flip()
    {
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
