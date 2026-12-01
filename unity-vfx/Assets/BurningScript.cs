using UnityEngine;
using UnityEngine.VFX;


public class BurningScript : MonoBehaviour
{
    [SerializeField] private Material burningMaterial;

    [SerializeField] private VisualEffect burningVisualEffect;
     //variable of the visual effect


    bool activated = false; // block begins extinguished.
    private float burningCounter = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // _burning is the name of the property in the shader. It stays as 0 to begin with (extinguished)
        burningMaterial.SetFloat("_Burning", 0);
        burningVisualEffect.SetBool("Fire Active", false);
        burningVisualEffect.SetBool("Embers Active", false);
        burningVisualEffect.SetBool("Smoke Active", true); 
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
           activated = !activated; // swap the state when space bar is pressed.
        }

        if (activated && burningMaterial.GetFloat("_Burning") < 1)
        { // increment burning counter
            burningMaterial.SetFloat("_Burning", Mathf.Clamp(burningCounter += Time.deltaTime,0,1)); // creates a range between 0 and 1 for burning. increments over deltatime
        }
        else if (!activated && burningMaterial.GetFloat("_Burning") >0)
        { // decrement burning counter
            burningMaterial.SetFloat("_Burning", Mathf.Clamp(burningCounter -= Time.deltaTime,0,1)); // creates a range between 0 and 1 for burning. decrements over deltatime
        } 

        if (burningMaterial.GetFloat("_Burning") >= 1)
        {
            burningVisualEffect.SetBool("Fire Active", true);
            burningVisualEffect.SetBool("Embers Active", true);
            burningVisualEffect.SetBool("Smoke Active", true); // smoke is always active, but for ease of editing it is stated.

        }
        else if (burningMaterial.GetFloat("_Burning") <= 0)
        {
            burningVisualEffect.SetBool("Fire Active", false);
            burningVisualEffect.SetBool("Embers Active", false);
            burningVisualEffect.SetBool("Smoke Active", true); // smoke is always active, but for ease of editing it is stated.
        }
        
    }
}

