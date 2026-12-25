using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private PlayerVisual _visual;
    [SerializeField] private FieldOfView _fieldOfView;
    [SerializeField] private PlayerDetection _detection;

    public override void OnNetworkSpawn()
    {
        _visual.ShowMesh(IsOwner);

        if (!IsOwner)
        {
            _fieldOfView.gameObject.SetActive(false);
            _detection.gameObject.SetActive(false);
        }
    }
}
