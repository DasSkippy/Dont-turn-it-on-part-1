using UnityEngine;

public class PrisonerBehavior : MonoBehaviour
{
    public Transform triggerTransform;
    public LayerMask playerLayer;

    private BoxCollider interactionBox;

    private void Start()
    {
        interactionBox = triggerTransform.GetComponent<BoxCollider>();
    }

    private void Update()
    {
        bool playerInside = Physics.CheckBox(
            interactionBox.bounds.center,
            interactionBox.bounds.extents,
            interactionBox.transform.rotation,
            playerLayer
        );

        if (playerInside)
        {
            Debug.Log("Player is inside!");
        }
    }
}
