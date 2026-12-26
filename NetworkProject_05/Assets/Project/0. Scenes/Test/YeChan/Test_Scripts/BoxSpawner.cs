using Unity.Netcode;
using UnityEngine;

public class BoxSpawner : NetworkBehaviour
{
    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private NetworkObject _boxPrefab;

    public override void OnNetworkSpawn()
    {
        if (!IsServer) return;
        BoxSpawn();
    }

    private void BoxSpawn()
    {
        if (!IsServer) return;

        if (_boxPrefab == null)
        {
            return;
        }

        if (_spawnPoints == null || _spawnPoints.Length == 0)
        {
            return;
        }

        foreach (Transform point in _spawnPoints)
        {
            if (point == null) continue;

            NetworkObject box = Instantiate(_boxPrefab, point.position, point.rotation);
            box.Spawn(destroyWithScene: true);
        }
    }
}