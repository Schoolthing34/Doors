using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;

public class CameraHeadTracker : MonoBehaviour
{

    [SerializeField]
    Camera Cam;

    [SerializeField]
    GameObject body;
    public float XSens;
    public float YSens;
    float yRotation;
    float xRotation;
    [SerializeField]
    float RotationStopper;
   // public GameObject Orientation;
   
    public InputActionAsset PlayerControls;
    InputAction MouseInputX;
    Vector3 screenCenter;
    private void Awake()
    {
        MouseInputX = InputSystem.actions.FindAction("Interafction/MouseX");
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
       screenCenter = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log(Vector2.Distance(MouseInputX.ReadValue<Vector2>(), screenCenter));
        if ((Vector2.Distance(MouseInputX.ReadValue<Vector2>(),screenCenter)>RotationStopper)&&(!Cursor.visible))
        {
            float MouseX = (MouseInputX.ReadValue<Vector2>().x - screenCenter.x) * Time.deltaTime * XSens;
            float MouseY = (MouseInputX.ReadValue<Vector2>().y - screenCenter.y) * Time.deltaTime * YSens;
            // Debug.Log(MouseX);
            yRotation += MouseX;
            xRotation -= MouseY;
            // Debug.Log(MouseX + " and  " + MouseY);
            xRotation = Mathf.Clamp(xRotation, -90f, 90f);
            //  yRotation = Mathf.Clamp(yRotation, -90f, 90f);


            // transform.Rotate(new Vector3(-mouse * 0.3f, 0, 0));
            this.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
            // Orientation.transform.rotation = Quaternion.Euler(0, yRotation, 0);



            
            Cam.transform.rotation = this.transform.rotation;
            body.transform.rotation = Quaternion.Euler(0, yRotation, 0);
        }
        Cam.transform.position = this.transform.position;

    }
}
