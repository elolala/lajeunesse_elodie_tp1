using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] private bool lockYOnly = true;   // ne tourne qu'autour de Y
    [SerializeField] private bool flipForward = false; // si le texte est a l'envers

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void LateUpdate()
    {
        if (cam == null)
        {
            cam = Camera.main;
            if (cam == null) return;
        }

        if (lockYOnly)
        {
            // On ignore completement la hauteur de la camera :
            // le prompt reste droit et ne fait que pivoter sur lui-meme.
            Vector3 target = cam.transform.position;
            target.y = transform.position.y;

            Vector3 dir = transform.position - target;

            if (flipForward)
                dir = -dir;

            if (dir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        }
        else
        {
            // Mode classique : le prompt suit la camera dans tous les axes
            Vector3 dir = transform.position - cam.transform.position;
            if (flipForward) dir = -dir;
            if (dir.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(dir);
        }
    }
}
