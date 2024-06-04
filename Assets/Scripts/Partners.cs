using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Partners : MonoBehaviour
{
    private NavMeshAgent agent;
    [SerializeField] private GameObject playerGo;
    private Animator anim;
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    
    void Update()
    {
        agent.SetDestination(playerGo.transform.position);

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            agent.isStopped = true;
        }

        if (agent.remainingDistance > agent.stoppingDistance)
        {
            agent.isStopped = false;
        }

    }
}
