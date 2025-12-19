using UnityEngine;

public class Player_JeonTu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameObject enemy = GameObject.FindWithTag("Fighting");
        if (enemy.name == "Enemy (2)")
        {
            transform.position = new Vector3(0, 0, 0);
        }
        else if (enemy.name == "Enemy (1)")
        {
            transform.position = new Vector3(-15, 0, 0);
        }
        else if (enemy.name == "Enemy")
        {
            transform.position = new Vector3(15, 0, 0);
        }
    }
}
