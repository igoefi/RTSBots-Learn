using System.Collections.Generic;
using UnityEngine;

public class ResourceSpawner : MonoBehaviour
{
    public Resource[] Resources => _resources.ToArray();

    private List<Resource> _resources;
    
    [SerializeField] int _maxResourcesCount;
    [SerializeField] Resource[] _resourcesPrefabs;
    [SerializeField] Transform _maxPosition;
    [SerializeField] private ResourceSearcher _resourceSearcher;
    
    private void Awake()
    {
        _resources = new List<Resource>();
        SpawnResourses();
        _resourceSearcher.SetResource(Resources);
    }

    private void SpawnResourses()
    {
        int count = Random.Range(0, _maxResourcesCount);

        for (int i = 0; i < count; i++)
        {
            Vector3 position = new Vector3(Random.Range(0, _maxPosition.position.x),
                _maxPosition.position.y, Random.Range(0, _maxPosition.position.z));
            _resources.Add(Instantiate(_resourcesPrefabs[Random.Range(0, _resourcesPrefabs.Length)],
                position,  Quaternion.identity));
        }
    }
}
