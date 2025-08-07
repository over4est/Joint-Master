using UnityEngine;

[RequireComponent (typeof(Rigidbody))]
public class ForceAdder : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private float _forceValue;
    [SerializeField] private Vector3 _forceVector;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        _inputReader.LeftMouseButtonClicked += AddForce;
    }

    private void OnDisable()
    {
        _inputReader.LeftMouseButtonClicked -= AddForce;
    }

    private void AddForce()
    {
        _rigidbody.AddForce(_forceVector * _forceValue);
    }
}