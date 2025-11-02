using UnityEngine;

public class BabyTrapBehavior : MonoBehaviour
{
    [SerializeField] private float babyTrapSpeed;
    [SerializeField] private float babyTrapLifeTime;
    [SerializeField] private Vector3 babyTrapDirection;
    private float babyTrapTimer;

    void Start()
    {
        babyTrapSpeed = 5;
        babyTrapDirection = new Vector3(1, 0, 0);
    }
    void Update()
    {
        BabyTrapDestroy();
        BabyTrapMovement();
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }

    private void BabyTrapDestroy()
    {
        babyTrapTimer += Time.deltaTime;
        if (babyTrapTimer >= babyTrapLifeTime)
        {
            Destroy(gameObject);
        }
    }

    private void BabyTrapMovement()
    {
        transform.Translate(Vector3.forward  * (babyTrapSpeed * Time.deltaTime), Space.Self);
    }
}
