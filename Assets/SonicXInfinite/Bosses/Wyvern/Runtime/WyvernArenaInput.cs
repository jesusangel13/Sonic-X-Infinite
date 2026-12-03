using UnityEngine;
using UnityEngine.InputSystem;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernArenaInput : MonoBehaviour
    {
        public Vector2 Move,Look;public float Elevation;public bool Boost,Attack,AttackHeld,Parry,Dodge,Lock,Special,Cyloop,Final,Pause,DebugToggle;
        public bool UsingGamepad {get;private set;}
        public int FormPressed {get;private set;}=-1;public int SkillPressed {get;private set;}=-1;public int CycleSkill;public bool CycleForm;
        [System.NonSerialized]public bool testing;[System.NonSerialized]public Keyboard testKeyboard;[System.NonSerialized]public Mouse testMouse;[System.NonSerialized]public Gamepad testGamepad;
        void Update()
        {
            var k=testing?testKeyboard:Keyboard.current;var m=testing?testMouse:Mouse.current;var g=testing?testGamepad:Gamepad.current;
            Move=Vector2.zero;Look=Vector2.zero;Elevation=0;Boost=Attack=AttackHeld=Parry=Dodge=Lock=Special=Cyloop=Final=Pause=DebugToggle=false;FormPressed=SkillPressed=-1;CycleSkill=0;CycleForm=false;
            if(k!=null)
            {
                Move=new Vector2((k.dKey.isPressed?1:0)-(k.aKey.isPressed?1:0),(k.wKey.isPressed?1:0)-(k.sKey.isPressed?1:0));
                Elevation=(k.spaceKey.isPressed?1:0)-(k.leftCtrlKey.isPressed?1:0);Boost=k.leftShiftKey.isPressed;
                Special=k.eKey.wasPressedThisFrame;Cyloop=k.qKey.wasPressedThisFrame;Lock=k.tabKey.wasPressedThisFrame;Dodge=k.leftAltKey.wasPressedThisFrame;Final=k.rKey.wasPressedThisFrame;
                Pause=k.escapeKey.wasPressedThisFrame;DebugToggle=k.f10Key.wasPressedThisFrame;
                if(k.f1Key.wasPressedThisFrame)FormPressed=0;if(k.f2Key.wasPressedThisFrame)FormPressed=1;if(k.f3Key.wasPressedThisFrame)FormPressed=2;
                CycleSkill=(k.periodKey.wasPressedThisFrame?1:0)-(k.commaKey.wasPressedThisFrame?1:0);
                Key[] digits={Key.Digit1,Key.Digit2,Key.Digit3,Key.Digit4,Key.Digit5,Key.Digit6,Key.Digit7,Key.Digit8,Key.Digit9,Key.Digit0};
                for(int i=0;i<10;i++)if(k[digits[i]].wasPressedThisFrame)SkillPressed=i;
                if(Move.sqrMagnitude>0||Special||Cyloop)UsingGamepad=false;
            }
            if(m!=null){Look=m.delta.ReadValue()*.08f;Attack=m.leftButton.wasPressedThisFrame;AttackHeld=m.leftButton.isPressed;Parry=m.rightButton.wasPressedThisFrame;if(Attack||Parry||Look.sqrMagnitude>.1f)UsingGamepad=false;}
            if(g!=null)
            {
                var move=g.leftStick.ReadValue();var look=g.rightStick.ReadValue();
                if(move.sqrMagnitude>.03f||look.sqrMagnitude>.03f||g.buttonSouth.wasPressedThisFrame||g.buttonWest.wasPressedThisFrame||g.buttonNorth.wasPressedThisFrame||g.leftTrigger.wasPressedThisFrame||g.rightTrigger.wasPressedThisFrame||g.rightShoulder.wasPressedThisFrame||g.dpad.ReadValue().sqrMagnitude>.1f||g.startButton.wasPressedThisFrame)UsingGamepad=true;
                if(UsingGamepad){Move=move;Look=look*150*Time.unscaledDeltaTime;Elevation=(g.buttonSouth.isPressed?1:0)-(g.buttonEast.isPressed?1:0);Boost=g.leftStickButton.isPressed;Attack|=g.buttonWest.wasPressedThisFrame;AttackHeld|=g.buttonWest.isPressed;Parry|=g.leftTrigger.wasPressedThisFrame;Dodge|=g.rightShoulder.wasPressedThisFrame;Lock|=g.rightStickButton.wasPressedThisFrame;Special|=g.buttonNorth.wasPressedThisFrame;Cyloop|=g.rightTrigger.wasPressedThisFrame;Pause|=g.startButton.wasPressedThisFrame;Final|=g.dpad.up.wasPressedThisFrame;CycleSkill=(g.dpad.right.wasPressedThisFrame?1:0)-(g.dpad.left.wasPressedThisFrame?1:0);CycleForm=g.dpad.down.wasPressedThisFrame;}
            }
        }
        public bool QTEPress(int index)
        {
            var k=testing?testKeyboard:Keyboard.current;var m=testing?testMouse:Mouse.current;var g=testing?testGamepad:Gamepad.current;
            bool key=(k?.xKey.wasPressedThisFrame??false)||(g?.buttonWest.wasPressedThisFrame??false);bool click=(m?.leftButton.wasPressedThisFrame??false)||(g?.rightTrigger.wasPressedThisFrame??false);
            return index%2==0?key:click;
        }
        public string QTELabel(int index)=>UsingGamepad?(index%2==0?(Gamepad.current is UnityEngine.InputSystem.DualShock.DualShockGamepad?"CUADRADO":"X"):"RT / R2"):(index%2==0?"X":"CLIC IZQUIERDO");
    }
}

