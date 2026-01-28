using UnityEngine;

public class DirectionalInput : MonoBehaviour
{
    public SwingType CurrentSwing { get; private set; }

    private bool aiOverride;

    public void UpdateSwingDirection(Vector2 mouseDelta)
    {
        if (aiOverride)
            return;

        if (Mathf.Abs(mouseDelta.x) > Mathf.Abs(mouseDelta.y))
            CurrentSwing = mouseDelta.x > 0 ? SwingType.Right : SwingType.Left;
        else
            CurrentSwing = mouseDelta.y > 0 ? SwingType.Overhead : SwingType.Thrust;
    }

    // AI CONTROL
    public void SetAISwing(SwingType swing)
    {
        aiOverride = true;
        CurrentSwing = swing;
    }

    public void ClearAIOverride()
    {
        aiOverride = false;
    }
}
