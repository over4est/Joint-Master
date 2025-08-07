using System.Collections.Generic;
using UnityEngine;

public class ProjectileSpawner : MonoBehaviour
{
    [SerializeField] private Projectile _prefab;
    [SerializeField] private int _startObjectCount;
    [SerializeField] private Transform _spawnPosition;

    private ObjectPool<Projectile> _objectPool;
    private List<Projectile> _objects = new();

    private void Awake()
    {
        _objectPool = new ObjectPool<Projectile>(_prefab, _startObjectCount, transform);
    }

    private void OnDisable()
    {
        foreach (Projectile projectile in _objects)
            projectile.DispawnNeeded -= Release;
    }

    public void Spawn()
    {
        Projectile projectile = _objectPool.Get();

        _objects.Add(projectile);
        projectile.DispawnNeeded += Release;
        projectile.transform.position = _spawnPosition.position;
        projectile.transform.rotation = _spawnPosition.rotation;
    }

    private void Release(Projectile projectile)
    {
        _objectPool.Release(projectile);
    }
}