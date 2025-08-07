using System;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public event Action<Projectile> DispawnNeeded;

    public void CallDispawn()
    {
        DispawnNeeded?.Invoke(this);
    }
}