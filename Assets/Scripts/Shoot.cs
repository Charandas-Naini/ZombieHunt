using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Shoot : MonoBehaviour
{
    [SerializeField]
    private float _maximumForce;

    [SerializeField]
    private float _maximumForceTime;

    private float _timeMouseButtonDown;

    private Camera _camera;

    public Zombie[] zombie;

    bool restart = false;
    void Awake()
    {
        Zombie.OnZombieSeen += ZombieSeen;
        _camera = Camera.main;
    }

    private void ZombieSeen()
    {
        bool allZombiesDead = true;
        for (int i = 0; i < zombie.Length; i++)
        {
            if (!zombie[i].zombieDead)
            {
                allZombiesDead = false;
                break;
            }
        }
        if (allZombiesDead)
        {
            restart = true;
            StartCoroutine(RelaodLevel());
        }
    }

    IEnumerator RelaodLevel()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(0);
    }
    private void OnDestroy()
    {

        Zombie.OnZombieSeen -= ZombieSeen;
    }


    // Update is called once per frame
    void Update()
    {
        if (restart) { return; }
        if (Input.GetMouseButtonDown(0))
        {
            _timeMouseButtonDown = Time.time;
        }

        if (Input.GetMouseButtonUp(0))
        {
            Ray ray = _camera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit hitInfo))
            {
                Zombie zombie = hitInfo.collider.GetComponentInParent<Zombie>();

                if (zombie != null)
                {
                    float mouseButtonDownDuration = Time.time - _timeMouseButtonDown;
                    float forcePercentage = mouseButtonDownDuration / _maximumForceTime;
                    float forceMagnitude = Mathf.Lerp(1, _maximumForce, forcePercentage);

                    Vector3 forceDirection = zombie.transform.position - _camera.transform.position;
                    forceDirection.y = 1;
                    forceDirection.Normalize();

                    Vector3 force = forceMagnitude * forceDirection;

                    zombie.TriggerRagdoll(force, hitInfo.point);
                }
            }
        }
    }
}
