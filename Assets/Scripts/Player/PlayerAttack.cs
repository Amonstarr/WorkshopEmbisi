using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    public int attackDamage = 1;
    public float attackRange = 0.8f;
    public float attackCooldown = 0.4f;

    [Header("References")]
    public Transform attackPoint;
    public LayerMask enemyLayers;

    private Animator anim;
    private float nextAttackTime = 0f;

    void Awake()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        // Abaikan input saat game sedang pause
        if (Time.timeScale == 0f) return;

        if (Time.time >= nextAttackTime && Input.GetMouseButtonDown(0))
        {
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
    }

    void Attack()
    {
        if (anim != null)
            anim.SetTrigger("Attack");

        if (SoundManager.instance != null && SoundManager.instance.attackSound != null)
            SoundManager.instance.PlaySound(SoundManager.instance.attackSound);
    }

    // Dipanggil oleh Animation Event pada frame tebasan di Attack.anim
    public void DealDamage()
    {
        if (attackPoint == null) return;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(attackDamage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
