using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 250f;
    [SerializeField] private float lifeTime = 2f;
    [SerializeField] private LayerMask hitLayerMask = ~0;

    private TrailRenderer trail;
    private bool hasHit = false;

    private void Awake()
    {
        trail = GetComponent<TrailRenderer>();
    }

    private void Start()
    {
        // Ép Trail ghi nhận điểm bắt đầu NGAY TẠI FirePoint trước khi đạn bay đi
        if (trail != null)
        {
            trail.AddPosition(transform.position);
        }

        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (hasHit) return;

        float distanceThisFrame = speed * Time.deltaTime;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, distanceThisFrame, hitLayerMask, QueryTriggerInteraction.Ignore))
        {
            transform.position = hit.point;
            OnHit(hit);
            return;
        }

        transform.position += transform.forward * distanceThisFrame;
    }

    private void OnHit(RaycastHit hit)
    {
        hasHit = true;

        // Ẩn model 3D của viên đạn đi (nhưng giữ lại TrailRenderer để vệt sáng không bị cắt cụt)
        foreach (MeshRenderer mr in GetComponentsInChildren<MeshRenderer>())
        {
            mr.enabled = false;
        }

        // Chờ Trail mờ hết rồi mới hủy object
        float destroyDelay = trail != null ? trail.time : 0f;
        Destroy(gameObject, destroyDelay);
    }
}