using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200072F RID: 1839
	public class ProfilePopup : MonoBehaviour, IPopUp
	{
		// Token: 0x060039C4 RID: 14788 RVA: 0x00013176 File Offset: 0x00011376
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x00013178 File Offset: 0x00011378
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x0001317B File Offset: 0x0001137B
		public Task Hide()
		{
			return null;
		}

		// Token: 0x060039C7 RID: 14791 RVA: 0x0001317E File Offset: 0x0001137E
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x00013181 File Offset: 0x00011381
		private void ClosePopup()
		{
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x00013183 File Offset: 0x00011383
		private Task CloseAsync()
		{
			return null;
		}

		// Token: 0x040020F1 RID: 8433
		[SerializeField]
		private Transform _container;

		// Token: 0x040020F2 RID: 8434
		[SerializeField]
		private Transform _containerTargetPosition;

		// Token: 0x040020F3 RID: 8435
		[SerializeField]
		private Transform _containerAnimationStartPosition;

		// Token: 0x040020F4 RID: 8436
		[SerializeField]
		private ProfilePopupAnimationConfig animationConfig;

		// Token: 0x040020F5 RID: 8437
		[SerializeField]
		private List<Button> _profilePopupCloseButtons;

		// Token: 0x040020F6 RID: 8438
		private bool _isAnimating;

		// Token: 0x040020F7 RID: 8439
		private Tween _animationTween;
	}
}
