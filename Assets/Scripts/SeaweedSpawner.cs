using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class SeaweedSpawner : MonoBehaviour
{
    public GameObject seaweedPrefab;

    public float gapSize = 2.5f;
    public float minCenterY = -1f;
    public float maxCenterY = 2f;
    public float spawnDistance = 3f;
    public float moveSpeed = 2f;
    public int initialCount = 5;

    private float leftEdge;
    private float rightEdge;

    private List<GameObject> activePairs = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ComputeCameraBounds();

        float x = rightEdge + 2f;
        for (int i = 0; i < initialCount; i++)
        {
            SpawnPair(x);
            x += spawnDistance;
        }
    }

    // Update is called once per frame
    void Update()
    {
        MovePairs();
        CleanupAndSpawn();
    }

    void ComputeCameraBounds()
    {
        float camHeight = Camera.main.orthographicSize;
        float camWidth = camHeight * Camera.main.aspect;

        leftEdge = Camera.main.transform.position.x - camWidth;
        rightEdge = Camera.main.transform.position.x + camWidth;
    }

    void SpawnPair(float xPos)
    {
        float centerY = Random.Range(minCenterY, maxCenterY);

        // Parent object to hold the pair
        GameObject parent = new GameObject("SeaweedPair");
        parent.transform.position = new Vector3(xPos, centerY, 0);

        // Spawn Bottom
        GameObject bottom = Instantiate(seaweedPrefab, parent.transform);
        bottom.transform.localPosition = new Vector3(0, -gapSize / 2f, 0);

        // Spawn Top
        GameObject top = Instantiate(seaweedPrefab, parent.transform);
        top.transform.localPosition = new Vector3(0, gapSize / 2f, 0);
        top.transform.localRotation = Quaternion.Euler(0, 0, 180);  // flip if needed

        activePairs.Add(parent);
    }

    void MovePairs()
    {
        foreach (GameObject pair in activePairs)
        {
            pair.transform.Translate(Vector3.left * moveSpeed * Time.deltaTime);
        }
    }

    void CleanupAndSpawn()
    {
        // Spawn next when last moves left enough
        if (activePairs.Count > 0)
        {
            GameObject last = activePairs[activePairs.Count - 1];

            if (last.transform.position.x < rightEdge - spawnDistance)
            {
                SpawnPair(last.transform.position.x + spawnDistance);
            }
        }

        // Cleanup old
        for (int i = activePairs.Count - 1; i >= 0; i--)
        {
            if (activePairs[i].transform.position.x < leftEdge - 2f)
            {
                Destroy(activePairs[i]);
                activePairs.RemoveAt(i);
            }
        }
    }
}
