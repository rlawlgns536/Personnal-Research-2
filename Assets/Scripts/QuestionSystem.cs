using UnityEngine;
using System.Collections.Generic;
using TMPro;
//2시간의 사투끝에 승리하였다!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
public class QuestionSystem : MonoBehaviour
{
    public TMP_Text tmp;
    List<string> List1 = new List<string>();
    List<string> List2 = new List<string>(); //영단어 비워놓기
    List<string> List3 = new List<string>(); //뜻 비워놓기
    List<string> List4 = new List<string>(); //2번 목표 담긴 리스트
    List<string> List5 = new List<string>(); //3번 목표 담긴 리스트
    int num = 0;
    int length = 0;
    int num2 = 0;
    int num3 = 0;
    private int type = 0;
    int qnum = 0;
    public static string A = "";  
    List<string> Q = new List<string>();
    string Q1 = "";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        List1 = new List<string>(InputSystem.content.Split(','));
        num = List1.Count;
        length = Random.Range(num/5 + 1, num); //리스트 2길이 결정, 나머지는 전부 리스트 3에 들어갈거
        for (int i = 0; i < num / 5; i++)
        {
            List2.Add(List1[i]);

        }
        for (int k = num / 5; k < num * 2 / 5; k++)
        {
            List3.Add(List1[k]);
        }
        for (int j = num * 2 / 5; j < length; j++)
        {
            List2.Add(List1[j]);
        }
        for (int l = length; l < num; l++)
        {
            List3.Add(List1[l]);
        }
        num2 = List2.Count;
        num3 = List3.Count;
        for (int i = 0; i < num2; i++)
        {
            Q1 = List2[i];
            List4.Add(Q1.Split(":")[1]);
        }
        for (int i = 0; i < num3; i++)
        {
            Q1 = List3[i];
            List5.Add(Q1.Split(":")[0]);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Button_Target.question == true)
        {
            Q.Clear();
            Button_Target.target = false;
            type = Random.Range(0, 2);
            if (type == 0)
            {
                Button_Target.question = false;
                qnum = Random.Range(0, num2);
                Q.Add(List4[qnum]);
                Q.Add(List2[qnum].Split(":")[0]);
                A = Q[1];
                tmp.text = "Q: 다음의 영어 스펠링을 적으시오" + Q[0];
                Button_Target.q2 = true;

            }
            else if (type == 1)
            {
                Button_Target.question = false;
                qnum = Random.Range(0, num3);
                Q.Add(List5[qnum]);
                Q.Add(List3[qnum].Split(":")[1]);
                A = Q[1];
                tmp.text = "Q: 다음의 영어 뜻을 적으시오" + Q[0];
                Button_Target.q2 = true;

            }
        }
    }
}
