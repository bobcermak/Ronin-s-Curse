using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class Enemy : MonoBehaviour
{
    [Header("Zdraví a Efekty")]
    public int currentHealth = 3; 
    public GameObject deathParticlePrefab;
    public Color hitColor = Color.red;
    private Color originalColor;
    [Header("Nastavení pohybu")]
    public float minSpeed = 1.5f;
    public float maxSpeed = 3.5f;
    private float currentSpeed;
    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    [Header("Nastavení útoku")]
    public float attackRange = 1.2f;
    public float damageCooldown = 1f;
    private float lastDamageTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        currentSpeed = Random.Range(minSpeed, maxSpeed);
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            Collider2D enemyCollider = GetComponent<Collider2D>();
            Collider2D playerCollider = playerObj.GetComponent<Collider2D>();
            
            if (enemyCollider != null && playerCollider != null)
            {
                Physics2D.IgnoreCollision(enemyCollider, playerCollider);
            }
        }
    }
    void Update()
    {
        if (player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);
            if (distanceToPlayer <= attackRange)
            {
                if (Time.time >= lastDamageTime + damageCooldown)
                {
                    PlayerController playerScript = player.GetComponent<PlayerController>();
                    if (playerScript != null)
                    {
                        playerScript.TakeDamage(1, true);
                        lastDamageTime = Time.time;
                    }
                }
            }
        }
    }
    void FixedUpdate()
    {
        if (player != null)
        {
            Vector2 direction = (player.position - transform.position).normalized;
            rb.MovePosition(rb.position + direction * currentSpeed * Time.fixedDeltaTime);
            UpdateAnimations(direction);
        }
    }
    void UpdateAnimations(Vector2 direction)
    {
        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            animator.SetBool("isRunningRight", direction.x > 0);
            animator.SetBool("isRunningLeft", direction.x < 0);
            animator.SetBool("isRunningUp", false);
            animator.SetBool("isRunningDown", false);
        }
        else
        {
            animator.SetBool("isRunningRight", false);
            animator.SetBool("isRunningLeft", false);
            animator.SetBool("isRunningUp", direction.y > 0);
            animator.SetBool("isRunningDown", direction.y < 0);
        }
    }
    public void TakeHitFromNinja()
    {
        currentHealth--;
        if (currentHealth > 0)
        {
            spriteRenderer.color = hitColor;
            Invoke(nameof(ResetColor), 0.15f);
        }
        else
        {
            PlayerController playerScript = Object.FindFirstObjectByType<PlayerController>();
            if (playerScript != null) playerScript.AddHealth(5); 
            if (deathParticlePrefab != null) Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
            Destroy(gameObject); 
        }
    }
    void ResetColor()
    {
        if (spriteRenderer != null) spriteRenderer.color = originalColor;
    }
}