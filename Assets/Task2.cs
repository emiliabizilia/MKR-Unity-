using UnityEngine;

public class VectorProduct : MonoBehaviour
{
    void Start()
    {
        Vector3 a = new Vector3(1, -5, 4);
        Vector3 b = new Vector3(2, 2, -6);

        Vector3 crossProduct = Vector3.Cross(a, b);

        Debug.Log("Вектор a = " + a);
        Debug.Log("Вектор b = " + b);
        Debug.Log("Векторний добуток a × b = " + crossProduct);
    }
}