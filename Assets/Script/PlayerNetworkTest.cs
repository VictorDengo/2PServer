using Mirror;
using UnityEngine;

public class PlayerNetworkTest : NetworkBehaviour
{
    void Start()
    {
        if (isLocalPlayer)
        {
            Debug.Log("Sou o jogador local!");

            // Test message after a short delay to ensure connection is ready
            Invoke(nameof(TestNetworkMessage), 1f);
        }
        else
        {
            Debug.Log("Sou um jogador remoto conectado!");
        }
    }

    void TestNetworkMessage()
    {
        if (isLocalPlayer)
        {
            CmdSendMessageToServer("Hello from client!");
        }
    }

    [Command]
    public void CmdSendMessageToServer(string message)
    {
        Debug.Log("Servidor recebeu: " + message);
        RpcSendMessageToClients(message);
    }

    [ClientRpc]
    void RpcSendMessageToClients(string message)
    {
        Debug.Log("Mensagem recebida no cliente: " + message);
    }

    void OnDestroy()
    {
        // Clean up any pending invokes when object is destroyed
        CancelInvoke();
    }
}