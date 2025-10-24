using System;
using _Project.Code.BusinessLogic.Models;
using _Project.Code.UILayer.Views.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace _Project.Code.UILayer.Views
{
    public class CalculatorView : MonoBehaviour, ICalculatorView
    {
        [Header("UI Elements")] [SerializeField]
        private TMP_InputField _inputField;

        [SerializeField] private Button _resultButton;
        [SerializeField] private Transform _historyContainer;
        [SerializeField] private GameObject _resultItemPrefab;
        [SerializeField] private TMP_Text _outputText;

        private ObjectPool<GameObject> _pool;

        public event Action<string> OnInputChanged;
        public event Action OnResultClicked;

        private void Awake()
        {
            _inputField?.onValueChanged.AddListener(value => OnInputChanged?.Invoke(value));
            _resultButton?.onClick.AddListener(() => OnResultClicked?.Invoke());

            InitializePool();
        }

        private void InitializePool()
        {
            if (_resultItemPrefab == null || _historyContainer == null)
            {
                Debug.LogError("[CalculatorView] Prefab or container is not assigned!");
                return;
            }

            _pool = new ObjectPool<GameObject>(
                createFunc: () => Instantiate(_resultItemPrefab, _historyContainer),
                actionOnGet: gameObject => gameObject.SetActive(true),
                actionOnRelease: gameObject => gameObject.SetActive(false),
                actionOnDestroy: Destroy,
                collectionCheck: false,
                defaultCapacity: 10,
                maxSize: 50
            );
        }

        public void SetInput(string text) => _inputField.text = text;

        public void ShowOutput(string text)
        {
            if (_outputText != null)
                _outputText.text = text;
            else
                Debug.LogWarning("[CalculatorView] outputText is not assigned");
        }

        public void AppendHistory(HistoryEntry entry)
        {
            if (_pool == null)
                InitializePool();

            var item = _pool.Get();
            var tmp = item.GetComponentInChildren<TMP_Text>();
            if (tmp != null)
                tmp.text = $"{entry.Input} = {entry.Output}";
        }

        public void ClearHistory()
        {
            foreach (Transform child in _historyContainer)
                Destroy(child.gameObject);
            _pool?.Clear();
        }
    }
}