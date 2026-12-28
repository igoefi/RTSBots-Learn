using System;
using System.Collections.Generic;
using UnityEngine;

public class Base : MonoBehaviour
{
    public static Base Instance { get; private set; }

    public event Action<int> AddedResource;
    
    [SerializeField] private Porter[] _porters;
    [SerializeField] private ResourceSearcher _searcher;
    
    private int _resourcesInBaseCount;
    
    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        foreach (var porter in _porters)
            porter.ReturnedWithResource += AddResourceToBase;
    }

    private void OnDisable()
    {
        foreach (var porter in _porters)
            porter.ReturnedWithResource -= AddResourceToBase;
    }

    private void Start()
    {
        SetPortersBasePositions();

        for (int i = 0; i < _porters.Length; i++)
        {
            SendPorter();
        }
    }

    private void SetPortersBasePositions()
    {
        foreach (var porter in  _porters)
        {
            porter.SetBasePosition(transform.position);
        }
    }
    
    private void AddResourceToBase(Resource resource)
    {
        _resourcesInBaseCount++;
        AddedResource?.Invoke(_resourcesInBaseCount);
        
        SendPorter();
    }

    private void SendPorter()
    {
        Porter porter = GetUnworkingPorter();
        
        if(porter == null)
            return;
        
        Resource resource = _searcher.PopNearestResource(transform.position);
        
        if(resource == null)
            return;
        
        porter.SetTarget(resource);
    }
    
    private Porter GetUnworkingPorter()
    {
        foreach (var porter in _porters)
        {
            if(porter.IsWorking == false)
                return porter;
        }
        
        return null;
    }
}
