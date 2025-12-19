using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveToItem : MonoBehaviour
{
    public static int coll = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void OnCollisionStay2D(Collision2D collision)
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        GameObject other = collision.gameObject;
        if (other.name == "Portal")
        {
            SceneManager.LoadScene("Item");
            Debug.Log("111");
        }
        else if (other.name == "Portal (1)")
        {
            SceneManager.LoadScene("Monster");
            Debug.Log("222");
        }
        else if (other.tag == "House")
        {
            coll = 1;
        }
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        GameObject other = collision.gameObject;
        if (other.tag == "House")
            coll = 0;
    }
}
