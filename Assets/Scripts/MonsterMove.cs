using UnityEngine;

public class MonsterMove : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject targetPosition;
    public float movespeed = 0.005f;

    void Update()
    {
        transform.position = Vector3.MoveTowards(gameObject.transform.position, targetPosition.transform.position, movespeed);
    }
}
