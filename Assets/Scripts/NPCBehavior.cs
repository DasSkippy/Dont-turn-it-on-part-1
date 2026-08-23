using UnityEngine;

public class NPCBehavior : MonoBehaviour
{
    public Transform triggerTransform;
    public LayerMask playerLayer;
    private Transform player;

    private BoxCollider interactionBox;
    private bool initialTrigger;

    public bool facePlayer;
    public string name;
    [TextArea]
    public string message;
    public MyColor color;

    private void Start()
    {
        interactionBox = triggerTransform.GetComponent<BoxCollider>();
        player = GameObject.Find("Player").transform;
    }

    private void Update()
    {
        bool playerInside = Physics.CheckBox(
            interactionBox.bounds.center,
            interactionBox.bounds.extents,
            interactionBox.transform.rotation,
            playerLayer
        );

        if (playerInside && !initialTrigger)
        {
            ChatManager.Instance.Tellraw(name, message, color);
            initialTrigger = true;
        }

        if (facePlayer)
            FacePlayer();
    }

    private void FacePlayer()
    {
        transform.LookAt(player);
    }
}
