using UnityEngine;

public class create : MonoBehaviour
{
    float time = 0;
    float randTime = 0;
    public GameObject wall;
    private bool flag = true;
    public float speed = 3.0f;
    void Update()
    {
        if(randTime == 0)
        {
            randTime = Random.Range(1f, 3f);
        }
        time += Time.deltaTime;
        if(time > randTime)
        {
            GameObject obj = Instantiate(wall);
            obj.transform.position = this.transform.position;
            float objSizeX = Random.Range(0.8f, 2.5f);
            float objSizeY = Random.Range(0.8f, 2.5f);
            obj.transform.localScale = new Vector3(objSizeX, objSizeY, 1f);
            randTime = Random.Range(2f, 5f);
            time = 0;
        }
        if (flag)
        {
            this.transform.position += new Vector3(0f, speed*Time.deltaTime, 0f);
            if(this.transform.position.y > 3.5)
            {
                flag = !flag;
            }
        }
        else {
            this.transform.position -= new Vector3(0f, speed*Time.deltaTime, 0f);
            if(this.transform.position.y < -1.6)
            {
                flag = !flag;
            }
        }
    }
}
