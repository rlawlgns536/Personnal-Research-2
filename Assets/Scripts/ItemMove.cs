using UnityEngine;

public class ItemMove : MonoBehaviour
{
    public static int nextnum = 0;
    public static int previousnum = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Previous_Page.previouspage == true && this.transform.position.x != 0)
        {
            transform.Translate(-18, 0, 0);
            previousnum += 1;
            Previous_Page.previouspage = false;
        }
        else if (Next_Page.nextpage == true && this.transform.position.x !=36)
        {
            transform.Translate(18, 0, 0);
            nextnum += 1;
            Next_Page.nextpage = false;
        }
    }
}
