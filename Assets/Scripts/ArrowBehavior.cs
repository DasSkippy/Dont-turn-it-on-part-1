using UnityEngine;
using System.Collections;
using DTIO;

public class ArrowBehavior : MonoBehaviour, IInteractable
{
    public int turnState = 0;
    public int targetState;
    bool isTurning;
    public float turnDuration = 0.12f;
    private bool correct;

    private void Start()
    {
        CheckArrow();
    }

    public void OnInteract()
    {
        TurnArrow();
    }

    private void TurnArrow()
    {
        if (isTurning)
            return;

        turnState++;
        if (turnState == 8)
            turnState = 0;

        StartCoroutine(RotateArrow());
        CheckArrow();

    }

    private void CheckArrow()
    {
        if (turnState == targetState)
            ArrowCorrect();
        else if (turnState != targetState && correct)
            ArrowIncorrect();
    }

    private IEnumerator RotateArrow()
    {
        isTurning = true;

        Quaternion startRotation = transform.localRotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(0f, 45f, 0f);

        float elapsed = 0f;

        while (elapsed < turnDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / turnDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localRotation =
                Quaternion.Slerp(startRotation, targetRotation, t);

            yield return null;
        }

        transform.localRotation = targetRotation;

        isTurning = false;
    }

    private void ArrowCorrect()
    {
        correct = true;
        GameManager.Instance.correctArrows++;
        GameManager.Instance.CheckArrow();
    }

    private void ArrowIncorrect()
    {
        correct = false;
        GameManager.Instance.correctArrows--;
        GameManager.Instance.CheckArrow();
    }
}

