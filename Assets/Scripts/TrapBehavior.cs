using UnityEngine;

public class TrapBehavior : MonoBehaviour
{
    [SerializeField] private float trapSpeed;
    [SerializeField] private int arrayIndex;
    [SerializeField] private Vector3[] directionArray;
    
    [SerializeField] private float[] timeLoop;
    
    //private Vector3 currentDirection;
    //private float currentTime;
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        TrapMovement();
    }
    
    void TrapMovement()
    {
        timer += Time.deltaTime;
        transform.Translate(directionArray[arrayIndex] * (trapSpeed * Time.deltaTime), Space.World);
        if (timer >= timeLoop[arrayIndex])
        {
            arrayIndex++;
            timer = 0;
        }

        if (arrayIndex >= directionArray.Length)
        {
            arrayIndex = 0;
        }
    }
}
