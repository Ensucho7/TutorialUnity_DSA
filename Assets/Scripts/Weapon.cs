using System.Collections;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public string weaponName;
    public int damage;
    public Vector3 hipPosition;
    public Vector3 aimPosition;
    public bool automaticFire;
    public float fireRate;
    public float bulletSpeed;
    public Transform bulletSpawnLocation;
    public ParticleSystem muzzleFlash;

    public void StandardFire(Camera cam, PlayerCombat combat)
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100))
        {
            muzzleFlash.Play();
            TrailRenderer trail = Instantiate(combat.bulletTrail, bulletSpawnLocation.position, Quaternion.identity);
            StartCoroutine(SpawnTrail(trail, hit, hit.normal, combat.hitEffect));
        }
    }

    public IEnumerator SpawnTrail(TrailRenderer trail, RaycastHit hit, Vector3 hitNormal, GameObject hitEffect)
    {
        Vector3 startPosition = trail.transform.position;
        float distance = Vector3.Distance(startPosition, hit.point);
        float remainingDistance = distance;

        //esperem que arribi al punt d'impacte
        while (remainingDistance > 0)
        {
            trail.transform.position = Vector3.Lerp(startPosition, hit.point, 1 - remainingDistance / distance);
            remainingDistance -= bulletSpeed * Time.deltaTime;
            yield return null;
        }
        trail.transform.position = hit.point;
        if (hit.transform != null && hit.transform.CompareTag("Enemy"))
        {
            Enemy enemy = hit.transform.root.GetComponent<Enemy>();
            enemy.TakeDamage(damage);
        }
        else
        {
            Instantiate(hitEffect, hit.point, Quaternion.identity);
        }

        if (hit.rigidbody != null)
            hit.rigidbody.AddForce(-hitNormal * 100);

        Destroy(trail.gameObject, trail.time);
    }
}
