using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;

class ClientServerJoin : MonoBehaviour
{
    [SerializeField] private string _serverAddress = "26.155.54.166";
    [SerializeField] private string _serverAddress2 = "26.168.65.97";
    [SerializeField] private ushort _serverPort = 7777;

    private string _currentAddress;

    private void Start()
    {
        _currentAddress = _serverAddress;
    }

    private void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.J))
        {
            if(NetworkManager.Singleton.IsClient || NetworkManager.Singleton.IsServer) return;

            UnityTransport transport = NetworkManager.Singleton.GetComponent<UnityTransport>();

            if(transport == null)
            {
                Debug.LogError("No UnityTransport component found on NetworkManager.");
                return;
            }

            transport.SetConnectionData(_currentAddress, _serverPort);

            Debug.Log("Client Joined");

            NetworkManager.Singleton.StartClient();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            Debug.Log("Host Started");

            NetworkManager.Singleton.StartHost();
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            _currentAddress = _serverAddress;
            Debug.Log("Selected Host 1");
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            _currentAddress = _serverAddress2;
            Debug.Log("Selected Host 2");
        }
    }
}