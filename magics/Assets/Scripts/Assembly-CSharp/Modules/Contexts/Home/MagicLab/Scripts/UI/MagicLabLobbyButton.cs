using System;
using Modules.Contexts.Home.UI.Common.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.MagicLab.Scripts.UI
{
	// Token: 0x02000931 RID: 2353
	public class MagicLabLobbyButton : MonoBehaviour
	{
		// Token: 0x06004E6F RID: 20079 RVA: 0x0001996C File Offset: 0x00017B6C
		private void Awake()
		{
		}

		// Token: 0x06004E70 RID: 20080 RVA: 0x0001996E File Offset: 0x00017B6E
		private void OnDestroy()
		{
		}

		// Token: 0x06004E71 RID: 20081 RVA: 0x00019970 File Offset: 0x00017B70
		public void OnEnable()
		{
		}

		// Token: 0x06004E72 RID: 20082 RVA: 0x00019972 File Offset: 0x00017B72
		private void OnButtonClick()
		{
		}

		// Token: 0x06004E73 RID: 20083 RVA: 0x00019974 File Offset: 0x00017B74
		private void UpdateState()
		{
		}

		// Token: 0x06004E74 RID: 20084 RVA: 0x00019976 File Offset: 0x00017B76
		public void SetCauldronImage()
		{
		}

		// Token: 0x04002D1D RID: 11549
		[SerializeField]
		private Button _button;

		// Token: 0x04002D1E RID: 11550
		[SerializeField]
		private MagicLabTimer _magicLabTimer;

		// Token: 0x04002D1F RID: 11551
		[SerializeField]
		private GameObject _root;

		// Token: 0x04002D20 RID: 11552
		[SerializeField]
		private GameObject[] _cauldrons;

		// Token: 0x04002D21 RID: 11553
		[SerializeField]
		private LobbyIconVariantController _variantController;

		// Token: 0x04002D22 RID: 11554
		private MagicLabService _service;
	}
}
