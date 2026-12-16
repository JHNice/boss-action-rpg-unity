using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

// 플레이어와 보스의 죽음을 듣고 승패를 정한다. 결과 화면과 재시작을 맡는다.
public class BattleManager : MonoBehaviour
{
    [SerializeField] Health playerHealth;
    [SerializeField] Health bossHealth;
    [SerializeField] BossAttack bossAttack;
    [SerializeField] ClickMove clickMove;
    [SerializeField] PlayerDodge playerDodge;
    [SerializeField] PlayerAttack playerAttack;
    [SerializeField] GameObject resultPanel;
    [SerializeField] TMP_Text resultText;

    bool isOver;

    void Start()
    {
        resultPanel.SetActive(false);
    }

    void OnEnable()
    {
        playerHealth.Died += OnPlayerDied;
        bossHealth.Died += OnBossDied;
    }

    void OnDisable()
    {
        playerHealth.Died -= OnPlayerDied;
        bossHealth.Died -= OnBossDied;
    }

    void OnPlayerDied() => EndBattle("DEFEAT");
    void OnBossDied() => EndBattle("VICTORY");

    void EndBattle(string message)
    {
        // 이미 결과가 났으면 무시한다 (승리 뒤 남은 장판에 맞아 죽는 경우 등).
        if (isOver) return;
        isOver = true;

        bossAttack.StopAttack();

        // 조작을 끈다. 끄면 각 스크립트의 OnDisable에서 입력 구독도 풀린다.
        clickMove.enabled = false;
        playerDodge.enabled = false;
        playerAttack.enabled = false;

        if (playerHealth.TryGetComponent(out NavMeshAgent agent))
            agent.isStopped = true;

        resultText.text = message;
        resultPanel.SetActive(true);
    }

    // 재시작 버튼의 OnClick에 연결한다.
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
