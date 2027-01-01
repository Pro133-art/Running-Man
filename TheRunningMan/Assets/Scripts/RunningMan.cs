using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RunningMan : MonoBehaviour {


    
    [SerializeField] public PlayerInput playerAction;
   
    public InputAction Move;
    private InputAction Jump;
    //private bool isJumping = false;
    //private int madeJump = 0;
    
    private Vector2 moveDir;
    public float moveSpeed = 10f;

    //private Vector2 gravityVel = new Vector2(0f, -200f);
    private Rigidbody2D rb;
    private void Awake() {
        Move = playerAction.actions["Move"];
        Jump = playerAction.actions["Jump"];
    }

    private void OnEnable() {
        Move.performed += OnMove;
        Move.canceled += OnMove;
    }

    private void OnDisable()
    {
        Move.performed -= OnMove;
        Move.canceled -= OnMove;
    }
    public void OnMove(InputAction.CallbackContext context) {
        moveDir = context.ReadValue<Vector2>();
    }

    /*public void OnJump() {
        // Takes the rigid velocity of y
        // Adds the force of velocity y to go up
        
    }*/


    // Start is called before the first frame update
    void Start() {
        rb = GetComponent<Rigidbody2D>();   
    }

    // Update is called once per frame
    void Update() {
        
        if (rb != null) {
            
            rb.velocity = moveDir * moveSpeed;

            // Jump Logic
            // if(isJumping and madeJump <= 2)
            // call the jump function
            // else set vector back to zero or set the velocity logic back to gravity

            // Platform Check logic
            // if player is touching the ground or platform
            // set madeJump back to 0
        }
    }


    
}
