
using UnityEngine;
using TMPro;

public class Finish : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
    [SerializeField] private TMP_Text _timeText;
    [SerializeField] private MonoBehaviour _playerController;

    private bool finished = false;

    private void Start()
    {
        _panel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !finished)
        {
            finished = true;

            float time = Time.timeSinceLevelLoad;

            _timeText.text = "Время прохождения: " +
                             time.ToString("F2") + " секунд";

            _panel.SetActive(true);

            Time.timeScale = 0f;
            _playerController.enabled = false;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("Уровень пройден!");
        }
    }
}

