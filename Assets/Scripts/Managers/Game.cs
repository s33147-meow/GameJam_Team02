using System.Security;
using UnityEngine;

public class Game : MonoBehaviour
{
    private static Game m_instance;
    public bool Exists => m_instance != null;

    [SerializeField] private BeatManager m_beatManager;
    public BeatManager BeatManager => m_beatManager;

    private void Awake() {
        if (m_instance != null) {
            Destroy(gameObject);
            return;
        }
        m_instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
