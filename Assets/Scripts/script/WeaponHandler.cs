using UnityEngine;

public class WeaponHandler : MonoBehaviour
{
    public Animator animator;       // Animator du personnage
    public GameObject weapon;       // Le pistolet au sol
    public Transform WeaponSocket;  // Empty dans la main droite

    public bool equipped = false;

    void Update()
    {
        // Ramasser le gun avec E
        if (Input.GetKeyDown(KeyCode.E) && !equipped)
        {
            animator.SetTrigger("Equip"); // joue l'animation Equip
            equipped = true;
            // Le pistolet sera attaché via Animation Event
        }
    }

    // Cette fonction sera appelée **à la fin du clip Equip** via Animation Event
    public void AttachWeapon()
    {
        // Le pistolet devient enfant de la main
        weapon.transform.SetParent(WeaponSocket);

        // Le placer exactement sur le WeaponSocket
        weapon.transform.localPosition = Vector3.zero;
        weapon.transform.localRotation = Quaternion.identity;

        // Optionnel : désactiver les collisions si besoin
        if (weapon.TryGetComponent<Rigidbody>(out Rigidbody rb))
        {
            rb.isKinematic = true;
        }
    }
}
