using UnityEngine;
using UnityEngine.Events;

public class FinishCheck : MonoBehaviour
{
  [SerializeField] private UnityEvent onFinished;

  private bool deepInside;
  private bool pinguinInside;

  private void OnTriggerEnter(Collider other)
  {
    Debug.Log(other.gameObject.name);
    if (other.CompareTag("Deer")) deepInside = true;
    if (other.CompareTag("Pinguin")) pinguinInside = true;

    if (deepInside && pinguinInside) onFinished.Invoke();
  }

  private void OnTriggerExit(Collider other)
  {
    Debug.Log(other.gameObject.name);
    if (other.CompareTag("Deer")) deepInside = false;
    if (other.CompareTag("Pinguin")) pinguinInside = false;
  }
}
