using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviour
{
    public NavMeshAgent enemy;
    public Transform player;
    private EnemyLife enemyLife;
    public float turnSpeed = 10f;
    void Start()
    {
        enemyLife = GetComponent<EnemyLife>();
        if (enemy == null) enemy = GetComponent<NavMeshAgent>();

        if (enemy != null)
        {
            enemy.updateRotation = false;
            enemyLife = GetComponent<EnemyLife>();
        }
    }
    void Update()
    {
        if (enemy == null || player == null) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        if (!enemyLife.isDead)
        {
            enemy.SetDestination(player.position);
        }
    }

}