using TMPro;
using UnityEngine;

public class TextFinish : MonoBehaviour
{
   [SerializeField] private TMP_Text text;

   
   public void ShowMessage()
   {
      text.text = "Agents Arrived";
      text.gameObject.SetActive(true);
   }
    
}
