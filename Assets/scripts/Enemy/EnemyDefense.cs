using UnityEngine;

public class EnemyDefense : MonoBehaviour
{
    public float blockChance = 0.3f;

    private BlockController block;

    void Awake()
    {
        block = GetComponent<BlockController>();
    }

    public void TryBlock(SwingType incoming)
    {
        if (block == null)
            return;

        if (Random.value > blockChance)
            return;

        block.StartBlock(incoming);
        Invoke(nameof(StopBlock), 0.6f);
    }

    void StopBlock()
    {
        block.StopBlock();
    }
}
