using UnityEngine;

public class Parallax : MonoBehaviour
{
    private float length, startpos;
    public GameObject cam;
    public float parallaxEffect;
    public bool autoScroll = false;
    public float scrollSpeed = 0.5f;

    void Start()
    {
        startpos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void FixedUpdate()
    {
        float temp, dist;
        if (autoScroll)
        {
            temp = (Time.time * scrollSpeed * (1 - parallaxEffect));
            dist = (Time.time * scrollSpeed * parallaxEffect);
        }
        else
        {
            temp = (cam.transform.position.x * (1 - parallaxEffect));
            dist = (cam.transform.position.x * parallaxEffect);
        }



        transform.position = new Vector3(startpos + dist, transform.position.y, transform.position.z);

        if (temp > startpos + length) startpos += length;
        else if (temp < startpos - length) startpos -= length;
    }
}
