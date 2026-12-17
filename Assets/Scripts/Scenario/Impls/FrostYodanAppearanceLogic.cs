using UnityEngine;
using System.Collections;
using Zenject;

namespace Scenario
{
    public class FrostYodanAppearanceLogic : ScenarioStageLogic
    {
        public GameObject prefab;
        public WeaponData defaultWeapon;
        public Transform spawnPoint;
        public SpecifiedPath path;
        public AudioSource roarSound;
        
        private ScenarioManager _scenarioManager;
        private IGameManager _gameManager;
        private IAttackController _attackController;
        private GameCharacterController _gameCharacterController;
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
            _attackController = attackController;
            _gameCharacterController = gameCharacterController;
            _behaviourFollowPath = behaviourFollowPath;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            // Если уже был убит, то не спавним.
            if (Profile.GetVar<bool>("FrostYodan_dead", false))
                yield break;

            // СОЗДАЕМ ВРАГА
            ICharacter character = _gameManager.CreateCharacter("FrostYodan", prefab, spawnPoint.position, spawnPoint.rotation * prefab.transform.rotation, SideType.Enemy);
            
            // ДАЕМ ДЕФОЛТНОЕ ОРУЖИЕ. У ВРАГОВ ОНО НЕ СОХРАНЯЕТСЯ
            if (character is IAttacker attacker)
                _attackController.SelectWeapon(attacker, defaultWeapon);
            
            // ЗВУК ПРИ ВЫХОДЕ
            if (roarSound)
                roarSound.Play();
            
            // ИДЕМ ОТ ТОЧКИ СПАВНА ДО ЗАДАННОЙ ПОЗИЦИИ
            if (character is IMovable movable)
            {
                movable.CurrentPath = path;
                _gameCharacterController.StateStart(character, _behaviourFollowPath);
                yield return null;
                while (movable.IsMoving)
                    yield return null;
            }
        }
    }
}