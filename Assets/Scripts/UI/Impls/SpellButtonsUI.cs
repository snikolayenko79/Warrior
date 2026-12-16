using System.Linq;
using UnityEngine;
using Zenject;

public class SpellButtonsUI : MonoBehaviour
{
    [SerializeField] private GameObject fireBallButton;
    [SerializeField] private GameObject iceBlockButton;
    
    [SerializeField] private SpellData fireBallSpell;
    [SerializeField] private SpellData iceBlockSpell;
    
    private IGameManager _gameManager;
    private ISpellCaster _spellCaster;

    [Inject]
    public void Construct(IGameManager gameManager)
    {
        _gameManager = gameManager;
        OnPlayerCreated(gameManager.PlayerCharacter);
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
        if (!playerCharacter.IsUnityNull())
        {
            if (playerCharacter is ISpellCaster spellCaster)
            {
                if (!_spellCaster.IsUnityNull())
                    _spellCaster.OnSpellKnow -= OnSpellKnow;

                _spellCaster = spellCaster;
                _spellCaster.OnSpellKnow += OnSpellKnow;

                if (fireBallButton && fireBallSpell)
                    fireBallButton.SetActive(_spellCaster.KnownSpells.Contains(fireBallSpell));
                if (iceBlockButton && iceBlockSpell)
                    iceBlockButton.SetActive(_spellCaster.KnownSpells.Contains(iceBlockSpell));
            }
        }
    }

    private void OnSpellKnow(SpellData spell)
    {
        if (spell == fireBallSpell)
        {
            if (fireBallButton)
                fireBallButton.SetActive(true);
        }
        else if (spell == iceBlockSpell)
        {
            if (iceBlockButton)
                iceBlockButton.SetActive(true);
        }
    }
}