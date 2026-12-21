using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(Animator))]
public sealed class FireMonsterAI : MonoBehaviour
{
    [Header("Patroli dan pengejaran")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField, Min(0.1f)] private float patrolDistance = 2.5f;
    [SerializeField, Min(0f)] private float patrolSpeed = 1.15f;
    [SerializeField, Min(0f)] private float chaseSpeed = 3.25f;
    [SerializeField, Min(0.1f)] private float detectionRange = 4.5f;
    [SerializeField, Min(0.1f)] private float forgetRange = 6.5f;
    [SerializeField] private SpriteRenderer visual;
    [SerializeField] private bool spriteFacesRight;

    [Header("Serangan")]
    [SerializeField, Min(0.1f)] private float attackRange = 1.30f;
    [SerializeField, Min(0f)] private float attackDamage = 30f;
    [SerializeField, Min(0f)] private float attackCooldown = 0.8f;
    [SerializeField, Range(0f, 1f)] private float impactFrame = 0.5f;
    [SerializeField, Min(1)] private int waterHitsToDefeat = 3;

    [Header("Suara")]
    [SerializeField] private AudioSource effects;
    [SerializeField] private AudioClip idleSound;
    [SerializeField] private AudioClip attackSound;

    [Header("Peringatan dan pemadaman")]
    [SerializeField, Min(0.1f)] private float warningRange = 2.4f;
    [Tooltip("Posisi peringatan relatif ke pojok kanan atas Canvas. X negatif ke kiri dan Y negatif ke bawah.")]
    [SerializeField] private Vector2 warningPosition = new Vector2(-30f, -141f);
    [SerializeField, Min(0.1f)] private float defeatFadeDuration = 0.75f;
    [SerializeField, Min(0.1f)] private float victoryDuration = 2.7f;
    private bool defeated;
    public event System.Action Defeated;

    private static readonly int ChaseParameter = Animator.StringToHash("IsChasing");
    private static readonly int AttackParameter = Animator.StringToHash("Attack");
    private static readonly int AttackState = Animator.StringToHash("Base Layer.Attack");

    private Rigidbody2D body;
    private BoxCollider2D hitbox;
    private Animator animator;
    private PlayerHealth player;
    private Collider2D playerCollider;
    private Transform audioListener;
    private float homeX;
    private float attackStartedAt;
    private float nextAttackAt;
    private int patrolDirection = 1;
    private int facing = -1;
    private int waterHitsRemaining;
    private bool chasing;
    private bool attacking;
    private bool enteredAttack;
    private bool impactChecked;

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        hitbox = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        homeX = body.position.x;
        waterHitsRemaining = waterHitsToDefeat;
    }

    private void Start()
    {
        player = FindObjectOfType<PlayerHealth>();
        if (player)
        {
            playerCollider = player.GetComponent<Collider2D>();
            if (playerCollider) Physics2D.IgnoreCollision(hitbox, playerCollider);
        }

        var camera = Camera.main;
        if (camera) audioListener = camera.transform;
    }

    private void FixedUpdate()
    {
        if (defeated) return;

        if (attacking)
        {
            Move(0f);
            return;
        }

        float range = chasing ? Mathf.Max(detectionRange, forgetRange) : detectionRange;
        chasing = CanReachPlayer(range)
            && Mathf.Abs(player.transform.position.x - homeX) <= patrolDistance + forgetRange;

        if (!chasing)
        {
            Patrol();
            return;
        }

        int direction = player.transform.position.x >= body.position.x ? 1 : -1;
        Face(direction);

        if (CanReachPlayer(attackRange))
        {
            Move(0f);
            animator.SetBool(ChaseParameter, false);
            if (Time.time >= nextAttackAt) BeginAttack();
            else SetIdleSound(true);
            return;
        }

        bool hasPath = CanMove(direction);
        animator.SetBool(ChaseParameter, hasPath);
        SetIdleSound(!hasPath);
        Move(hasPath ? direction * chaseSpeed : 0f);
    }

    private void Patrol()
    {
        float fromHome = body.position.x - homeX;
        if (fromHome >= patrolDistance) patrolDirection = -1;
        else if (fromHome <= -patrolDistance) patrolDirection = 1;
        else if (!CanMove(patrolDirection)) patrolDirection = -patrolDirection;

        bool hasPath = CanMove(patrolDirection);
        if (hasPath) Face(patrolDirection);
        animator.SetBool(ChaseParameter, false);
        SetIdleSound(true);
        Move(hasPath ? patrolSpeed * patrolDirection : 0f);
    }

    private bool CanMove(int direction)
    {
        var bounds = hitbox.bounds;
        Vector2 forward = Vector2.right * direction;
        Vector2 side = (Vector2)bounds.center + forward * (bounds.extents.x + 0.08f);
        var edge = new Vector2(side.x, bounds.min.y + 0.18f);
        var wall = Physics2D.Raycast(bounds.center, forward, bounds.extents.x + 0.10f, groundLayer);
        var floor = Physics2D.Raycast(edge, Vector2.down, 0.42f, groundLayer);
        return !wall.collider && floor.collider;
    }

    private bool CanReachPlayer(float range)
    {
        if (!player || !player.isActiveAndEnabled || !playerCollider || PlayerHealth.IsDead) return false;

        Vector2 start = hitbox.bounds.center;
        Vector2 end = playerCollider.bounds.center;
        return (end - start).sqrMagnitude <= range * range
            && !Physics2D.Linecast(start, end, groundLayer).collider;
    }

    private void Move(float x)
    {
        body.velocity = new Vector2(x, body.velocity.y);
    }

    private void Face(int direction)
    {
        facing = direction;
        if (visual) visual.flipX = spriteFacesRight ? direction < 0 : direction > 0;
    }

    private void BeginAttack()
    {
        attacking = true;
        enteredAttack = false;
        impactChecked = false;
        attackStartedAt = Time.time;
        animator.SetTrigger(AttackParameter);
        if (effects)
        {
            effects.Stop();
            effects.loop = false;
            if (attackSound) effects.PlayOneShot(attackSound);
        }
    }

    private void Update()
    {
        if (defeated) return;
        UpdateProximityWarning();

        if (!attacking) return;

        var pose = animator.GetCurrentAnimatorStateInfo(0);
        if (pose.fullPathHash == AttackState)
        {
            enteredAttack = true;
            if (pose.normalizedTime >= impactFrame) CheckImpact();
            return;
        }

        if (!enteredAttack && Time.time - attackStartedAt < 0.25f) return;

        if (enteredAttack) CheckImpact();
        attacking = false;
        nextAttackAt = Time.time + attackCooldown;
    }

    private void CheckImpact()
    {
        if (impactChecked) return;
        impactChecked = true;
        if (CanReachPlayer(attackRange) && facing * (player.transform.position.x - body.position.x) >= -0.10f)
            player.TakeDamage(attackDamage);
    }

    private void SetIdleSound(bool playIdle)
    {
        if (!effects) return;
        if (playIdle && idleSound)
        {
            if (effects.loop && effects.isPlaying) return;

            effects.clip = idleSound;
            effects.loop = true;
            effects.Play();
        }
        else if (effects.loop)
        {
            effects.Stop();
            effects.loop = false;
        }
    }

    private void LateUpdate()
    {
        if (!effects || !audioListener) return;

        var position = effects.transform.position;
        position.z = audioListener.position.z;
        effects.transform.position = position;
    }

    public void ApplyWater()
    {
        if (waterHitsRemaining <= 0 || !isActiveAndEnabled) return;
        waterHitsRemaining--;
        var bar = GetComponentInChildren<TargetHealthBar>();
        if (bar) bar.ShowHealth(waterHitsRemaining, waterHitsToDefeat);
        if (waterHitsRemaining == 0) StartCoroutine(Defeat());
    }

    private IEnumerator Defeat()
    {
        defeated = true;
        Defeated?.Invoke();
        attacking = false;
        ClearWarning();
        ShowVictory();

        Vector3 smokePosition = hitbox.bounds.center;
        Move(0f);
        body.simulated = false;
        animator.enabled = false;
        if (effects) effects.Stop();
        PlayDefeatSmoke(smokePosition);

        if (visual)
        {
            Color initial = visual.color;
            float elapsed = 0f;
            while (elapsed < defeatFadeDuration)
            {
                elapsed += Time.deltaTime;
                Color faded = initial;
                faded.a = Mathf.Lerp(initial.a, 0f, elapsed / defeatFadeDuration);
                visual.color = faded;
                yield return null;
            }
        }

        gameObject.SetActive(false);
    }

    private void PlayDefeatSmoke(Vector3 position)
    {
        ParticleSystem smoke = null;
        foreach (var fire in FindObjectsOfType<FireHazard>(true))
        {
            if (fire.gameObject.scene != gameObject.scene || !fire.smokeEffect) continue;
            var original = fire.smokeEffect.GetComponent<ParticleSystem>();
            if (!original) continue;

            smoke = Instantiate(original, position, Quaternion.identity);
            smoke.gameObject.SetActive(true);
            break;
        }

        if (!smoke)
        {
            smoke = new GameObject("Asap Monster Api").AddComponent<ParticleSystem>();
            smoke.transform.position = position;
            smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var puff = smoke.main;
            puff.duration = 0.3f;
            puff.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.95f);
            puff.startSpeed = 0.5f;
            puff.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.24f);
            puff.startColor = new Color(0.43f, 0.39f, 0.36f, 0.5f);
            var shape = smoke.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;
            shape.rotation = new Vector3(-90f, 0f, 0f);
            var emission = smoke.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)12) });
            var shader = Shader.Find("Sprites/Default");
            if (shader)
            {
                var material = new Material(shader);
                smoke.GetComponent<ParticleSystemRenderer>().sharedMaterial = material;
                Destroy(material, 1.5f);
            }
        }

        smoke.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        smoke.name = "Asap Monster Api";
        smoke.transform.localScale = Vector3.one;
        var main = smoke.main;
        main.loop = false;
        main.stopAction = ParticleSystemStopAction.Destroy;
        if (visual)
        {
            var renderer = smoke.GetComponent<ParticleSystemRenderer>();
            renderer.sortingLayerID = visual.sortingLayerID;
            renderer.sortingOrder = visual.sortingOrder + 1;
        }
        smoke.Play();
    }

    private sealed class EncounterHud
    {
        public PauseMenu Owner;
        public GameObject Warning;
        public GameObject Victory;
        public Coroutine VictoryTimer;
        public readonly HashSet<FireMonsterAI> Nearby = new HashSet<FireMonsterAI>();
    }

    private static EncounterHud sharedHud;
    private EncounterHud encounterHud;

    private void UpdateProximityWarning()
    {
        if (!CanReachPlayer(warningRange))
        {
            ClearWarning();
            return;
        }

        var hud = GetHud();
        if (hud == null) return;

        hud.Nearby.Add(this);
        RefreshWarning(hud);
    }

    private void ClearWarning()
    {
        if (encounterHud == null || !encounterHud.Nearby.Remove(this)) return;
        RefreshWarning(encounterHud);
    }

    private static void RefreshWarning(EncounterHud hud)
    {
        if (!hud.Warning) return;

        FireMonsterAI nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (var monster in hud.Nearby)
        {
            if (!monster || !monster.player) continue;

            float distance = ((Vector2)(monster.transform.position - monster.player.transform.position)).sqrMagnitude;
            if (distance >= nearestDistance) continue;

            nearest = monster;
            nearestDistance = distance;
        }

        if (nearest)
            ((RectTransform)hud.Warning.transform).anchoredPosition = nearest.warningPosition;

        bool show = nearest != null;
        if (hud.Warning.activeSelf != show) hud.Warning.SetActive(show);
    }

    private void ShowVictory()
    {
        var hud = GetHud();
        if (hud == null) return;

        if (hud.VictoryTimer != null) hud.Owner.StopCoroutine(hud.VictoryTimer);
        hud.Victory.SetActive(true);
        hud.VictoryTimer = hud.Owner.StartCoroutine(HideVictory(hud, victoryDuration));
    }

    private static IEnumerator HideVictory(EncounterHud hud, float duration)
    {
        yield return new WaitForSeconds(duration);
        if (hud.Victory) hud.Victory.SetActive(false);
        hud.VictoryTimer = null;
    }

    private EncounterHud GetHud()
    {
        if (encounterHud != null && encounterHud.Owner) return encounterHud;
        if (sharedHud != null && sharedHud.Owner && sharedHud.Owner.gameObject.scene == gameObject.scene)
        {
            encounterHud = sharedHud;
            return encounterHud;
        }

        foreach (var owner in FindObjectsOfType<PauseMenu>())
        {
            if (owner.gameObject.scene != gameObject.scene) continue;

            Transform parent = owner.transform.Find("HUD Peringatan Damar");
            if (!parent) parent = owner.transform;
            var sample = owner.GetComponentInChildren<TMP_Text>(true);
            TMP_FontAsset font = sample ? sample.font : null;
            encounterHud = new EncounterHud
            {
                Owner = owner,
                Warning = CreateBanner(parent, "Peringatan Monster Api", "AWAS! MONSTER API DEKAT",
                    new Vector2(1f, 1f), warningPosition, new Vector2(470f, 65f),
                    new Color(0.52f, 0.07f, 0.08f, 0.94f), font),
                Victory = CreateBanner(parent, "Kemenangan Monster Api", "Kamu mengalahkan monster api!",
                    new Vector2(0.5f, 1f), new Vector2(0f, -369f), new Vector2(600f, 75f),
                    new Color(0.15f, 0.26f, 0.17f, 0.94f), font)
            };
            sharedHud = encounterHud;
            return encounterHud;
        }

        return null;
    }

    private static GameObject CreateBanner(Transform parent, string objectName, string message, Vector2 anchor,
        Vector2 position, Vector2 size, Color background, TMP_FontAsset font)
    {
        var panel = new GameObject(objectName, typeof(RectTransform), typeof(Image));
        panel.layer = parent.gameObject.layer;
        var rect = (RectTransform)panel.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        var image = panel.GetComponent<Image>();
        image.color = background;
        image.raycastTarget = false;

        var child = new GameObject("Pesan", typeof(RectTransform), typeof(TextMeshProUGUI));
        child.layer = panel.layer;
        var text = child.GetComponent<TextMeshProUGUI>();
        text.rectTransform.SetParent(rect, false);
        text.rectTransform.anchorMin = Vector2.zero;
        text.rectTransform.anchorMax = Vector2.one;
        text.rectTransform.offsetMin = new Vector2(12f, 6f);
        text.rectTransform.offsetMax = new Vector2(-12f, -6f);
        if (font)
        {
            text.font = font;
            text.fontSharedMaterial = font.material;
        }
        text.text = message;
        text.alignment = TextAlignmentOptions.Center;
        text.color = new Color(1f, 0.94f, 0.87f);
        text.enableAutoSizing = true;
        text.fontSizeMin = 18f;
        text.fontSizeMax = 27f;
        text.raycastTarget = false;
        panel.SetActive(false);
        return panel;
    }

    private void OnDisable()
    {
        ClearWarning();
        if (effects) effects.Stop();
    }
}
