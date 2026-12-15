using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] LayerMask bossLayer;
    [SerializeField] int damage = 10;
    [SerializeField] float attackCooldown = 0.8f;
    [SerializeField] float attackRange = 1.5f;
    [SerializeField] float attackRadius = 1.5f;
    InputAction attackAction;
    float nextAttackTime;

    private void Awake()
    {
        attackAction = new InputAction("Attack", InputActionType.Button, "<Mouse>/leftButton");
    }

    private void OnEnable()
    {
        attackAction.performed += OnAttack;
        attackAction.Enable();
    }
    private void OnDisable()
    {
        attackAction.performed -= OnAttack;
        attackAction.Disable();
    }

    void OnAttack(InputAction.CallbackContext context)
    {
        if (Time.time < nextAttackTime) return;
        Debug.Log("공격 입력");

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        Plane groundPlane = new Plane(Vector3.up, transform.position);
        if(!groundPlane.Raycast(ray, out float enter)) return;
        Vector3 point = ray.GetPoint(enter);

        Vector3 dir = point - transform.position;
        dir.y = 0f;
        dir = dir.normalized;

        Vector3 center = transform.position + dir * attackRange;
        Debug.DrawLine(transform.position, center, Color.red, 0.5f);

        Collider[] hits = Physics.OverlapSphere(center, attackRadius, bossLayer);
        Debug.Log($"잡힌 콜라이더 수: {hits.Length}");
        foreach (Collider c in hits)
        {
            if (c.TryGetComponent(out Health health))
            {
                health.TakeDamage(damage);
            }
        }

        nextAttackTime = Time.time + attackCooldown;

        
    }
}
