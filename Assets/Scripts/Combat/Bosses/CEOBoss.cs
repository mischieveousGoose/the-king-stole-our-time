using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CEOBoss : MonoBehaviour
{
    enum State
    {
        Fleeing,
        Lasers,
        Saw,
        Deploying
    }

    [Header("Fleeing")]
    public float fleeingDuration;
    public float speed;

    [Header("Laser")]
    public float laserDuration;
    public GameObject laserPrefab;
    public float laserDamage;
    public float laserFrequency;
    float laserFrequencyTimer;

    [Header("Saw")]
    public float sawDuration;
    public GameObject sawObject;

    [Header("Deploying")]
    public float deployingDuration;
    public GameObject dronePrefab;
    public int dronesToDeploy;

    float stateTimer;
    Transform player;

    State state;


    [HideInInspector] public Queue<Transform> pointsQueue = new Queue<Transform>();

    Rigidbody2D rb;

    void Start()
    {
        sawObject.SetActive(false);
        rb = GetComponent<Rigidbody2D>();
        player = FindFirstObjectByType<Player>().transform;
        if (player == null) Debug.LogError("Player not found in the scene.");
    }

    void Update()
    {
        FollowPath();
        stateTimer -= Time.deltaTime;
        switch (state)
        {
            case State.Fleeing:
                Fleeing();
                break;
            case State.Lasers:
                Lasers();
                break;
            case State.Saw:
                Saw();
                break;
            case State.Deploying:
                Deploying();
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
                laser.GetComponent<Laser>().InitialiseLaser((Vector2)transform.position, (Vector2)(player.position - transform.position), laserDamage);

            Debug.Log("Laser fired at player position: " + player.position);
        }

        if (stateTimer < 0)
        {
            ChangeState();
        }
    }


    void Saw()
    {
        sawObject.SetActive(true);
        if (stateTimer < 0)
        {
            ChangeState();
            sawObject.SetActive(false);
        }
    }

    void Deploying()
    {
        if (stateTimer < 0)
        {
            for (int i = 0; i < dronesToDeploy; i++)
            {
                Instantiate(dronePrefab, transform.position, Quaternion.identity);
            }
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
        rb.linearVelocity = (nextPoint.position - transform.position).normalized * speed;

        if (Vector2.Distance(transform.position, nextPoint.position) < 0.5f)
        {
            pointsQueue.Dequeue();
        }
    }

    void ChangeState()
    {
        state = (State)Random.Range(0, 4);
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
            case State.Saw:
                stateTimer = sawDuration;
                break;
            case State.Deploying:
                stateTimer = deployingDuration;
                break;
        }
    }



}

