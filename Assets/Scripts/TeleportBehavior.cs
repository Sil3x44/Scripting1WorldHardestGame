using Unity.VisualScripting;
using UnityEngine;

public class TeleportBehavior : MonoBehaviour
{
    [SerializeField] private Transform teleportTo;
    private bool isTeleporting;
    private float teleportTimer;
    [SerializeField] private float teleportCooldown;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        
    }
    
}
