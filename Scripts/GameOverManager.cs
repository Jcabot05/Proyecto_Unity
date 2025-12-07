using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager instance;
    private Canvas gameOverCanvas;
    private bool isGameOver = false;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        CreateGameOverUI();
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(KeyCode.Space))
        {
            RestartGame();
        }
    }

    void CreateGameOverUI()
    {
        GameObject canvasObj = new GameObject("GameOverCanvas");
        gameOverCanvas = canvasObj.AddComponent<Canvas>();
        gameOverCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<GraphicRaycaster>();

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        GameObject panelObj = new GameObject("Panel");
        panelObj.transform.SetParent(gameOverCanvas.transform, false);
        Image panelImage = panelObj.AddComponent<Image>();
        panelImage.color = new Color(0, 0, 0, 0.8f);
        
        RectTransform panelRect = panelObj.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        GameObject textObj = new GameObject("GameOverText");
        textObj.transform.SetParent(panelObj.transform, false);
        Text gameOverText = textObj.AddComponent<Text>();
        gameOverText.text = "¡MORISTE!";
        gameOverText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        gameOverText.fontSize = 120;
        gameOverText.fontStyle = FontStyle.Bold;
        gameOverText.alignment = TextAnchor.MiddleCenter;
        gameOverText.color = new Color(1, 0, 0, 1); // Rojo puro
        gameOverText.horizontalOverflow = HorizontalWrapMode.Overflow;
        gameOverText.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        // Crear texto de instrucciones
        GameObject instructionObj = new GameObject("InstructionText");
        instructionObj.transform.SetParent(panelObj.transform, false);
        Text instructionText = instructionObj.AddComponent<Text>();
        instructionText.text = "Presiona ESPACIO para reiniciar";
        instructionText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        instructionText.fontSize = 50;
        instructionText.fontStyle = FontStyle.Bold;
        instructionText.alignment = TextAnchor.MiddleCenter;
        instructionText.color = Color.white;
        instructionText.horizontalOverflow = HorizontalWrapMode.Overflow;
        instructionText.verticalOverflow = VerticalWrapMode.Overflow;

        RectTransform instructionRect = instructionObj.GetComponent<RectTransform>();
        instructionRect.anchorMin = new Vector2(0.5f, 0.3f);
        instructionRect.anchorMax = new Vector2(0.5f, 0.3f);
        instructionRect.anchoredPosition = Vector2.zero;
        instructionRect.sizeDelta = new Vector2(1000, 200);

        // Ocultar el canvas al inicio
        gameOverCanvas.gameObject.SetActive(false);
        Debug.Log("GameOverUI creado correctamente");
    }

    public static void ShowGameOver()
    {
        if (instance != null)
        {
            Debug.Log("Mostrando Game Over");
            AudioManager.PlayGameOverSound();
            AudioManager.PauseBackgroundMusic();
            instance.isGameOver = true;
            instance.gameOverCanvas.gameObject.SetActive(true);
            Time.timeScale = 0f; // Pausar el juego
        }
        else
        {
            Debug.LogError("GameOverManager instance no encontrado!");
        }
    }

    void RestartGame()
    {
        Debug.Log("Reiniciando juego");
        Time.timeScale = 1f; // Reanudar el tiempo
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
