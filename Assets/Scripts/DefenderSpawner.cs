using UnityEngine;

public class DefenderSpawn : MonoBehaviour
{
    public GameObject archer;
    public Transform spawnPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnArcher()
    {
        Instantiate(archer, spawnPoint.position, Quaternion.identity);
        Debug.Log("Archer");
    }
}
