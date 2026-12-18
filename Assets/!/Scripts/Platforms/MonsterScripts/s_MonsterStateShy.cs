using UnityEngine;

public class s_MonsterStateShy : s_MonsterStateBase
{
    private float shyTimer;
    private bool lookedAt;

    public override void EnterState(s_MonsterStateManager monster)
    {
        shyTimer = 2;
    }

    public override void UpdateState(s_MonsterStateManager monster)
    {
        var playerObj = GameObject.FindWithTag("Player");
        var monsterPos = monster.transform.position;

        bool rightOfPlayer = playerObj.transform.position.x < monsterPos.x+3;
        bool leftOfPlayer = playerObj.transform.position.x > monsterPos.x-3;
        bool playerLookingRight = Game.Player.LookDirection == PlayerLookDirection.right;
        if (playerLookingRight && rightOfPlayer)
        {
            lookedAt = true;
            shyTimer = 1;
        }
        else if (!playerLookingRight && leftOfPlayer)
        {
            lookedAt = true;
            shyTimer = 1;
        }
        else
            lookedAt = false;


        if (shyTimer < 0 && !lookedAt)
        {
            monster.SwitchState(monster.HuntState);
        }
        else if (!lookedAt)
            shyTimer -= (2 * Time.deltaTime);


        float distance = Vector2.Distance(playerObj.transform.position, monsterPos);

        if (distance > 50)
        {

            monster.SwitchState(monster.DeadState);

        }


    }

    public override void OnCollisionEnter(s_MonsterStateManager monster, Collision2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            monster.transform.SetParent(null);
            Debug.Log("Touched player");

        }

        bool didLand = PlayerControllerUtils.IsPlatformCleared(Game.Player.Controller, monster.GetComponent<Collider2D>());
    
        if (other.gameObject.CompareTag("Player") && didLand && other.transform.position.y > monster.transform.position.y)
        {
            //Player bounces on it
            monster.SwitchState(monster.DeadState);
            

        }
        else if (other.gameObject.CompareTag("Player") && !didLand && other.transform.position.y < monster.transform.position.y)
        {
            
            Game.Player.Kill();

            if (Game.Player.Shield != null)
            {
                monster.SwitchState(monster.DeadState);
            }

        }

    }
}
