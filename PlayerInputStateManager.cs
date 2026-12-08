using UnityEngine;

public class PlayerInputStateManager : MonoBehaviour
{
    [SerializeField] private InputReader _inputReader;

    private void OnEnable()
    {
        _inputReader.ClickEvent += TestClick;
    }

    private void OnDisable()
    {
        _inputReader.ClickEvent -= TestClick;
    }

    private void TestClick() { Debug.Log("Click Input Received"); }
}
