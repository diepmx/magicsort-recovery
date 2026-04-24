using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.ServerCommunication.Scripts;
using Modules.Contexts.Home.UI.Profile.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.Home.Profile.Scripts
{
	// Token: 0x02000744 RID: 1860
	public class ProfileForceNameChangeArrowPopup : MonoBehaviour, IPopUp
	{
		// Token: 0x06003A4C RID: 14924 RVA: 0x0001337F File Offset: 0x0001157F
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06003A4D RID: 14925 RVA: 0x00013382 File Offset: 0x00011582
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06003A4E RID: 14926 RVA: 0x00013384 File Offset: 0x00011584
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06003A4F RID: 14927 RVA: 0x00013387 File Offset: 0x00011587
		private void OnProfileButtonClicked()
		{
		}

		// Token: 0x06003A50 RID: 14928 RVA: 0x00013389 File Offset: 0x00011589
		private void FadeInBackground()
		{
		}

		// Token: 0x06003A51 RID: 14929 RVA: 0x0001338B File Offset: 0x0001158B
		private void PlayArrowAnimation()
		{
		}

		// Token: 0x06003A52 RID: 14930 RVA: 0x0001338D File Offset: 0x0001158D
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002175 RID: 8565
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04002176 RID: 8566
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x04002177 RID: 8567
		[SerializeField]
		private UITouchableElement _backgroundTouchableElement;

		// Token: 0x04002178 RID: 8568
		[SerializeField]
		private AnimationCurve _backgroundFadeInCurve;

		// Token: 0x04002179 RID: 8569
		[SerializeField]
		private Transform _arrowTransform;

		// Token: 0x0400217A RID: 8570
		[SerializeField]
		private Vector3 _arrowOffset;

		// Token: 0x0400217B RID: 8571
		private ProfileButton _profileButton;

		// Token: 0x0400217C RID: 8572
		private SortingGroup _profileButtonSortingGroup;

		// Token: 0x0400217D RID: 8573
		private int _profileButtonDefaultRaycastOrder;

		// Token: 0x0400217E RID: 8574
		private SyncService _syncService;

		// Token: 0x0400217F RID: 8575
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002180 RID: 8576
		private Tween _arrowTween;

		// Token: 0x04002181 RID: 8577
		private Tween _backgroundFadeTween;
	}
}
