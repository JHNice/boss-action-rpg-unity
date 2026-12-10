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
        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector2 pos = Mouse.current.position.ReadValue();
            
            Ray ray = Camera.main.ScreenPointToRay(pos);
            RaycastHit hit;
            if(Physics.Raycast(ray, out hit, 100f, groundLayer))
            {
                Debug.DrawLine(ray.origin, hit.point, Color.red, 3f);
                Debug.Log($"Right click : {hit.point}");
                agent.SetDestination(hit.point);
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * 100f, Color.yellow, 3f);
                Debug.Log("허공");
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
