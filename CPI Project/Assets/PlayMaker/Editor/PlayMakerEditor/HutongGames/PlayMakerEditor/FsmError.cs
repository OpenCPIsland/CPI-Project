using System;
using System.ComponentModel;
using HutongGames.PlayMaker;
using UnityEngine;

namespace HutongGames.PlayMakerEditor
{
	internal class FsmError : IComparable
	{
		public enum ErrorType
		{
			general,
			missingRequiredComponent,
			requiredField,
			missingTransitionEvent,
			eventNotGlobal,
			missingVariable
		}

		public Fsm Fsm;

		public FsmState State;

		public FsmStateAction Action;

		public string Parameter;

		public FsmTransition Transition;

		public string ErrorString;

		public GameObject GameObject;

		public Type ObjectType;

		public bool RuntimeError;

		public ErrorType Type;

		public string info;

		public FsmError()
		{
		}

		public FsmError(FsmState state, FsmStateAction action, string errorString)
		{
			Action = action;
			State = state;
			Fsm = state.Fsm;
			ErrorString = errorString;
		}

		public FsmError(FsmState state, FsmStateAction action, string parameter, string errorString)
		{
			Action = action;
			Parameter = parameter;
			State = state;
			Fsm = state.Fsm;
			ErrorString = errorString;
		}

		public FsmError(FsmState state, FsmTransition transition, string errorString)
		{
			State = state;
			Fsm = state.Fsm;
			Transition = transition;
			ErrorString = errorString;
		}

		public bool SameAs(FsmError error)
		{
			if (error == null)
			{
				return false;
			}
			if (Fsm != error.Fsm)
			{
				return false;
			}
			if (State != error.State)
			{
				return false;
			}
			if (Action != error.Action)
			{
				return false;
			}
			if (Parameter != error.Parameter)
			{
				return false;
			}
			if (Transition != error.Transition)
			{
				return false;
			}
			if (ErrorString != error.ErrorString)
			{
				return false;
			}
			if (Type != error.Type)
			{
				return false;
			}
			if (ObjectType != error.ObjectType)
			{
				return false;
			}
			return true;
		}

		[Localizable(false)]
		public string GetPath()
		{
			string text = Labels.GetFullFsmLabel(Fsm);
			if (State != null)
			{
				text = text + " : " + State.Name;
			}
			if (Action != null)
			{
				text = text + " : " + Labels.StripNamespace(Action.ToString());
			}
			if (Parameter != null)
			{
				text = text + " : " + Parameter;
			}
			return text;
		}

		[Localizable(false)]
		public override string ToString()
		{
			return GetPath() + " : " + ErrorString;
		}

		public int CompareTo(object obj)
		{
			return string.Compare(ToString(), obj.ToString(), StringComparison.Ordinal);
		}
	}
}
