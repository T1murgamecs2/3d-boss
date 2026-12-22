using UnityEngine;

public class RaycastColorChanger : MonoBehaviour
{
    [Header("Кольори")]
    public Color правий = Color.blue;
    public Color лівий = Color.green;

    void Update()
    {
        if (Camera.main == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        // Тільки об'єкти на шарі "Clickable"
        LayerMask mask = LayerMask.GetMask("Clickable");

        if (Physics.Raycast(ray, out hit, 100f, mask))
        {
            Debug.DrawLine(ray.origin, hit.point, Color.yellow);
            Debug.DrawRay(hit.point, hit.normal * 2f, Color.magenta);

            Renderer rend = hit.transform.GetComponent<Renderer>();

            if (rend != null)
            {
                if (Input.GetMouseButtonDown(0))
                {
                    rend.material.color = правий;
                    Debug.Log("left click for " + hit.transform.name);
                }

                if (Input.GetMouseButtonDown(1))
                {
                    rend.material.color = лівий;
                    Debug.Log("right click for " + hit.transform.name);
                }
            }
        }
    }
}

