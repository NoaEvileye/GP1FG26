using System.Diagnostics;
using UnityEngine;

public class s_MonsterStateManager : MonoBehaviour
{

    s_MonsterStateBase currentState;
    public s_MonsterStateSpawn SpawnState = new s_MonsterStateSpawn();
    public s_MonsterStateHunt HuntState = new s_MonsterStateHunt();
    public s_MonsterStateShy ShyState = new s_MonsterStateShy();
    public s_MonsterStateDead DeadState = new s_MonsterStateDead();
    private float deathTimer = 0;
    private bool deathTimerOn = false;
    private Animator monsterAnimator;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentState = SpawnState;
        monsterAnimator = GetComponent<Animator>();
        monsterAnimator.SetBool("isSpawn", true);
        SwitchState(SpawnState);
        currentState.EnterState(this);

    }
    
    // Update is called once per frame
    void Update()
    {
        
        currentState.UpdateState(this);

        if (deathTimerOn && deathTimer > 0)
        {
            deathTimer -= 1 * Time.deltaTime;
        }
        else if (deathTimerOn && deathTimer <= 0)
        {
            SwitchState(DeadState);
            deathTimerOn = false;
        }

    }

    void OnCollisionEnter2D(Collision2D other)
    {
        currentState.OnCollisionEnter(this, other);
    }



    public void SwitchState(s_MonsterStateBase state)
    {
        currentState = state;
        currentState.EnterState(this);

        if (currentState == HuntState && deathTimer <= 0)
        {
            deathTimerOn = true;
            deathTimer = 8;
        }

        monsterAnimator.SetBool("isSpawn", currentState == SpawnState);
        monsterAnimator.SetBool("isHunt", currentState == HuntState);
        monsterAnimator.SetBool("isShy", currentState == ShyState);
        monsterAnimator.SetBool("isDead", currentState == DeadState);

    }

}
