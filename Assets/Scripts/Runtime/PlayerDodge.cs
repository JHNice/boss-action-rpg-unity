using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

public class PlayerDodge : MonoBehaviour
{
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float dodgeDistance = 3f;
    NavMeshAgent agent;
    InputAction dodgeAction;
    [SerializeField] float dodgeSpeed = 20f;
    bool isDodging;
    Vector3 dodgeTarget;
    [SerializeField] float dodgeCooldown = 8f;
    float nextDodgeTime;
    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        dodgeAction = new InputAction("Dodge", InputActionType.Button, "<Keyboard>/space");
    }

    private void OnEnable()
    {
        dodgeAction.performed += OnDodge;
        dodgeAction.Enable();
    }

    void OnDisable()
    {
        dodgeAction.performed -= OnDodge;
        dodgeAction.Disable();
    }

    void OnDodge(InputAction.CallbackContext context)
    {
        if (Time.time < nextDodgeTime) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (!Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer)) return;

        Vector3 offset = hit.point - transform.position;
        offset.y = 0f;
        offset = Vector3.ClampMagnitude(offset, dodgeDistance);

        Vector3 target = transform.position + offset;
        target.y = hit.point.y;

        if (agent.Raycast(target, out NavMeshHit navHit))
            target = navHit.position;

        Debug.DrawLine(transform.position, target, Color.purple, 1f);

        agent.ResetPath();
        dodgeTarget = target;
        isDodging = true;
        nextDodgeTime = Time.time + dodgeCooldown;
    }

    private void Update()
    {
        if (!isDodging) return;

        Vector3 toTarget = dodgeTarget - transform.position;
        toTarget.y = 0f;

        float step = dodgeSpeed * Time.deltaTime;
        agent.Move(Vector3.ClampMagnitude(toTarget, step));

        if (toTarget.magnitude <= step)
        {
            isDodging = false;
        }


    }
}