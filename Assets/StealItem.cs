using UnityEngine;

public class StealItem : MonoBehaviour
{
    private GameObject nearbyItem = null;

    // 물건을 붙일 위치
    public Transform holdPoint;

    void Update()
    {
        if (nearbyItem != null)
        {
            // Rigidbody가 있으면 비활성화 
            Rigidbody rb = nearbyItem.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
                rb.useGravity = false;
            }

            Collider col = nearbyItem.GetComponent<Collider>();
            if (col != null)
            {
                col.enabled = false;
            }

            // 도둑 손 위치에 고정
            nearbyItem.transform.SetParent(holdPoint);
            nearbyItem.transform.localPosition = Vector3.zero;
            nearbyItem.transform.localRotation = Quaternion.identity;

            Debug.Log("Main DB USB Stolen" + nearbyItem.name);
            nearbyItem = null;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("USB"))
        {
            nearbyItem = other.gameObject;
            Debug.Log("Getting close to USB" + other.name);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("USB") && other.gameObject == nearbyItem)
        {
            nearbyItem = null;
            Debug.Log("Moving far from USB");
        }
    }
}