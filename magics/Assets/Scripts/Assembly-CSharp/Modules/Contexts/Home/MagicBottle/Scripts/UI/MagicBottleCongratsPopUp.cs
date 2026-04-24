using System;
using System.Threading.Tasks;
using DG.Tweening;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using Modules.Infrastructure.UI.Common.Scripts.PopUp;
using Modules.Infrastructure.Utils;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicBottle.Scripts.UI
{
	// Token: 0x02000945 RID: 2373
	public class MagicBottleCongratsPopUp : MonoBehaviour, IPopUp
	{
		// Token: 0x06004F61 RID: 20321 RVA: 0x00019ECB File Offset: 0x000180CB
		private void Awake()
		{
		}

		// Token: 0x06004F62 RID: 20322 RVA: 0x00019ECD File Offset: 0x000180CD
		public void Show(PopUpArguments popUpArguments)
		{
		}

		// Token: 0x06004F63 RID: 20323 RVA: 0x00019ECF File Offset: 0x000180CF
		public Task ShowAsync(PopUpArguments popUpArguments)
		{
			return null;
		}

		// Token: 0x06004F64 RID: 20324 RVA: 0x00019ED2 File Offset: 0x000180D2
		private void OnTapToContinueButtonClick()
		{
		}

		// Token: 0x06004F65 RID: 20325 RVA: 0x00019ED4 File Offset: 0x000180D4
		private void PlayCongratsFirstPart(Vector3 bottleStartPosition)
		{
		}

		// Token: 0x06004F66 RID: 20326 RVA: 0x00019ED6 File Offset: 0x000180D6
		private void PlayCongratsSecondPart()
		{
		}

		// Token: 0x06004F67 RID: 20327 RVA: 0x00019ED8 File Offset: 0x000180D8
		private Vector3[] GetBottleFirstPath(Vector3 targetCenterPosition)
		{
			return null;
		}

		// Token: 0x06004F68 RID: 20328 RVA: 0x00019EDB File Offset: 0x000180DB
		public Task Hide()
		{
			return null;
		}

		// Token: 0x06004F69 RID: 20329 RVA: 0x00019EDE File Offset: 0x000180DE
		public GameObject GetGameObject()
		{
			return null;
		}

		// Token: 0x04002D99 RID: 11673
		[SerializeField]
		private SpriteRenderer _bottleSprite;

		// Token: 0x04002D9A RID: 11674
		[SerializeField]
		private SpriteRenderer _backgroundSprite;

		// Token: 0x04002D9B RID: 11675
		[SerializeField]
		private MagicBottleCongratsAnimationConfig _animationConfig;

		// Token: 0x04002D9C RID: 11676
		[SerializeField]
		private TextSequenceAnimator _textSequenceAnimator;

		// Token: 0x04002D9D RID: 11677
		[SerializeField]
		private TextMeshPro _descriptionText;

		// Token: 0x04002D9E RID: 11678
		[SerializeField]
		private TextMeshPro _tapToContinueText;

		// Token: 0x04002D9F RID: 11679
		[SerializeField]
		private Button _tapToContinueButton;

		// Token: 0x04002DA0 RID: 11680
		[SerializeField]
		private ParticleSystem _startParticleSystem;

		// Token: 0x04002DA1 RID: 11681
		[SerializeField]
		private ParticleSystem _firstHitParticleSystem;

		// Token: 0x04002DA2 RID: 11682
		private CurrencyRewardTarget _currencyRewardTarget;

		// Token: 0x04002DA3 RID: 11683
		private TaskCompletionSource<bool> _popupDisplayFlow;

		// Token: 0x04002DA4 RID: 11684
		private PlayButtonContainer _playButton;

		// Token: 0x04002DA5 RID: 11685
		private Sequence _firstSequence;

		// Token: 0x04002DA6 RID: 11686
		private Sequence _secondSequence;
	}
}
