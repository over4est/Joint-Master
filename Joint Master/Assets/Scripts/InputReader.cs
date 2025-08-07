using System;
using UnityEngine;

public class InputReader : MonoBehaviour
{
    public event Action LeftMouseButtonClicked;
    public event Action RightMouseButtonClicked;

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
            LeftMouseButtonClicked?.Invoke();

        if (Input.GetMouseButtonDown(1))
            RightMouseButtonClicked?.Invoke();
    }
}