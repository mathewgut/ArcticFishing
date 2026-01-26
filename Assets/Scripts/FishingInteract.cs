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
    public FishLuring Luring;

    public float triggerRange;

    public bool isLooking;
    public bool isFishing;
    public RaycastHit hit;

    float elapsedTime;
    public float interpolationRate = 0.5f;
    float lureYPos; // we track the initial y position bc we effectively only want the lure to move in 2d

    int tick = 0;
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
            if (Luring.isCaught)
            {
                Lure.SetActive(false);
                Luring.isCaught = true;
                InteractText.text = "You caught a fish! \n Press F to exit";
                return;
            }

            if (Vector3.Distance(MainCamera.transform.position, FishSpot.transform.position) <= triggerRange) {
                Debug.Log("close");

                Debug.DrawRay(MainCamera.transform.position, MainCamera.transform.forward);

                if (Physics.Raycast(Camera.main.transform.position, camForward, out hit, 50f) && hit.transform.CompareTag("FishingBoundary")) {
                    //Debug.Log("hit boundary");

                    if (!HasFishingRod())
                    {
                        isLooking = false;
                        InteractText.text = "You need a fishing rod to fish";
                        InteractText.enabled = true;
                    }
                    else if (!isFishing && !Luring.isCaught) {
                        InteractText.text = "Click to fish";
                    }
                    else if (Luring.isCaught)
                    {
                        InteractText.text = "You caught a fish! \n Press F to exit";
                    }
                    isLooking = true;
                    InteractText.enabled = true;
                }

                else
                {
                    isFishing = false;
                    isLooking = false;
                    InteractText.enabled = false;
                    playerController.playerCanMove = true;
                    Lure.SetActive(false);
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
            Luring.isCaught = false;
        }
        else if (isFishing && !Luring.isCaught) {
            Fishing();
        }

    }
    
    
    bool HasFishingRod()
    {
        return FishingRod.transform.IsChildOf(EquipmentSlot.transform) ? true : false;
    }

    void Fishing()
    {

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
            if (Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit) && hit.transform.CompareTag("FishingBoundary"))
            {
                elapsedTime += Time.deltaTime;
                float completionPercent = elapsedTime / interpolationRate;

                Vector3 newLurePos = new Vector3(
                    hit.point.x,
                    lureYPos,
                    hit.point.z
                    );

                Lure.transform.position = Vector3.Lerp(
                    Lure.transform.position,
                    newLurePos,
                    interpolationRate * Time.deltaTime
                );

                Lure.transform.LookAt(newLurePos);

                /*
                Vector3 newShadowPos = new Vector3(
                    fishingHit.point.x,
                    lureYPos,
                    fishingHit.point.z
                    );

                Luring.FishShadow.transform.position = Vector3.Lerp(
                    Luring.FishShadow.transform.position,
                    newShadowPos,
                    (interpolationRate + 0.5f) * Time.deltaTime
                );
                */

            }
            else
            {
                isFishing = false;
                playerController.playerCanMove = true;
            }

            Debug.DrawRay(MainCamera.transform.position, Camera.main.transform.forward, Color.green);
        }
    }
    void ExitFishing()
    {
        isFishing = false;
        playerController.playerCanMove = true;
        Lure.SetActive(false);
    }

}
