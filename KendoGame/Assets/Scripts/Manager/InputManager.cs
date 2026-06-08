using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : Singleton<InputManager>
{
    Dictionary<BtnType, InputActionData> btnActionMap;

    class InputActionData
    {
        public InputAction inputAction;

        uint pressTime = 0;

        public void Update()
        {
            //押しているかの判定
            //押していると時間を+1し続ける。そうでないと時間を0にする
            if (inputAction.IsPressed()) pressTime++; else pressTime = 0;
        }

        public bool IsPress()
        {
            if (pressTime > 0) return true;
            return false;
        }

        public bool IsTrigger()
        {
            if (pressTime == 1) return true;
            return false;
        }

        public Vector2 GetStick()
        {
            return inputAction.ReadValue<Vector2>();
        }
    }

    //Enumで列挙する
    public enum BtnType
    {
        Attack_Men,

        Attack_DOU,

        Guard,

        Move,
    }

    private void Awake()
    {
        btnActionMap = new();
        

        InputActionData inputActionData = new InputActionData();
        inputActionData.inputAction = InputSystem.actions.FindAction("Attack_Men");
        btnActionMap.Add(BtnType.Attack_Men, inputActionData);

        inputActionData = new InputActionData();
        inputActionData.inputAction = InputSystem.actions.FindAction("Move");
        btnActionMap.Add(BtnType.Move, inputActionData);

        inputActionData = new InputActionData();
        inputActionData.inputAction = InputSystem.actions.FindAction("Attack_DOU");
        btnActionMap.Add(BtnType.Attack_DOU, inputActionData);
        
        inputActionData = new InputActionData();
        inputActionData.inputAction = InputSystem.actions.FindAction("Guard");
        btnActionMap.Add(BtnType.Guard, inputActionData);

    }

    private void Update()
    {
        foreach(var data in btnActionMap)
        {
            //データのディクショナリに順番に入れていく
            data.Value.Update();
        }
    }

    public bool IsPressed(BtnType tag)
    {
        bool flag = false;
        if (btnActionMap.ContainsKey(tag))
            flag = btnActionMap[tag].IsPress();

        return flag;
    }

    public bool IsTrigger(BtnType tag)
    {
        bool flag = false;
        if (btnActionMap.ContainsKey(tag))
            flag = btnActionMap[tag].IsTrigger();

        return flag;
    }

    public Vector2 GetStick(BtnType tag)
    {
        Vector2 vector = Vector2.zero;
        if (btnActionMap.ContainsKey(tag))
            vector = btnActionMap[tag].GetStick();

        return vector;
    }
}
