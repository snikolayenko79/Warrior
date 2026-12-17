using UnityEngine;
using System.Collections;
using Zenject;

namespace Scenario
{
    public class BossSpawnLogic : ScenarioStageLogic
    {
        public GameObject bossPrefab;
        public WeaponData defaultWeapon;
        public Transform spawnPoint;
        public string bossName;
        
        private ScenarioManager _scenarioManager;
        private IGameManager _gameManager;
        private IAttackController _attackController;
        private GameCharacterController _gameCharacterController;
        private BehaviourBase _behaviourFollowPath;
        private BehaviourBase _behaviourAttackPlayer;
        private BehaviourBase _behaviourFollowPlayer;
        
        [Inject]
        public void Construct(
            ScenarioManager scenarioManager,
            IGameManager gameManager,
            IDialogManager dialogManager,
            IAttackController attackController,
            GameCharacterController gameCharacterController,
            BehaviourFollowPath behaviourFollowPath,
            BehaviourAttackPlayer behaviourAttackPlayer,
            BehaviourFollowPlayer behaviourFollowPlayer)
        {
            _scenarioManager = scenarioManager;
            _gameManager = gameManager;
            _attackController = attackController;
            _gameCharacterController = gameCharacterController;
            _behaviourFollowPath = behaviourFollowPath;
            _behaviourAttackPlayer = behaviourAttackPlayer;
            _behaviourFollowPlayer = behaviourFollowPlayer;
        }
        
        protected override IEnumerator ExecuteCoroutine()
        {
            // Если уже был убит, то не спавним.
            if (Profile.GetVar<bool>(bossName + "_dead", false))
                yield break;
            
            ICharacter character = _gameManager.CreateCharacter(bossName, bossPrefab, spawnPoint.position, spawnPoint.rotation * bossPrefab.transform.rotation, SideType.Enemy);
                
            if (character is IAttacker attacker)
                _attackController.SelectWeapon(attacker, defaultWeapon);

            if (character is IMovable movable)
            {
                movable.CurrentPath = new RandomPath(movable);
                _gameCharacterController.StateStart(character, _behaviourFollowPath);
                _gameCharacterController.StateStart(character, _behaviourAttackPlayer);
                _gameCharacterController.StateStart(character, _behaviourFollowPlayer);
            }
        }
    }
}