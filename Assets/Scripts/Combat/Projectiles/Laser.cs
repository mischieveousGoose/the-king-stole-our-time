using UnityEngine;
using System.Collections;

public class Laser : MonoBehaviour
{
    LineRenderer lr;
    public float length;
    public float warningTime;
    public float activeTime;

    public Color warningColor;
    public Color activeColor;

    public LayerMask attackLayer;
    float damage = 0;

    Transform origin;
    Vector2 direction;

    bool active = false;

    void Start()
    {
        lr = GetComponent<LineRenderer>();
    }



    public void InitialiseLaser(Transform origin, Vector2 direction, float damage)
    {
        this.origin = origin;
        this.direction = direction;
        lr = GetComponent<LineRenderer>();
        this.damage = damage;
        if (lr == null)
        {
            Debug.LogError("LineRenderer component is missing on the Laser object.");
            return;
        }
        lr.enabled = true;

        StartCoroutine(LaserRoutine());
    }

    void Update()
    {
        lr.SetPosition(0, origin.position);
        lr.SetPosition(1, (Vector2)origin.position + direction.normalized * length);
        if (active)
        {
            RaycastHit2D[] hits = Physics2D.RaycastAll(
                lr.GetPosition(0),
                (lr.GetPosition(1) - lr.GetPosition(0)).normalized,
                length,
                attackLayer
                );

            foreach (RaycastHit2D hit in hits)
            {
                hit.collider.GetComponent<Attackable>().TakeDamage(damage);
            }
        }
    }

    IEnumerator LaserRoutine()
    {
        lr.startColor = warningColor;
        lr.endColor = warningColor;
        yield return new WaitForSeconds(warningTime);
        active = true;
        lr.startColor = activeColor;
        lr.endColor = activeColor;
        yield return new WaitForSeconds(activeTime);
        Destroy(gameObject);
    }
}
