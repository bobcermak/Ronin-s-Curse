using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Zdraví a Efekty")]
    public int maxHealth = 20;
    public int currentHealth = 20;
    public GameObject deathParticlePrefab;
    public Color hitColor = Color.red;
    private Color originalColor;
    [Header("Nastavení pohybu")]
    public float moveSpeed = 5f;
    private Vector2 movementInput;
    private Vector2 lastDirection = Vector2.down;
    [Header("Nastavení útoku")]
    public GameObject knifeObject;
    public Vector2 offsetRight = new Vector2(0.8f, 0f);
    public Vector2 offsetLeft = new Vector2(-0.8f, 0f);
    public Vector2 offsetUp = new Vector2(0f, 0.8f);
    public Vector2 offsetDown = new Vector2(0f, -0.8f);
    private bool isAttacking = false;
    [Header("Obrázky útoku")]
    public Sprite stabUp;
    public Sprite stabDown;
    public Sprite stabLeft;
    public Sprite stabRight;
    [Header("UI a Sběr")]
    public int coinCount = 0;
    private int coinsAtLevelStart;
    public TextMeshProUGUI coinText;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI playerNameText;
    public GameUIManager uiManager;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Sprite defaultSprite;
    private string currentPlayerName;
    [Header("Zvuky")]
    public AudioClip stabClip; 
    public AudioClip coinClip; 
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        currentPlayerName = SaveManager.LoadLastPlayerName();
        if (playerNameText != null) playerNameText.text = currentPlayerName;
        coinsAtLevelStart = SaveManager.LoadCoins(currentPlayerName);
        coinCount = coinsAtLevelStart;
        maxHealth = SaveManager.LoadMaxHP(currentPlayerName);
        currentHealth = SaveManager.LoadCurrentHP(currentPlayerName, maxHealth);
        if (currentHealth <= 0)
        {
            if (uiManager != null) uiManager.TriggerGameOver();
            gameObject.SetActive(false); 
            return; 
        }
        if (SaveManager.HasSavedPosition(currentPlayerName))
        {
            float savedX = SaveManager.LoadPosX(currentPlayerName, transform.position.x);
            float savedY = SaveManager.LoadPosY(currentPlayerName, transform.position.y);
            transform.position = new Vector3(savedX, savedY, transform.position.z);
        }
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        defaultSprite = spriteRenderer.sprite;
        originalColor = spriteRenderer.color;
        if (knifeObject != null) knifeObject.SetActive(false);
        UpdateCoinUI();
        UpdateHealthUI();
        InvokeRepeating(nameof(LoseHealthOverTime), 3f, 3f);
    }
    void Update()
    {
        if (!isAttacking) UpdateAnimations();
    }
    void FixedUpdate()
    {
        if (isAttacking)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            rb.linearVelocity = movementInput * moveSpeed;
            if (movementInput.magnitude > 0.1f) SaveManager.SavePosition(currentPlayerName, transform.position.x, transform.position.y);
        }
    }
    public void AddHealth(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        UpdateHealthUI();
        SaveManager.SaveData(coinCount, maxHealth, currentHealth, currentPlayerName);
    }
    public void AddCoin(int amount, string coinID)
    {
        if (coinClip != null && audioSource != null) audioSource.PlayOneShot(coinClip);
        coinCount += amount;
        SaveManager.MarkCoinAsCollected(currentPlayerName, coinID);
        SaveManager.SaveData(coinCount, maxHealth, currentHealth, currentPlayerName);
        UpdateCoinUI();
        if (coinCount >= 20) if (uiManager != null) uiManager.TriggerVictory();
    }
    public void TakeDamage(int damage, bool isEnemyHit = true)
    {
        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;
        UpdateHealthUI();
        SaveManager.SaveData(coinCount, maxHealth, currentHealth, currentPlayerName);
        if (currentHealth <= 0) Die();
        else if (isEnemyHit)
        {
            spriteRenderer.color = hitColor;
            Invoke(nameof(ResetColor), 0.15f);
        }
    }
    void Die()
    {
        if (deathParticlePrefab != null) Instantiate(deathParticlePrefab, transform.position, Quaternion.identity);
        if (uiManager != null) uiManager.TriggerGameOver();
        gameObject.SetActive(false);
    }
    public void ResetStatsForRestart()
    {
        currentHealth = 20; 
        maxHealth = 20;
        coinCount = 0;
        SaveManager.SaveData(coinCount, maxHealth, currentHealth, currentPlayerName);
        PlayerPrefs.DeleteKey(currentPlayerName + "_PosX");
        PlayerPrefs.DeleteKey(currentPlayerName + "_PosY");
        PlayerPrefs.Save(); 
        UpdateCoinUI();
        UpdateHealthUI();
    }
    void OnAttack() { if (!isAttacking) Attack(); }
    void Attack()
    {
        if (stabClip != null && audioSource != null) audioSource.PlayOneShot(stabClip); 
        isAttacking = true;
        animator.enabled = false;
        if (lastDirection.x > 0) spriteRenderer.sprite = stabRight;
        else if (lastDirection.x < 0) spriteRenderer.sprite = stabLeft;
        else if (lastDirection.y > 0) spriteRenderer.sprite = stabUp;
        else if (lastDirection.y < 0) spriteRenderer.sprite = stabDown;
        if (knifeObject != null)
        {
            knifeObject.SetActive(true);
            if (lastDirection.x > 0) { knifeObject.transform.localPosition = offsetRight; knifeObject.transform.localRotation = Quaternion.Euler(0, 0, 90f); }
            else if (lastDirection.x < 0) { knifeObject.transform.localPosition = offsetLeft; knifeObject.transform.localRotation = Quaternion.Euler(0, 0, -90f); }
            else if (lastDirection.y > 0) { knifeObject.transform.localPosition = offsetUp; knifeObject.transform.localRotation = Quaternion.Euler(0, 0, 180f); }
            else if (lastDirection.y < 0) { knifeObject.transform.localPosition = offsetDown; knifeObject.transform.localRotation = Quaternion.Euler(0, 0, 0f); }
        }
        Invoke(nameof(EndAttack), 0.2f);
    }
    void EndAttack()
    {
        isAttacking = false;
        if (knifeObject != null) knifeObject.SetActive(false);
        animator.enabled = true;
        spriteRenderer.sprite = defaultSprite;
    }
    void OnMove(InputValue value)
    {
        movementInput = value.Get<Vector2>();
        if (movementInput.magnitude > 0)
        {
            if (Mathf.Abs(movementInput.x) > Mathf.Abs(movementInput.y)) lastDirection = new Vector2(Mathf.Sign(movementInput.x), 0);
            else lastDirection = new Vector2(0, Mathf.Sign(movementInput.y));
        }
    }
    void UpdateAnimations()
    {
        bool isMoving = movementInput.magnitude > 0;
        animator.enabled = isMoving;
        if (isMoving)
        {
            animator.SetBool("isRunningRight", movementInput.x > 0);
            animator.SetBool("isRunningLeft", movementInput.x < 0);
            animator.SetBool("isRunningUp", movementInput.y > 0);
            animator.SetBool("isRunningDown", movementInput.y < 0);
        }
        else spriteRenderer.sprite = defaultSprite;
    }
    void UpdateCoinUI() { if (coinText != null) coinText.text = coinCount.ToString(); }
    void UpdateHealthUI() { if (healthText != null) healthText.text = currentHealth.ToString(); }
    void ResetColor() { spriteRenderer.color = originalColor; }
    void LoseHealthOverTime() { if (currentHealth > 0) TakeDamage(1, false); }
}