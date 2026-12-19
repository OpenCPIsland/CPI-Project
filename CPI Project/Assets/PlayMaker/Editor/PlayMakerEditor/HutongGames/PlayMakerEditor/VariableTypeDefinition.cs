using System;

namespace HutongGames.PlayMakerEditor
{
	[Serializable]
	public class VariableTypeDefinition
	{
		public string Name;

		public string Type;

		public VariableTypeDefinition(string name, string type)
		{
			Name = name;
			Type = type;
		}

		public VariableTypeDefinition(string name)
		{
			Name = name;
		}
	}
}
