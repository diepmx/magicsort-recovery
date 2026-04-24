using System;
using DG.Tweening;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJump.Scripts.UI
{
	// Token: 0x020006C7 RID: 1735
	public class SkyJumpLobbyButton : MonoBehaviour
	{
		// Token: 0x06003656 RID: 13910 RVA: 0x0001222E File Offset: 0x0001042E
		private void Awake()
		{
		}

		// Token: 0x06003657 RID: 13911 RVA: 0x00012230 File Offset: 0x00010430
		private void OnDestroy()
		{
		}

		// Token: 0x06003658 RID: 13912 RVA: 0x00012232 File Offset: 0x00010432
		public void OnEnable()
		{
		}

		// Token: 0x06003659 RID: 13913 RVA: 0x00012234 File Offset: 0x00010434
		private void OnButtonClick()
		{
		}

		// Token: 0x0600365A RID: 13914 RVA: 0x00012236 File Offset: 0x00010436
		private void UpdateState()
		{
		}

		// Token: 0x0600365B RID: 13915 RVA: 0x00012238 File Offset: 0x00010438
		public Tween PlayCollectibleAnimation()
		{
			return null;
		}

		// Token: 0x0600365C RID: 13916 RVA: 0x0001223B File Offset: 0x0001043B
		private void SetStepText()
		{
		}

		// Token: 0x04001E74 RID: 7796
		[SerializeField]
		private Button _button;

		// Token: 0x04001E75 RID: 7797
		[SerializeField]
		private SkyJumpLobbyButtonTimer _timer;

		// Token: 0x04001E76 RID: 7798
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x04001E77 RID: 7799
		[SerializeField]
		private GameObject _rankObject;

		// Token: 0x04001E78 RID: 7800
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04001E79 RID: 7801
		[SerializeField]
		private GameObject _root;

		// Token: 0x04001E7A RID: 7802
		private SkyJumpService _service;
	}
}
