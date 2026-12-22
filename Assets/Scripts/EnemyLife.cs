using UnityEngine;

public class EnemyLife : MonoBehaviour
{
    private EnemyFollow enemyFollow;
    private SpriteRenderer spriteRenderer;
    public Sprite aliveSprite;
    public Sprite deadSprite;
    public bool isDead = false;

    void Start()
    {
        enemyFollow = GetComponent<EnemyFollow>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.sprite = aliveSprite;
        isDead = false;
    }

    public void Death()
    {
        isDead = true;
        spriteRenderer.sprite = deadSprite;
        enemyFollow.enemy.isStopped = true;
    }
}
