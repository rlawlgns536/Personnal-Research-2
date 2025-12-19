using UnityEngine;

public class AnimonControl : MonoBehaviour
{
    public int h = 0;
    public int v = 0;
    Animator anim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKey(KeyCode.W))
        {
            v = 1;
            h = 0;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            v = -1;
            h = 0;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            h = -1;
            v = 0;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            h = 1;
            v = 0;
        }
        else
        {
            h = 0;
            v = 0;
        }
        anim.SetInteger("hAxisRaw", h);
        anim.SetInteger("vAxisRaw", v);
    }
}
