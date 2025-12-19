using UnityEngine;

public class DontEnter : MonoBehaviour
{
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (MoveToItem.coll == 0)
        {
            transform.position = new Vector2(412.75f, -1000f);
            Debug.Log("충돌X");
        }
        else if (MoveToItem.coll == 1)
        {
            transform.position = new Vector2(412.75f, 100f);
            Debug.Log("충돌O");
        }
    }
}
