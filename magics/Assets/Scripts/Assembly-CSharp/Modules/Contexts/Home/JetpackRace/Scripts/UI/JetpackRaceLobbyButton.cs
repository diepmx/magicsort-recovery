using System;
using DG.Tweening;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.JetpackRace.Scripts.UI
{
	// Token: 0x020009C9 RID: 2505
	public class JetpackRaceLobbyButton : MonoBehaviour
	{
		// Token: 0x060054C3 RID: 21699 RVA: 0x0001BB9D File Offset: 0x00019D9D
		private void Awake()
		{
		}

		// Token: 0x060054C4 RID: 21700 RVA: 0x0001BB9F File Offset: 0x00019D9F
		private void OnDestroy()
		{
		}

		// Token: 0x060054C5 RID: 21701 RVA: 0x0001BBA1 File Offset: 0x00019DA1
		public void OnEnable()
		{
		}

		// Token: 0x060054C6 RID: 21702 RVA: 0x0001BBA3 File Offset: 0x00019DA3
		private void OnButtonClick()
		{
		}

		// Token: 0x060054C7 RID: 21703 RVA: 0x0001BBA5 File Offset: 0x00019DA5
		private void UpdateState()
		{
		}

		// Token: 0x060054C8 RID: 21704 RVA: 0x0001BBA7 File Offset: 0x00019DA7
		public Tween PlayCollectibleAnimation()
		{
			return null;
		}

		// Token: 0x060054C9 RID: 21705 RVA: 0x0001BBAA File Offset: 0x00019DAA
		public void SetScoreText()
		{
		}

		// Token: 0x0400309C RID: 12444
		[SerializeField]
		private Button _button;

		// Token: 0x0400309D RID: 12445
		[SerializeField]
		private JetpackRaceTimer _timer;

		// Token: 0x0400309E RID: 12446
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x0400309F RID: 12447
		[SerializeField]
		private GameObject _rankObject;

		// Token: 0x040030A0 RID: 12448
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x040030A1 RID: 12449
		[SerializeField]
		private GameObject _root;

		// Token: 0x040030A2 RID: 12450
		private JetpackRaceService _service;
	}
}
