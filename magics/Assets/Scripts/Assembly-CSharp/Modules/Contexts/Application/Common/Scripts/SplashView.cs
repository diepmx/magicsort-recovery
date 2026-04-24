using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Application.Common.Scripts
{
	// Token: 0x02000C04 RID: 3076
	public class SplashView : MonoBehaviour
	{
		// Token: 0x06006C71 RID: 27761 RVA: 0x00022CC0 File Offset: 0x00020EC0
		private void Awake()
		{
		}

		// Token: 0x06006C72 RID: 27762 RVA: 0x00022CC2 File Offset: 0x00020EC2
		public void Update()
		{
		}

		// Token: 0x06006C73 RID: 27763 RVA: 0x00022CC4 File Offset: 0x00020EC4
		public void Show()
		{
		}

		// Token: 0x06006C74 RID: 27764 RVA: 0x00022CC6 File Offset: 0x00020EC6
		public void RequestHiding()
		{
		}

		// Token: 0x06006C75 RID: 27765 RVA: 0x00022CC8 File Offset: 0x00020EC8
		private void Hide()
		{
		}

		// Token: 0x04003E00 RID: 15872
		private bool _isActivated;

		// Token: 0x04003E01 RID: 15873
		[SerializeField]
		private TextMeshPro _textMesh;

		// Token: 0x04003E02 RID: 15874
		[SerializeField]
		private TextMeshPro _clientIdText;

		// Token: 0x04003E03 RID: 15875
		[SerializeField]
		private SplashSupportButton _supportButton;

		// Token: 0x04003E04 RID: 15876
		private string _loadingText;

		// Token: 0x04003E05 RID: 15877
		private List<string> _loadingTexts;
	}
}
