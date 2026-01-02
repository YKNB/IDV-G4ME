using UnityEngine;

public class TrunkModel
{
    // Vitesse de déplacement du Trunk
    public float MoveSpeed { get; set; }

    // Indique si le Trunk est conscient du joueur
    public bool Aware { get; set; }

    // Indique si le Trunk est en patrouille
    public bool Patrol { get; set; }

    // Distance à laquelle le Trunk devient conscient du joueur
    public float AwareDistance { get; set; }

    // Indique la direction vers laquelle le Trunk fait face
    public bool IsFacingLeft { get; set; }

    // Transform du joueur que le Trunk doit détecter
    public Transform PlayerTransform { get; set; }

    // Constructeur du modèle Trunk
    public TrunkModel(Transform playerTransform, float awareDistance, bool isFacingLeft, float moveSpeed = 3f)
    {
        // Initialisation des propriétés avec les valeurs passées en paramètres
        MoveSpeed = moveSpeed;
        PlayerTransform = playerTransform;
        AwareDistance = awareDistance;
        IsFacingLeft = isFacingLeft;
    }
}
