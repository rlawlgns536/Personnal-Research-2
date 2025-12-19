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
        GameObject enemy = GameObject.FindWithTag("Fighting");
        Debug.Log(enemy);
    }
    public void OnButtonClicked()
    {
        GameObject enemy = GameObject.FindWithTag("Fighting");
        if (Button_Target.target == true)
        {
            
            if (enemy.name == "Enemy")
            {
                Enemy_Jap.enemy_hp -= Player.attackpower_total;
                Debug.Log(Enemy_Jap.enemy_hp);
                Button_Target.target = false;
                tex = 1;
                Button_Target.turn += 1;
            }
            else if (enemy.name == "Enemy (1)")
            {
                Enemy_middleboss.enemy_hp -= Player.attackpower_total;
                Debug.Log(Enemy_middleboss.enemy_hp);
                Button_Target.target = false;
                tex = 1;
                Button_Target.turn += 1;
            }
            else if (enemy.name == "Enemy (2)")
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
