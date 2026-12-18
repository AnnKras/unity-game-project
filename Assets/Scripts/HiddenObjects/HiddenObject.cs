using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class HiddenObject : MonoBehaviour
{
    [SerializeField] private HiddenObjectData data;
    private HiddenObjectManager _manager;
    private bool _isFound;

    public HiddenObjectData Data => data;

    public void Init(HiddenObjectManager manager)
    {
        _manager = manager;
        _isFound = false;
        gameObject.SetActive(true);
    }

    private void OnMouseDown()
    {
        if (_isFound || _manager == null) return;
        _manager.TryCollect(this);
    }

    public void MarkAsFound()
    {
        _isFound = true;
        gameObject.SetActive(false);
    }
}
