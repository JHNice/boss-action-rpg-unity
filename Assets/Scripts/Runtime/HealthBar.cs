using UnityEngine;
using UnityEngine.UI;

// Health의 체력을 Slider(0~1)로 보여 준다. 체력이 바뀔 때만 갱신한다.
public class HealthBar : MonoBehaviour
{
    [SerializeField] Health target;
    [SerializeField] Slider slider;

    void OnEnable()
    {
        target.HealthChanged += Refresh;
    }

    void OnDisable()
    {
        target.HealthChanged -= Refresh;
    }

    void Start()
    {
        Refresh();
    }

    void Refresh()
    {
        slider.value = (float)target.CurrentHealth / target.MaxHealth;
    }
}
