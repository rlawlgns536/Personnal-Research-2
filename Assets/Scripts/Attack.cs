using UnityEngine;

public class Attack : MonoBehaviour
{
    public static int tex = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(Enemy_middleboss.enemy_hp);
        Debug.Log(Enemy_Jap.enemy_hp);
        Debug.Log(Enemy_Finalboss.enemy_hp);
    }
    public void OnButtonClicked()
    {
        if (Button_Target.target == true)
        {
            GameObject enemy = GameObject.FindWithTag("Fighting");
            if (enemy.name == "Enemy")
            {
                Enemy_Jap.enemy_hp -= Player.attackpower_total;
                Debug.Log(Enemy_Jap.enemy_hp);
                Button_Target.target = false;
                tex = 1;
                Button_Target.turn += 1;
            }
            else if (enemy.name == "Enemy (2)")
            {
                Enemy_middleboss.enemy_hp -= Player.attackpower_total;
                Debug.Log(Enemy_middleboss.enemy_hp);
                Button_Target.target = false;
                tex = 1;
                Button_Target.turn += 1;
            }
            else if (enemy.name == "Enemy (1)")
            {
                Enemy_Finalboss.enemy_hp -= Player.attackpower_total;
                Debug.Log(Enemy_Finalboss.enemy_hp);
                Button_Target.target = false;
                tex = 1;
                Button_Target.turn += 1;
            }
        }
        else if (Button_Target.target == false)
        { 
            
        }
    }
}
