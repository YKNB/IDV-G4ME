using UnityEngine;

public class BatModel
{
    // Propriété de vitesse de déplacement
    public float MoveSpeed { get; private set; }

    // Point de départ initial de la chauve-souris
    public Transform StartingPoint { get; private set; }

    // Transform du joueur
    public Transform PlayerTransform { get; private set; }

    // Indique si la chauve-souris est en train de poursuivre le joueur
    public bool IsChasing { get; set; }

    // Indique si la chauve-souris est consciente du joueur
    public bool Aware { get; set; }

    // Indique si la chauve-souris est à son point de départ initial
    public bool IsAtStart { get; set; }

    // Distance à laquelle la chauve-souris commencera à poursuivre le joueur
    public float ChaseDistance { get; private set; }

    // Distance à laquelle la chauve-souris devient consciente du joueur
    public float AwareDistance { get; private set; }

    // Constructeur de la classe BatModel
    public BatModel(float moveSpeed, Transform startingPoint, Transform playerTransform, float chaseDistance, float awareDistance)
    {
        // Initialisation des propriétés avec les valeurs passées en paramètre
        MoveSpeed = moveSpeed;
        StartingPoint = startingPoint;
        PlayerTransform = playerTransform;
        ChaseDistance = chaseDistance;
        AwareDistance = awareDistance;

        // Par défaut, la chauve-souris n'est pas en train de poursuivre le joueur
        IsChasing = false;

        // Par défaut, la chauve-souris n'est pas consciente du joueur
        Aware = false;

        // Par défaut, la chauve-souris est à son point de départ initial
        IsAtStart = true;
    }
}
