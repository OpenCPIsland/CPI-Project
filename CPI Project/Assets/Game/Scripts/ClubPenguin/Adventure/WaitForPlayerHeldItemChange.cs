using ClubPenguin.Core;
using ClubPenguin.Props;
using Disney.Kelowna.Common.DataModel;
using Disney.MobileNetwork;
using HutongGames.PlayMaker;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace ClubPenguin.Adventure
{
    [AutoStaticsCleanup]
    [ActionCategory("Props")]
    public partial class WaitForPlayerHeldItemChange : FsmStateAction
    {
        public FsmString ObjectId;
        public FsmEvent RetrievedEvent;

        private static DataEntityHandle handle;

        public override void OnEnter()
        {
            Prop component = base.Owner.GetComponent<Prop>();
            if (component != null)
            {
                var cpDataEntityCollection = Service.Get<CPDataEntityCollection>();
                if (cpDataEntityCollection != null)
                {
                    if (!cpDataEntityCollection.ContainsEntityByName("FishingRod"))
                    {
                        handle = cpDataEntityCollection.AddEntity("FishingRod");
                    }
                    else
                    {
                        handle = cpDataEntityCollection.FindEntityByName("FishingRod");
                    }

                    if (!handle.IsNull)
                    {
                        var heldObjectsData = cpDataEntityCollection.GetComponent<HeldObjectsData>(handle);
                        if (heldObjectsData != null)
                        {
                            heldObjectsData.PlayerHeldObjectChanged -= onPlayerHeldItemChanged;
                            heldObjectsData.PlayerHeldObjectChanged += onPlayerHeldItemChanged;
                        }
                        else
                        {
                        }
                    }
                    else
                    {
                    }
                }
                else
                {
                }
            }
        }

        public override void OnExit()
        {
            if (!handle.IsNull)
            {
                var cpDataEntityCollection = Service.Get<CPDataEntityCollection>();
                var heldObjectsData = cpDataEntityCollection?.GetComponent<HeldObjectsData>(handle);
                if (heldObjectsData != null)
                {
                    heldObjectsData.PlayerHeldObjectChanged -= onPlayerHeldItemChanged;
                }
            }
        }

        private void onPlayerHeldItemChanged(DHeldObject heldObject)
        {
            ObjectId.Value = (heldObject != null) ? heldObject.ObjectId : "";
            base.Fsm.Event(RetrievedEvent);
        }
    }
}
