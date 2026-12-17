using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Serialization;
using System;
using UnityEngine.Android;
using Zenject;

public class GameManager : MonoBehaviour, IGameManager
{
    [FormerlySerializedAs("characterController")] [FormerlySerializedAs("characterStateController")] public GameCharacterController gameCharacterController;
    public float timeBeforeDespawn = 2.0f; // Время в секундах, пока играет анимация смерти
    
    // TODO. хранить ICharacter?
    private Dictionary<SideType, List<ICharacter>> _characters = new  Dictionary<SideType, List<ICharacter>>();
    private List<ICharacter> _allCharacters = new List<ICharacter>();
    private ICharacter _playerCharacter;
    
    public event System.Action<ICharacter> OnPlayerCreated;
    
    private ICharacterFactory _characterFactory;

    private IAttackController _attackController;

    private int _gameplayLock = 0;

    [Inject]
    public void Construct(ICharacterFactory characterFactory, IAttackController attackController)
    {
        _characterFactory = characterFactory;
        _attackController = attackController;
    }
    
    public ICharacter CreateCharacter(string characterName, GameObject prefab, Vector3 position, Quaternion rotation, SideType side)
    {
        // TODO. Создавать ICharacter?
        GameObject go = _characterFactory.SpawnCharapter(prefab, characterName, position, rotation);
        
        // Принудительно синхронизируем физику с текущим положением трансформы.
        // Если у этого персонажа есть Rigidbody, его буфер интерполяции мгновенно
        // примет эту точку за стартовую, и рывка вперед не произойдет.
        Physics.SyncTransforms();
        
        // 2. Получаем интерфейс движения
        Character character = go.GetComponent<Character>();
        if (!character.IsUnityNull())
        {
            if (!_characters.ContainsKey(side))
                _characters[side] = new List<ICharacter>();
        
            _characters[side].Add(character);
            _allCharacters.Add(character);
            
            character.OnDead += OnCharapterDead;
        
            // 3. Возвращаем персонажу "жизнь" (сбрасываем здоровье до 100)
            if (character is IDataContainer dataContainer)
                dataContainer.InitializeData();

            // 4. Сбрасываем и настраиваем навигацию
            // Если на персонаже висит настроенный в инспекторе INavigationPath, возвращаем его как стартовый компас
            if (go.TryGetComponent<INavigationPath>(out var path))
            {
                character.CurrentPath = path;
            }
            else
            {
                // Если патруля нет (например, статичная турель), навигатор по умолчанию отсутствует
                character.CurrentPath = null;
            }

            if (character is IAttacker attacker)
            {
                if (!attacker.SelectedWeapon.IsUnityNull())
                    _attackController.SelectWeapon(attacker, attacker.SelectedWeapon);
            }

            // 5. Регистрируем сущность в глобальной системе симуляции движения
            if (gameCharacterController != null)
            {
                gameCharacterController.RegisterEntity(character);
            }
            
            if (side == SideType.Player)
            {
                _playerCharacter = character;
                OnPlayerCreated?.Invoke(_playerCharacter);
            }
        }
        
        return character;
    }

    public IReadOnlyList<ICharacter> GetCharactersBySide(SideType side)
    {
        if (_characters.TryGetValue(side, out List<ICharacter> characters))
        {
            return characters;
        }
        
        return System.Array.Empty<ICharacter>();
    }
    
    public IReadOnlyList<ICharacter> GetAllCharacters()
    {
        return _allCharacters;
    }

    public ICharacter PlayerCharacter => _playerCharacter;
    
    public void SetGameplayLocked(bool bLock)
    {
        if (bLock)
            _gameplayLock++;
        else
            _gameplayLock--;
    }

    public bool IsGameplayLocked()
    {
        return _gameplayLock > 0 || Time.timeScale == 0;
    }
    
    void OnCharapterDead(Character character)
    {
        character.OnDead -= OnCharapterDead;
        
        if (gameCharacterController != null)
        {
            gameCharacterController.UnregisterEntity(character);
        }
        
        // TODO. Удалять из списков.
        
        StartCoroutine(DelayedDespawnRoutine((character)));
    }
    
    private IEnumerator DelayedDespawnRoutine(Character charapter)
    {
        // Ждем указанное количество секунд (пока враг красиво падает на землю)
        yield return new WaitForSeconds(timeBeforeDespawn);
        
        _characterFactory.DespawnCharacter(charapter);
    }
}