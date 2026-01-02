using UnityEngine;

public class RinoModel
{
    // Vitesse de déplacement du rhinocéros
    public float MoveSpeed { get; private set; }

    // Points de patrouille du rhinocéros
    public Transform[] PatrolPoints { get; private set; }

    // Destination actuelle de patrouille
    public int patrolDestination { get; set; }

    // Constructeur de la classe RinoModel
    public RinoModel(float moveSpeed, Transform[] patrolPoints)
    {
        // Initialisation de la vitesse de déplacement et des points de patrouille
        MoveSpeed = moveSpeed;
        PatrolPoints = patrolPoints;

        // Initialisation de la destination de patrouille à zéro
        patrolDestination = 0;
    }
}
