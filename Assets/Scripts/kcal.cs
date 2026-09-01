using UnityEngine;
using UnityEngine.UI;

public class kcal : MonoBehaviour
{
    public Text text;
    private float time = 0f;
    static public int kcl;
    void Start()
    {
        kcl = 0;
        text = text.GetComponent<Text>();
    }
    void Update()
    {
        time += Time.deltaTime;
        if(time >= 1f)
        {
            time -= 1f;
            kcl += 10;
        }
        text.text = $"消費カロリー {kcl}kcal";
    }
}
