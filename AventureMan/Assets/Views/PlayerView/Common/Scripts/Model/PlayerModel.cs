using UnityEngine;

public class PlayerModel
{
    // ----------- MOVEMENT -----------

    // Propriétés éditables dans l'éditeur Unity
    public float MovementSpeedInit { get; set; }  // Vitesse initiale de déplacement
    public float JumpForceInit { get; set; }  // Force de saut initiale
    public LayerMask JumpableGround { get; set; }  // Masque des sols sur lesquels le joueur peut sauter
    public Transform GroundCheck { get; set; }  // Point de vérification pour détecter le sol
    public float DashDuration { get; set; }  // Durée du dash
    public float DashSpeed { get; set; }  // Vitesse du dash
    public LayerMask WallLayer { get; set; }  // Masque des murs
    public Transform WallCheckRight { get; set; }  // Point de vérification du mur à droite
    public Transform WallCheckLeft { get; set; }  // Point de vérification du mur à gauche
    public float WallJumpingDuration { get; set; }  // Durée du saut mural
    public Vector2 WallJumpingPower { get; set; }  // Puissance du saut mural
    public float FragilePlatformDuration { get; set; }  // Durée de la plateforme fragile

    // Propriétés de mouvement de base
    public float Movement { get; set; }  // Mouvement
    public float MovementSpeed { get; set; }  // Vitesse de déplacement
    public float JumpForce { get; set; }  // Force de saut
    public bool IsFastFalling { get; set; }  // Indique si le joueur est en chute rapide

    // Propriétés du Dash
    public float DashRate { get; set; }  // Taux de recharge du dash
    public float NextDash { get; set; }  // Temps avant le prochain dash
    public bool IsDashing { get; set; }  // Indique si le joueur est en train de dasher

    // Propriétés du WallJump
    public bool IsWallJumping { get; set; }  // Indique si le joueur est en train de faire un saut mural
    public bool IsHanging { get; set; }  // Indique si le joueur est en train de s'accrocher à un mur

    // Constructeur de la classe PlayerModel
    public PlayerModel(
        float movementSpeedInit, float jumpForceInit, LayerMask jumpableGround, Transform groundCheck, float dashDuration,
        float dashSpeed, LayerMask wallLayer, Transform wallCheckRight, Transform wallCheckLeft, float wallJumpingDuration,
        Vector2 wallJumpingPower, float fragilePlatformDuration
        )
    {
        // Initialisation des propriétés avec les valeurs passées en paramètre
        MovementSpeedInit = movementSpeedInit;
        JumpForceInit = jumpForceInit;
        JumpableGround = jumpableGround;
        GroundCheck = groundCheck;
        DashDuration = dashDuration;
        DashSpeed = dashSpeed;
        WallLayer = wallLayer;
        WallCheckRight = wallCheckRight;
        WallCheckLeft = wallCheckLeft;
        WallJumpingDuration = wallJumpingDuration;
        WallJumpingPower = wallJumpingPower;
        FragilePlatformDuration = fragilePlatformDuration;

        // Initialisation d'autres propriétés par défaut
        IsDashing = false;
        DashRate = 0.8f;
        IsFastFalling = false;
        IsDashing = false;
        IsHanging = false;
        WallJumpingPower = new Vector2(9f, 4f);
        IsHanging = false;
    }
}
