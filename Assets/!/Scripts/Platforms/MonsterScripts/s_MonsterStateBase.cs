using UnityEngine;
using UnityEngine.InputSystem.XR.Haptics;

public abstract class s_MonsterStateBase
{
    public abstract void EnterState(s_MonsterStateManager monster);
    public abstract void UpdateState(s_MonsterStateManager monster);
    public abstract void OnCollisionEnter(s_MonsterStateManager monster, Collision2D other);




}
