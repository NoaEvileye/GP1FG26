using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEditor;
using System.Collections;

public class s_CloudParticleSimulator : MonoBehaviour
{
    private Rigidbody2D player;
    private ParticleSystem particleSystem;

    [SerializeField]
    private GameObject prefab;
    private static float speed = 5f;
    private static float angle = 45f;

    private void Awake()
    {
        particleSystem = GetComponent<ParticleSystem>();
        player = GameObject.FindWithTag("Player").GetComponent<Rigidbody2D>();
    }

    void Play(float speed, Vector2 angle)
    {
        
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Quaternion playerRotation = Quaternion.identity;
        Vector2 playerDirection = collision.attachedRigidbody.linearVelocity;
        float angle = Mathf.Atan2(playerDirection.x, playerDirection.y) * Mathf.Rad2Deg;

        playerRotation = Quaternion.Euler(0, 0, -angle);

        GameObject instance = Instantiate(prefab, collision.gameObject.transform.position, playerRotation);

        Destroy(instance, 1f);
    }

    private void DestroyParticle(GameObject particle)
    {
        Destroy(particle);
    }
}
