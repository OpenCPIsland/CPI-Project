using ClubPenguin.Core;
using ClubPenguin.Puffles;
using Disney.Kelowna.Common.DataModel;
using Disney.MobileNetwork;
using UnityEngine;

namespace ClubPenguin.UI
{
	public class PlayerCardPuffle : MonoBehaviour
	{
		[SerializeField]
		private PlayerCardController playerCardController;

		[SerializeField]
		private PufflePreview preview;

		private AvatarRenderTextureComponent avatarRenderer;

		private AvatarDetailsData avatarDetails;

		private bool isAvatarShown;

		private void Awake()
		{
			avatarRenderer = playerCardController.AvatarRenderTextureComponent;
			playerCardController.OnHandleSet += onHandleSet;
			avatarRenderer.OnAvatarImageSet += onAvatarImageSet;
			avatarRenderer.OnModelRotated += onModelRotated;
			preview.Show(null);
		}

		private void Start()
		{
			if (avatarDetails == null && !DataEntityHandle.IsNullValue(playerCardController.Handle))
			{
				onHandleSet(playerCardController.Handle);
			}
		}

		private void OnDestroy()
		{
			playerCardController.OnHandleSet -= onHandleSet;
			if (avatarRenderer != null)
			{
				avatarRenderer.OnAvatarImageSet -= onAvatarImageSet;
				avatarRenderer.OnModelRotated -= onModelRotated;
			}
			unbind();
		}

		private void onHandleSet(DataEntityHandle handle)
		{
			unbind();
			if (Service.Get<CPDataEntityCollection>().TryGetComponent(handle, out avatarDetails))
			{
				avatarDetails.PlayerPuffleChanged += onPuffleChanged;
				avatarDetails.PlayerPuffleOutfitChanged += onPuffleOutfitChanged;
			}
			showPuffle((avatarDetails != null) ? avatarDetails.PuffleId : null);
		}

		private void unbind()
		{
			if (avatarDetails != null)
			{
				avatarDetails.PlayerPuffleChanged -= onPuffleChanged;
				avatarDetails.PlayerPuffleOutfitChanged -= onPuffleOutfitChanged;
				avatarDetails = null;
			}
		}

		private void onAvatarImageSet()
		{
			isAvatarShown = true;
			showPuffle((avatarDetails != null) ? avatarDetails.PuffleId : null);
		}

		private void onPuffleChanged(string puffleId)
		{
			showPuffle(puffleId);
		}

		private void onPuffleOutfitChanged(string puffleOutfit)
		{
			showPuffle((avatarDetails != null) ? avatarDetails.PuffleId : null);
		}

		private void onModelRotated(float degrees)
		{
			preview.Rotate(degrees);
		}

		private void showPuffle(string puffleId)
		{
			preview.Show(isAvatarShown ? PuffleCatalog.Instance.Find(puffleId) : null, (avatarDetails != null) ? avatarDetails.PuffleOutfit : null);
		}
	}
}
