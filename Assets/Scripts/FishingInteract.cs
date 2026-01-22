using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.UI;
using TMPro;

public class FishingInteract : MonoBehaviour
{
    public GameObject FishSpot;
    public TMP_Text InteractText;
    public GameObject EquipmentSlot;
    public GameObject FishingRod;

    public bool isLooking;
    RaycastHit hit;

    int tick = 0;

    Camera MainCamera;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainCamera = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        tick += 1;

        Vector3 camForward = MainCamera.transform.TransformDirection(Vector3.forward);

        // optimization measure
        if (tick % 3 == 0) {
            

            if (Vector3.Distance(MainCamera.transform.position, FishSpot.transform.position) <= 8.5f) {

                if (!HasFishingRod())
                {
                    isLooking = false;
                    InteractText.text = "You need a fishing rod to fish";
                    InteractText.enabled = true;
                }
                else if (Physics.Raycast(Camera.main.transform.position, camForward, out hit, 20f) && hit.transform.CompareTag("Fishing"))
                {
                    print("looking");
                    Debug.DrawRay(MainCamera.transform.position, hit.point);

                    InteractText.text = "Click to fish";
                    isLooking = true;
                    InteractText.enabled = true;
                }

                else
                {
                    isLooking = false;
                    InteractText.enabled = false;
                }

            }
            else
            {
                isLooking = false;
                InteractText.enabled = false;
            }
        }
    }
    
    
    bool HasFishingRod()
    {
        return FishingRod.transform.IsChildOf(EquipmentSlot.transform) ? true : false;
    }

}
