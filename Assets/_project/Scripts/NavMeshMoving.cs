using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshMoving : MonoBehaviour
{
    public event Action StopedMoving;

    [SerializeField] private NavMeshAgent _agent;
    private bool _isGoing;
    
    WaitForSeconds _wait;
    
    public void Move(Vector3 target)
    {
        _agent.SetDestination(target);
        StartCoroutine(CompletePath());
    }

    private IEnumerator CompletePath()
    {
        yield return new WaitUntil(() => _agent.remainingDistance <= _agent.stoppingDistance 
            && _agent.pathPending == false);
            
        StopedMoving?.Invoke();
    }
}
