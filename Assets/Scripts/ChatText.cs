using UnityEngine;
using System.Collections;

public class ChatText : MonoBehaviour
{
    public float time;

    private void Start()
    {
        StartCoroutine(LifeTime());
    }

    private IEnumerator LifeTime()
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
    }
}
