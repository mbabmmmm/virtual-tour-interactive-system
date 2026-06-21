using UnityEngine;
using UnityEngine.SceneManagement;

public class ClickObjectFromCamera : MonoBehaviour
{
    [Header("Scene Jump")]
    [SerializeField] private string triggerObjectName = "JiaoHuZuJian";
    [SerializeField] private string targetSceneName = "SampleScene";
    [SerializeField] private bool allowNameContains = true;

    void Update()
    {
        // ?????????????
        if (Input.GetMouseButtonDown(0))
        {
            // ????????????????????
            Camera cam = ResolveActiveCamera();
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // ??????????????
            if (Physics.Raycast(ray, out hit))
            {
                //Debug.Log("???????" + hit.collider.gameObject.name);
                if (IsTriggerObject(hit.collider.gameObject.name))
                {
                    GomokuReturnContext.PreviousSceneName = SceneManager.GetActiveScene().name;
                    if (!string.IsNullOrWhiteSpace(targetSceneName))
                    {
                        SceneManager.LoadScene(targetSceneName);
                    }
                }
            }
        }
    }

    private Camera ResolveActiveCamera()
    {
        return ActiveCameraResolver.ResolveInteractionCamera();
    }

    private bool IsTriggerObject(string objectName)
    {
        if (string.IsNullOrWhiteSpace(triggerObjectName) || string.IsNullOrWhiteSpace(objectName))
        {
            return false;
        }

        if (objectName == triggerObjectName)
        {
            return true;
        }

        return allowNameContains && objectName.Contains(triggerObjectName);
    }
}