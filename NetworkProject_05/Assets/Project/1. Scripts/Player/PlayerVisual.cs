using UnityEngine;
using UnityEngine.Rendering;

public class PlayerVisual : MonoBehaviour
{
    [SerializeField] private MeshRenderer _stencilObjectMeshRenderer;
    [SerializeField] private MeshRenderer _litMeshRenderer;

    public void ShowMesh(bool isOwner)
    {
        if (isOwner)
        {
            _stencilObjectMeshRenderer.gameObject.SetActive(false);
            _litMeshRenderer.gameObject.SetActive(true);
        }
        else
        {
            _stencilObjectMeshRenderer.gameObject.SetActive(true);
            _litMeshRenderer.gameObject.SetActive(false);
        }
    }

    public void ShowShadow()
    {
        _stencilObjectMeshRenderer.shadowCastingMode = ShadowCastingMode.On;
    }

    public void HideShadow()
    {
        _stencilObjectMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
    }
}
