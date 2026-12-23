namespace PuffleLaunch
{
	public interface mg_pl_IClipOwner
	{
		void OnClipSound(mg_pl_ESound _sound, float _volume);

		void OnClipEvent(mg_pl_Clip _clip, string _event);

		string GetClipText(mg_pl_Clip _clip);
	}
}
