using System;
using UnityEngine;

public class Porter : MonoBehaviour
{
    [SerializeField] private NavMeshMoving _moving;

    public event Action<Resource> ReturnedWithResource;
    public bool IsWorking { get; private set; }

    private Vector3 _basePosition;
    private Resource _resource;
    private bool _isWithResource;

    private void OnEnable()
    {
        _moving.StopedMoving += ChechStopping;
    }

    private void OnDisable()
    {
        _moving.StopedMoving -= ChechStopping;
    }

    public void SetBasePosition(Vector3 position)
    {
        _basePosition = position;
    }
    
    public void SetTarget(Resource target)
    {
        _moving.Move(target.transform.position);
        _resource = target;
        IsWorking = true;
    }

    private void ChechStopping()
    {
        if (_isWithResource)
        {
            _isWithResource = false;
            IsWorking = false;
            ReturnedWithResource?.Invoke(_resource);
        }
        else
        {
            _isWithResource = true;
            Destroy(_resource.gameObject);
            _resource = null;
            _moving.Move(_basePosition);
        }
    }
}
