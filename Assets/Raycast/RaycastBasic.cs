using UnityEngine;

public class RaycastBasic : MonoBehaviour
{
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log("Під курсором: " + hit.transform.name);
            Debug.Log("Відстань: " + hit.distance.ToString("F2") + "м");
        }
        // Тільки об'єкти на шарі "Interactable"
        LayerMask mask = LayerMask.GetMask("Interactable");

        if (Physics.Raycast(ray, out hit, 100f, mask))
        {
            Debug.Log("Знайдено інтерактивний об'єкт: " + hit.transform.name);
        }
        
       
    }
}
