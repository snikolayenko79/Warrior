using System;
using UnityEngine;
using TMPro;
using Zenject;

public class PlayerDataUI : MonoBehaviour
{
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI manaText;
    public TextMeshProUGUI experienceText;
    public TextMeshProUGUI coinsText;

    private PlayerData _playerData;
    private IGameManager _gameManager;

    [Inject]
    public void Construct(IGameManager gameManager)
    {
        _gameManager = gameManager;
        OnPlayerCreated(_gameManager.PlayerCharacter);
        if (isActiveAndEnabled)
            _gameManager.OnPlayerCreated += OnPlayerCreated;
    }

    public void OnEnable()
    {
        if (_gameManager != null)
            _gameManager.OnPlayerCreated += OnPlayerCreated;
    }
    
    public void OnDisable()
    {
        if (_gameManager != null)
            _gameManager.OnPlayerCreated -= OnPlayerCreated;
    }

    private void OnPlayerCreated(ICharacter playerCharacter)
    {
        if (playerCharacter is Player player)
        {
            if (_playerData != null)
            {
                _playerData.OnDataInitializedEvent -= OnDataInitialized;
                _playerData.OnDataChangedEvent -= OnDataChanged;
            }
            
            _playerData = player.CurrentPlayerData;
            
            _playerData.OnDataInitializedEvent += OnDataInitialized;
            _playerData.OnDataChangedEvent += OnDataChanged;
            
            UpdateUI(_playerData);
        }
    }

    private void OnDataInitialized(IData data)
    {
        UpdateUI(_playerData);
    }
    
    private void OnDataChanged(IData data)
    {
        UpdateUI(_playerData);
    }

    private void UpdateUI(PlayerData playerData)
    {
        if (playerData.IsUnityNull())
            return;
        
        if (healthText)
            healthText.text = Mathf.CeilToInt(playerData.Health).ToString("00") + "/" + playerData.MaxHealth.ToString("00");
        if (manaText)
            manaText.text = playerData.Mana.ToString("00") + "/100";
        if (experienceText)
            experienceText.text = playerData.Experience.ToString("00") + "/100";
        if (healthText)
            coinsText.text = playerData.Coins.ToString("00");
        
    }
}