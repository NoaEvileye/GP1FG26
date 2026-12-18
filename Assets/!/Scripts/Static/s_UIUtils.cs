using System;
using System.Collections;
using UnityEngine;

public static class UIUtils
{
    public static readonly int ButtonPressedHash = Animator.StringToHash("Pressed");

    public static void ExecuteOnAnimationStateExit(MonoBehaviour caller, Animator animator, Action onCurrentAnimationFinished)
    {
        caller.StopAllCoroutines();
        caller.StartCoroutine(ExecuteOnAnimationExit(animator, onCurrentAnimationFinished));
    }

    private static IEnumerator ExecuteOnAnimationExit(Animator animator, Action onCurrentAnimationFinished)
    {
        int initialStateHash = animator.GetCurrentAnimatorStateInfo(0).shortNameHash;

        while (animator.GetCurrentAnimatorStateInfo(0).shortNameHash == initialStateHash)
        {
            yield return null;
        }

        onCurrentAnimationFinished.Invoke();
    }
}