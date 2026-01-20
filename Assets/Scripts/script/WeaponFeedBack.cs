using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class WeaponFeedback : MonoBehaviour
{
    Renderer r;
    MaterialPropertyBlock b;

    void Awake()
    {
        r = GetComponent<Renderer>();
        b = new MaterialPropertyBlock();
    }

    public void HoverOn()
    {
        b.SetFloat("_Hover", 1);
        r.SetPropertyBlock(b);
    }

    public void HoverOff()
    {
        b.SetFloat("_Hover", 0);
        r.SetPropertyBlock(b);
    }

    public void GrabOn()
    {
        b.SetFloat("_Grab", 1);
        r.SetPropertyBlock(b);
    }

    public void GrabOff()
    {
        b.SetFloat("_Grab", 0);
        r.SetPropertyBlock(b);
    }
}