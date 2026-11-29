using UnityEngine;
using System.Collections.Generic;
using System;

public class ClientManager : MonoBehaviour
{
    public List<GameObject> clientPrefabs;
    public List<double> clientSpawnChances;
    [NonSerialized] public List<double> currentClientSpawnChances;

    [SerializeField] private GameObject managerClientPrefab;
    private bool managerSpawnedToday = true;

    [SerializeField] public Vector3 clientsSpawnCoordinates;
    [SerializeField] private int summonedClients;
    [SerializeField] private int defaultCilentsStartQueue;

    private void Start() => GameManager.singleton.nextDay += () => managerSpawnedToday = false;

    public Client GetClient()
    {
        if (!managerSpawnedToday)
        {
            managerSpawnedToday = true;
            return SpawnClient(managerClientPrefab);
        }
        if (summonedClients > defaultCilentsStartQueue)
            return SpawnClient(clientPrefabs.Randomize(clientSpawnChances));
        else
            return SpawnClient(clientPrefabs[0]);

    }

    public Client GetDefaultClient() => SpawnClient(clientPrefabs[0]);

    private Client SpawnClient(GameObject selectedPrefab)
    {
        Client newClient = Instantiate(selectedPrefab).GetComponent<Client>();
        newClient.transform.position = clientsSpawnCoordinates;
        newClient.Spawned();
        summonedClients++;
        return newClient;
    }
}