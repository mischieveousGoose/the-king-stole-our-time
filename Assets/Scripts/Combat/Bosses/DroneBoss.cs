using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class DroneBoss : MonoBehaviour, Attackable
{
    enum State
    {
        Fleeing,
        Lasers,
        Barage,
        Deploying,
        Vulnerable
    }

    [Header("Health")]
    public float breakTimeReward;
    public float iFrames = 0.2f;
    float iFrameTimer;
    public float startProtection;
    public float startHealth;
    float curProtection;
    float curHealth;

    public Slider healthBar;
    public Slider protectionBar;

    [Header("Fleeing")]
    public float fleeingDuration;
    public float speed;
    public float fleeSpeedUpMultiplier = 1.5f;
    public float slowThreshold;
    public float slowMultiplier;

    [Header("Laser")]
    public float laserDuration;
    public GameObject laserPrefab;
    public float laserDamage;
    public float laserFrequency;
    float laserFrequencyTimer;

    [Header("Barage")]
    public float barageDuration;
    public int barageProjectiles;
    public GameObject barageProjectilePrefab;
    public float barageProjectileSpeed;
    public float barageProjectileFrequency;
    float barageProjectileFrequencyTimer;


    [Header("Deploying")]
    public float deployWaitTime;
    public float deployingDuration;
    public GameObject dronePrefab;
    public int dronesToDeploy;

    [Header("Vulnerable")]
    public float vulnerableDuration;

    Player playerTime;

    float stateTimer;
    Transform player;

    State state;


    [HideInInspector] public Queue<Transform> pointsQueue = new Queue<Transform>();

    Rigidbody2D rb;
    ComboManager comboManager;

    void Start()
    {
        comboManager = FindFirstObjectByType<ComboManager>();
        playerTime = FindFirstObjectByType<Player>();
        curProtection = startProtection;
        curHealth = startHealth;
        state = State.Fleeing;
        stateTimer = fleeingDuration;
        rb = GetComponent<Rigidbody2D>();
        player = FindFirstObjectByType<Player>().transform;
        if (player == null) Debug.LogError("Player not found in the scene.");
    }

    public void TakeDamage(float damage)
    {
        if (iFrameTimer > 0f) return;
        iFrameTimer = iFrames;
        if (state == State.Vulnerable)
        {
            curHealth -= damage;
            healthBar.value = curHealth / startHealth;
            if (curHealth <= 0)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            TemporarySpeedBoost(1.5f, 2f);
            curProtection -= damage;
            protectionBar.value = curProtection / startProtection;
            if (curProtection <= 0)
            {
                playerTime.AddTime(breakTimeReward);
                comboManager.GainPopup(breakTimeReward, transform.position);
                ChangeState(State.Vulnerable);
            }
        }


    }

    void Update()
    {
        iFrameTimer -= Time.deltaTime;
        tempBoostTimer -= Time.deltaTime;
        if (state != State.Vulnerable) FollowPath();
        stateTimer -= Time.deltaTime;

        switch (state)
        {
            case State.Fleeing:
                Fleeing();
                break;
            case State.Lasers:
                Lasers();
                break;
            case State.Barage:
                Barage();
                break;
            case State.Deploying:
                Deploying();
                break;
            case State.Vulnerable:
                Vulnerable();
                break;
        }
    }


    void Fleeing()
    {
        if (stateTimer <= 0)
        {
            ChangeState();
        }
    }

    void Lasers()
    {
        laserFrequencyTimer -= Time.deltaTime;
        if (laserFrequencyTimer <= 0)
        {
            laserFrequencyTimer = laserFrequency;
            GameObject laser = Instantiate(laserPrefab, transform.position, Quaternion.identity);
            if (laser == null) Debug.LogError("Laser prefab does not have a Laser component attached.");
            else
                laser.GetComponent<Laser>().InitialiseLaser(transform, (Vector2)(player.position - transform.position), laserDamage);

            Debug.Log("Laser fired at player position: " + player.position);
        }

        if (stateTimer < 0)
        {
            ChangeState();
        }
    }


    void Barage()
    {
        barageProjectileFrequencyTimer -= Time.deltaTime;
        if (barageProjectileFrequencyTimer <= 0)
        {
            barageProjectileFrequencyTimer = barageProjectileFrequency;
            SpawnBarageProjectile();
        }

        if (stateTimer < 0)
        {
            ChangeState();
        }
    }

    void SpawnBarageProjectile()
    {
        float rotIncrement = 360f / barageProjectiles;
        float rot = 0;
        for (int i = 0; i < barageProjectiles; i++)
        {
            Vector2 rotVector = new Vector2(Mathf.Cos(rot * Mathf.Deg2Rad), Mathf.Sin(rot * Mathf.Deg2Rad));
            GameObject proj = Instantiate(barageProjectilePrefab, transform.position, Quaternion.identity);
            proj.GetComponent<Rigidbody2D>().linearVelocity = rotVector * barageProjectileSpeed;
            rot += rotIncrement;
        }
    }

    bool hasDeployed = false;
    void Deploying()
    {
        if (stateTimer <= deployWaitTime && !hasDeployed)
        {
            for (int i = 0; i < dronesToDeploy; i++)
            {
                hasDeployed = true;
                Instantiate(dronePrefab, transform.position, Quaternion.identity);
            }
        }

        if (stateTimer < 0)
        {
            hasDeployed = false;
            ChangeState();
        }
    }

    void Vulnerable()
    {
        rb.linearVelocity = Vector2.zero;
        if (stateTimer < 0)
        {
            curProtection = startProtection;
            protectionBar.value = 1;
            ChangeState();
        }
    }

    void OnEnable()
    {
        FindFirstObjectByType<LevelSpawner>().OnRoomSpawned += OnRoomSpawned;
    }

    void OnDisable()
    {
        FindFirstObjectByType<LevelSpawner>().OnRoomSpawned -= OnRoomSpawned;
    }

    public void OnRoomSpawned(GameObject room)
    {
        foreach (Transform child in room.transform.Find("Path"))
        {
            pointsQueue.Enqueue(child);
        }
    }

    void FollowPath()
    {
        Transform nextPoint = pointsQueue.Peek();

        float bossPointDistance = Vector2.Distance(transform.position, nextPoint.position);
        float playerPointDistance = Vector2.Distance(player.position, nextPoint.position);
        float bossPlayerDistance = Vector2.Distance(transform.position, player.position);
        float curSpeed = speed;

        if (tempBoostTimer > 0f)
        {
            curSpeed *= tempBoostMultiplier;
        }

        if (playerPointDistance < bossPointDistance)
        {
            curSpeed *= fleeSpeedUpMultiplier;
        }

        if (bossPlayerDistance > slowThreshold)
        {
            curSpeed *= slowMultiplier;
        }
        rb.linearVelocity = (nextPoint.position - transform.position).normalized * curSpeed;

        if (bossPointDistance < 0.5f)
        {
            pointsQueue.Dequeue();
        }
    }

    void ChangeState(State? newState = null)
    {
        if (newState == null)
        {
            state = (State)Random.Range(0, 4);
        }
        else
        {
            state = newState.Value;
        }

        Debug.Log("State changed to: " + state.HumanName());
        switch (state)
        {
            case State.Fleeing:
                stateTimer = fleeingDuration;
                break;
            case State.Lasers:
                stateTimer = laserDuration;
                laserFrequencyTimer = 0;
                break;
            case State.Barage:
                stateTimer = barageDuration;
                break;
            case State.Deploying:
                stateTimer = deployingDuration + deployWaitTime;
                break;
            case State.Vulnerable:
                stateTimer = vulnerableDuration;
                break;
        }
    }

    float tempBoostTimer = 0f;
    float tempBoostMultiplier = 1f;
    void TemporarySpeedBoost(float multiplier, float duration)
    {
        tempBoostMultiplier = multiplier;
        tempBoostTimer = duration;
    }



}

