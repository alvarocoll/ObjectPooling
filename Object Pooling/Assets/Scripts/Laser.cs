using UnityEngine;

public class Laser : MonoBehaviour
{
    [SerializeField] private float laserSpeed = 5f;
    [SerializeField] private Rigidbody2D laserRb;

  

    private void OnEnable()
    {
        laserRb.linearVelocity = Vector2.up * laserSpeed;
    }

    private void OnCollisionEnter2D()
    {
        //Destroy(gameObject);
        gameObject.SetActive(false); // En lugar de destruir el objeto, lo desactivamos para que pueda ser reutilizado por el pool
    }




}
