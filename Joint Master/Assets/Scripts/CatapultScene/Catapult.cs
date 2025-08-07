using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpringChanger), typeof(Rigidbody))]
public class Catapult : MonoBehaviour
{
    [SerializeField] private ProjectileSpawner _spawner;
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _springForce;
    [SerializeField] private float _spawnDelay;

    private SpringChanger _springChanger;
    private ProjectileSpawner _projectileSpawner;
    private Rigidbody _rigidbody;
    private Coroutine _coroutine;

    private void Awake()
    {
        _projectileSpawner = GetComponent<ProjectileSpawner>();
        _springChanger = GetComponent<SpringChanger>();
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.sleepThreshold = 0f;
    }

    private void OnEnable()
    {
        _inputReader.LeftMouseButtonClicked += Fire;
        _inputReader.RightMouseButtonClicked += Reload;
    }

    private void OnDisable()
    {
        _inputReader.LeftMouseButtonClicked -= Fire;
        _inputReader.RightMouseButtonClicked -= Reload;
    }

    private void Fire()
    {
        _springChanger.ResetSpring();
    }

    private void Reload()
    {
        _springChanger.ChangeSpring(_springForce);

        if(_coroutine != null)
            StopCoroutine( _coroutine );

        _coroutine = StartCoroutine(SpawnWithDelay(_spawnDelay));
    }

    private IEnumerator SpawnWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        _spawner.Spawn();
    }
}
