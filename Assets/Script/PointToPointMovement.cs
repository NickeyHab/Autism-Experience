using Unity.VisualScripting;
using UnityEngine;

public class PointToPointMovement : MonoBehaviour
{
    [SerializeField] private GameObject[] pointLoc;
    [SerializeField] private int moveDuration = 1;

    private Vector3 point1Pos;
    private Vector3 point2Pos;

    private float elapsedTime;

    private bool isMoving = false;

    private void Update()
    {
        if (isMoving == true)
        {
            MoveToPoint();
        }
    }

    public void MoveToPoint()
    {
        isMoving = true;
        elapsedTime += Time.deltaTime;

        float t = elapsedTime / moveDuration;

        transform.position = Vector3.Lerp(point1Pos, point2Pos, t);
        
        if (Vector3.Distance(transform.position, point2Pos) < 0.01f)
        {
            isMoving = false;
        }
    }
}
