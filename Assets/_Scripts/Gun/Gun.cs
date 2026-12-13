using UnityEngine;

public class Gun : MonoBehaviour
{

    [Header("Gun")]
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = .2f;
    [SerializeField] private float maxAimDistance = 100f;
    [SerializeField] private LayerMask aimLayerMask = ~0;


    [Header("Aim Settings")]
    [SerializeField] private float aimSmoothSpeed = 30f;
    [SerializeField] private Camera mainCamera;

    private InputActions inputActions;
    private float nextFireTime;


    private void Awake()
    {
        if (!mainCamera)
        {
            mainCamera = Camera.main;
        }

        inputActions = new InputActions();

    }

    private void OnEnable()
    {
        inputActions.Player.Shoot.Enable();
        inputActions.Player.Shoot.performed += ctx => Shoot();
    }

    private void LateUpdate()
    {
        Aiming();
    }

    private void Aiming()
    {
        Quaternion targetRotation = Quaternion.LookRotation(mainCamera.transform.forward);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, aimSmoothSpeed * Time.deltaTime);

    }

    private void Shoot()
    {
        if(Time.time < nextFireTime) return;

        if(!bulletPrefabs && !firePoint) return;

        nextFireTime = Time.time + fireRate;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Vector3 targetPoint;

        if(Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimLayerMask, QueryTriggerInteraction.Ignore) &&
                Vector3.Dot(hit.point - firePoint.position, mainCamera.transform.forward) > 0)
        {
            targetPoint = hit.point;
        }
        else
        {
            // if aim at the sky, clamp the distance
            targetPoint = ray.GetPoint(maxAimDistance);
        }

        Vector3 shootDirection = (targetPoint - firePoint.position).normalized;

        Instantiate(bulletPrefabs, firePoint.position, Quaternion.LookRotation(shootDirection));

    }


}
