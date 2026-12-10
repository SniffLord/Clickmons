using UnityEngine;
using UnityEngine.InputSystem;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private void OnMouseDrag()
    {
        Debug.Log("dragged");
        transform.position = Mouse.current.position.ReadValue();
    }
}
