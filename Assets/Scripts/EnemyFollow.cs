using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviour
{
    public NavMeshAgent enemy;
    public GameObject player;
    private EnemyLife enemyLife;
    private PlayerHp playerHp;
    public float turnSpeed = 10f;
    public float damage = 1f;
    public float attackCooldown = 1f;
    private bool canDamage = true;
    void Start()
    {
        enemyLife = GetComponent<EnemyLife>();
        if (enemy == null) enemy = GetComponent<NavMeshAgent>();

        if (enemy != null)
        {
            enemy.updateRotation = false;
            enemyLife = GetComponent<EnemyLife>();
        }

        if (player != null)
        {
            playerHp = player.GetComponent<PlayerHp>();
        }
    }
    void Update()
    {
        if (enemy == null || player == null) return;

        Vector3 direction = player.transform.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        if (!enemyLife.isDead)
        {
            enemy.SetDestination(player.transform.position);

            float attackDistance = Vector3.Distance(transform.position, player.transform.position);

            if (enemy.destination != null
                && attackDistance <= enemy.stoppingDistance
                && canDamage
                && playerHp.currentHp > 0)
            {
                StartCoroutine(DamagePlayer());
                canDamage = false;
            }
        }
    }

    private IEnumerator DamagePlayer()
    {
        playerHp.TakeDamage(damage);
        yield return new WaitForSeconds(attackCooldown);
        canDamage = true;
    }

}