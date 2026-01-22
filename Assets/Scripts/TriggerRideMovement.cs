using UnityEngine;

public class TriggerRideMovement : MonoBehaviour
{
    public GameObject MountableObject;
    public FirstPersonController PlayerController;
    public GameObject KeyContainer;
    GameObject Player;
    Collider PlayerCollider;
   
    public bool isMounted = false;
    bool inArea = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
                Player.gameObject.transform.localPosition = Vector3.zero;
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
}
