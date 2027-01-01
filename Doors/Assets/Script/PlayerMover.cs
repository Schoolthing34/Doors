using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMover : MonoBehaviour
{



    public InputActionAsset PlayerControls;
    InputAction Foward;
    InputAction Right;
    [SerializeField]
    GameObject PlayerHead;
    [SerializeField]
    float Speed;
    [SerializeField]
    GameObject Main;
    //nputAction MouseInputY;
   
    private void Awake()
    {
        Foward = InputSystem.actions.FindAction("Interafction/Foward1");
        Right = InputSystem.actions.FindAction("Interafction/Backward1");
        //  MouseInputY = InputSystem.actions.FindAction("Interafction/MouseY");
        // dave = DoorActions.Interafction;
    }


    private void OnEnable()
    {
        PlayerControls.FindActionMap("Interafction").Enable();
    }

    private void OnDisable()
    {
        PlayerControls.FindActionMap("Interafction").Disable();

    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float x = 0;
        float z = Foward.ReadValue<float>() * Speed * Time.deltaTime; ;
        float y = 0;
      this.transform.position +=transform.forward * Foward.ReadValue<float>() * Speed * Time.deltaTime;
        this.transform.position+= transform.right* Right.ReadValue<float>()*Speed*Time.deltaTime ;
        PlayerHead.transform.position = new Vector3(this.transform.position.x, PlayerHead.transform.position.y,this.transform.position.z);
    }
}
