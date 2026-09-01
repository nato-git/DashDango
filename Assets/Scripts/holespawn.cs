using UnityEngine;

public class holespawn : MonoBehaviour
{
    float time = 0;
    float randTime = 0;
    public GameObject hole;
    public float speed = 3.0f;
    void Update()
    {
        if(randTime == 0)
        {
            randTime = Random.Range(3f, 5f);
        }
        time += Time.deltaTime;
        if(time > randTime)
        {
            GameObject obj = Instantiate(hole);
            obj.transform.position = new Vector3(this.transform.position.x, -3.75f, -4f);
            float objSizeX = Random.Range(2.5f, 8f);
            obj.transform.localScale = new Vector3(objSizeX, 2.5f, 1f);
            randTime = Random.Range(3f, 8f);
            time = 0;
        }
    }
}
