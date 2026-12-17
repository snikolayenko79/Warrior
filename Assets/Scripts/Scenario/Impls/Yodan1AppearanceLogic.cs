using UnityEngine;
using System.Collections;
using Zenject;

namespace Scenario
{
    public class Yodan1AppearanceLogic : ScenarioStageLogic
    {
        public GameObject prefab;
        public WeaponData defaultWeapon;
        public Transform spawnPoint;
        public SpecifiedPath path;
        public Dialogue dialogue = null;
        public AudioSource roarSound;
        
        private ScenarioManager _scenarioManager;
        private IGameManager _gameManager;
        private IDialogManager _dialogManager;
        private IAttackController _attackController;
        private GameCharacterController _gameCharacterController;
        private BehaviourBase _behaviourAttackPlayer;
        private BehaviourBase _behaviourFollowPlayer;
        private BehaviourBase _behaviourFollowPath;
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            IGameManager gameManager,
            IDialogManager dialogManager,
            IAttackController attackController,
            GameCharacterController gameCharacterController,
            BehaviourAttackPlayer behaviourAttackPlayer,
            BehaviourFollowPlayer behaviourFollowPlayer,
            BehaviourFollowPath behaviourFollowPath)
        {
            _scenarioManager = scenarioManager;
            _gameManager = gameManager;
            _dialogManager = dialogManager;
            _attackController = attackController;
            _gameCharacterController = gameCharacterController;
            _behaviourAttackPlayer = behaviourAttackPlayer;
            _behaviourFollowPlayer = behaviourFollowPlayer;
            _behaviourFollowPath = behaviourFollowPath;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            // Если уже был убит, то не спавним.
            if (Profile.GetVar<bool>("Yodan1_dead", false))
            {
                yield break;
            }

            bool isFirstAppear = Profile.GetVar<bool>("Yodan1_firstAppear", true);
            
            // СОЗДАЕМ ВРАГА
            ICharacter character = _gameManager.CreateCharacter("Yodan1", prefab, spawnPoint.position, spawnPoint.rotation * prefab.transform.rotation, SideType.Enemy);

            // ДАЕМ ДЕФОЛТНОЕ ОРУЖИЕ. У ВРАГОВ ОНО НЕ СОХРАНЯЕТСЯ
            if (character is IAttacker attacker)
                _attackController.SelectWeapon(attacker, defaultWeapon);
            
            IMovable movable = character as IMovable;
            
            if (isFirstAppear)
            {
                _gameManager.SetGameplayLocked(true);
                
                // ЗВУК ПРИ ПЕРВОМ ВЫХОДЕ
                if (roarSound)
                    roarSound.Play();
                yield return new WaitForSeconds(0.5f);
                
                // ИДЕМ ОТ ТОЧКИ СПАВНА ДО ЗАДАННОЙ ПОЗИЦИИ
                if (!movable.IsUnityNull())
                    movable.CurrentPath = path;
                _gameCharacterController.StateStart(character, _behaviourFollowPath);
                yield return null;
                while (movable.IsMoving)
                    yield return null;
                
                // ДИАЛОГ С ИГРОКОМ ПРИ 1-М ВЫХОДЕ
                yield return new WaitForSeconds(0.50f);
                if (!dialogue.IsUnityNull())
                    _dialogManager.StartDialogue(dialogue);
                while (_dialogManager.IsDialogueRunning)
                    yield return null;
                
                _gameManager.SetGameplayLocked(false);
            }
            else
            {
                // ХОДИМ ПО РАНДОМНОМУ МАРШРУТУ
                if (!movable.IsUnityNull())
                    movable.CurrentPath = new RandomPath(movable);
                _gameCharacterController.StateStart(character, _behaviourFollowPath);
            }

            // ДАЕМ ВОЗМОЖНОСТИ ПРЕСЛЕДОВАТЬ ИГРОКА И АТАКОВАТЬ
            _gameCharacterController.StateStart(character, _behaviourAttackPlayer);
            _gameCharacterController.StateStart(character, _behaviourFollowPlayer);
            
            Profile.SetVar<bool>("Yodan1_firstAppear", false);
        }
    }
}