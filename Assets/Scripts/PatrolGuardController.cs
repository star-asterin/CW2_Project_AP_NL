using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class PatrolGuardController : MonoBehaviour
    //Hana
{

    public List<Transform> WAYPoint;

    NavMeshAgent navMeshAgent;
    public int CurrentWayPoint = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       navMeshAgent = GetComponent<NavMeshAgent>();
    }
    void Patrol()
    {
        float distanceWaypoint = Vector3.Distance(WAYPoint[CurrentWayPoint].position, transform.position);
        

        if (WAYPoint.Count == 0)
        {
            return;
        }




        if (distanceWaypoint <= 8)
        {
            CurrentWayPoint = (CurrentWayPoint + 1) % WAYPoint.Count;
            



        }

        if (CurrentWayPoint == 2)
        {
            CurrentWayPoint = 0 % WAYPoint.Count;
        }


        navMeshAgent.SetDestination(WAYPoint[CurrentWayPoint].position);

    }

    // Update is called once per frame
    void Update()
    {
        Patrol();
    }
}
