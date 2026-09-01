using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
public class end : MonoBehaviour
{
    public Text text;
    void Awake()
    {
        text = text.GetComponent<Text>();
    }
    void Start()
    {
        text.text = $"{god.kca}kcal 消費";
        StartCoroutine(wait());
    }

    IEnumerator wait()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("start");
    }
}
