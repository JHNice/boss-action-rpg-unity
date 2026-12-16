using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.AI;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ClickMove : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField]
    LayerMask groundLayer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }
    void Update()
    {
        if(Mouse.current.rightButton.isPressed)
        {
            Vector2 pos = Mouse.current.position.ReadValue();

            Ray ray = Camera.main.ScreenPointToRay(pos);
            Plane groundPlane = new Plane(Vector3.up, transform.position);
            if (!groundPlane.Raycast(ray, out float enter)) return;
            Vector3 point = ray.GetPoint(enter);

            if (NavMesh.SamplePosition(point, out NavMeshHit navHit, 100f, NavMesh.AllAreas))
            {
                Debug.DrawLine(ray.origin, navHit.position, Color.red, 0.5f);
                agent.SetDestination(navHit.position);
            }
        }
    }
#if UNITY_EDITOR
    void OnDrawGizmos()
    {
        if (agent == null) return;

        Vector3[] corners = agent.path.corners;
        Handles.color = Color.green;
        Gizmos.color = Color.green;
        for (int i = 0; i < corners.Length; i++)
        {
            Gizmos.DrawSphere(corners[i], 0.1f);
            if (i < corners.Length - 1)
            {
                Handles.DrawLine(corners[i], corners[i + 1], 4f);
            }
        }
    }
#endif
}
