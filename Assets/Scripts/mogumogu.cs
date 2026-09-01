using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.UI;

public class mogumogu : MonoBehaviour
{
    private bool flag = true;
    private bool flagE = false;
    private float time = 0f;
    public GameObject text;
    private Text textComponent;
    void Start()
    {
        text.SetActive(false);
        textComponent = text.GetComponent<Text>();
    }
    void Update()
    {
        if (flag && Keyboard.current.ctrlKey.wasPressedThisFrame)
        {
            text.SetActive(true);
            StartCoroutine(eat());
        }
    }
    IEnumerator eat()
    {
        flag = false;
        time = 0f;
        while(time < 10f)
        {
            time += Time.deltaTime;
            flagE = true;
            yield return null;
        }
        while(10f <= time && time < 40f)
        {
            textComponent.text = "チートデイ禁止期間中";
            time += Time.deltaTime;
            flagE = false;
            yield return null;
        }
        textComponent.text = "チートデイ発動中";
        text.SetActive(false);
        flag = true;
        yield break;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log(other.gameObject.name);
        if(other.gameObject.name == "wall(Clone)" && flagE)
        {
            other.gameObject.SetActive(false);
            Destroy(other.gameObject);
            kcal.kcl -= 100;
        }
    }
}
