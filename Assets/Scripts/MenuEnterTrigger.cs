using UnityEngine;

public class MenuEnterTrigger : MonoBehaviour
{
    public Transform AssociatedCameraPosition;

    [SerializeField] private Canvas AssociatedCanvas;

    public Canvas EnableCanvas()
    {
        AssociatedCanvas.gameObject.SetActive(true);

        return AssociatedCanvas;
    }

    public void DisableCanvas()
    {
        AssociatedCanvas.gameObject.SetActive(false);
    }
}
