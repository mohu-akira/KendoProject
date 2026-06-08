using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class MyCharacter_Camera : MonoBehaviour
{
    [SerializeField] private Transform head;
    [SerializeField] float sensi = 2.0f;
    [SerializeField] float minVer = -90.0f;
    [SerializeField] float maxVer = 90.0f;

    private float rotationX = 0f;

    void Start()
    {
        //カーソル非表示
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if(MyCharacter_State.Instance.isGameOver)
            return;
        //マウス入力取得
        //横の移動量
        float mouseX = Input.GetAxis("Mouse X") * sensi;
        //縦の移動量
        float mouseY = Input.GetAxis("Mouse Y") * sensi;
        //キャラクターの回転
        transform.Rotate(0, mouseX, 0);
        //頭の回転
        //縦の更新
        rotationX -= mouseY;
        //回転の角度をClampで制限・指定
        rotationX = Mathf.Clamp(rotationX, minVer, maxVer);
        //Headの回転を設定　rotateXを入れる
        head.localRotation = Quaternion.Euler(rotationX, 0, 0);
        

        //ESCでカーソル表示
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = Cursor.lockState == CursorLockMode.Locked
            ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = !Cursor.visible;
        }
    }
}
