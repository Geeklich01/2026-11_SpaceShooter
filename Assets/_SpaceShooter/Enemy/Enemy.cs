using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : MonoBehaviour
{
    [Header("Properties")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float lifeTime = 10f;

    [Header("Shot")]
    [SerializeField] private GameObject shotPrefab;
    [SerializeField] private Transform shotPosition;
    [SerializeField] private float shotRate = 1.0f;
    private Rigidbody2D rigidbody;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DestroySelf(lifeTime);
    }

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        StartCoroutine(SpawnerRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("ShotPlayer"))
        {
            Destroy(collision.gameObject);
            DestroySelf(0f);
        }
    }

    private void Move()
    {
        rigidbody.linearVelocity = Vector2.down * speed;
    }

    private void DestroySelf(float inSenconds)
    {
        Destroy(gameObject, inSenconds);
    }

    IEnumerator SpawnerRoutine()
    {
        while (true)
        {
            Instantiate(shotPrefab, shotPosition.position, shotPosition.rotation);
            yield return new WaitForSeconds(shotRate);
        }
    }
}
