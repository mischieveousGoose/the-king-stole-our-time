
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class NodeRenderer : MonoBehaviour
{
    public GameObject roadPrefab;
    Roadmap roadmap;
    public List<Sprite> icons;
    SpriteRenderer sr;

    RoadmapNode node;

    public void Setup(RoadmapNode thisNode)
    {
        node = thisNode;
        roadmap = FindFirstObjectByType<Roadmap>();
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = icons[(int)node.nodeType];
        transform.position = new Vector3(node.x - (roadmap.width / 2), node.y, 0f);

        for (int i = 0; i < node.nextNodes.Count; i++)
        {
            RoadmapNode nextNode = node.nextNodes[i];
            // Node Point

            MakeRoad(transform.position, new Vector3(nextNode.x - (roadmap.width / 2), nextNode.y, 0f));

        }
    }

    void Update()
    {
        if (roadmap.currentNode == node)
        {
            sr.color = Color.yellow;
        }
        else if (roadmap.currentNode.nextNodes.Contains(node))
        {
            sr.color = Color.green;
        }
        else
        {
            sr.color = Color.white;
        }
    }

    void MakeRoad(Vector2 start, Vector2 end)
    {
        GameObject road = Instantiate(roadPrefab, transform);
        LineRenderer roadLR = road.GetComponent<LineRenderer>();
        roadLR.positionCount = 2;
        roadLR.SetPosition(0, start);
        roadLR.SetPosition(1, end);

    }

    void OnMouseUpAsButton()
    {
        roadmap.SelectNode(node);
    }

}
