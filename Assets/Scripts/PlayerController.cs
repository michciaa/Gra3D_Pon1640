using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 12f;
    public Transform groundCheck;
    public LayerMask groundMask;
    Vector3 velocity;

    CharacterController characterController;

    RaycastHit hit;

    void PlayerMove()
    {
        
        if(Physics.Raycast(groundCheck.position, transform.TransformDirection(Vector3.down), out hit, 0.8f, groundMask))
        {
            string terrainType;
            terrainType = hit.collider.gameObject.tag;

            switch(terrainType)
            {
                default:
                    speed = 12;
                break;
                
                case "Low":
                    speed = 3;
                break;

                case "High":
                    speed = 18;
                break;
            } 
        }
        
        float x = 0f, z = 0f;

        if(Keyboard.current.wKey.isPressed) z = 1f;
        if(Keyboard.current.sKey.isPressed) z = -1f;
        if(Keyboard.current.aKey.isPressed) x = -1f;
        if(Keyboard.current.dKey.isPressed) x = 1f;

        Vector3 move = transform.right * x + transform.forward * z;
        move = Vector3.ClampMagnitude(move, 1f);

        characterController.Move(move * speed * Time.deltaTime);      
  
    }

    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
       if(hit.gameObject.tag == "PickUp")
        {
            hit.gameObject.GetComponent<PickUp>().Picked();
        } 
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      characterController = GetComponent<CharacterController>();  
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMove();
    }
}
