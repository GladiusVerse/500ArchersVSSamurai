using UnityEngine;

public class ArcherStateMachine : MonoBehaviour
{
    public ArcherState archerState;
    public float detectionRange = 6;
    public LayerMask enemyLayer;
    public DefenderMovement defenderMovement;
    public Bow bow;
    public SpriteRenderer bowSr;
    private DefenderController defenderAnimation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        archerState = ArcherState.Walking;
        bow.enabled = false;
        bowSr.enabled = false;
        defenderAnimation = GetComponent<DefenderController>();
    }

    // Update is called once per frame
    void Update()
    {
        if(archerState == ArcherState.Walking)
        {
            RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.right , detectionRange, enemyLayer);
            if(hit.collider != null)
            {
                archerState = ArcherState.Shooting;
                
            }
            
        }
        if(archerState == ArcherState.Shooting)
        {
            bow.enabled = true;
            bowSr.enabled = true;
            defenderMovement.enabled = false;
            defenderAnimation.DoShooting();
        }
    }
     
}

public enum ArcherState
{
    Idle,
    Walking,
    Shooting,
    Dead
}