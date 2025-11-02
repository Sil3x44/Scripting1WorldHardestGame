using UnityEngine;

public class SpiralBehavior : MonoBehaviour
{
    [SerializeField] float initialRotationSpeed;
    private float currentRotationSpeed;
    //[SerializeField] Vector3 rotationDirection;
    //[SerializeField] private float rotationDirectionModifier;
    
    
    [SerializeField] private int arrayIndex;
    [SerializeField] private Vector3[] rotationDirectionArray;
    [SerializeField] private float[] timeLoop;
    
    
    
    
    
    //[SerializeField] private float moveTime;
    //[SerializeField] private float stopTime;
    
    private float timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentRotationSpeed = initialRotationSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        SpiralRotation();
    }

    void SpiralRotation()
    {
        if (rotationDirectionArray.Length <= 1)
        {
            transform.Rotate(rotationDirectionArray[arrayIndex] * (currentRotationSpeed* Time.deltaTime), Space.World);
        }
        else
        {
            timer += Time.deltaTime;
            Debug.Log(timer);
            transform.Rotate(rotationDirectionArray[arrayIndex] * (currentRotationSpeed* Time.deltaTime), Space.World);
            if (timer >= timeLoop[arrayIndex])
            {
                if (arrayIndex % 2 == 0)
                {
                    arrayIndex++;
                    currentRotationSpeed = 0;
                    timer = 0;
                }
                else
                {
                    arrayIndex++;
                    currentRotationSpeed = initialRotationSpeed;
                    timer = 0;
                }
            }
        
            if (arrayIndex >= rotationDirectionArray.Length)
            {
                arrayIndex = 0;
            }
        }
    }
}
