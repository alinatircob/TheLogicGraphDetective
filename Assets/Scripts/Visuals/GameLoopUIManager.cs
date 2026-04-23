using UnityEngine;
using TMPro;
using The_Detective.Events;
using UnityEngine.SceneManagement;

namespace The_Detective.Visuals
{
    public class GameLoopUIManager : MonoBehaviour
    {
        [Header("Ecranul de Final")]
        public GameObject endgamePanel;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI feedbackText;

        private void Start()
        {
            endgamePanel.SetActive(false);
            GameEventManager.OnGameEnded += ShowEndScreen;
        }
        
        public void OnSolveCaseButtonClicked()
        {
            GameEventManager.TriggerSolveCaseRequested();
        }

        private void ShowEndScreen(bool isVictory, string feedback)
        {
            endgamePanel.SetActive(true);

            if (isVictory)
            {
                titleText.text = "CAZ REZOLVAT";
                titleText.color = Color.green;
            }
            else
            {
                titleText.text = "INVESTIGAȚIE EȘUATĂ";
                titleText.color = Color.red;
            }

            feedbackText.text = feedback;
        }
        
        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnDestroy()
        {
            GameEventManager.OnGameEnded -= ShowEndScreen;
        }
    }
}