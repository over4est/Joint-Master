using UnityEngine;

[RequireComponent (typeof(SpringJoint))]
public class SpringChanger : MonoBehaviour
{
    private SpringJoint _springJoint;

    private void Awake()
    {
        _springJoint = GetComponent<SpringJoint>();
    }

    public void ChangeSpring(float newValue)
    {
        _springJoint.spring = newValue;
    }

    public void ResetSpring()
    {
        _springJoint.spring = 0f;
    }
}