using UnityEngine;
using UnityEngine.UI;

public class CoinCounter : MonoBehaviour
{
    public static CoinCounter instance;
    public Text coinText;
    private int coinCount = 0;
    private Canvas coinCanvas;

    void Start()
    {
        Debug.Log("CoinCounter: Start() llamado");
        
        if (instance == null)
        {
            instance = this;
            Debug.Log("CoinCounter: Instance creada");
        }
        else
        {
            Debug.Log("CoinCounter: Ya existe una instancia, destruyendo este");
            Destroy(gameObject);
            return;
        }

        // Siempre crear un nuevo Canvas visible
        CreateCoinUI();
    }

    void CreateCoinUI()
    {
        // Crear Canvas
        GameObject canvasObj = new GameObject("CoinCanvas");
        Canvas coinCanvas = canvasObj.AddComponent<Canvas>();
        coinCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        coinCanvas.sortingOrder = 100; // Asegurar que esté arriba de todo

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // Agregar GraphicRaycaster
        GraphicRaycaster raycaster = canvasObj.AddComponent<GraphicRaycaster>();

        // Crear Text
        GameObject textObj = new GameObject("CoinText");
        textObj.transform.SetParent(canvasObj.transform, false);
        coinText = textObj.AddComponent<Text>();
        coinText.text = "Monedas: 0";
        coinText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        coinText.fontSize = 80;
        coinText.fontStyle = FontStyle.Bold;
        coinText.color = Color.yellow;
        coinText.alignment = TextAnchor.UpperLeft;
        coinText.horizontalOverflow = HorizontalWrapMode.Overflow;
        coinText.verticalOverflow = VerticalWrapMode.Overflow;

        // Posición: esquina superior izquierda con más espacio
        RectTransform rectTransform = textObj.GetComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0, 1); // Arriba a la izquierda
        rectTransform.anchorMax = new Vector2(0, 1); // Arriba a la izquierda
        rectTransform.pivot = new Vector2(0, 1);     // Esquina superior izquierda como referencia
        rectTransform.anchoredPosition = new Vector2(30, -30);
        rectTransform.sizeDelta = new Vector2(500, 150);

        Debug.Log("✓ CoinUI creado en esquina superior izquierda - VISIBLE");
    }

    void ConfigureCoinText()
    {
        coinText.text = "Monedas: 0";
        coinText.fontSize = 60;
        coinText.fontStyle = FontStyle.Bold;
        coinText.color = Color.yellow;
        coinText.alignment = TextAnchor.UpperLeft;
        
        RectTransform rectTransform = coinText.GetComponent<RectTransform>();
        if (rectTransform != null)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.zero;
            rectTransform.anchoredPosition = new Vector2(50, -50);
            rectTransform.sizeDelta = new Vector2(400, 100);
        }

        Debug.Log("CoinCounter inicializado. Text encontrado: " + coinText.gameObject.name);
    }

    public static void AddCoin()
    {
        if (instance != null)
        {
            AudioManager.PlayCoinSound();
            instance.coinCount++;
            instance.UpdateDisplay();
            Debug.Log("Moneda agarrada. Total: " + instance.coinCount);
        }
    }

    void UpdateDisplay()
    {
        if (coinText != null)
        {
            coinText.text = "Monedas: " + coinCount;
            Debug.Log("Texto actualizado a: " + coinText.text);
        }
    }

    public int GetCoinCount()
    {
        return coinCount;
    }

    public void ResetCoins()
    {
        coinCount = 0;
        UpdateDisplay();
    }
}
