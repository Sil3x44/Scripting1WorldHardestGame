using UnityEngine;

public class SpawnerBehavior : MonoBehaviour
{
    [SerializeField] private GameObject babyTrapPrefab;
    [SerializeField] private Vector3 shootingDirection;
    [SerializeField] private float shotSpeed;

    [SerializeField] private float shotCooldown;
    private float reloadTimer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        SpawnBabyTrap();
        BabyTrapMovement();
    }

    private void SpawnBabyTrap()
    {
        reloadTimer += Time.deltaTime;
        if (reloadTimer >= shotCooldown)
        {
            Instantiate(babyTrapPrefab, transform.position, Quaternion.identity);
            reloadTimer = 0;
        }
    }

    private void BabyTrapMovement()
    {
        babyTrapPrefab.transform.Translate(shootingDirection.normalized * (shotSpeed * Time.deltaTime), Space.World); ;
    }
}
