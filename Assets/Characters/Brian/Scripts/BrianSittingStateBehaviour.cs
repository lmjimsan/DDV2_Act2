using UnityEngine;

public class BrianSittingStateBehaviour : StateMachineBehaviour
{
    private bool hasSnapped;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        hasSnapped = false;
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (hasSnapped)
        {
            return;
        }

        var controller = animator.GetComponent<BrianController>();
        if (controller != null)
        {
            controller.SnapToSitDownBed();
        }

        hasSnapped = true;
    }
}
