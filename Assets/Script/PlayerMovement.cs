using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.06f;
    public LayerMask groundLayer;

    [Header("Water Spray")]
    [SerializeField] private Sprite[] waterFrames;
    private const float SprayCooldown = 0.5f;
    private const string SprayState = "Base Layer.shoot";
    private readonly HashSet<FireHazard> watered = new HashSet<FireHazard>();
    private readonly HashSet<FireMonsterAI> wateredMonsters = new HashSet<FireMonsterAI>();
    private MafiaBoss wateredBoss;
    private readonly List<Collider2D> targets = new List<Collider2D>();
    private readonly RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private ContactFilter2D groundFilter;
    private Rigidbody2D rb;
    private SpriteRenderer body, water;
    private Animator animator;
    private float moveInput, nextSpray;
    private bool spraying;
    private bool waterStarted;

    public event System.Action WaterSprayed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        body = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        groundFilter.SetLayerMask(groundLayer);
        groundFilter.SetNormalAngle(35f, 145f);
        groundFilter.useTriggers = false;

        water = new GameObject("Water Spray").AddComponent<SpriteRenderer>();
        water.transform.SetParent(transform, false);
        water.sortingLayerID = body.sortingLayerID;
        water.sortingOrder = body.sortingOrder + 1;
    }

    void Update()
    {
        if (LevelIntroVideo.IsShowing) return;

        moveInput = Input.GetAxisRaw("Horizontal");
        if (!spraying && moveInput != 0)
            body.flipX = moveInput < 0;

        // Only surfaces under the feet count, excluding walls and tree triggers.
        bool grounded = rb.velocity.y <= 0.1f &&
            Physics2D.CircleCast((Vector2)groundCheck.position + Vector2.up * 0.13f,
                groundCheckRadius, Vector2.down, groundFilter, groundHits, 0.1f) > 0;

        if (grounded && Input.GetKeyDown(KeyCode.Space))
        {
            grounded = false;
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        if (spraying) return;
        if (Input.GetKeyDown(KeyCode.J) && TrySpray()) return;

        if (!grounded)
        {
            float phase = Mathf.InverseLerp(jumpForce, -jumpForce, rb.velocity.y);
            animator.Play("Base Layer.jump", 0, phase);
        }
        else
        {
            string target = moveInput == 0 ? "Base Layer.idle" : "Base Layer.walk";
            if (!animator.GetCurrentAnimatorStateInfo(0).IsName(target))
                animator.Play(target, 0, 0f);
        }
    }

    public bool TrySpray()
    {
        if (!isActiveAndEnabled || spraying || Time.time < nextSpray ||
            Time.timeScale == 0 || waterFrames == null || waterFrames.Length == 0)
            return false;

        spraying = true;
        waterStarted = false;
        watered.Clear();
        wateredMonsters.Clear();
        wateredBoss = null;
        animator.Play(SprayState, 0, 0f);
        return true;
    }

    void FixedUpdate()
    {
        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    void LateUpdate()
    {
        if (!spraying) return;

        // Read the pose after Animator has sampled the character this frame.
        var state = animator.GetCurrentAnimatorStateInfo(0);
        if (!state.IsName(SprayState) || state.normalizedTime >= 1f)
        {
            spraying = false;
            water.sprite = null;
            nextSpray = Time.time + SprayCooldown;
            return;
        }

        int frame = Mathf.FloorToInt(state.normalizedTime * waterFrames.Length);
        water.sprite = waterFrames[frame];
        float direction = body.flipX ? -1f : 1f;
        water.flipX = body.flipX;
        water.transform.localPosition = new Vector3(direction * 0.83f, -0.12f, 0);

        // Water first leaves the nozzle on frame 4 and breaks into droplets after 13.
        if (frame < 3 || frame > 12) return;
        if (!waterStarted)
        {
            waterStarted = true;
            WaterSprayed?.Invoke();
        }
        float reach = Mathf.Lerp(0.25f, 1.95f, (frame - 3) / 6f);
        Vector2 nozzle = transform.TransformPoint(direction * 0.42f, -0.12f, 0);
        Vector2 forward = Vector2.right * direction;
        var wall = Physics2D.Raycast(nozzle, forward, reach, groundLayer);
        if (wall) reach = wall.distance;
        if (reach <= 0f) return;

        var filter = new ContactFilter2D { useTriggers = true };
        Physics2D.OverlapBox(nozzle + forward * (reach * 0.5f),
            new Vector2(reach, 0.35f), 0, filter, targets);
        foreach (var target in targets)
        {
            var fire = target.GetComponentInParent<FireHazard>();
            if (fire && watered.Add(fire))
                fire.ApplyWater();

            var monster = target.GetComponentInParent<FireMonsterAI>();
            if (monster && wateredMonsters.Add(monster))
                monster.ApplyWater();

            var boss = target.GetComponent<MafiaBoss>();
            if (boss && boss != wateredBoss)
            {
                wateredBoss = boss;
                boss.ApplyWater();
            }
        }
    }

    void OnDisable()
    {
        spraying = false;
        if (water) water.sprite = null;
    }
}
