using UnityEngine;

public class TriggerSound : MonoBehaviour

{

    // Посилання на AudioSource — перетягнемо його вручну в Inspector

    public AudioSource audioSource;

    // Прапорець: чи гравець зараз всередині зони?
    private bool isInsideTrigger = false;

    // Unity викликає цей метод, коли Collider з тегом "Player" входить в тригер
    private void OnTriggerEnter(Collider other)
    {
        // Перевіряємо тег, щоб не реагувати на всі об'єкти підряд
        // isInsideTrigger захищає від повторного запуску звуку всередині зони
        if (other.gameObject.CompareTag("Player") && !isInsideTrigger)
        {
            audioSource.Play();
            isInsideTrigger = true; // Позначаємо: гравець всередині
        }
    }

    // Unity викликає цей метод, коли об'єкт покидає тригер
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            isInsideTrigger = false; // Скидаємо — наступного разу звук зіграє знову
        }
    }
}