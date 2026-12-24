using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Weapon currentWeapon;
    private PlayerLook look;
    private bool isFiring;
    private bool isAiming;
    private float hipFireTimer;
    private float aimFireTimer;
    private float nextTimeToFire;

    public TrailRenderer bulletTrail;
    public GameObject hitEffect;

    public bool IsFiring { get => isFiring; set => isFiring = value; }
    public bool IsAiming { get => isAiming; set => isAiming = value; }

    void Start()
    {
        look = GetComponent<PlayerLook>();
    }

    void Update()
    {
        if (currentWeapon != null)
        {
            if (isAiming)
                AimDownSights();
            else
                ReturnToHip();

            if (!currentWeapon.automaticFire)
                return;

            if (isFiring && Time.time > nextTimeToFire)
            {
                nextTimeToFire = Time.time + 1f / currentWeapon.fireRate;
                Fire();
            }
        }
    }

    public void StartFiring()
    {
        if (currentWeapon != null)
        {
            if (!currentWeapon.automaticFire)
                Fire();
            else
                isFiring = true;
        }
    }

    public void StopFiring()
    {
        isFiring = false;
    }

    public void Fire()
    {
        currentWeapon.StandardFire(look.cam, this);
    }

    public void AimDownSights()
    {
        look.SetSensitivity(10, 10);
        hipFireTimer = 0;
        aimFireTimer += Time.deltaTime;
        float p = aimFireTimer / 1;
        look.cam.fieldOfView = Mathf.Lerp(look.cam.fieldOfView, 30, p);
        currentWeapon.transform.localPosition = Vector3.Lerp(currentWeapon.transform.localPosition, currentWeapon.aimPosition, p);
        if (p > 1)
            aimFireTimer = 0;
    }

    public void ReturnToHip()
    {
        look.SetSensitivity(20, 20);
        aimFireTimer = 0;
        hipFireTimer += Time.deltaTime;
        float p = hipFireTimer / 1;
        look.cam.fieldOfView = Mathf.Lerp(look.cam.fieldOfView, 60, p);
        currentWeapon.transform.localPosition = Vector3.Lerp(currentWeapon.transform.localPosition, currentWeapon.hipPosition, p);
        if (p > 1)
            hipFireTimer = 0;
    }
}
