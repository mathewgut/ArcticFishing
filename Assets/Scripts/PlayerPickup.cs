using NUnit.Framework.Internal;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    bool isHeld = false;
    public GameObject heldObject;
    public GameObject heldItemContainer;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;

        /*
        if (heldObject)
        {
            heldObject.transform.localPosition = heldItemContainer.transform.position;
            heldObject.transform.rotation = heldItemContainer.transform.rotation;
        }
        */

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("keydown");
            if (isHeld)
            {
                Rigidbody rb = heldObject.GetComponent<Rigidbody>();
                Debug.Log("dropped");
                isHeld = false;
                heldObject.transform.SetParent(null, true);
                //heldObject.transform.rotation = Quaternion.Euler(-50, 0, -90);

                if (rb)
                {
                    rb.isKinematic = false;
                }
                heldObject = null;
                

            }

            else if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.TransformDirection(Vector3.forward), out hit))
            {
                Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward) * 10, Color.red, 2f);
                Debug.Log("hit obj");
                if (hit.transform.CompareTag("Equipable"))
                {

                    heldObject = hit.transform.GameObject();

                    Rigidbody rb = heldObject.GetComponent<Rigidbody>();

                    isHeld = true;

                    if (rb)
                    {
                        rb.isKinematic = true;
                    }

                    heldObject.transform.SetParent(heldItemContainer.transform);
                    heldObject.transform.localPosition = Vector3.zero;

                    heldObject.transform.rotation = heldItemContainer.transform.rotation;

                    heldObject.transform.localRotation = Quaternion.Euler(-50, 0, -90);

                    
                }
            }
        }
    }
    void FixedUpdate()
    {
        
    }
}
