using System.Collections;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public sealed class MafiaBoss : MonoBehaviour
{
    [SerializeField] private Sprite[] idle, shoot, summon, emergence;
    [SerializeField] private Sprite bullet;
    [SerializeField] private FireMonsterAI monsterPrefab;
    [SerializeField] private PlayerHealth player;
    [SerializeField] private LevelFinish finish;
    [SerializeField, Min(1)] private int maxHealth = 120;
    [SerializeField, Min(1)] private int waterDamage = 10;
    [SerializeField, Min(0)] private float shotDamage = 12;
    [SerializeField, Min(0.1f)] private float shotInterval = 2.5f;
    [SerializeField, Min(0)] private float summonDelay = 5;
    [SerializeField] private Transform healthFill;

    [Header("Suara Mafia")]
    [Tooltip("Gunakan AudioSource di luar hierarki Mafia agar suara kalah tidak terputus.")]
    [SerializeField] private AudioSource voice;
    [SerializeField] private AudioClip idleLaugh;
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip deathSound;
    [SerializeField, Min(2f)] private float laughInterval = 8f;

    private FireMonsterAI monster;
    [SerializeField] private SpriteRenderer body;
    public bool IsDefeated { get; private set; }
    private Collider2D target;
    private int ground, health;
    private int summonsMade;
    private float nextShot, spawnAt, flashUntil;
    private bool engaged, summoning, shooting;
    private float nextLaugh;
    private const int MaxSummons = 5;
    private const float CastTime = 1f;
    private const float ShotTime = 0.85f;

    private void Awake()
    {
        target = player.GetComponent<Collider2D>();
        ground = LayerMask.GetMask("Ground");
        health = maxHealth;
    }

    private void Update()
    {
        if (Time.timeScale == 0 || PlayerHealth.IsDead) return;
        float now = Time.time;
        Vector2 delta = target.bounds.center - transform.position;
        bool visible = delta.sqrMagnitude < 36 &&
            !Physics2D.Linecast(transform.position, target.bounds.center, ground);
        body.color = now < flashUntil ? new Color(1, .4f, .4f) : Color.white;
        body.flipX = delta.x > 0;
        body.sprite = idle[(int)(now * 12) % idle.Length];
        if (!engaged && visible)
        {
            engaged = true;
            spawnAt = now + CastTime;
            nextShot = spawnAt + .3f;
        }
        if (!engaged) return;
        if (!monster) UpdateAttack(now, visible);

        if (!voice || !idleLaugh) return;
        if (summoning || shooting)
        {
            if (voice.clip == idleLaugh && voice.isPlaying) voice.Stop();
            return;
        }
        if (visible && now >= nextLaugh && !voice.isPlaying)
        {
            PlayVoice(idleLaugh);
            nextLaugh = now + laughInterval;
        }
    }

    private void UpdateAttack(float now, bool visible)
    {
        bool canSummon = summonsMade < MaxSummons;
        if (canSummon && !summoning && now >= spawnAt - CastTime)
            StartCoroutine(Summon());
        if (summoning)
        {
            body.sprite = Frame(summon, 1 - (spawnAt - now) / CastTime);
            return;
        }
        if (visible && now >= nextShot && (!canSummon || now + ShotTime <= spawnAt - CastTime))
        {
            nextShot = now + shotInterval;
            StartCoroutine(Shoot());
        }
    }

    private static Sprite Frame(Sprite[] frames, float progress)
    {
        return frames[Mathf.Clamp((int)(progress * frames.Length), 0, frames.Length - 1)];
    }

    private IEnumerator Summon()
    {
        summoning = true;
        var effect = new GameObject("Summon Api").AddComponent<SpriteRenderer>();
        effect.transform.SetParent(transform, true);
        effect.transform.position = transform.position + new Vector3(-1.65f, .04f, 0);
        effect.transform.localScale = Vector3.one * .8f;
        effect.sortingOrder = body.sortingOrder + 1;
        while (Time.time < spawnAt)
        {
            effect.sprite = Frame(emergence, 1 - (spawnAt - Time.time) / CastTime);
            yield return null;
        }
        Destroy(effect.gameObject);
        monster = Instantiate(monsterPrefab, transform.position + new Vector3(-1.65f, -.54f, 0), Quaternion.identity);
        summonsMade++;
        monster.Defeated += ScheduleSummon;
        summoning = false;
    }

    private void ScheduleSummon()
    {
        monster.Defeated -= ScheduleSummon;
        Destroy(monster.gameObject, 1.5f);
        monster = null;
        spawnAt = Time.time + summonDelay;
    }

    private IEnumerator Shoot()
    {
        shooting = true;
        float start = Time.time;
        bool fired = false;
        while (Time.time - start < ShotTime)
        {
            float progress = (Time.time - start) / ShotTime;
            body.sprite = Frame(shoot, progress);
            if (!fired && progress >= .4f)
            {
                fired = true;
                Vector2 origin = transform.position + Vector3.up * .12f;
                Vector2 direction = ((Vector2)target.bounds.center - origin).normalized;
                StartCoroutine(Fly(origin, direction));
            }
            yield return null;
        }
        shooting = false;
    }

    private void PlayVoice(AudioClip clip)
    {
        if (!voice || !clip) return;
        voice.clip = clip;
        voice.Play();
    }

    private IEnumerator Fly(Vector2 position, Vector2 direction)
    {
        var shot = new GameObject("Peluru Mafia").AddComponent<SpriteRenderer>();
        shot.transform.SetParent(transform, true);
        shot.sprite = bullet;
        shot.sortingOrder = body.sortingOrder + 2;
        shot.transform.right = -direction;
        var hits = new RaycastHit2D[16];
        var filter = new ContactFilter2D { useTriggers = false };
        filter.SetLayerMask(ground | (1 << player.gameObject.layer));
        for (float distance = 0; !monster && distance < 9; distance += Time.deltaTime * 4)
        {
            float step = Time.deltaTime * 4;
            int count = Physics2D.CircleCast(position, .045f, direction, filter, hits, step);
            for (int i = 0; i < count; i++)
            {
                var hit = hits[i].collider;
                if (hit == target) player.TakeDamage(shotDamage);
                else if ((ground & (1 << hit.gameObject.layer)) == 0) continue;
                Destroy(shot.gameObject);
                yield break;
            }
            position += direction * step;
            shot.transform.position = position;
            yield return null;
        }
        Destroy(shot.gameObject);
    }

    public void ApplyWater()
    {
        if (health <= 0) return;
        health = Mathf.Max(0, health - waterDamage);
        flashUntil = Time.time + .14f;
        var bar = GetComponentInChildren<TargetHealthBar>();
        if (bar) bar.ShowHealth(health, maxHealth);
        else if (healthFill) healthFill.localScale = new Vector3((float)health / maxHealth, 1, 1);
        if (health > 0)
        {
            PlayVoice(hitSound);
            nextLaugh = Mathf.Max(nextLaugh, Time.time + 2f);
            return;
        }
        IsDefeated = true;
        PlayVoice(deathSound);
        if (monster)
        {
            monster.Defeated -= ScheduleSummon;
            Destroy(monster.gameObject);
        }
        finish.SelesaikanLevel();
        gameObject.SetActive(false);
    }
}
