using UnityEngine;

public class UnarmedAttackHandler : IAttackHandler
{
    private bool nextIsRightHand = true;

    private static readonly int PunchRightHash = Animator.StringToHash("PunchRight");
    private static readonly int PunchLeftHash = Animator.StringToHash("PunchLeft");

    public void Attack(Animator animator)
    {
        int trigger = nextIsRightHand ? PunchRightHash : PunchLeftHash;
        animator.SetTrigger(trigger);
        nextIsRightHand = !nextIsRightHand;
    }
}