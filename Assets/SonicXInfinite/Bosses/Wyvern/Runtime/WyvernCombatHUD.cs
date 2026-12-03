using UnityEngine;
namespace SonicXInfinite.Wyvern
{
    public sealed class WyvernCombatHUD : MonoBehaviour
    {
        public WyvernBattleManager battle;public Texture2D qteRing;public bool debug;Vector2 scroll;float[] volumes={.8f,.8f,.8f,.5f,.7f};GUIStyle title,label;
        void Update(){if(battle.input.DebugToggle)debug=!debug;}
        void OnGUI()
        {
            if(!battle)return;if(title==null){title=new GUIStyle(GUI.skin.label){fontSize=27,fontStyle=FontStyle.Bold};label=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};}
            float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            GUI.Label(new Rect(485,20,320,30),"WYVERN",title);Bar(new Rect(480,53,320,8),battle.boss.Health/battle.config.bossHealth,new Color(1,.08f,.32f));
            if(battle.State==ArenaState.Introduction||battle.State==ArenaState.Victory||battle.State==ArenaState.Defeat)GUI.Label(new Rect(25,590,1200,44),battle.Message,label);
            if(battle.State==ArenaState.QTE){float size=140+80*Mathf.Clamp01(battle.QTERemaining/3);if(qteRing){GUI.color=new Color(1,.65f,.08f);GUI.DrawTexture(new Rect(640-size/2,330-size/2,size,size),qteRing);GUI.color=Color.white;GUI.DrawTexture(new Rect(585,275,110,110),qteRing);}var prompt=new GUIStyle(title){alignment=TextAnchor.MiddleCenter,fontSize=battle.QTEStep%2==0?48:23};GUI.Label(new Rect(520,295,240,70),battle.input.QTELabel(battle.QTEStep),prompt);GUI.Label(new Rect(535,435,300,35),"REMATE  "+(battle.QTEStep+1)+" / 3",label);}
            if(battle.Paused)GUI.Label(new Rect(530,330,300,60),"PAUSA",title);
            if(debug)Panel();
            GUI.color=Color.white;GUI.matrix=Matrix4x4.identity;
        }
        void Bar(Rect r,float fill,Color color){GUI.color=new Color(.12f,.12f,.17f);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=color;r.width*=Mathf.Clamp01(fill);GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;}
        void Panel(){GUI.Box(new Rect(830,100,410,480),"");GUILayout.BeginArea(new Rect(845,110,380,458));scroll=GUILayout.BeginScrollView(scroll);
            GUILayout.Label("PRUEBAS WYVERN — F10",title);GUILayout.Label("FPS medio "+battle.AverageFPS.ToString("0.0")+" | peor "+battle.WorstFrameMs.ToString("0.0")+" ms");
            battle.config.InfiniteBoost=GUILayout.Toggle(battle.config.InfiniteBoost,"Boost infinito");battle.config.SuperSonicInvulnerable=GUILayout.Toggle(battle.config.SuperSonicInvulnerable,"Super Sonic invulnerable");battle.config.InfiniteRings=GUILayout.Toggle(battle.config.InfiniteRings,"Anillos infinitos");battle.config.endBattleAtZeroRings=GUILayout.Toggle(battle.config.endBattleAtZeroRings,"Finalizar al quedar sin anillos");
            GUILayout.Label("Segundos por anillo: "+(battle.config.ringDrainPerSecond>0?1/battle.config.ringDrainPerSecond:0).ToString("0"));float period=GUILayout.HorizontalSlider(battle.config.ringDrainPerSecond>0?1/battle.config.ringDrainPerSecond:20,1,120);battle.config.ringDrainPerSecond=1/period;
            GUILayout.Label("Velocidad Wyvern: "+battle.config.bossSpeed.ToString("0"));battle.config.bossSpeed=GUILayout.HorizontalSlider(battle.config.bossSpeed,10,180);if(GUILayout.Button("Reposicionar Wyvern delante"))battle.boss.RepositionNearPlayer();
            if(GUILayout.Button("Reiniciar combate"))battle.Restart();if(GUILayout.Button("Restaurar Rings y medidores")){battle.RestoreRings();battle.combat.ChargeMeters();}if(GUILayout.Button("Restaurar Wyvern"))battle.boss.Restore();if(GUILayout.Button("Activar fase 2"))battle.boss.ForcePhase2();
            if(GUILayout.Button("Un misil"))battle.boss.FireMissiles(1);if(GUILayout.Button("Lluvia de misiles"))battle.boss.FireMissiles(12);
            if(GUILayout.Button("Probar Parry")){battle.combat.BeginParry();battle.missiles.Launch(battle.player.Position+Vector3.forward*8,Vector3.back);}
            if(GUILayout.Button("Probar Perfect Parry")){battle.combat.BeginParry();battle.missiles.Launch(battle.player.Position+Vector3.forward*2,Vector3.back);}
            if(GUILayout.Button("Quick Cyloop")){battle.combat.ChargeMeters();battle.combat.Activate(SuperSkill.QuickCyloop);}
            foreach(SuperForm f in System.Enum.GetValues(typeof(SuperForm)))if(GUILayout.Button(f.ToString()))battle.TransformTo(f);
            if(GUILayout.Button("QTE / remate de prueba"))battle.BeginFinalQTE(true);
            foreach(var skill in battle.config.skills)if(GUILayout.Button((battle.combat.selected==skill.skill?"> ":"")+skill.title)){battle.combat.selected=skill.skill;battle.combat.Activate(skill.skill);}
            if(GUILayout.Button("Música: reproducir"))battle.music.Begin();if(GUILayout.Button("Música: detener suavemente"))battle.music.Finish();
            string[] names={"Music","Voices","SFX","Ambience","UI"};for(int i=0;i<names.Length;i++){GUILayout.Label(names[i]);float v=GUILayout.HorizontalSlider(volumes[i],0,1);if(v!=volumes[i]){volumes[i]=v;battle.audio.Volume(names[i],v);}}
            GUILayout.EndScrollView();GUILayout.EndArea();}
    }
}

