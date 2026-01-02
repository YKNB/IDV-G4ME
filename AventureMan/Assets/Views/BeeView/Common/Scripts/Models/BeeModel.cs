using UnityEngine;

public class BeeModel
{
    // Distance verticale à maintenir par rapport au joueur
    public float YDistanceToPlayer { get; private set; }

    // Vitesse horizontale de l'abeille
    public float XSpeed { get; private set; }

    // Vitesse verticale de l'abeille
    public float YSpeed { get; private set; }

    // Transform du joueur
    public Transform PlayerTransform { get; private set; }

    // Indique si l'abeille est en train de poursuivre le joueur
    public bool isChasing { get; set; }

    // Distance à partir de laquelle l'abeille commence à poursuivre le joueur
    public float ChaseDistance { get; private set; }

    // Constructeur de la classe BeeModel
    public BeeModel(Transform playerTransform, float chaseDistance, float yDistanceToPlayer, float xSpeed, float ySpeed)
    {
        // Initialisation des propriétés avec les valeurs spécifiées
        YDistanceToPlayer = yDistanceToPlayer;
        ChaseDistance = chaseDistance;
        PlayerTransform = playerTransform;
        XSpeed = xSpeed;
        YSpeed = ySpeed;
    }
}
