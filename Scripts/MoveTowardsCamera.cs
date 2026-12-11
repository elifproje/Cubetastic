using UnityEngine;

public class MoveTowardsCamera : MonoBehaviour
{
    public Transform cameraTransform; // Kameranýn transformu
    public float speed = 5f; // Hareket hýzý

    void Update()
    {
        // Kameraya doðru yönelme
        Vector3 direction = (cameraTransform.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }
}