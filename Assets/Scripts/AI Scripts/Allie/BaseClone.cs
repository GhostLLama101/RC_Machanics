using System;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Splines;

public abstract class BaseClone : MonoBehaviour
{
    protected NavMeshAgent agent;
    public bool DoingSomething = false; // this is for the selector scipt dont delete for no jsut dont use it anywhere else
    public Interactable currentTask; // get a reference to the thing they are on
    public bool Arrived => !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance;
    public bool Running => agent.hasPath && !Arrived;
    public int Rank { get; protected set; }

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void MoveTo(Vector3 position)
    {
        agent.SetDestination(position);
    }

    // add more stuff that the clone can use ion the future
}
