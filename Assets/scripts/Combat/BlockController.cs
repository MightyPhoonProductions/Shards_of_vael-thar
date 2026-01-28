using UnityEngine;

public class BlockController : MonoBehaviour
{
    public SwingType blockDirection;
    public bool isBlocking;

    public void StartBlock(SwingType direction)
    {
        blockDirection = direction;
        isBlocking = true;
    }

    public void StopBlock()
    {
        isBlocking = false;
    }

    public bool CanBlock(SwingType incoming)
    {
        return isBlocking && incoming == blockDirection;
    }
}
