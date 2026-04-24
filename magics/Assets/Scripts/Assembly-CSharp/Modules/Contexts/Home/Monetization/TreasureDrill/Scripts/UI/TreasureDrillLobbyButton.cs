using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.Monetization.TreasureDrill.Scripts.UI
{
	// Token: 0x020007A0 RID: 1952
	public class TreasureDrillLobbyButton : MonoBehaviour
	{
		// Token: 0x06003E21 RID: 15905 RVA: 0x00014766 File Offset: 0x00012966
		private void Awake()
		{
		}

		// Token: 0x06003E22 RID: 15906 RVA: 0x00014768 File Offset: 0x00012968
		private void OnDestroy()
		{
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x0001476A File Offset: 0x0001296A
		public void OnEnable()
		{
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x0001476C File Offset: 0x0001296C
		private void OnButtonClick()
		{
		}

		// Token: 0x06003E25 RID: 15909 RVA: 0x0001476E File Offset: 0x0001296E
		private void UpdateState()
		{
		}

		// Token: 0x04002367 RID: 9063
		[SerializeField]
		private Button _button;

		// Token: 0x04002368 RID: 9064
		[SerializeField]
		private TreasureDrillTimer _timer;

		// Token: 0x04002369 RID: 9065
		[SerializeField]
		private GameObject _root;

		// Token: 0x0400236A RID: 9066
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x0400236B RID: 9067
		private TreasureDrillService _service;
	}
}
