using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Light))]
public class FlickeringLight : MonoBehaviour
{
    [Header("Time Between Flicker Bursts")]
    [SerializeField] private float minWait = 3f;
    [SerializeField] private float maxWait = 10f;

    [Header("Flicker Burst")]
    [SerializeField] private int minFlickers = 2;
    [SerializeField] private int maxFlickers = 8;

    [Header("Flicker Speed")]
    [SerializeField] private float minOffTime = 0.03f;
    [SerializeField] private float maxOffTime = 0.12f;
    [SerializeField] private float minOnTime = 0.02f;
    [SerializeField] private float maxOnTime = 0.08f;

    [Header("Chance to Stay Off")]
    [Range(0f, 1f)]
    [SerializeField] private float stayOffChance = 0.15f;

    [SerializeField] private float maxStayOffTime = 2f;

    private Light lightSource;

    private void Awake()
    {
        lightSource = GetComponent<Light>();
    }

    private void Start()
    {
        StartCoroutine(FlickerRoutine());
    }

    private IEnumerator FlickerRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(minWait, maxWait));

            int flickers = Random.Range(minFlickers, maxFlickers + 1);

            for (int i = 0; i < flickers; i++)
            {
                lightSource.enabled = false;
                yield return new WaitForSeconds(Random.Range(minOffTime, maxOffTime));

                lightSource.enabled = true;
                yield return new WaitForSeconds(Random.Range(minOnTime, maxOnTime));
            }

            // Occasionally leave the light off for a while.
            if (Random.value < stayOffChance)
            {
                lightSource.enabled = false;
                yield return new WaitForSeconds(Random.Range(0.5f, maxStayOffTime));
                lightSource.enabled = true;
            }
        }
    }
}
