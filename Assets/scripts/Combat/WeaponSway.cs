using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    public float swayAmount = 2f;
    public float swaySmooth = 8f;

    private Vector3 startRotation;

    void Start()
    {
        startRotation = transform.localEulerAngles;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        Vector3 sway = new Vector3(
            -mouseY * swayAmount,
            mouseX * swayAmount,
            0
        );

        transform.localEulerAngles = Vector3.Lerp(
            transform.localEulerAngles,
            startRotation + sway,
            Time.deltaTime * swaySmooth
        );
    }
}
