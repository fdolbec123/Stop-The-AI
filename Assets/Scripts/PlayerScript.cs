using UnityEngine;
using UnityEngine.InputSystem;
[RequireComponent(typeof(CharacterController))]
public class PlayerScript : MonoBehaviour
{
//variables
    private Vector2 moveVector, lookVector; //These are the vectors needed for detecting the direction the player wants to move and for detecting the direction the player want to look respectively.
    private Vector3 movementResult, velocity;
    public GameObject playerBody;
    public Camera playerCamera;
    private CharacterController playerController;
    private float speed = 5f, rotationSpeed = 0.5f, pitch, gravity = -9.81f;
    private bool touchesGround;

    void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    //void Update()
    //{
        
    //}
    public void OnMove(InputValue value) //This is called each time WASD (or else) is triggered
    {
        moveVector = value.Get<Vector2>(); // What's the resulting direction in a x,y plane the WASD (or else) results?
        //Debug.Log("The vector is:" + value.Get<Vector2>()); //SILENCED FOR NOW, WILL BE RE-ENABLE IF TROUBLESHOOTING IS NEEDED...
    }

    public void OnLook(InputValue value)
    {
        pitch = Mathf.Clamp(pitch -lookVector.y, -65f, 65f); // Making sure the camera doesn't clip into the character's body or goes upside down...
        lookVector = value.Get<Vector2>(); // What's the resulting direction in a x,y plane the mouse (or else) results for looking?
        //Debug.Log("The vector is:" + value.Get<Vector2>()); //SILENCED FOR NOW, WILL BE RE-ENABLE IF TROUBLESHOOTING IS NEEDED...
        playerCamera.transform.localRotation = Quaternion.Euler(pitch * rotationSpeed, 0f, 0f); // If the player want to see it's feet or the ceilling, the camera will change it's rotation
        playerBody.transform.Rotate(0,lookVector.x * rotationSpeed,0); // If the player want to head to the left or the right, we apply it to the player itself, the camera will follow anyway
        // We need to turn the whole body of the player in this case, not just the head, cause we consider that the player wants to change direction
    }
    private void Update()
    {
        touchesGround = playerController.isGrounded;
        if (touchesGround)
        {
            //Debug.Log(touchesGround + " & " + movementResult.y);
            if ( velocity.y < -2f)
            {
                Debug.Log("Here!!!");
                velocity.y = -2f;

            }

        }
        else
        {
            velocity.y += gravity * Time.deltaTime;
        }
   
        movementResult = playerController.transform.right * moveVector.x + playerController.transform.forward * moveVector.y; // Defining the vector direction in the world we are
        Vector3 finalMovement = new Vector3(movementResult.x, velocity.y, movementResult.z);
        playerController.Move(speed * Time.deltaTime * finalMovement); // Applying that vector while checking if there's an obstacle in the way. Prevent clipping through by the same occasion
        //Debug.Log(velocity.y);
        //playerController.Move(speed * Time.deltaTime * movementResult); 
    }
}
