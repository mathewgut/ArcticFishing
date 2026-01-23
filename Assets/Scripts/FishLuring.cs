using TMPro;
using UnityEngine;

public class FishLuring : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Lure;
    public GameObject FishShadow;
    public float positionChange = 0;
    public FishingInteract fishing;

    Color fishShadowColor;
    float fishShadowAlpha;

    public float minLureSpeed = 0.3f;
    public float maxLureSpeed = 1.8f;

    public float maxLureTime;
    public float minLureTime;

    public float targetLureSpeed; 
    public float targetLureTime;

    public float withinTargetStartTime;
    public float withinTargetTime;
    public float withinTargetTolerance;

    public bool isCaught;

    int tick;


    void Start()
    {
        targetLureSpeed = -1f;
        targetLureTime = -1f;
        withinTargetTime = -1f;
        withinTargetStartTime = -1f;

        withinTargetTolerance = 0.5f;

        maxLureTime = 8f;
        minLureTime = 3f;

        fishShadowColor = FishShadow.GetComponent<MeshRenderer>().material.color;

        fishShadowAlpha = 0f;

    }

    // Update is called once per frame
    void Update()
    {
        

    }
    private void FixedUpdate()
    {
        tick += 1;

        if (tick % 4 == 0)
        {
            CheckPosChange();

            if (fishing.isFishing && targetLureSpeed == -1 && targetLureTime == -1)
            {
                SetLureRequirements();
            }

            else if (fishing.isFishing)
            {
                Debug.Log("time: " + Time.time);

                if (positionChange > 0.150f)
                {
                    CheckWithinTarget();
                }
            }
            else if (!fishing.isFishing && targetLureSpeed != -1 && targetLureTime != -1)
            {
                targetLureSpeed = -1;
                targetLureTime = -1;
            }
        }
    }

    // check and update position distance change (redumentry form of velocity)
    void CheckPosChange()
    {
        if (fishing.isFishing) {
            Debug.Log(positionChange);
            float distance = Vector3.Distance(fishing.fishingHit.point, Lure.transform.position);
            positionChange = distance;
        }
        else
        {
            positionChange = 0f;
        }

    }

    // set random lure speed and lure time
    void SetLureRequirements()
    {
        targetLureSpeed = Random.Range(minLureSpeed, maxLureSpeed);
        targetLureTime = Random.Range(minLureTime, maxLureTime);
    }

    // check if within lure time and increment target time if in tolerance range
    void CheckWithinTarget()
    {
        fishShadowAlpha = withinTargetStartTime == -1 && withinTargetTime == -1 ? 0f : withinTargetTime / targetLureTime;
        Debug.Log("Alpha" + fishShadowAlpha);

        if (withinTargetTime >= targetLureTime)
        {
            isCaught = true;
        }

        // if within the range of error tolerance
        if(Mathf.Abs(positionChange - targetLureSpeed) <= withinTargetTolerance)
        {
            if(withinTargetStartTime == -1 && withinTargetTime == -1)
            {
                withinTargetStartTime = Time.time;
                withinTargetTime = 0f;
            }

            else
            {
                withinTargetTime = Time.time - withinTargetStartTime;
            }

            FishShadow.GetComponent<MeshRenderer>().material.color = new Color(
                    fishShadowColor.r, 
                    fishShadowColor.g, 
                    fishShadowColor.b, 
                    fishShadowAlpha
            );
        }
        else
        {
            withinTargetStartTime = -1f;
            withinTargetTime = -1f;
        }

    }

}
