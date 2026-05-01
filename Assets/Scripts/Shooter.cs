using UnityEngine;
using UnityEngine.InputSystem; 

public class Shooter : MonoBehaviour
{
    [SerializeField] private Transform shootPoint;      
    [SerializeField] private GameObject target;         
    [SerializeField] private GameObject bulletPrefab;   
    [SerializeField] private float timeToHit = 1.0f;

    void Update()
    {
        Vector2 screenPos = Mouse.current.position.ReadValue(); 
        
        Vector3 targetPosition = Camera.main.ScreenToWorldPoint(screenPos);
        targetPosition.z = 0;
        if (target != null) target.transform.position = targetPosition;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (bulletPrefab != null && shootPoint != null)
            {
                GameObject newBullet = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);
                
                Vector2 startPos = shootPoint.position;
                Vector2 endPos = targetPosition;
                Vector2 distance = endPos - startPos;
                Vector2 gravity = Physics2D.gravity;

               
                Vector2 velocity = (distance / timeToHit) - (0.5f * gravity * timeToHit);

                
                Bullet bulletScript = newBullet.GetComponent<Bullet>();
                if (bulletScript != null)
                {
                    bulletScript.SetVelocity(velocity);
                }
            }
        }
    }
}