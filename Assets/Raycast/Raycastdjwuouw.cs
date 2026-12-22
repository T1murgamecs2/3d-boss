using UnityEngine;

public class Raycastdjwuouw : MonoBehaviour
{
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Debug.DrawLine(ray.origin, hit.point, Color.green);
            Debug.DrawRay(hit.point, hit.normal, Color.blue);
            Debug.Log(hit.normal);
        }
    }
}

