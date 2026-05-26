using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PromotionTest
{
    public class InputConnector  : MonoBehaviour
    {
        [Header("이 컴포넌트는 PlayerInput에 들어온 Pressed를 통하여 value값을 뽑아냅니다.")]
        [Header("Player Input Value")]
        // Input으로 들어온 방향키나 커서의 이동 벨류를 담습니다.
        [SerializeField] public Vector2 moveValue;
        [SerializeField] public Vector2 lookValue;
        // 각 입력 상태를 저장합니다.
        [SerializeField] public bool jump;
        [SerializeField] public bool run;
        [SerializeField] public bool interact;
        [SerializeField] public bool attack;
        //마우스 움직임에 커서를 잠급니다.
        [SerializeField] public bool cursorInputLock = true;

        private void Update()
        {
            cursorLock();
        }

        private void cursorLock()
        {
            if (cursorInputLock)
            {
                Cursor.lockState = CursorLockMode.Locked;
            }
            else
            {
                Cursor.lockState = CursorLockMode.None;
            }
        }

        # region Unity_Input_System

        public void OnMove(InputValue value)
        {
            MoveInput(value.Get<Vector2>());
        }
        public void OnLook(InputValue value)
        {
            if(cursorInputLock)
            {
                LookInput(value.Get<Vector2>());
            }
        }
        public void OnJump(InputValue value)
        {
            JumpInput(value.isPressed);
        }
        public void OnRun(InputValue value)
        {
            RunInput(value.isPressed);
        }
        public void OnAttack(InputValue value)
        {
            AttackInput(value.isPressed);
        }
        public void OnInteraction(InputValue value)
        {
            InteractInput(value.isPressed);
        }

        public void OnESC(InputValue value)
        {
            ESCInput(value.isPressed);
        }
        # endregion
        
        //인풋 처리
        #region processInput

        private void MoveInput(Vector2 value)
        {
            moveValue =  value;
        }
        private void LookInput(Vector2 value)
        {
            lookValue = value;
        }
        private void JumpInput(bool valueIsPressed)
        {
            jump = valueIsPressed;
        }
        private void RunInput(bool valueIsPressed)
        {
            run = valueIsPressed;
        }
        private void AttackInput(bool valueIsPressed)
        {
            if (!cursorInputLock) cursorInputLock = true;
            attack =  valueIsPressed;
        }
        private void InteractInput(bool valueIsPressed)
        {
            interact = valueIsPressed;
        }

        private void ESCInput(bool valueIsPressed)
        {
            cursorInputLock =  false;
        }
        #endregion
    }
}