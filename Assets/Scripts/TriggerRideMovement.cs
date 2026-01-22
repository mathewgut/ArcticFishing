using UnityEngine;

public class TriggerRideMovement : MonoBehaviour
{
    public GameObject MountableObject;
    public FirstPersonController PlayerController;
    public GameObject KeyContainer;
    GameObject Player;
    Collider PlayerCollider;
   
    public float speed = 5f;
    public float steerSpeed = 20f;
    public bool isMounted = false;
    public float maxMagnitude = 20f;

    bool inArea = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(inArea && Input.GetKeyDown(KeyCode.F) )
        {
            if (isMounted)
            {
                Player.gameObject.transform.SetParent(null);
                Player.transform.position = new Vector3( // place player outside of object
                    MountableObject.transform.position.x + 2,
                    MountableObject.transform.position.y,
                    MountableObject.transform.position.z
                );

                Player.transform.localScale = new Vector3(1, 1, 1); // on mount shrinks the player for some reason? unity is crazy man

                isMounted = false;
                PlayerCollider.enabled = true;
                Player.GetComponent<Rigidbody>().isKinematic = false;
                PlayerController.playerCanMove = true;

            }
            else
            {
                PlayerController.playerCanMove = false;
                Player.GetComponent<Rigidbody>().isKinematic = true;
                PlayerCollider.enabled = false;

                Player.gameObject.transform.SetParent(MountableObject.transform);
                Player.gameObject.transform.localPosition = new Vector3(
                    0,
                    1,
                    -0.5f
                    );
                isMounted = true;
            }
        }

        if(!isMounted && KeyContainer.activeSelf == true)
        {
            KeyContainer.transform.LookAt(Camera.main.transform.position);
        }


        if (isMounted)
        {
            PlayerController.playerCanMove = false;
            KeyContainer.SetActive(false);
            Player.GetComponent<Rigidbody>().isKinematic = true;
        }

        HandleMove();
    }


    private void OnTriggerEnter(Collider other)
    { 
        if (other.CompareTag("Player"))
        {
            PlayerCollider = other;
            Player = other.gameObject;
            KeyContainer.SetActive(true);
            inArea = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.gameObject.transform.SetParent(null);
            isMounted = false;
            KeyContainer.SetActive(false);
            inArea = false;
        }
    }

    void HandleMove ()
    {
        RaycastHit hit;
        Vector3 rayDirection = new Vector3(MountableObject.transform.position.x, -1f, MountableObject.transform.position.z); 

        Rigidbody rb = MountableObject.GetComponent<Rigidbody>();
        //Debug.Log(MountableObject.transform.forward);

        //Debug.Log(rb.linearVelocity.magnitude);

        Debug.Log(rb.linearVelocity.magnitude);

        if (isMounted)
        {
            // fowards backwards if not on ground, (i.e ray hits nothing within 2m opposite of the player), dont move

            if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.S))
            {
                return;
            }
            else if (Input.GetKey(KeyCode.W) && Physics.Raycast(MountableObject.transform.position, rayDirection, out hit, 2f))
            {
                rb.AddForce(MountableObject.transform.forward * speed);
                Debug.DrawRay(MountableObject.transform.position, rayDirection, Color.red);
            }
            else if (Input.GetKey(KeyCode.S) && Physics.Raycast(MountableObject.transform.position, rayDirection, out hit, 2f))
            {
                rb.AddForce((MountableObject.transform.forward * -1f) * speed);
                Debug.DrawRay(MountableObject.transform.position, rayDirection, Color.red);
            }



            // steering
            // if velocity is negative (moving backwards), flip steering controls


            float velocityDirection = Vector3.Dot(rb.linearVelocity, MountableObject.transform.forward);

            // increments the steering depending how long the user is holding down the button
            float steerForce = 0;
            if (Input.GetKey(KeyCode.D)) steerForce += 1;
            if (Input.GetKey(KeyCode.A)) steerForce -= 1;

            steerForce = Mathf.Clamp(steerForce, -35, 35);

            if (steerForce != 0 && Mathf.Abs(velocityDirection) > 0.01f)
            {
                float steeringDirection = velocityDirection > 0 ? 1f : -1f;
                MountableObject.transform.Rotate(Vector3.up * steerForce * steerSpeed * steeringDirection * Time.deltaTime);
            }
        }


        if (rb.linearVelocity.magnitude > maxMagnitude) {
            rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxMagnitude);
        }
     
    }

}
