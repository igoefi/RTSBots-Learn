using System;
using TMPro;
using UnityEngine;

public class ResourceShower : MonoBehaviour
{
    [SerializeField] private Base _base;
    [SerializeField] private TMP_Text _text;

    private void OnEnable()
    {
        _base.AddedResource += ChangeResourceCount;
    }
    
    private void OnDisable()
    {
        _base.AddedResource -= ChangeResourceCount;
    }

    private void ChangeResourceCount(int count)
    {
        _text.text = count.ToString();
    }
}
