using UnityEngine;

public class WeaponPickup : Interactable
{
    public GameObject weaponPrefab;

    protected override void Interact()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();
        if (playerCombat.enabled == false)
            playerCombat.enabled = true;

        //posem l'arma com a filla de la càmera
        GameObject clone = Instantiate(weaponPrefab, player.GetComponent<PlayerLook>().cam.transform);
        clone.transform.localRotation = Quaternion.identity;
        Weapon weapon = clone.GetComponent<Weapon>();
        playerCombat.currentWeapon = weapon;
        Destroy(gameObject);
    }
}
