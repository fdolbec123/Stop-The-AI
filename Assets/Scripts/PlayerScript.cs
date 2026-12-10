using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerScript : MonoBehaviour
{
//variables
    private Vector2 moveVector; //This is the vector needed for moving the player
    private Vector2 lookVector; //this is the vector needed for changing the camera rotation of the player
    public GameObject playerBody;
    public Camera playerCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void OnMove(InputValue value)
    {
        moveVector = value.Get<Vector2>();
        Debug.Log("The vector is:" + value.Get<Vector2>());
        //playerBody.transform.position += new Vector3(moveVector.x, 0, moveVector.y); 
        Vector3 direction = playerBody.transform.right * moveVector.x + playerBody.transform.forward * moveVector.y;
        playerBody.transform.position += direction;
    
    }

    public void OnLook(InputValue value)
    {
        lookVector = value.Get<Vector2>();
        Debug.Log("The vector is:" + value.Get<Vector2>());
        playerCamera.transform.Rotate(-lookVector.y,0,0);
        playerBody.transform.Rotate(0,lookVector.x,0);
    }
}
