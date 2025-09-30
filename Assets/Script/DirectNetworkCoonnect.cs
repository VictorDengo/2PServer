using Mirror;
using UnityEngine;

public class DirectNetworkConnect : MonoBehaviour
{
    [Header("Configuração de IP")]
    public string serverIP = "192.168.1.4"; // IP do host
    public bool isHost = true; // Defina true no PC host e false no client

    void Start()
    {
        // Wait a frame to ensure NetworkManager is fully initialized
        Invoke(nameof(InitializeNetwork), 0.1f);
    }

    void InitializeNetwork()
    {
        if (isHost)
        {
            StartHostMode();
        }
        else
        {
            StartClientMode();
        }
    }

    void StartHostMode()
    {
        if (NetworkManager.singleton != null)
        {
            NetworkManager.singleton.StartHost();
            Debug.Log("Servidor iniciado automaticamente no PC host");
        }
        else
        {
            Debug.LogError("NetworkManager not found!");
        }
    }

    void StartClientMode()
    {
        if (NetworkManager.singleton != null)
        {
            NetworkManager.singleton.networkAddress = serverIP;
            NetworkManager.singleton.StartClient();
            Debug.Log("Cliente tentando conectar automaticamente em: " + serverIP);
        }
        else
        {

        }
        {
            Debug.LogError("NetworkManager not found!");
        }
    }

    void OnApplicationQuit()
    {
        SafeShutdown();
    }

    void SafeShutdown()
    {
        if (NetworkManager.singleton != null)
        {
            if (NetworkServer.active && NetworkClient.active)
            {
                // Host mode
                NetworkManager.singleton.StopHost();
            }
            else if (NetworkClient.active)
            {
                // Client mode
                NetworkManager.singleton.StopClient();
            }
            else if (NetworkServer.active)
            {
                // Server only mode
                NetworkManager.singleton.StopServer();
            }
        }
    }
}