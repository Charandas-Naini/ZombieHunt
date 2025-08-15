using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class Zombie : MonoBehaviour
{
    private enum ZombieState
    {
        Walking,
        Running,
        Crawling,
        Screaming,
        idle,
        Attack,
        Ragdoll
    }

    [SerializeField]
    private Transform _camera;
    [SerializeField] private Vector3 offset = Vector3.forward;

    private Rigidbody[] _ragdollRigidbodies;
    [SerializeField] private ZombieState _currentState = ZombieState.idle;
    private Animator _animator;
    private CharacterController _characterController;
    [SerializeField] private int runRotationSpeed = 200;
    internal static Action OnZombieSeen;
    [SerializeField] private Transform[] wayPoints;
    private int index;
    bool scream = true;
    internal bool zombieDead = false;
    bool zombieSceen = false;
    private NavMeshAgent navMeshAgent;
    void Awake()
    {
        _camera = Camera.main.transform;
        navMeshAgent = GetComponent<NavMeshAgent>();
        OnZombieSeen += ZombieSeen;
        _ragdollRigidbodies = GetComponentsInChildren<Rigidbody>();
        _animator = GetComponent<Animator>();
        _characterController = GetComponent<CharacterController>();

        DisableRagdoll();
        scream = true;
    }

    private void ZombieSeen()
    {
        if (zombieSceen) return;

        zombieSceen = true;

        if (_animator.enabled)
        {
            if (scream)
            {
                _animator.SetTrigger("ZombieSeen");
                _currentState = ZombieState.Screaming;
            }
            else
            {
                ChangeToRunningState();
            }
        }
        OnZombieSeen -= ZombieSeen;
    }

    public void ChangeToRunningState()
    {
        _animator.SetTrigger("MoveToPlayer");
        _currentState = ZombieState.Running;
        navMeshAgent.isStopped = false;

    }
    // Update is called once per frame
    void Update()
    {
        switch (_currentState)
        {
            case ZombieState.Walking:
                MoveToWayPoint();
                //MoveToWayPoint(walkRotationSpeed);
                break;
            case ZombieState.Running:
                navMeshAgent.speed = 3;
                navMeshAgent.angularSpeed = 100;
                navMeshAgent.SetDestination(_camera.position+ offset);
                //MoveToPlayer(runRotationSpeed);
                break;
            case ZombieState.Crawling:

                navMeshAgent.SetDestination(_camera.position + offset);
                //MoveToPlayer(crawlRotationSpeed);
                break;
            case ZombieState.Screaming:
                navMeshAgent.isStopped = true;

                MoveToPlayer(runRotationSpeed);
                break;
            case ZombieState.idle:

                break;
            case ZombieState.Attack:
                break;
            case ZombieState.Ragdoll:
                RagdollBehaviour();
                break;
        }
    }

    public void TriggerRagdoll(Vector3 force, Vector3 hitPoint)
    {
        EnableRagdoll();

        Rigidbody hitRigidbody = FindHitRigidbody(hitPoint);

        hitRigidbody.AddForceAtPosition(force, hitPoint, ForceMode.Impulse);

        _currentState = ZombieState.Ragdoll;

        navMeshAgent.isStopped = true;

        zombieDead = true;

        OnZombieSeen?.Invoke();
    }

    private Rigidbody FindHitRigidbody(Vector3 hitPoint)
    {
        Rigidbody closestRigidbody = null;
        float closestDistance = 0;

        foreach (var rigidbody in _ragdollRigidbodies)
        {
            float distance = Vector3.Distance(rigidbody.position, hitPoint);

            if (closestRigidbody == null || distance < closestDistance)
            {
                closestDistance = distance;
                closestRigidbody = rigidbody;
            }
        }

        return closestRigidbody;
    }
    private void DisableRagdoll()
    {
        foreach (var rigidbody in _ragdollRigidbodies)
        {
            rigidbody.isKinematic = true;
        }

        _animator.enabled = true;
        _characterController.enabled = true;
    }

    private void EnableRagdoll()
    {
        foreach (var rigidbody in _ragdollRigidbodies)
        {
            rigidbody.isKinematic = false;
        }

        _animator.enabled = false;
        _characterController.enabled = false;
    }

    private void MoveToPlayer(int rotationSpeed)
    {
        Vector3 direction = (_camera.position + offset) - transform.position;
        direction.y = 0;
        direction.Normalize();

        Quaternion toRotation = Quaternion.LookRotation(direction, Vector3.up);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, toRotation, rotationSpeed * Time.deltaTime);
    }
    private void MoveToWayPoint()
    {
        if (Vector3.Distance(wayPoints[index].transform.position , transform.position) < 1f)
        {
            index++;
            if (index > wayPoints.Length - 1)
            {
                index = 0;
            }
        }

        navMeshAgent.SetDestination(wayPoints[index].transform.position);
        
    }

    private void RagdollBehaviour()
    {

    }

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.CompareTag("Player") && _animator.enabled)
        {
            _currentState = ZombieState.Attack;
            _animator.SetTrigger("Attack");
            navMeshAgent.isStopped = true;

        }
        if (collider.CompareTag("NonScream") && _animator.enabled)
        {
            scream = false;
        }
    }
    private void OnTriggerExit(Collider collider)
    {
        if (collider.CompareTag("NonScream") && _animator.enabled)
        {
            scream = true;
        }
    }
}