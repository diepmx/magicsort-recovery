using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000724 RID: 1828
	public class ProfileButton : MonoBehaviour
	{
		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x0600396F RID: 14703 RVA: 0x0001300B File Offset: 0x0001120B
		public Button Button
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06003970 RID: 14704 RVA: 0x0001300E File Offset: 0x0001120E
		// (set) Token: 0x06003971 RID: 14705 RVA: 0x00013016 File Offset: 0x00011216
		public bool ClosePopupsBeforeOpen { get; set; }

		// Token: 0x06003972 RID: 14706 RVA: 0x0001301F File Offset: 0x0001121F
		private void Awake()
		{
		}

		// Token: 0x06003973 RID: 14707 RVA: 0x00013021 File Offset: 0x00011221
		private void OpenProfilePopup()
		{
		}

		// Token: 0x06003974 RID: 14708 RVA: 0x00013023 File Offset: 0x00011223
		public void OnDestroy()
		{
		}

		// Token: 0x040020C2 RID: 8386
		[SerializeField]
		private Button _button;
	}
}
