using UnityEngine;

public class InteractableDoor : MonoBehaviour
{
    [SerializeField] private Transform hinge;
    [SerializeField] private float openAngle = 105f;
    [SerializeField] private float animationSpeed = 2.5f;
    private bool isOpen;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    private void Awake()
    {
        if (hinge == null) hinge = transform;
        closedRotation = hinge.localRotation;
        openRotation = closedRotation * Quaternion.Euler(0f, openAngle, 0f);
    }
    public void Toggle()
    {
        isOpen = !isOpen;
        StopAllCoroutines();
        StartCoroutine(RotateDoor(isOpen ? openRotation : closedRotation));
    }
    private System.Collections.IEnumerator RotateDoor(Quaternion target)
    {
        while (Quaternion.Angle(hinge.localRotation, target) > 0.2f)
        {
            hinge.localRotation = Quaternion.Slerp(hinge.localRotation, target, Time.deltaTime * animationSpeed);
            yield return null;
        }
        hinge.localRotation = target;
    }
}
