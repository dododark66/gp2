using UnityEngine;
using UnityEngine.UIElements;

public class PauseManager : Singleton<PauseManager>
{
    [SerializeField] UIDocument m_pauseMenuUI;

    bool m_isPaused = false;
    float m_previousTimeScale = 1f;

    protected override void Awake()
    {
        base.Awake();

        if( m_pauseMenuUI )
        {
            m_pauseMenuUI.enabled = false;
        }
    }

    public void TogglePause()
    {
        if( m_isPaused )
        {
            Unpause();
        }
        else
        {
            Pause();
        }
    }

    void Pause()
    {
        m_isPaused = true;
        m_previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        if( m_pauseMenuUI )
        {
            m_pauseMenuUI.enabled = true;
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;

            VisualElement root = m_pauseMenuUI.rootVisualElement;
            Button continueButton = root.Q<Button>( "pauseContinue" );
            continueButton.clicked += Unpause;

            Button exitButton = root.Q<Button>( "pauseExit" );
            exitButton.clicked += Exit;
        }
    }

    void Unpause()
    {
        m_isPaused = false;
        Time.timeScale = m_previousTimeScale;
        if( m_pauseMenuUI )
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;

            VisualElement root = m_pauseMenuUI.rootVisualElement;
            Button continueButton = root.Q<Button>( "pauseContinue" );
            continueButton.clicked -= Unpause;

            Button exitButton = root.Q<Button>( "pauseExit" );
            exitButton.clicked -= Exit;

            m_pauseMenuUI.enabled = false;
        }
    }

    void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#endif

        Application.Quit();
    }

    public bool IsPaused() => m_isPaused;
}