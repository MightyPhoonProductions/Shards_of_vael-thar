using UnityEngine;

public class HeadBob : MonoBehaviour
{
    public float bobSpeed = 14f;
    public float bobAmount = 0.05f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float speed = new Vector2(
            Input.GetAxis("Horizontal"),
            Input.GetAxis("Vertical")
        ).magnitude;

        if (speed > 0.1f)
        {
            float bob = Mathf.Sin(Time.time * bobSpeed) * bobAmount;
            transform.localPosition = startPos + Vector3.up * bob;
        }
        else
        {
            transform.localPosition = Vector3.Lerp(
                transform.localPosition,
                startPos,
                Time.deltaTime * bobSpeed
            );
        }
    }
}
