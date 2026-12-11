using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
public class PlayerScript : MonoBehaviour
{
//variables
    private Vector2 moveVector; //This is the vector needed for detecting the direction the player wants to move.
    private Vector2 lookVector; //this is the vector needed for detecting the direction the player want to look.
    private Vector3 movementResult;
    public GameObject playerBody;
    public Camera playerCamera;
    private CharacterController playerController;
    private float speed = 10f, rotationSpeed = 5f;

    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    //void Update()
    //{
        
    //}
    public void OnMove(InputValue value)
    {
        moveVector = value.Get<Vector2>();
        Debug.Log("The vector is:" + value.Get<Vector2>());
    }

    public void OnLook(InputValue value)
    {
        lookVector = value.Get<Vector2>();
        Debug.Log("The vector is:" + value.Get<Vector2>());
        playerCamera.transform.Rotate(-lookVector.y,0,0);
        playerBody.transform.Rotate(0,lookVector.x,0);
    }
    private void FixedUpdate()
    {
        movementResult = playerController.transform.right * moveVector.x + playerController.transform.forward * moveVector.y;
        playerController.Move(speed * Time.deltaTime * movementResult);
    }
}
