using UnityEngine;

public class PlayerCombatInput : MonoBehaviour
{
    public DirectionalInput directionalInput;

    void Update()
    {
        Vector2 mouseDelta = new Vector2(
            Input.GetAxis("Mouse X"),
            Input.GetAxis("Mouse Y")
        );

        directionalInput.UpdateSwingDirection(mouseDelta);
    }
}
