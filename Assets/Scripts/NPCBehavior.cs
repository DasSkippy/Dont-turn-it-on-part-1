using UnityEngine;
using UnityEngine.UI;

public class NPCBehavior : MonoBehaviour
{
    private Transform player;
    private Transform camera;
    private Quaternion startPos;

    int mask;
    public float maxDistance;

    public bool facePlayer;
    public string name;
    [TextArea]
    public string message;
    public MyColor color;

    private bool interactable;

    private void Start()
    {
        startPos = transform.rotation;
        mask = ~LayerMask.GetMask("Player");
        player = GameObject.Find("Player").transform;
        camera = GameObject.Find("Main Camera").transform;
    }

    private void Update()
    {
        if (Physics.Raycast(camera.position, camera.forward, out RaycastHit hit, maxDistance, mask))
        {
            if (hit.collider.gameObject == this.gameObject)
            {
                Highlight();
            }
            else
                DeHighlight();
        }
        else
            DeHighlight();

        if (facePlayer)
            FacePlayer();

        if (Input.GetKeyDown(KeyCode.E) && interactable)
            Interact();
    }

    private void FacePlayer()
    {
        Vector3 targetPosition = player.position;
        targetPosition.y = transform.position.y;

        transform.LookAt(targetPosition);
    }

    private void Highlight()
    {
        GetComponent<Outline>().enabled = true;
        facePlayer = true;
        interactable = true;
    }

    private void DeHighlight()
    {
        GetComponent<Outline>().enabled = false;
        facePlayer = false;
        transform.rotation = startPos;
        interactable = false;
    }

    private void Interact()
    {
        ChatManager.Instance.Tellraw(name, message, color);
    }
}
