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

    private void OnDisable()
    {
        inputActions.Player.Shoot.Disable();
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
        if(!bulletPrefabs || !firePoint) return;

        if(Time.time < nextFireTime) return;
        nextFireTime = Time.time + fireRate;

        Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        
        Vector3 targetPoint;

        if(Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimLayerMask, QueryTriggerInteraction.Ignore) &&
                Vector3.Dot(hit .point - firePoint.position, mainCamera.transform.forward) > 0)
        {
            targetPoint = hit.point;
        }
        else
        {
            // if aim at the sky or at far away, clamp the distance
            targetPoint = ray.GetPoint(maxAimDistance);
        }

        Vector3 shootDirection = (targetPoint - firePoint.position).normalized;

        Instantiate(bulletPrefabs, firePoint.position, Quaternion.LookRotation(shootDirection));

    }

    private void OnDrawGizmos()
{
    // Tránh báo lỗi Null nếu biến chưa được gán (nhất là khi chưa bấm Play)
    if (mainCamera == null || firePoint == null) return;

    Ray ray = mainCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
    Vector3 targetPoint;

    bool hasHit = Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimLayerMask, QueryTriggerInteraction.Ignore);

    if (hasHit)
    {
        bool isInFrontOfGun = Vector3.Dot(hit.point - firePoint.position, mainCamera.transform.forward) > 0;

        if (isInFrontOfGun)
        {
            // TRƯỜNG HỢP 1: Trúng mục tiêu hợp lệ (phía trước nòng súng)
            targetPoint = hit.point;

            // Vẽ tia từ Camera tới điểm trúng (Màu vàng)
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(ray.origin, targetPoint);

            // Vẽ quả cầu ở điểm trúng (Màu xanh lá)
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(targetPoint, 0.15f);
        }
        else
        {
            // TRƯỜNG HỢP 2: Trúng vật cản nằm SAU LƯNG nòng súng (bị Vector3.Dot loại)
            targetPoint = ray.GetPoint(maxAimDistance);

            // Vẽ điểm bị loại (Màu đỏ) để bạn dễ thấy tại sao cần Vector3.Dot
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(hit.point, 0.15f);
            Gizmos.DrawLine(ray.origin, hit.point);

            // Vẽ điểm target dự phòng ở tít đằng xa (Màu xanh dương)
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(ray.origin, targetPoint);
            Gizmos.DrawWireSphere(targetPoint, 0.3f);
        }
    }
    else
    {
        // TRƯỜNG HỢP 3: Ngắm lên trời hoặc không trúng gì -> Lấy điểm tối đa
        targetPoint = ray.GetPoint(maxAimDistance);

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(ray.origin, targetPoint);
        Gizmos.DrawWireSphere(targetPoint, 0.3f);
    }

    // Vẽ đường đạn thực tế từ NÒNG SÚNG (firePoint) tới targetPoint (Màu xanh ngọc)
    Gizmos.color = Color.cyan;
    Gizmos.DrawLine(firePoint.position, targetPoint);
}


}
