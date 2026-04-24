using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicStreakGAE.Scripts
{
	// Token: 0x020008CF RID: 2255
	public class MagicStreakGaePopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004A2B RID: 18987 RVA: 0x00018500 File Offset: 0x00016700
		private void Awake()
		{
		}

		// Token: 0x06004A2C RID: 18988 RVA: 0x00018502 File Offset: 0x00016702
		private void OpenMagicStreakGaeInfoPopUp()
		{
		}

		// Token: 0x06004A2D RID: 18989 RVA: 0x00018504 File Offset: 0x00016704
		private void OnDestroy()
		{
		}

		// Token: 0x06004A2E RID: 18990 RVA: 0x00018506 File Offset: 0x00016706
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004A2F RID: 18991 RVA: 0x00018508 File Offset: 0x00016708
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004A30 RID: 18992 RVA: 0x0001850B File Offset: 0x0001670B
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004A31 RID: 18993 RVA: 0x0001850E File Offset: 0x0001670E
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x06004A32 RID: 18994 RVA: 0x00018511 File Offset: 0x00016711
		private void PlayIntroduceAnimations(int maxIndex)
		{
		}

		// Token: 0x06004A33 RID: 18995 RVA: 0x00018513 File Offset: 0x00016713
		private void SetMultiplierTexts(List<int> multipliers)
		{
		}

		// Token: 0x06004A34 RID: 18996 RVA: 0x00018515 File Offset: 0x00016715
		private void SetMultiplierIndexView(int index)
		{
		}

		// Token: 0x04002A9C RID: 10908
		[SerializeField]
		private Button _infoPopupButton;

		// Token: 0x04002A9D RID: 10909
		[SerializeField]
		private MagicStreakGaeRewardsSwipeController _magicStreakGaeRewardsSwipeController;

		// Token: 0x04002A9E RID: 10910
		[SerializeField]
		private MagicStreakGaeProgressBarView _magicStreakGaeProgressBarView;

		// Token: 0x04002A9F RID: 10911
		[SerializeField]
		private MagicStreakGaeMultiplierBarView _magicStreakGaeMultiplierBarView;

		// Token: 0x04002AA0 RID: 10912
		[SerializeField]
		private List<TextMeshPro> _goldMultiplierTexts;

		// Token: 0x04002AA1 RID: 10913
		[SerializeField]
		private List<TextMeshPro> _multiplierTexts;

		// Token: 0x04002AA2 RID: 10914
		[SerializeField]
		private MagicStreakGaeAnimationConfig _animationConfig;

		// Token: 0x04002AA3 RID: 10915
		[SerializeField]
		private MagicStreakGaeTimer _magicStreakGaeTimer;

		// Token: 0x04002AA4 RID: 10916
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002AA5 RID: 10917
		private Sequence _sequence;
	}
}
