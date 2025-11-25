using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundSpawner : MonoBehaviour
{
    public GameObject backgroundPrefab;
    public float scrollSpeed;

    private Vector3 vectorLeft;
    private float leftEdge;
    private float rightEdge;
    private List<GameObject> backgroundInstances = new List<GameObject>();

    private float spriteWorldWidth;
    private float spriteHalfWidth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        vectorLeft = new Vector3(-1f, 0f, 0f);

        SpriteRenderer sr = backgroundPrefab.GetComponent<SpriteRenderer>();
        spriteWorldWidth = sr.sprite.bounds.size.x * backgroundPrefab.transform.localScale.x;
        spriteHalfWidth = spriteWorldWidth / 2f;

        CalculateCameraBounds();
        SpawnInitialBackgrounds();
    }

    // Update is called once per frame
    void Update()
    {
        MoveAndDelete();
    }

    void CalculateCameraBounds()
    {
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = cameraHeight * Camera.main.aspect;

        leftEdge = Camera.main.transform.position.x - cameraWidth;
        rightEdge = Camera.main.transform.position.x + cameraWidth;

    }

    void SpawnInitialBackgrounds()
    {
        float currX = leftEdge - spriteHalfWidth;        
        while (currX + spriteHalfWidth < rightEdge)
        {
            float spawnX = currX;

            if (backgroundInstances.Count > 0)
            {
                GameObject last = backgroundInstances[backgroundInstances.Count - 1];
                spawnX = last.transform.position.x;
            }

            Vector3 spawnPosition = new Vector3(spawnX + spriteWorldWidth, 0f, 1f);
            GameObject backgroundInstance = Instantiate(backgroundPrefab, spawnPosition, Quaternion.identity);
            backgroundInstances.Add(backgroundInstance);
            currX = currX + (2 * spriteHalfWidth);
        }
        
    }

    void MoveAndDelete()
    {
        for (int i = 0; i < backgroundInstances.Count; i++)
        {
            backgroundInstances[i].transform.Translate(vectorLeft * scrollSpeed * Time.deltaTime);
        }

        if (backgroundInstances[backgroundInstances.Count - 1].transform.position.x + spriteHalfWidth < rightEdge)
        {
            Vector3 spawnPosition = new Vector3(rightEdge + spriteHalfWidth, 0f, 1f);
            GameObject backgroundInstance = Instantiate(backgroundPrefab, spawnPosition, Quaternion.identity);
            backgroundInstances.Add(backgroundInstance);
        }

        if (backgroundInstances[0].transform.position.x + spriteHalfWidth < leftEdge)
        {
            Destroy(backgroundInstances[0]);
            backgroundInstances.RemoveAt(0);
        }
    }
}
