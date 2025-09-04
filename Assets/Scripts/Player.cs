using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Player : MonoBehaviour
{

    public static Player Instance { get; private set; }



    public event EventHandler<OnSelectedCounterChangeEventArgs> OnSelectedCounterChanged;
    public class OnSelectedCounterChangeEventArgs : EventArgs
    {
        public ClearCounter selectedCounter;
    }


    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private GameInput gameInput;
    [SerializeField] private LayerMask countersLayerMask;


    private bool isWalking;
    private Vector3 lastInteraction;
    private ClearCounter selectedCounter;


    private void Awake()
    {
        if (Instance != null)
        {
            Debug.LogError("There is more than one Player instance");
        }
        Instance = this;
    }
    private void Start()
    {
        gameInput.OnInteractAction += GameInput_OnInteractAction;
    }

    private void GameInput_OnInteractAction(object sender, System.EventArgs e)
    {
        if (selectedCounter != null)
        {
            selectedCounter.Interact();
        }
    }

    private void Update()
    {
        HandleMovement();
        HandleInteractions();

    }

    public bool IsWalking()
    {
        return isWalking;
    }

    private void HandleInteractions()
    {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();

        Vector3 movDir = new Vector3(inputVector.x, 0f, inputVector.y);

        if (movDir != Vector3.zero)
        {
            lastInteraction = movDir;
        }

        float interacDistance = 2f;
        if(Physics.Raycast(transform.position, lastInteraction, out RaycastHit raycastHit, interacDistance, countersLayerMask)) // mengecek apakah menyentuh (hit) object yang memiliki physics collider   
        {
            if (raycastHit.transform.TryGetComponent(out ClearCounter clearCounter)) {
                // has ClearCounter
                if (clearCounter != selectedCounter)
                {
                    SetSelectedCounter(clearCounter);
                }
            }
            else
            {
                SetSelectedCounter(null);
            }
        }
        else
        {
            SetSelectedCounter(null);
        }
    }

    private void HandleMovement()
    {
        Vector2 inputVector = gameInput.GetMovementVectorNormalized();

        // tahap untuk menggerakkan object
        Vector3 movDir = new Vector3(inputVector.x, 0f, inputVector.y); // kita mengambil input dari vector2 karena gamenya 3d dan menaruhnya di posisi yang sesuai untuk game 3d yaitu di x dan z

        // bagian untuk mendeteksi collusion terhadap object lain
        float movDistance = Time.deltaTime * moveSpeed;
        float playerRadius = .7f;
        float playerHeight = 2f;
        //bool canMove = !Physics.Raycast(transform.position, movDir, playerSize); // tanpa !, dia akan mengembalikan true jika hit sesuatu dan false jika tidak

        bool canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, movDir, movDistance);

        if (!canMove)
        {
            // cannot move towards movedir

            // Attempt only X movement
            Vector3 movDirX = new Vector3(movDir.x, 0, 0).normalized;
            canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, movDirX, movDistance);

            if (canMove)
            {
                // can move only on the X
                movDir = movDirX;
            }
            else
            {
                // cannot move only on the x

                // Attempt only on z
                Vector3 movDirZ = new Vector3(0, 0, movDir.z).normalized;
                canMove = !Physics.CapsuleCast(transform.position, transform.position + Vector3.up * playerHeight, playerRadius, movDirZ, movDistance);

                if (canMove)
                {
                    // can move only on the Z
                    movDir = movDirZ;
                }
            }
        }

        if (canMove)
        {
            transform.position += movDir * movDistance;
        }
        // transform.position akan merubah posisi object. akan diupdate dengan menambahkannya dengan movDir kemudian Time.deltatime untuk menyesuaikan frame rate dan movespeed untuk mengatur kecepatan bergeraknya

        // tahap untuk melakukan rotasi terhadap object
        // transform.forward = movDir; // .forward akan mengarahkan rotasi ke vector yang ditambahkan, misal ditekan a, maka x akan menjadi -1 dan rotasi akan mengarah ke -1, nam
        // Debug.Log(transform.forward);

        isWalking = movDir != Vector3.zero;

        // tahap untuk menambahkan smooth di dalam rotasi
        float rotationSpeed = 10f;
        transform.forward = Vector3.Slerp(transform.forward, movDir, Time.deltaTime * rotationSpeed); // maksudnya setiap waktu dengan kecepatan rotasi, rotasi akan mengarah ke movDir ( posisi yang dituju )
        //Debug.Log(transform.forward);
    }

    private void SetSelectedCounter(ClearCounter selectedCounter)
    {
        this.selectedCounter = selectedCounter;

        OnSelectedCounterChanged?.Invoke(this, new OnSelectedCounterChangeEventArgs
        {
            selectedCounter = selectedCounter
        });
    }
}
