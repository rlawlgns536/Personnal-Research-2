using UnityEngine;
using TMPro;
public class AnswerSystem : MonoBehaviour
{
    public TMP_InputField InputField;
    public string an = "";
    public static int Answer = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (Submit.sub == true)
        {
            Submit.sub = false;
            an = InputField.text;
            
            Button_Target.target = false;
            if (an.Trim() == QuestionSystem.A.Trim() && Button_Target.q2 == true)
            {
                Button_Target.target = true;
                Button_Target.q2 = false;
                Attack.tex = 0;
                Answer = 1;
            }
            else if (an.Trim() != QuestionSystem.A.Trim() && Button_Target.q2 == true)
            {
                Button_Target.target = false;
                Button_Target.q2 = false;
                Attack.tex = 0;
                Answer = 0;
            }
        }
        
        Debug.Log("Á¤´ä°ª: " + QuestionSystem.A);
    }
}
