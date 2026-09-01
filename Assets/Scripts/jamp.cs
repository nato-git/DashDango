using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class jamp : MonoBehaviour
{
    private float time;
    public float speed = 10.0f;
    private bool flag = false;
    private Rigidbody2D rb;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        if(flag && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            StartCoroutine(Jump());
        }
        if(this.transform.position.x < -5.5)
        {
            if(this.transform.position.x < -10 || this.transform.position.y < -7)
            {
                SceneManager.LoadScene("gameover");
            }
            this.transform.position += new Vector3(3.0f*Time.deltaTime, 0f, 0f); 
        }
        else if(this.transform.position.x > -4.5)
        {
            this.transform.position -= new Vector3(3.0f*Time.deltaTime, 0f, 0f);
        }
        if(this.transform.position.y < -7)
        {
            SceneManager.LoadScene("gameover");
        }

        this.transform.rotation = new Quaternion(0f, 0f, 0f, 0f);
    }
    void OnCollisionStay2D(Collision2D other)
    {
        if(other.gameObject.name != "hole(Clone)"){
            flag = true;
            rb.gravityScale = 1f;
        }
    }

    IEnumerator Jump()
    {
        time = 0f;
        while (time<1f){
            flag = false;
            rb.gravityScale = 0f;
            time += Time.deltaTime;
            Vector3 moving = new Vector3(0f, Time.deltaTime*speed, 0f);
            this.transform.position += moving;
            yield return null;
        }
        rb.gravityScale = 0.5f;
        yield break;
    }
}
