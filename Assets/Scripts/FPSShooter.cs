using UnityEngine;

public class FPSShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator weaponAnimator;  // drag Armature here
    [SerializeField] private Camera fpCamera;           // drag Main Camera here
    [SerializeField] private Transform muzzlePoint;     // drag MuzzlePoint (child of gun bone) here

    [Header("Settings")]
    [SerializeField] private float fireRate = 0.15f;
    [SerializeField] private float range = 100f;
    [SerializeField] private int damage = 25;
    [SerializeField] private LayerMask hitLayers;

    [Header("Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private GameObject hitEffectPrefab;

    private float nextFireTime;

    // must match the Trigger parameter name in your Animator Controller exactly
    private static readonly int ShootTrigger = Animator.StringToHash("Shoot");

    private void Update()
    {
        HandleShooting();
    }

    private void HandleShooting()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Fire();
        }
    }

    private void Fire()
    {
        // triggers Shooting Animation — hand_R and gun bone recoil play automatically
        weaponAnimator.SetTrigger(ShootTrigger);

        if (muzzleFlash != null)
            muzzleFlash.Play();

        Ray ray = fpCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit, range, hitLayers))
        {
            if (hit.collider.TryGetComponent<IDamageable>(out var target))
                target.TakeDamage(damage);

            if (hitEffectPrefab != null)
                Instantiate(hitEffectPrefab, hit.point,
                    Quaternion.LookRotation(hit.normal));
        }
    }
}
