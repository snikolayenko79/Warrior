using UnityEngine;

public class UIViewMainMenu : UIView
{
    [SerializeField] private GameObject buttonContinue;
    
    public override void OnCreate(params object[] args)
    {
        bool isSaves = Profile.IsVarExist<string>("LastLocationName");
        if (buttonContinue)
            buttonContinue.SetActive(isSaves);
    }
}