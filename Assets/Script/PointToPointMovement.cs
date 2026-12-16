using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PointToPointMovement : MonoBehaviour
{
    [SerializeField] private Transform[] pointLocations;

    [SerializeField] private float platformSpeed = 2f;

    private Vector3[] pointPositions;

    private Rigidbody rb;

    private int currentIndex = 0;

    private bool isMoving;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        pointPositions = new Vector3[pointLocations.Length];

        for (int i = 0; i < pointLocations.Length; i++)
        {
            pointPositions[i] = pointLocations[i].position;
        }
        
        rb.position = pointPositions[0];
    }

    private void FixedUpdate()
    {
        if (isMoving)
        {
            MovePlatform();
        }
    }

    public void MoveToPoint()
    {
        if (isMoving || currentIndex >= pointPositions.Length - 1)
            return;
        
        currentIndex++;
        isMoving = true;
    }

    private void MovePlatform()
    {
        Vector3 targetPosition = pointPositions[currentIndex];

        Vector3 newPosition = Vector3.MoveTowards(rb.position, targetPosition, platformSpeed * Time.fixedDeltaTime);

        rb.MovePosition(newPosition);

        if (Vector3.Distance(newPosition, targetPosition) < 0.01f)
        {
            isMoving = false;
            currentIndex++;
        }
    }
}
