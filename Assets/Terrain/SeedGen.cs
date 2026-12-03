using UnityEngine;

public class Offset : MonoBehaviour
{
    public static float offsetX;
    public static float offsetY;
    
    void Start()
    {
        offsetX = Random.Range(0f, 9999f);
        offsetY = Random.Range(0f, 9999f);
        Debug.Log(offsetX);
        Debug.Log(offsetY);
    }
}
