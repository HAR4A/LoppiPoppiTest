using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _Project.Code.MessagesBoxLogic.Implementation
{
    public class MessageBoxView : MonoBehaviour
    {
        [Header("UI Elements")] 
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button _okButton;

        private UniTaskCompletionSource _tcs;

        private void Awake()
        {
            if (_okButton != null)
                _okButton.onClick.AddListener(Close);
            Hide();
        }

        public void SetText(string title, string message)
        {
            if (_messageText != null)
                _messageText.text = message;
        }

        public void Show()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
                _canvasGroup.blocksRaycasts = true;
                _canvasGroup.interactable = true;
            }
        }

        private void Hide()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.blocksRaycasts = false;
                _canvasGroup.interactable = false;
            }
        }

        private void Close()
        {
            Hide();
            _tcs?.TrySetResult();
        }

        public UniTask WaitForCloseAsync()
        {
            _tcs = new UniTaskCompletionSource();
            return _tcs.Task;
        }
    }
}