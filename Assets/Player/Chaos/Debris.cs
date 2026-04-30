using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UIElements;

public class Debris : MonoBehaviour
{
    public SplineContainer spline;

    private Rigidbody rb;

    public int KnotIndex;

    private float dist;

    private float speed = 50;

    private float progress;

    private bool splineFinished;

    private bool shouldGo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        transform.position = spline.transform.TransformPoint( spline.Spline[KnotIndex].Position );
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        splineFinished = checkSplineProgress();
        if( splineFinished )
            return;
        progress += (speed * Time.fixedDeltaTime) / spline.Spline.GetLength();
        Vector3 sampledpos = spline.EvaluatePosition( progress );
        Vector3 direction = sampledpos - rb.position;
        Vector3 force = direction * 70 - rb.linearVelocity * 0.95f;
        rb.AddForce( direction * 170, ForceMode.Acceleration );
        rb.linearVelocity *= 0.5f;
    }

    private bool checkSplineProgress()
    {
        if( progress >= 1 )
        {
            return true;
        }
        return false;
    }

    public void SetSpline(SplineContainer spline)
    {
        this.spline = spline;
    }
}