using System.Collections;
using TMPro;
using UnityEngine;

public class WaveUIManager : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("El componente de texto (TextMeshProUGUI) que mostrará el número de ronda.")]
    [SerializeField] private TextMeshProUGUI waveText;
    [Tooltip("El Spawner de rondas de la escena.")]
    [SerializeField] private EnemyWaveSpawner waveSpawner;

    [Header("Configuración HUD VR")]
    [Tooltip("Distancia frente a la cámara a la que aparecerá el texto.")]
    [SerializeField] private float distanceFromCamera = 1.5f;
    [Tooltip("Altura respecto al centro de la cámara.")]
    [SerializeField] private float heightOffset = -0.2f;

    private Transform playerCameraTransform;
    private Canvas canvasComponent;
    private Coroutine displayCoroutine;

    private void Awake()
    {
        canvasComponent = GetComponent<Canvas>();
    }

    private void Start()
    {
        if (canvasComponent != null)
        {
            canvasComponent.renderMode = RenderMode.WorldSpace;
        }

        if (Camera.main != null)
        {
            playerCameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogError("No se encontró ninguna MainCamera para el HUD de VR.");
        }

        if (waveSpawner != null)
        {
            waveSpawner.OnWaveCompleted += ShowWaveCompletedUI;
        }

        if (waveText != null)
        {
            waveText.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (waveSpawner != null)
        {
            waveSpawner.OnWaveCompleted -= ShowWaveCompletedUI;
        }
    }

    private void ShowWaveCompletedUI(int completedWaveNumber)
    {
        if (displayCoroutine != null)
        {
            StopCoroutine(displayCoroutine);
        }

        displayCoroutine = StartCoroutine(DisplayWaveRoutine(completedWaveNumber));
    }

    private IEnumerator DisplayWaveRoutine(int waveNumber)
    {
        if (waveText != null)
        {
          
            if (playerCameraTransform != null)
            {
                transform.position = playerCameraTransform.position +
                                     (playerCameraTransform.forward * distanceFromCamera) +
                                     (Vector3.up * heightOffset);

                transform.rotation = Quaternion.LookRotation(transform.position - playerCameraTransform.position);
            }

            waveText.text = $"RONDA {waveNumber} COMPLETADA";
            waveText.gameObject.SetActive(true);

            yield return new WaitForSeconds(3f);

            waveText.gameObject.SetActive(false);
        }

        displayCoroutine = null;
    }
}