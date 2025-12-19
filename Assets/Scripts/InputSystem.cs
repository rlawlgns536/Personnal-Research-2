using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class InputSystem : MonoBehaviour
{
    public TMP_InputField InputField;
    public static string content = "";
    private float timer = 0;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= 0.1f)
        {
            timer -= 0.1f;
            InputText();
        }
    }
    //¸¶¿ì½º
    public void InputText()
    {
        content = InputField.text;
    }
}