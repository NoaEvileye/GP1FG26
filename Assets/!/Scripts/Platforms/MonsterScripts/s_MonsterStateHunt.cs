using Unity.Cinemachine;
using UnityEngine;

public class s_MonsterStateHunt : s_MonsterStateBase
{

    private int chaseDistance = 25;
    private GameObject playerObj;


    public override void EnterState(s_MonsterStateManager monster)
    {
        playerObj = GameObject.FindWithTag("Player");
        monster.GetComponent<Collider2D>().isTrigger = false;
    }

    public override void UpdateState(s_MonsterStateManager monster)
    {
        var monsterPos = monster.transform.position;
        float distance = Vector2.Distance(playerObj.transform.position, monsterPos);


        if (distance < chaseDistance)
        {
            monster.transform.position = Vector2.MoveTowards(monsterPos, playerObj.transform.position, 3 * Time.deltaTime);

        }
        else if (distance > 50)
        {

            monster.SwitchState(monster.DeadState);

        }

        bool rightOfPlayer = playerObj.transform.position.x < monsterPos.x;

        if (rightOfPlayer)
        {
            monster.gameObject.transform.localScale = new Vector3(-1, 1, 1);

        }
        else if (!rightOfPlayer) 
        {
            monster.gameObject.transform.localScale = new Vector3(1, 1, 1);

        }

        if(Game.Player.LookDirection == PlayerLookDirection.right && rightOfPlayer == true)
        {
            monster.SwitchState(monster.ShyState);

        }
        else if (Game.Player.LookDirection == PlayerLookDirection.left && rightOfPlayer == false)
        {
            monster.SwitchState(monster.ShyState);
        }


    }

    public override void OnCollisionEnter(s_MonsterStateManager monster, Collision2D other)
    {
        if (other.gameObject == playerObj)
        {
            Game.Player.Kill();
            if (Game.Player.Shield != null)
            {
                monster.SwitchState(monster.DeadState);
            }
        }


    }
}
