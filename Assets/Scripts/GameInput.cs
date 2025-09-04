using UnityEngine;
using System;

public class GameInput : MonoBehaviour
{
    public event EventHandler OnInteractAction;
    private PlayerInputActions playerInputActions;
    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
        playerInputActions.Player.Enable();

        playerInputActions.Player.Interact.performed += Interact_performed;
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        //if (OnInteractAction != null)
        //{
        //    OnInteractAction(this, EventArgs.Empty);
        //}

        // yang diatas saya yang dibawah sama perilakunya
        OnInteractAction?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMovementVectorNormalized()
    {
        // tahap untuk mendapatkan lokasi dari object (input vector)
        Vector2 inputVector = playerInputActions.Player.Move.ReadValue<Vector2>(); // cara kerjanya sama dengan membaca input dengan vector 2 yang ada if 4 buah

        inputVector = inputVector.normalized; // menormalisasikan apabila 2 tombol ditekan secara bersamaan
        //Debug.Log(inputVector);
        return inputVector;
    }
}
