using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using UnityEngine;

namespace Modules.Contexts.Home.Daily.Scripts.UI
{
	// Token: 0x02000B35 RID: 2869
	public class DailyQuitPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x0600630D RID: 25357 RVA: 0x0002044E File Offset: 0x0001E64E
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x0600630E RID: 25358 RVA: 0x00020450 File Offset: 0x0001E650
		public void QuitFromDaily()
		{
		}

		// Token: 0x0600630F RID: 25359 RVA: 0x00020452 File Offset: 0x0001E652
		public void ResumePlayingAfterQuit()
		{
		}

		// Token: 0x06006310 RID: 25360 RVA: 0x00020454 File Offset: 0x0001E654
		private void PlayScaleAnimation()
		{
		}

		// Token: 0x06006311 RID: 25361 RVA: 0x00020456 File Offset: 0x0001E656
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06006312 RID: 25362 RVA: 0x00020459 File Offset: 0x0001E659
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06006313 RID: 25363 RVA: 0x0002045C File Offset: 0x0001E65C
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x0400392B RID: 14635
		[SerializeField]
		private Transform _container;

		// Token: 0x0400392C RID: 14636
		[SerializeField]
		private Button _quitButton;

		// Token: 0x0400392D RID: 14637
		[SerializeField]
		private Button _closeButton;

		// Token: 0x0400392E RID: 14638
		private FailFlowAnimationConfig _animationConfig;

		// Token: 0x0400392F RID: 14639
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04003930 RID: 14640
		private Tween _tween;
	}
}
