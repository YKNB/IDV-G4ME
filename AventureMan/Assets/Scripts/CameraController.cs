using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float xOffSetFromPlayer;
    [SerializeField] private float yOffSetFromPlayer;

    // Start is called before the first frame update
    private void Start()
    {
        // Vous pouvez ajouter ici du code d'initialisation si nécessaire
    }

    // Update is called once per frame
    private void Update()
    {
        // Met à jour la position de la caméra en suivant le joueur avec des décalages
        UpdateCameraPosition();
    }

    private void UpdateCameraPosition()
    {
        // Utilise la position du joueur avec des décalages pour définir la position de la caméra
        Vector3 newPosition = new Vector3(player.position.x + xOffSetFromPlayer, player.position.y + yOffSetFromPlayer, transform.position.z);

        // Applique la nouvelle position à la caméra
        transform.position = newPosition;
    }
}
