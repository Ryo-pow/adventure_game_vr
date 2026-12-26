using UnityEngine.InputSystem;

namespace StarwindVR
{
    /// <summary>
    /// 入力の定義。Quest のコントローラーと、エディタでのテスト用キーボード／マウスの両方に対応。
    ///  左スティック / WASD        : 移動
    ///  右スティック                : スナップターン（デスクトップはマウス）
    ///  A / E                       : はなす・しらべる・決定
    ///  B / X キー                  : いいえ／（会話していないとき）案内役のミルに きく
    ///  右グリップ / 右トリガー      : つかむ（剣を引き抜く）
    ///  左トリガー / 右クリック      : フレア（攻撃魔法）
    ///  X ボタン / Q                : ヒール（回復魔法）
    ///  Y ボタン / R                : やくそう
    ///  左クリック (デスクトップ)    : 剣をふる
    ///  左Shift (デスクトップ)       : 盾をかまえる
    /// </summary>
    public static class GameInput
    {
        public static InputAction Move, Turn, Interact, Cancel, CastFire, CastHeal, UsePotion, Grab, DesktopSwing, DesktopShield;
        static InputAction[] all;

        public static void Init()
        {
            if (all != null) return;

            Move = new InputAction("Move", InputActionType.Value, expectedControlType: "Vector2");
            Move.AddBinding("<XRController>{LeftHand}/{Primary2DAxis}");
            Move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            Turn = new InputAction("Turn", InputActionType.Value, expectedControlType: "Vector2");
            Turn.AddBinding("<XRController>{RightHand}/{Primary2DAxis}");

            Interact = Button("Interact", "<XRController>{RightHand}/{PrimaryButton}", "<Keyboard>/e");
            Cancel = Button("Cancel", "<XRController>{RightHand}/{SecondaryButton}", "<Keyboard>/x");
            CastFire = Button("CastFire", "<XRController>{LeftHand}/{TriggerButton}", "<Mouse>/rightButton");
            CastHeal = Button("CastHeal", "<XRController>{LeftHand}/{PrimaryButton}", "<Keyboard>/q");
            UsePotion = Button("UsePotion", "<XRController>{LeftHand}/{SecondaryButton}", "<Keyboard>/r");
            Grab = Button("Grab", "<XRController>{RightHand}/{GripButton}", "<XRController>{RightHand}/{TriggerButton}");
            DesktopSwing = Button("DesktopSwing", "<Mouse>/leftButton");
            DesktopShield = Button("DesktopShield", "<Keyboard>/leftShift");

            all = new[] { Move, Turn, Interact, Cancel, CastFire, CastHeal, UsePotion, Grab, DesktopSwing, DesktopShield };
            foreach (var a in all) a.Enable();
        }

        public static void Shutdown()
        {
            if (all == null) return;
            foreach (var a in all)
            {
                a.Disable();
                a.Dispose();
            }
            all = null;
        }

        static InputAction Button(string name, params string[] paths)
        {
            var a = new InputAction(name, InputActionType.Button);
            foreach (var p in paths) a.AddBinding(p);
            return a;
        }
    }
}
