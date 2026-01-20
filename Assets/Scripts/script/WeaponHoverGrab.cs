using UnityEngine;

public class WeaponHoverGrab : MonoBehaviour
{
    public Transform playerCamera;
    public WeaponHandler playerHandler;
    public float hoverDistance = 2f;

    private Renderer rend;
    private MaterialPropertyBlock block;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();

        if (playerHandler == null)
            Debug.LogWarning("WeaponHoverGrab: PlayerHandler n'est pas assigné !");
    }

    void Update()
    {
        
        if (playerHandler == null) return;

        // État équipement
        bool isEquipped = playerHandler.equipped && transform.parent == playerHandler.WeaponSocket;

        // État hover
float dist = Vector3.Distance(transform.position, playerHandler.transform.position);
        bool hover = (!isEquipped && dist <= hoverDistance);
        Debug.Log("Dist: " + dist + " | Hover: " + hover);

        // Met à jour le shader via MaterialPropertyBlock
        rend.GetPropertyBlock(block);
        block.SetFloat("_Hover", hover ? 1f : 0f);
        block.SetFloat("_Grab", isEquipped ? 1f : 0f);
        rend.SetPropertyBlock(block);
    }
}
