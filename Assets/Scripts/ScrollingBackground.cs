using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float backgroundSpeed;
    [SerializeField] private Renderer backgroundRenderer;

    private Vector2 backgroundMovementDirection;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        backgroundMovementDirection = new Vector3(0, -1).normalized;
    }
    // Update is called once per frame
    void Update()
    {
        backgroundRenderer.material.mainTextureOffset += backgroundMovementDirection * (backgroundSpeed * Time.deltaTime);
    }
}
