using UnityEngine;

public class ModelOnclick : MonoBehaviour
{
    public GameObject obj;
    private void OnMouseDown()
    {
        if (obj != null)
        {
            obj.SetActive(true);
            Debug.Log("?????" + obj.name);
        }
    }
}
