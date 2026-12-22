using Unity.VisualScripting;
using UnityEngine;

public class RunData
{
    public int level;
    public float time;


    public RoadmapNode rootNode;
    public RoadmapNode currentNode;

    public float levelTimer;

    public int area;



    public RunData(float startTime)
    {
        levelTimer = 0;
        level = 1;
        time = startTime;

        rootNode = null;
        currentNode = null;

        area = 0;


    }
}
