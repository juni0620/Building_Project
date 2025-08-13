using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Cinemachine;





public class CCTVController : MonoBehaviour
{
    [Header("시야 설정")]
    public float viewAngle = 45f;
    public float viewDistance = 10f;
    public LayerMask detectionMask;

    [Header("Spotlight 설정")]
    public Light spotlight;

    [Header("Cinemachine 설정")]
    public CinemachineCamera cctvCamera;
    public float cameraActiveTime = 3f;

    private Dictionary<GameObject, float> detectedThieves = new Dictionary<GameObject, float>();
    private List<(GameObject thief, float enterTime, float exitTime)> detectionLog = new List<(GameObject, float, float)>();

    private HashSet<GameObject> currentlyVisible = new HashSet<GameObject>();

    private AudioSource audioSource;


    void Update()
    {
        DetectThieves();
        UpdateSpotlight();
        audioSource = GetComponent<AudioSource>();
    }

    void DetectThieves()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, viewDistance, detectionMask);
        currentlyVisible.Clear();

        foreach (Collider col in hits)
        {
            if (col.CompareTag("Thief"))
            {
                GameObject thief = col.gameObject;
                Vector3 dirToThief = (thief.transform.position - transform.position).normalized;
                float angle = Vector3.Angle(transform.forward, dirToThief);

                if (angle < viewAngle / 2f)
                {
                    Ray ray = new Ray(transform.position, dirToThief);
                    if (Physics.Raycast(ray, out RaycastHit hit, viewDistance))
                    {
                        if (hit.collider.gameObject == thief)
                        {
                            currentlyVisible.Add(thief);

                            if (!detectedThieves.ContainsKey(thief))
                            {
                                // 처음 감지
                                detectedThieves[thief] = Time.time;
                                ActivateCCTVCamera();
                                Debug.Log("Detection Start : " + thief.name);
                            }
                        }
                    }
                }
            }
        }

        List<GameObject> toRemove = new List<GameObject>();
        foreach (var kvp in detectedThieves)
        {
            GameObject thief = kvp.Key;

            if (!currentlyVisible.Contains(thief))
            {
                float enterTime = kvp.Value;
                float exitTime = Time.time;

                detectionLog.Add((thief, enterTime, exitTime));

                foreach (var log in detectionLog)
                {
                    string name = log.thief != null ? log.thief.name : "Unknown";
                    Debug.Log($"Detection Log - {name}: {log.enterTime:F1}s ~ {log.exitTime:F1}s");
                }

                float duration = exitTime - enterTime;
                if (duration >= 5f)
                {
                    Alarm(thief, duration);
                }

                Debug.Log($"Detection Over: {thief.name}, {enterTime:F1}s ~ {exitTime:F1}s");

                toRemove.Add(thief);
            }
        }

        foreach (GameObject t in toRemove)
        {
            detectedThieves.Remove(t);
        }
    }

    void Alarm(GameObject thief, float duration)
    {
        Debug.Log($"🚨 [ALARM] {thief.name} Detected for ({duration:F1}sec)");
        
        if (audioSource != null && !audioSource.isPlaying)
        {
            audioSource.Play(); // Play 경고음
        }
    }

    void ActivateCCTVCamera()
    {
        if (cctvCamera != null)
        {
            cctvCamera.Priority = 20; // 높은 우선순위로 전환
            StartCoroutine(DeactivateCameraAfterDelay());
        }
    }

    IEnumerator DeactivateCameraAfterDelay()
    {
        yield return new WaitForSeconds(cameraActiveTime);
        if (cctvCamera != null)
        {
            cctvCamera.Priority = 0; // 다시 낮춤
        }
    }

    void UpdateSpotlight()
    {
        if (spotlight != null)
        {
            spotlight.spotAngle = viewAngle;
            spotlight.range = viewDistance;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, viewDistance);

        Vector3 leftDir = Quaternion.Euler(0, -viewAngle / 2f, 0) * transform.forward * viewDistance;
        Vector3 rightDir = Quaternion.Euler(0, viewAngle / 2f, 0) * transform.forward * viewDistance;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + leftDir);
        Gizmos.DrawLine(transform.position, transform.position + rightDir);
    }
}


