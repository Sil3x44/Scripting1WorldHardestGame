using UnityEngine;

public class SpiralBehavior : MonoBehaviour
{
    [SerializeField] float initialRotationSpeed;
    private float currentRotationSpeed;
    [SerializeField] Vector3 rotationDirection;
    [SerializeField] private float rotationDirectionModifier;
    
    [SerializeField] private float moveTime;
    [SerializeField] private float stopTime;
    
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
        timer += Time.deltaTime;
        Debug.Log(timer);
        transform.Rotate(rotationDirection * (currentRotationSpeed * Time.deltaTime), Space.World);
        if (timer >= moveTime)
        {
            currentRotationSpeed = 0;
        }
        
        if (timer >= stopTime)
        {
            Debug.Log("Me muevo");
            timer = 0;
            currentRotationSpeed = initialRotationSpeed;
            rotationDirectionModifier *= rotationDirectionModifier;
        }
    }
}
