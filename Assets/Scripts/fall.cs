using UnityEngine;

public class fall : MonoBehaviour
{
    private BoxCollider2D bcP;
    private BoxCollider2D bcC;
    void Awake()
    {
        GameObject parent = this.transform.parent.gameObject;
        bcP = parent.GetComponent<BoxCollider2D>();
        bcC = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        Debug.Log($"parent:{bcP.isTrigger}, child:{bcC.isTrigger}");
        if(this.transform.parent.transform.position.y >= -1.45f)
        {
            bcP.isTrigger = false;
            bcC.isTrigger = false;
        }
    }

    void OnCollisionStay2D(Collision2D other)
    {
        if(other.gameObject.name == "hole(Clone)")
        {
            bcP.isTrigger = true;
            bcC.isTrigger = true;
        }
        else if(other.gameObject.name == "ground")
        {
            bcP.isTrigger = false;
            bcC.isTrigger = false;
        }
    }
}
