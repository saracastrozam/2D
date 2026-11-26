using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    // Básico
    public NavMeshAgent agent;
    public Transform player;
    public LayerMask playerLayer;

    // Estados
    public float sightRange, attackRange;


    private bool playerInSightRange, playerInAttackRange;

    // Patrullaje
    public Vector3 walkPoint;
    private bool walkPointSet;
    public float walkPointRange;


    private bool alreadyAttack;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.Find("Player").transform;

        // Configuración obligatoria para que NavMeshPlus funcione en 2D sin rotar el sprite
        agent.updateRotation = false;
        agent.updateUpAxis = false;

    }

    private void Update()
    {
        // Detección en 2D usando OverlapCircle
        playerInSightRange = Physics2D.OverlapCircle(transform.position, sightRange, playerLayer);
        playerInAttackRange = Physics2D.OverlapCircle(transform.position, attackRange, playerLayer);

        if (!playerInSightRange && !playerInAttackRange) { Patroling(); }
        if (playerInSightRange && !playerInAttackRange) { Chasing(); }
        if (playerInSightRange && playerInAttackRange) { Attack(); }
    }

    void Patroling()
    {
        if (!walkPointSet) { SearchPoint(); }
        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }

        Vector3 distanceWalkPosition = transform.position - walkPoint;

        if (distanceWalkPosition.magnitude < 1)
        {
            walkPointSet = false;

            
        }

    }

    void SearchPoint()
    {
        float randomX = Random.Range(-walkPointRange, walkPointRange);
        float randomY = Random.Range(-walkPointRange, walkPointRange);

       walkPoint = new Vector3(transform.position.x + randomX, transform.position.y + randomY, 0f);

 
        walkPointSet = true;
       
    }

    void Chasing()
    {
        // Reiniciamos el estado de patrullaje para que al perder de vista al jugador busque un punto nuevo
        walkPointSet = false;
 
            agent.SetDestination(player.position);
        MirarAlObjetivo2D(player.position);
       
    }


    void MirarAlObjetivo2D(Vector3 objetivo)
    {
        Vector2 direccion = (objetivo - transform.position).normalized;
        transform.up = direccion;
    }

    void Attack()
    {
        // Detiene al enemigo en su sitio
        agent.SetDestination(transform.position);
        MirarAlObjetivo2D(player.position);


        if (!alreadyAttack)
        {
            // Aquí va el código de ataque
            Debug.Log("Ataco en 2D");
            alreadyAttack = true;
            Invoke(nameof(ResetAttack), 5f);
        }
    }

 

    void ResetAttack()
    {
        alreadyAttack = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
