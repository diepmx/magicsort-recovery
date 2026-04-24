using System;
using Modules.Contexts.Application.Player.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.SettingsPopUp.Scripts
{
	// Token: 0x0200071F RID: 1823
	public class UserIdView : MonoBehaviour
	{
		// Token: 0x06003950 RID: 14672 RVA: 0x00012F91 File Offset: 0x00011191
		public void Awake()
		{
		}

		// Token: 0x06003951 RID: 14673 RVA: 0x00012F93 File Offset: 0x00011193
		private void CopyUserId()
		{
		}

		// Token: 0x06003952 RID: 14674 RVA: 0x00012F95 File Offset: 0x00011195
		private void OnDestroy()
		{
		}

		// Token: 0x040020A8 RID: 8360
		[SerializeField]
		private Button _button;

		// Token: 0x040020A9 RID: 8361
		[SerializeField]
		private TextMeshPro _textMeshPro;

		// Token: 0x040020AA RID: 8362
		private IPlayerService _playerService;
	}
}
