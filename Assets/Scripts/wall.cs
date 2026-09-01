using UnityEngine;

public class wall : MonoBehaviour
{
    public float speed = 3.0f;
    // Update is called once per frame
    void Update()
    {
        Vector3 moving = new Vector3(-1*Time.deltaTime*speed, 0f, 0f);
        this.transform.position += moving;
        if(this.transform.position.x <= -15f)
        {
            Destroy(this.gameObject);
        }
    }
}
