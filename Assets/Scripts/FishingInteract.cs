using UnityEngine;
using TMPro;

public class FishingInteract : MonoBehaviour
{
    public GameObject FishSpot;
    public TMP_Text InteractText;
    public GameObject EquipmentSlot;
    public GameObject FishingRod;
    public FirstPersonController playerController;
    public GameObject Lure;
    public GameObject FishingBoundary;

    public bool isLooking;
    public bool isFishing;
    RaycastHit hit;

    int tick = 0;
    float lureYPos; // we track the 

    Camera MainCamera;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MainCamera = Camera.main;
        lureYPos = Lure.transform.position.y;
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

                
                if (Physics.Raycast(Camera.main.transform.position, camForward, out hit, 20f) && hit.transform.CompareTag("FishingBoundary")) { 
                    print("looking");
                    Debug.DrawRay(MainCamera.transform.position, hit.point);

                    if (!isFishing)
                    {
                        InteractText.text = "Click to fish";
                    }

                    isLooking = true;
                    InteractText.enabled = true;
                }
                

                else
                {
                    isFishing = false;
                    isLooking = false;
                    InteractText.enabled = false;
                }

            }


            else
            {
                isFishing = false;
                isLooking = false;
                InteractText.enabled = false;
            }
        }

        if (isLooking && Input.GetMouseButtonDown(0))
        {
            isFishing = true;
        }

        if (isFishing && Input.GetKeyDown(KeyCode.F))
        {
            playerController.playerCanMove = true;
            isFishing = false;
            Lure.SetActive(false);
        }
        else if (isFishing) {
            Fishing();
        }


    }
    
    
    bool HasFishingRod()
    {
        return FishingRod.transform.IsChildOf(EquipmentSlot.transform) ? true : false;
    }

    void Fishing()
    {
        RaycastHit fishingHit;

        if (HasFishingRod())
        {
            isFishing = true;
            InteractText.text = "Press F to stop fishing";
            playerController.playerCanMove = false;
            
        }
        else
        {
            isFishing = false;
            return;
        }

        if (isFishing)
        {
            Lure.SetActive(true);
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out fishingHit) && hit.transform.CompareTag("FishingBoundary"))
            {
                Lure.transform.position = new Vector3(
                    fishingHit.point.x,
                    lureYPos,
                    fishingHit.point.z
                    );
            }
            Debug.DrawRay(MainCamera.transform.position, Camera.main.transform.forward, Color.green);
        }
    }


}
