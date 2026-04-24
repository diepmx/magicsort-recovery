using System;
using DG.Tweening;
using EasyButtons;
using Modules.Contexts.Application.Inventory.Scripts.UI;
using Modules.Contexts.GamePlay.UI.Common.Scripts;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.DuckFestival.Scripts.UI.Lobby
{
	// Token: 0x02000A37 RID: 2615
	public class DuckFestivalLobbyButton : MonoBehaviour
	{
		// Token: 0x060058A5 RID: 22693 RVA: 0x0001D09D File Offset: 0x0001B29D
		private void Awake()
		{
		}

		// Token: 0x060058A6 RID: 22694 RVA: 0x0001D09F File Offset: 0x0001B29F
		private void OnEnable()
		{
		}

		// Token: 0x060058A7 RID: 22695 RVA: 0x0001D0A1 File Offset: 0x0001B2A1
		private void OnDuckFestivalStateChanged()
		{
		}

		// Token: 0x060058A8 RID: 22696 RVA: 0x0001D0A3 File Offset: 0x0001B2A3
		private void OnDestroy()
		{
		}

		// Token: 0x060058A9 RID: 22697 RVA: 0x0001D0A5 File Offset: 0x0001B2A5
		private void OnButtonClick()
		{
		}

		// Token: 0x060058AA RID: 22698 RVA: 0x0001D0A7 File Offset: 0x0001B2A7
		public void UpdateState()
		{
		}

		// Token: 0x060058AB RID: 22699 RVA: 0x0001D0A9 File Offset: 0x0001B2A9
		public void UpdateProgress(bool isDelayed)
		{
		}

		// Token: 0x060058AC RID: 22700 RVA: 0x0001D0AB File Offset: 0x0001B2AB
		private void UpdatePlayerRank(bool isDelayed)
		{
		}

		// Token: 0x060058AD RID: 22701 RVA: 0x0001D0AD File Offset: 0x0001B2AD
		private void UpdateClaimCountText(int unclaimCount)
		{
		}

		// Token: 0x060058AE RID: 22702 RVA: 0x0001D0AF File Offset: 0x0001B2AF
		public Tween PlayCollectibleAndProgressAnimation()
		{
			return null;
		}

		// Token: 0x060058AF RID: 22703 RVA: 0x0001D0B2 File Offset: 0x0001B2B2
		[Button]
		private Tween PlayCollectedKeyCountTextAnimation(int keyCount)
		{
			return null;
		}

		// Token: 0x040032D0 RID: 13008
		[SerializeField]
		private Button _button;

		// Token: 0x040032D1 RID: 13009
		[SerializeField]
		private Timer _timer;

		// Token: 0x040032D2 RID: 13010
		[SerializeField]
		private DuckFestivalCircleProgressBar _circleProgressBar;

		// Token: 0x040032D3 RID: 13011
		[SerializeField]
		private DuckFestivalLobbyIconCollectibleAnimation[] _lobbyIconCollectibleAnimations;

		// Token: 0x040032D4 RID: 13012
		[SerializeField]
		private DuckFestivalLobbyButtonAnimationConfig _animationConfig;

		// Token: 0x040032D5 RID: 13013
		[SerializeField]
		private GameObject _root;

		// Token: 0x040032D6 RID: 13014
		[SerializeField]
		private TextMeshPro _unclaimedText;

		// Token: 0x040032D7 RID: 13015
		[SerializeField]
		private GameObject _unclaimedTextRoot;

		// Token: 0x040032D8 RID: 13016
		[SerializeField]
		private GameObject _playerRankParent;

		// Token: 0x040032D9 RID: 13017
		[SerializeField]
		private TextMeshPro _playerRankText;

		// Token: 0x040032DA RID: 13018
		[SerializeField]
		private ParticleSystem _collectCompleteParticle;

		// Token: 0x040032DB RID: 13019
		[SerializeField]
		private TextMeshPro _collectAmountText;

		// Token: 0x040032DC RID: 13020
		[SerializeField]
		private DuckMultiplierCurrencyDisplayerController _currencyDisplayerController;

		// Token: 0x040032DD RID: 13021
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x040032DE RID: 13022
		private DuckFestivalService _service;

		// Token: 0x040032DF RID: 13023
		private bool _isVisible;

		// Token: 0x040032E0 RID: 13024
		private bool _shouldShowRewardText;
	}
}
