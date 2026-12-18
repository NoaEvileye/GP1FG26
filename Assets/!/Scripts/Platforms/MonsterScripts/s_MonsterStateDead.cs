using UnityEngine;

public class s_MonsterStateDead : s_MonsterStateBase
{
    private float respawnTimer;
    
    public override void EnterState(s_MonsterStateManager monster)
    {
        float distance = Vector2.Distance(Game.Player.transform.position, monster.transform.position);
        monster.GetComponent<Collider2D>().isTrigger = true;
        monster.transform.SetParent(null);
        respawnTimer = 30;

        if (distance < 50)
        {
            var statHandler = GameObject.FindWithTag("LevelGenerator");
            statHandler.GetComponent<s_scoreHandler>().comboTracker(true);
            statHandler.GetComponent<s_scoreHandler>().addScorePlattform(100);
            statHandler.GetComponent<s_scoreHandler>().comboTracker(false);
        }

    }

    public override void UpdateState(s_MonsterStateManager monster)
    {
        respawnTimer -= (Time.deltaTime);

        if (respawnTimer < 0)
        {
            monster.SwitchState(monster.SpawnState);

        }
    }

    public override void OnCollisionEnter(s_MonsterStateManager monster, Collision2D other)
    {


    }
}
