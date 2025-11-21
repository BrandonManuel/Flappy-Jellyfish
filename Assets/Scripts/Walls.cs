using System.Collections;
using UnityEngine;

public class Walls : MonoBehaviour
{
    public Camera mainCamera;
    public float wallMoveSpeed;
    public GameObject topWall;
    public GameObject bottomWall;
    public GameObject wallPrefab;

    private Vector3 topStartPosition;
    private Vector3 bottomStartPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        topWall.GetComponent<Rigidbody2D>().linearVelocityX = -1 * wallMoveSpeed;
        topStartPosition = topWall.transform.position;

        bottomWall.GetComponent<Rigidbody2D>().linearVelocityX = -1 * wallMoveSpeed;
        bottomStartPosition = bottomWall.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        GameObject newTopWall = checkInCamera(topWall);
        if (newTopWall != null)
        {
            topWall = newTopWall;
        }

        GameObject newBottomWall = checkInCamera(bottomWall);
        if (newBottomWall != null)
        {
            bottomWall = newBottomWall;
        }
    }

    GameObject checkInCamera(GameObject wall)
    {
        GameObject newWall = null;

        ArrayList destroyWalls = new ArrayList();
        Vector3 wallLeftEdge = new Vector3(wall.transform.position.x - (.5f * wall.transform.localScale.x), wall.transform.position.y, wall.transform.position.z);
        Vector3 viewportPointLeft = mainCamera.WorldToViewportPoint(wallLeftEdge);


        bool inViewLeft = viewportPointLeft.x >= 0 && viewportPointLeft.x <= 1 &&
                      viewportPointLeft.y >= 0 && viewportPointLeft.y <= 1 &&
                      viewportPointLeft.z > 0;

        if (!inViewLeft)
        {
            bool isTopWall = false;

            Vector3 spawnPosition;
            if (wall.transform.position.y > 0)
            {
                spawnPosition = topStartPosition;
                isTopWall = true;
            }
            else
            {
                spawnPosition = bottomStartPosition;
            }

            GameObject childObject = Instantiate(wallPrefab, spawnPosition, Quaternion.identity);
            childObject.transform.SetParent(transform);
            childObject.GetComponent<Rigidbody2D>().linearVelocityX = -1 * wallMoveSpeed;

            if (isTopWall)
            {
                newWall = childObject;
            } else
            {
                newWall = childObject;
            }
        }

        Vector3 wallRightEdge = new Vector3(wall.transform.position.x + wall.transform.localScale.x, wall.transform.position.y, wall.transform.position.z);

        Vector3 viewportPointRight = mainCamera.WorldToViewportPoint(wallLeftEdge);


        bool inViewRight = viewportPointRight.x >= 0 && viewportPointRight.x <= 1 &&
                      viewportPointRight.y >= 0 && viewportPointRight.y <= 1 &&
                      viewportPointRight.z > 0;

        if (!inViewRight)
        {
            destroyWalls.Add(wall);
        }


        foreach (GameObject gameObject in destroyWalls)
        {
            Destroy(gameObject);
        }

        return newWall;
    }
}
