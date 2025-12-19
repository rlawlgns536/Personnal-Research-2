using UnityEngine;
using UnityEngine.SceneManagement;
public class Player : MonoBehaviour
{
    public float PlayerSpeed = 0.1f;
    private int w = 0;
    private int a = 0;
    private int s= 0;
    private int d = 0;
    public static int hp_default = 100;
    public static int hp_delta = 0;
    public static int hp_add = 9000;
    public static float hp_total = hp_default + hp_add;
    public static int mp_default = 100;
    public static int mp_delta = 0;
    public static int mp_add = 100;
    public static int mp_total = mp_default + mp_add;
    public static int attackpower_df = 250;
    public static int attackpower_add = 0;
    public static int attackpower_total = attackpower_df + attackpower_add;
    public static float atk_pure = attackpower_total;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp_total = hp_default + hp_add;
        attackpower_total = attackpower_df + attackpower_add;
        hp_total = hp_default;
        atk_pure = attackpower_total;
        hp_total += hp_add;

    }

    // Update is called once per frame
    void Update()
    {
        atk_pure = attackpower_total;
        Debug.Log(hp_total);
        if (hp_delta > 0)
        {
            hp_total -= hp_delta;
            Player.hp_delta = 0;
        }
        if (Input.GetKey(KeyCode.W) && a == 0 && s == 0 && d == 0)
        {
            transform.Translate(0f, PlayerSpeed, 0f);
            w = 1;
            
        }
        else if (Input.GetKeyUp(KeyCode.W))
        {
            w = 0;
            
        }
        else if (Input.GetKey(KeyCode.A) && w == 0 && s == 0 && d == 0)
        {
            transform.Translate(-PlayerSpeed, 0f, 0f);
            a = 1;
            
        }
        else if (Input.GetKeyUp(KeyCode.A))
        {
            a = 0;
            
        }
        else if (Input.GetKey(KeyCode.S) && a == 0 && w == 0 && d == 0)
        {
            transform.Translate(0f, -PlayerSpeed, 0f);
            s = 1;
            
        }
        else if (Input.GetKeyUp(KeyCode.S))
        {
            s = 0;
            
        }
        else if (Input.GetKey(KeyCode.D) && a == 0 && s == 0 && w == 0)
        {
            transform.Translate(PlayerSpeed, 0f, 0f);
            d = 1;
            
        }
        else if (Input.GetKeyUp(KeyCode.D))
        {
            d = 0;
            
        }
        if (hp_total <= 0)
        {
            hp_delta = 0;
            SceneManager.LoadScene("Start");
        }
        
        
    }
}
