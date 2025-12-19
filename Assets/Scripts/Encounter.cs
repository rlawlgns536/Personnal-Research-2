using UnityEngine;
using UnityEngine.SceneManagement;

public class Encounter : MonoBehaviour
{
    public static int type = 0; //1 == 잡몹, 2 == 중간보스, 3 == 최종보스
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Enemy_Jap")
        {
            type = 1;
            SceneManager.LoadScene("JeonTu");
        }
        if (other.gameObject.tag == "Enemy_middleboss")
        {
            type = 2;
            SceneManager.LoadScene("JeonTu");
        }
        if (other.gameObject.tag == "Enemy_FinalBoss")
        {
            type = 3;
            SceneManager.LoadScene("JeonTu");
        }
    }
}
