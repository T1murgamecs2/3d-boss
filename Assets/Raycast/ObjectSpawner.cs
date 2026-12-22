using System.Collections.Generic;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Що спавнити")]
    public GameObject prefabToSpawn;
    public GameObject previewPrefab; // інший префаб для водіння перед спавном

    [Header("Налаштування")]
    public float maxDistance = 100f;
    public LayerMask spawnableLayers; // на яких поверхнях можна спавнити
    public int maxObjects = 15;
    public float minDistance = 2f;

    private readonly List<Vector3> spawnedPositions = new List<Vector3>();
    private GameObject previewInstance;

    void Start()
    {
        if (previewPrefab != null)
        {
            previewInstance = Instantiate(previewPrefab);
            previewInstance.SetActive(false);

            foreach (Collider col in previewInstance.GetComponentsInChildren<Collider>())
            {
                col.enabled = false;
            }
        }
    }

    void Update()
    {
        UpdatePreview();

        if (Input.GetMouseButtonDown(0))
        {
            SpawnAtClick();
        }
    }

    void UpdatePreview()
    {
        if (previewInstance == null || Camera.main == null) return;

        if (spawnedPositions.Count >= maxObjects)
        {
            previewInstance.SetActive(false);
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance, spawnableLayers))
        {
            previewInstance.SetActive(true);
            previewInstance.transform.position = hit.point;
            previewInstance.transform.rotation = Quaternion.FromToRotation(Vector3.up, hit.normal);
        }
        else
        {
            previewInstance.SetActive(false);
        }
    }

    void SpawnAtClick()
    {
        if (prefabToSpawn == null || Camera.main == null) return;

        if (spawnedPositions.Count >= maxObjects)
        {
            Debug.Log("Досягнуто ліміт спавну: " + maxObjects);
            return;
        }

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance, spawnableLayers))
        {
            foreach (Vector3 pos in spawnedPositions)
            {
                if (Vector3.Distance(pos, hit.point) < minDistance)
                {
                    Debug.Log("Занадто близько до іншого об'єкта (< " + minDistance + "f)");
                    return;
                }
            }

            Quaternion slopeRotation = Quaternion.FromToRotation(Vector3.up, hit.normal);

            GameObject newObj = Instantiate(prefabToSpawn, hit.point, slopeRotation);
            spawnedPositions.Add(hit.point);

            Debug.Log("Заспавнено " + prefabToSpawn.name + " на " + hit.transform.name);
        }
    }
}

