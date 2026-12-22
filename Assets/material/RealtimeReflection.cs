using UnityEngine;

[RequireComponent(typeof(ReflectionProbe))]
public class RealtimeReflection : MonoBehaviour
{
    private ReflectionProbe reflectionProbe;

    void Start()
    {
        reflectionProbe = GetComponent<ReflectionProbe>();
    }

    void Update()
    {
        // Каждые кадр (или можно сделать по таймеру / при движении) 
        // принудительно заставляем зонд перерисовывать отражение
        reflectionProbe.RenderProbe();
    }
}