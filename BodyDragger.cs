
using GTA;
using GTA.Math;
using GTA.Native;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

public class BodyDragger : Script
{
    public bool Debugging = false;
    private ScriptSettings IniSettings;
    public Ped DragPed = (Ped)null;
    public Bone boneToDrag = Bone.SKEL_L_Foot;
    public bool fixRot = false;
    public float maxDistance = 1.2f;
    private float width = 0.0f;
    private float xPos = 0.8387099f;
    private Prop obj;
    public bool ShowControlsHelp;
    private int timesDragged = 0;
    public Ped player;
    public Model propModel;
    public Keys dragBodyKey;
    public BodyDragger.ModifierKey modifierKey;
    public bool WasPressed = false;
    public float holdTime = 400f;
    public float timeWhenPressed = 0.0f;
    private bool gameLoading = false;

    public BodyDragger()
    {
        this.IniSettings = ScriptSettings.Load("scripts\\BodyDraggerSettings.ini");
        this.dragBodyKey = this.IniSettings.GetValue<Keys>("DragBodyKey", "KeyboardKey", Keys.G);
        this.modifierKey = this.IniSettings.GetValue<BodyDragger.ModifierKey>("DragBodyKey", "ModifierKey", BodyDragger.ModifierKey.None);
        this.ShowControlsHelp = this.IniSettings.GetValue<bool>("DragBodyKey", nameof(ShowControlsHelp), true);
        this.propModel = new Model("prop_candy_pqs");
        this.propModel.Request();
        if (this.propModel.IsInCdImage && this.propModel.IsValid)
        {
           
            UI.Notify("~b~Bodydragger loaded!~n~~s~Hold ~b~" + this.dragBodyKey.ToString() + "~s~ to start dragging.~n~Made by ~r~Patrinus");
            this.Tick += new EventHandler(this.on_Tick);
        }
        else
            UI.Notify("Obj doesnt exist error. BodyDragger aborted");
    }

    private void SpawnAttachedProp()
    {
        foreach (Prop nearbyProp in World.GetNearbyProps(Game.Player.Character.Position, 2f, this.propModel))
        {
            if (this.Debugging)
                UI.ShowSubtitle("prop checked", 1000);
            if (nearbyProp.IsAttached())
            {
                if (this.Debugging)
                    UI.Notify("prop deleted");
                nearbyProp.Delete();
            }
        }
        if (!this.propModel.IsLoaded)
        {
            this.propModel.Request();
            while (!this.propModel.IsLoaded)
                Script.Yield();
        }
        this.obj = World.CreateProp(this.propModel, Game.Player.Character.GetOffsetInWorldCoords(new Vector3(0.0f, 1f, 0.0f)), true, false);
        this.obj.AttachTo((Entity)Game.Player.Character, Game.Player.Character.GetBoneIndex(Bone.PH_L_Hand));
        if (this.Debugging)
            return;
        this.obj.Alpha = 0;
    }

    private void on_Tick(object sender, EventArgs e)
    {
        if (!Game.Player.Character.Exists() || !Game.Player.Character.IsAlive)
            return;
        this.player = Game.Player.Character;
        if (!this.player.IsInVehicle() && !this.player.IsInCover() && !Game.Player.IsAiming)
            this.CheckDragBody();
        else if (this.Debugging)
            UI.ShowSubtitle("Cant drag", 10);
    }

    public void DragBody(Ped player, Ped body, Bone boneToDrag, bool fixRot)
    {
        this.SpawnAttachedProp();
        if (!this.obj.Exists())
        {
            UI.Notify("DRAGGING BODY ERROR: ~n~Obj doesn't exist!");
        }
        else
        {
            player.HasCollision = true;
            player.Weapons.Give(WeaponHash.Unarmed, 12, true, true);
            player.Task.PlayAnimation("combat@drag_ped@", "injured_drag_plyr", 2f, -1, AnimationFlags.Loop | AnimationFlags.AllowRotation);
            body.SetNoCollision((Entity)player, true);
            if (boneToDrag == Bone.SKEL_R_Forearm || boneToDrag == Bone.SKEL_L_Forearm)
            {
                Function.Call(Hash._0xC3675780C92F90F9, (InputArgument)body, (InputArgument)this.obj, (InputArgument)body.GetBoneIndex(Bone.SKEL_R_Forearm), (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument) (- 0.1f), (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)100000f, (InputArgument)fixRot, (InputArgument)1, (InputArgument)0, (InputArgument)0, (InputArgument)1);
                Function.Call(Hash._0xC3675780C92F90F9, (InputArgument)body, (InputArgument)this.obj, (InputArgument)body.GetBoneIndex(Bone.SKEL_L_Forearm), (InputArgument)0.0f, (InputArgument)(-0.1f), (InputArgument)(-0.4f), (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)100000f, (InputArgument)fixRot, (InputArgument)1, (InputArgument)0, (InputArgument)0, (InputArgument)1);
            }
            else if (boneToDrag == Bone.SKEL_L_Foot || boneToDrag == Bone.SKEL_R_Foot)
            {
                Function.Call(Hash._0xC3675780C92F90F9, (InputArgument)body, (InputArgument)this.obj, (InputArgument)body.GetBoneIndex(Bone.PH_R_Foot), (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)(-0.02f), (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)100000f, (InputArgument)fixRot, (InputArgument)1, (InputArgument)0, (InputArgument)0, (InputArgument)1);
                Function.Call(Hash._0xC3675780C92F90F9, (InputArgument)body, (InputArgument)this.obj, (InputArgument)body.GetBoneIndex(Bone.PH_L_Foot), (InputArgument)0.0f, (InputArgument)(-0.1f), (InputArgument)(-0.4f), (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)0.0f, (InputArgument)100000f, (InputArgument)fixRot, (InputArgument)1, (InputArgument)0, (InputArgument)0, (InputArgument)1);
            }
            bool flag = true;
            Notification notification = (Notification)null;
            if (this.ShowControlsHelp)
                notification = UI.Notify("Press ~b~" + this.dragBodyKey.ToString() + "~s~ again to stop dragging");
            ++this.timesDragged;
            while ((Entity)body != (Entity)null && (Entity)player != (Entity)null && !player.IsInMeleeCombat && !player.IsInVehicle() && !this.IsEntityStatic((Entity)body))
            {
                if (Game.IsKeyPressed(this.dragBodyKey) && !flag)
                    break;
                if (!Game.IsKeyPressed(this.dragBodyKey))
                    flag = false;
                if (this.ShowControlsHelp)
                {
                    string str = "Hold ~INPUT_MOVE_UP_ONLY~ and steer with ~INPUT_MOVE_LEFT_ONLY~ and ~INPUT_MOVE_RIGHT_ONLY~";
                    Function.Call(Hash._0x8509B634FBE7DA11, new InputArgument[1]
                    {
            (InputArgument) "STRING"
                    });
                    Function.Call(Hash._0x6C188BE134E074AA, new InputArgument[1]
                    {
            (InputArgument) str
                    });
                    Function.Call(Hash._0x238FFE5C7B0498A6, new InputArgument[4]
                    {
            (InputArgument) 0,
            (InputArgument) 0,
            (InputArgument) 1,
            (InputArgument)(-1)
                    });
                }
                Game.DisableControlThisFrame(2, GTA.Control.Attack);
                Game.DisableControlThisFrame(2, GTA.Control.Aim);
                Game.DisableControlThisFrame(2, GTA.Control.Cover);
                Game.DisableControlThisFrame(2, GTA.Control.SelectWeapon);
                Game.DisableControlThisFrame(2, GTA.Control.Enter);
                Game.DisableControlThisFrame(2, GTA.Control.Attack2);
                Game.DisableControlThisFrame(2, GTA.Control.MeleeAttack1);
                Game.DisableControlThisFrame(2, GTA.Control.Reload);
                Game.DisableControlThisFrame(2, GTA.Control.Phone);
                Function.Call(Hash._0xF4080490ADC51C6F, new InputArgument[1]
                {
          (InputArgument) this.obj
                });
                Script.Yield();
            }
            if (player.Exists())
            {
                player.Task.ClearAll();
                if (body.Exists())
                {
                    body.Detach();
                    body.SetNoCollision((Entity)player, false);
                }
                if (this.obj.Exists())
                    this.obj.Delete();
            }
            notification?.Hide();
            if (this.Debugging)
                UI.Notify("Stopped dragging");
            this.ResetValues();
            Script.Wait(500);
        }
    }

    private void ResetValues()
    {
        if (this.Debugging)
            UI.Notify("Resetted Dragbody values ", true);
        this.DragPed = (Ped)null;
        this.width = 0.0f;
        this.xPos = 0.8387099f;
        this.boneToDrag = Bone.SKEL_L_Foot;
        this.fixRot = true;
        this.maxDistance = 1.2f;
    }

    public bool IsEntityStatic(Entity entity)
    {
        return Function.Call<bool>(Hash._0x1218E6886D3D8327, new InputArgument[1]
        {
      (InputArgument) entity
        });
    }

    private void CheckDragBody()
    {
        if (!Game.IsKeyPressed(this.dragBodyKey) && this.WasPressed)
        {
            this.ResetValues();
            this.WasPressed = false;
            if (!this.Debugging)
                return;
            UI.ShowSubtitle("resetted values", 1000);
        }
        else
        {
            if (!Game.IsKeyPressed(this.dragBodyKey))
                return;
            if (!this.WasPressed)
                this.WasPressed = true;
            if (this.SearchForDraggableBody() && this.CheckTimer())
                this.DragBody(this.player, this.DragPed, this.boneToDrag, this.fixRot);
        }
    }

    public bool SearchForDraggableBody()
    {
        this.DragPed = (Ped)null;
        foreach (Entity nearbyEntity in World.GetNearbyEntities(this.player.Position, this.maxDistance + 1f))
        {
            if (nearbyEntity.Exists() && nearbyEntity.IsDead && nearbyEntity.Model.IsPed && nearbyEntity != (Entity)this.player)
            {
                Function.Call(Hash._0x1718DE8E3F2823CA, new InputArgument[2]
                {
          (InputArgument) nearbyEntity,
          (InputArgument) true
                });
                Ped ped = (Ped)nearbyEntity;
                if (ped.IsHuman && !this.IsEntityStatic((Entity)ped))
                {
                    this.DragPed = ped;
                    break;
                }
            }
        }
        if ((Entity)this.DragPed != (Entity)null && !this.DragPed.IsInVehicle())
        {
            List<float> source = new List<float>();
            source.Add(Vector3.Distance(this.player.GetBoneCoord(Bone.SKEL_L_Hand), this.DragPed.GetBoneCoord(Bone.SKEL_L_Foot)));
            source.Add(Vector3.Distance(this.player.GetBoneCoord(Bone.SKEL_R_Hand), this.DragPed.GetBoneCoord(Bone.SKEL_R_Foot)));
            if (!this.DragPed.IsCuffed)
            {
                source.Add(Vector3.Distance(this.player.GetBoneCoord(Bone.SKEL_L_Hand), this.DragPed.GetBoneCoord(Bone.SKEL_L_Forearm)));
                source.Add(Vector3.Distance(this.player.GetBoneCoord(Bone.SKEL_R_Hand), this.DragPed.GetBoneCoord(Bone.SKEL_R_Forearm)));
            }
            if ((double)source.Min() <= (double)this.maxDistance)
            {
                switch (source.IndexOf(source.Min()))
                {
                    case 1:
                        this.boneToDrag = Bone.SKEL_R_Foot;
                        this.fixRot = false;
                        break;
                    case 3:
                        this.boneToDrag = Bone.SKEL_L_Forearm;
                        this.fixRot = false;
                        break;
                    case 4:
                        this.boneToDrag = Bone.SKEL_R_Forearm;
                        this.fixRot = false;
                        break;
                    default:
                        this.boneToDrag = Bone.SKEL_L_Foot;
                        this.fixRot = false;
                        break;
                }
            }
            else
                this.DragPed = (Ped)null;
        }
        if ((Entity)this.DragPed != (Entity)null)
            return true;
        if (this.Debugging)
            UI.Notify("No body found", true);
        return false;
    }

    public bool CheckTimer()
    {
        this.width += Game.LastFrameTime * 0.36f;
        this.xPos += Game.LastFrameTime * 0.18f;
        Function.Call(Hash._0x3A618A217E5154F0, new InputArgument[8]
        {
      (InputArgument) 0.9f,
      (InputArgument) 0.92f,
      (InputArgument) 0.13f,
      (InputArgument) 0.02f,
      (InputArgument) 0,
      (InputArgument) 0,
      (InputArgument) 0,
      (InputArgument) 240
        });
        Function.Call(Hash._0x3A618A217E5154F0, new InputArgument[8]
        {
      (InputArgument) 0.9f,
      (InputArgument) 0.919f,
      (InputArgument) 0.122f,
      (InputArgument) 0.01f,
      (InputArgument) 40,
      (InputArgument) 40,
      (InputArgument) 40,
      (InputArgument) 240
        });
        Function.Call(Hash._0x3A618A217E5154F0, new InputArgument[8]
        {
      (InputArgument) this.xPos,
      (InputArgument) 0.919f,
      (InputArgument) this.width,
      (InputArgument) 0.01f,
      (InputArgument) (int) byte.MaxValue,
      (InputArgument) 20,
      (InputArgument) 0,
      (InputArgument) 240
        });
        return (double)this.xPos >= 0.89999997615814209;
    }

    public enum ModifierKey
    {
        None,
        Shift,
        Alt,
    }
}
