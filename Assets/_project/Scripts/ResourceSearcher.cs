using System;
using System.Collections.Generic;
using UnityEngine;

public class ResourceSearcher : MonoBehaviour
{
    [SerializeField] private ResourceSpawner _spawner;
    
    private List<Resource> _resourcesInWorld;

    private void Awake()
    {
        _resourcesInWorld = new List<Resource>(_spawner.Resources);
    }

    public Resource PopNearestResource(Vector3 position)
    {
        if(_resourcesInWorld.Count == 0)
            return null;

        Resource res = null;
        float distance = 0;
        
        foreach (var resource in _resourcesInWorld)
        {
            if (distance == 0)
            {
                res = resource;
                distance = Vector3.Distance(resource.transform.position, position);
            }
            else
            {
                float distanceToResource = Vector3.Distance(resource.transform.position, position);
                
                if (distanceToResource < distance)
                {
                    res = resource;
                    distance = distanceToResource;
                }
            }
        }

        _resourcesInWorld.Remove(res);
        return res;
    }
}

