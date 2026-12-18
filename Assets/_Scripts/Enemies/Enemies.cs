using NUnit.Framework;
using Unity.Mathematics;
using UnityEngine;

public class Enemies : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float turnSpeed = 4f;
    [SerializeField] private float stopDistance = 1.5f;
    private Vector3 currentVelocity;

    private Rigidbody rb;
    private Transform player;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

    }

    private void Start()
    {
        GameObject playerGameObj = GameObject.FindGameObjectWithTag("Player");

        if(playerGameObj != null)
        {
            player = playerGameObj.transform;
        }
    }

    private void FixedUpdate()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        if(player == null) return;

        Vector3 direction = player.position - transform.position;

        direction.y = 0;

        float distance = direction.magnitude;

        Vector3 targetVelocity = Vector3.zero;

        if(distance > stopDistance)
        {
            targetVelocity = direction.normalized * moveSpeed;
        }

        currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, acceleration * Time.fixedDeltaTime);

        rb.linearVelocity = new Vector3(currentVelocity.x, rb.linearVelocity.y, currentVelocity.z);

        if(direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
            Quaternion smoothRotation = Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed *  Time.fixedDeltaTime);
            rb.MoveRotation(smoothRotation);
        }

    }

}
