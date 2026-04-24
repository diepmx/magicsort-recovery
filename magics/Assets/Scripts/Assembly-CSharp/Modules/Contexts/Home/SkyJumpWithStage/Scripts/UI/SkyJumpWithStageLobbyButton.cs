using System;
using DG.Tweening;
using Modules.Contexts.Home.TowerWinStreak.Scripts.UI;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.SkyJumpWithStage.Scripts.UI
{
	// Token: 0x02000690 RID: 1680
	public class SkyJumpWithStageLobbyButton : MonoBehaviour
	{
		// Token: 0x0600337C RID: 13180 RVA: 0x000111C9 File Offset: 0x0000F3C9
		private void Awake()
		{
		}

		// Token: 0x0600337D RID: 13181 RVA: 0x000111CB File Offset: 0x0000F3CB
		private void OnDestroy()
		{
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x000111CD File Offset: 0x0000F3CD
		public void OnEnable()
		{
		}

		// Token: 0x0600337F RID: 13183 RVA: 0x000111CF File Offset: 0x0000F3CF
		private void OnButtonClick()
		{
		}

		// Token: 0x06003380 RID: 13184 RVA: 0x000111D1 File Offset: 0x0000F3D1
		private void UpdateState()
		{
		}

		// Token: 0x06003381 RID: 13185 RVA: 0x000111D3 File Offset: 0x0000F3D3
		public Tween PlayCollectibleAnimation()
		{
			return null;
		}

		// Token: 0x06003382 RID: 13186 RVA: 0x000111D6 File Offset: 0x0000F3D6
		private void SetStepText()
		{
		}

		// Token: 0x04001CFB RID: 7419
		[SerializeField]
		private Button _button;

		// Token: 0x04001CFC RID: 7420
		[SerializeField]
		private SkyJumpWithStageLobbyButtonTimer _timer;

		// Token: 0x04001CFD RID: 7421
		[SerializeField]
		private LobbyIconCollectibleAnimation _lobbyIconCollectibleAnimation;

		// Token: 0x04001CFE RID: 7422
		[SerializeField]
		private GameObject _rankObject;

		// Token: 0x04001CFF RID: 7423
		[SerializeField]
		private TextMeshPro _rankText;

		// Token: 0x04001D00 RID: 7424
		[SerializeField]
		private GameObject _root;

		// Token: 0x04001D01 RID: 7425
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04001D02 RID: 7426
		private SkyJumpWithStageService _service;
	}
}
