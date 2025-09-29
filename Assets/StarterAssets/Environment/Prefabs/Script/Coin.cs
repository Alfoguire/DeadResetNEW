using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotateSpeed = 100f;

    private void Update()
    {
        transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
    }
}
