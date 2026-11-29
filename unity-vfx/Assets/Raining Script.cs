using UnityEngine;
using UnityEngine.VFX;

public class RainingScript : MonoBehaviour
{
    [SerializeField] private Material cloudMaterial;

    [SerializeField] private VisualEffect cloudVisualEffect;

    bool activated = false;
    private float rainingCounter = 0;

    void Start()
    {
        cloudMaterial.SetFloat("_isRaining", 0);
        cloudVisualEffect.SetBool("RainOn", false);
        cloudVisualEffect.SetBool("LightningOn", false);
        cloudVisualEffect.SetBool("RainbowOn", true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            activated = !activated; // swap the state when space bar is pressed.
        }

        if (activated && cloudMaterial.GetFloat("_isRaining") < 1)
        {
            cloudMaterial.SetFloat("_isRaining", Mathf.Clamp(rainingCounter += Time.deltaTime,0,1));
        }
        else if (!activated && cloudMaterial.GetFloat("_isRaining") > 0)
        {
            cloudMaterial.SetFloat("_isRaining", Mathf.Clamp(rainingCounter -= Time.deltaTime,0,1));
        }


        if (cloudMaterial.GetFloat("_isRaining") >=1) // if fully raining, enable rain and lightning + disable rainbow
        {
            cloudVisualEffect.SetBool("RainOn", true);
            cloudVisualEffect.SetBool("LightningOn", true);
            cloudVisualEffect.SetBool("RainbowOn", false);
            Debug.Log("raining going");
        }
        else if (cloudMaterial.GetFloat("_isRaining") <= 0) // if fully (not) raining, enable rainbow + disable rain and lightning
        {
            cloudVisualEffect.SetBool("RainOn", false);
            cloudVisualEffect.SetBool("LightningOn", false);
            cloudVisualEffect.SetBool("RainbowOn", true);
            Debug.Log ("not raining going");
        }

    }

}
