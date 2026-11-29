using UnityEngine;

public class CylinderCollision : MonoBehaviour
{
    public delegate void CubeHitDelegate();
    public static event CubeHitDelegate OnCubeHit;

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Cube"))
        {
            if (OnCubeHit != null)
            {
                OnCubeHit();
            }
        }
    }
}
