using UnityEngine;

public class Button_Target : MonoBehaviour
{
    public static bool target = false;
    public static int turn = 0;
    public static bool question = false;
    public static bool q2 = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(turn);
    }
    public void OnButtonClicked()
    {
        turn += 1;
        question = true;
        q2 = false;
        target = false;
    }
}
