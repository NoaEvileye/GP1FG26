using UnityEngine;

public abstract class BaseActionButtons : MonoBehaviour
{
    [SerializeField] private s_ActionButtons actionButtons;

    protected void CheckOptionPressed()
    {
        if (Game.Input.LeftOption.WasPressedThisFrame())
        {
            OnLeftPressedDelayed();
            actionButtons.Left.animator.SetTrigger(UIUtils.ButtonPressedHash);
        }

        if(Game.Input.RightOption.WasPressedThisFrame())
        {
            OnRightPressedDelayed();
            actionButtons.Right.animator.SetTrigger(UIUtils.ButtonPressedHash);
        }
    }

    public void OnLeftPressedDelayed()
    {
        UIUtils.ExecuteOnAnimationStateExit(this, actionButtons.Left.animator, OnLeftAction);
    }

    public void OnRightPressedDelayed()
    {
        UIUtils.ExecuteOnAnimationStateExit(this, actionButtons.Right.animator, OnRightAction);
    }

    protected abstract void OnLeftAction();
    protected abstract void OnRightAction();
}