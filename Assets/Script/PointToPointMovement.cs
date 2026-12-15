using Unity.VisualScripting;
using UnityEngine;

public class PointToPointMovement : MonoBehaviour
{
    [SerializeField] private GameObject[] pointLocation;
    [SerializeField] private int moveDuration = 1;

    private Vector3 point1Pos;
    private Vector3 point2Pos;
    private int currentIndex;

    private float elapsedTime;

    private bool isMoving = false;

    private void Start()
    {
        currentIndex = currentIndex;
    }
    private void Update()
    {
        if (isMoving == true)
        {
            MoveToPoint();
        }
    }
    public void Test(int currentIndex)
    {
        this.currentIndex = currentIndex;
    }

    private void PointIndex()
    {
        
    }

    public void MoveToPoint()
    {
        isMoving = true;
        elapsedTime += Time.deltaTime;

        float t = elapsedTime / moveDuration;

        transform.position = Vector3.Lerp(point1Pos, point2Pos, t);
        //rigidbody.moveposition
        
        if (Vector3.Distance(transform.position, point2Pos) < 0.01f)
        {
            //use to update currentindex
            isMoving = false;
        }
    }
}
