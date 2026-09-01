using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class sliding : MonoBehaviour
{
    private bool flag = true;
    private float time = 0f;
    void Update()
    {
        if(flag && Keyboard.current.shiftKey.wasPressedThisFrame)
        {
            StartCoroutine(slide());
        }
    }

    IEnumerator slide()
    {
        time = 0f;
        while(time < 0.5f)
        {
            flag = false;
            time += Time.deltaTime;
            this.transform.localScale = new Vector3(5f, 1f, 5f);
            yield return null;
        }
        flag = true;
        this.transform.localScale = new Vector3(5f, 5f, 5f);
        yield break;
    }
}
