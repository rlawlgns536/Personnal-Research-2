using UnityEngine;
using UnityEngine.SceneManagement;

public class BossMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.tag == "BossRoom")
        {
            SceneManager.LoadScene("BossRoom");
        }
    }
}
