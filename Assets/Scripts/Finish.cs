using UnityEngine;

public class Finish : MonoBehaviour
{
    private bool finished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !finished)
        {
            finished = true;

            float time = Time.timeSinceLevelLoad;

            Debug.Log("Уровень пройден!");
            Debug.Log("Время прохождения: " + time.ToString("F2") + " секунд");
        }
    }
}
