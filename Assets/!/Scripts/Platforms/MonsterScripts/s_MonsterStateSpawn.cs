using UnityEngine;

public class s_MonsterStateSpawn : s_MonsterStateBase
{

    private float spriteOpacity;
    private SpriteRenderer monsterSprite;
    private GameObject playerObj;
    private GameObject cameraObj;
    public override void EnterState(s_MonsterStateManager monster)
    {
        playerObj = GameObject.FindWithTag("Player");
        cameraObj = GameObject.FindWithTag("MainCamera");

        var monsterSpawnX = UnityEngine.Random.Range(-10, 10);
        var monsterSpawnY = UnityEngine.Random.Range(-5, 4);
        monster.transform.position = new Vector3(monsterSpawnX, cameraObj.transform.position.y + monsterSpawnY, 0);

        monster.transform.SetParent(cameraObj.transform);

        spriteOpacity = 0.5f;
        monsterSprite = monster.GetComponent<SpriteRenderer>();

        monsterSprite.color = new Color(1f, 1f, 1f, spriteOpacity);

        monster.GetComponent<Collider2D>().isTrigger = true;

    }

    public override void UpdateState(s_MonsterStateManager monster)
    {
        var monsterPos = monster.transform.position;
        float distanceY = (monsterPos.y - playerObj.transform.position.y);

        if (spriteOpacity < 1 && distanceY < 15)
        {
            spriteOpacity += 0.1f * Time.deltaTime;

            monsterSprite.color = new Color(0f, 0f, 0f, spriteOpacity);
        }
        else
        {
            monster.SwitchState(monster.HuntState);

        }

    }

    public override void OnCollisionEnter(s_MonsterStateManager monster, Collision2D other)
    {


    }

}
