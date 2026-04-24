using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MagicPass.Scripts.UI
{
	// Token: 0x020008FF RID: 2303
	public class MagicPassLobbyButton : MonoBehaviour
	{
		// Token: 0x06004C49 RID: 19529 RVA: 0x00018ECF File Offset: 0x000170CF
		private void Awake()
		{
		}

		// Token: 0x06004C4A RID: 19530 RVA: 0x00018ED1 File Offset: 0x000170D1
		private void OnDestroy()
		{
		}

		// Token: 0x06004C4B RID: 19531 RVA: 0x00018ED3 File Offset: 0x000170D3
		private void OnEnable()
		{
		}

		// Token: 0x06004C4C RID: 19532 RVA: 0x00018ED5 File Offset: 0x000170D5
		private void OnButtonClick()
		{
		}

		// Token: 0x06004C4D RID: 19533 RVA: 0x00018ED7 File Offset: 0x000170D7
		public void UpdateState()
		{
		}

		// Token: 0x06004C4E RID: 19534 RVA: 0x00018ED9 File Offset: 0x000170D9
		public Tween PlayCollectibleAndProgressAnimation(int keyCount)
		{
			return null;
		}

		// Token: 0x06004C4F RID: 19535 RVA: 0x00018EDC File Offset: 0x000170DC
		[Button]
		private Tween PlayCollectedKeyCountTextAnimation(int keyCount)
		{
			return null;
		}

		// Token: 0x06004C50 RID: 19536 RVA: 0x00018EDF File Offset: 0x000170DF
		private Tween PlayProgressAnimation()
		{
			return null;
		}

		// Token: 0x04002BC6 RID: 11206
		[SerializeField]
		private Button _button;

		// Token: 0x04002BC7 RID: 11207
		[SerializeField]
		private GameObject _root;

		// Token: 0x04002BC8 RID: 11208
		[SerializeField]
		private LobbyIconCollectibleAnimation[] _collectibleAnimations;

		// Token: 0x04002BC9 RID: 11209
		[SerializeField]
		private CircleProgressBar _circleProgressBar;

		// Token: 0x04002BCA RID: 11210
		[SerializeField]
		private Timer _timer;

		// Token: 0x04002BCB RID: 11211
		[SerializeField]
		private Transform _unclaimedRewardsIcon;

		// Token: 0x04002BCC RID: 11212
		[SerializeField]
		private TextMeshPro _unclaimedRewardsCountText;

		// Token: 0x04002BCD RID: 11213
		[SerializeField]
		private TextMeshPro _collectedKeyCountText;

		// Token: 0x04002BCE RID: 11214
		[SerializeField]
		private Transform _collectedKeyCountParent;

		// Token: 0x04002BCF RID: 11215
		[SerializeField]
		private MagicPassLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x04002BD0 RID: 11216
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04002BD1 RID: 11217
		private MagicPassService _service;
	}
}
