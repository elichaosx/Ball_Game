using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Button))]
public class MenuButton : MonoBehaviour
{
    public enum ActionType { AbrirVentanaUI, CambiarEscena }
    
    [Header("Tipo de Acción")]
    [SerializeField] private ActionType actionType;

    [Header("Configuración")]
    [Tooltip("Escribe el ID de la ventana (si es UI) o el nombre exacto de la escena (si es cambio de escena).")]
    [SerializeField] private string targetName;

    private void Start()
    {
        Button btn = GetComponent<Button>();
        btn.onClick.AddListener(OnClickAction);
    }

    private void OnClickAction()
    {
        if (actionType == ActionType.AbrirVentanaUI)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowWindow(targetName);
            }
        }
        else if (actionType == ActionType.CambiarEscena)
        {
            Time.timeScale = 1f; 
            SceneManager.LoadScene(targetName);
        }
    }
}