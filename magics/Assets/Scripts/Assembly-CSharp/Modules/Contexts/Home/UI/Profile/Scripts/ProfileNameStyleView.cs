using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200072D RID: 1837
	public class ProfileNameStyleView : MonoBehaviour
	{
		// Token: 0x060039B8 RID: 14776 RVA: 0x00013152 File Offset: 0x00011352
		public void Initialize(string nameStyleId, string nameText)
		{
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x00013154 File Offset: 0x00011354
		public void ShowOwnNameStyle()
		{
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x00013156 File Offset: 0x00011356
		public void ShowDefaultNameStyle(string nameText)
		{
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x00013158 File Offset: 0x00011358
		public void SetSize(Vector2 size)
		{
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x0001315A File Offset: 0x0001135A
		public void SetPosition(Vector2 position)
		{
		}

		// Token: 0x060039BD RID: 14781 RVA: 0x0001315C File Offset: 0x0001135C
		public void SetEnableAutoSizing(bool isEnable)
		{
		}

		// Token: 0x040020EE RID: 8430
		[SerializeField]
		private List<ProfileNameStyleView.NameStyleObjectView> _nameStyles;

		// Token: 0x02000FA2 RID: 4002
		[Serializable]
		public class NameStyleObjectView
		{
			// Token: 0x04004A1C RID: 18972
			public string NameStyleId;

			// Token: 0x04004A1D RID: 18973
			public GameObject NameStyleObject;

			// Token: 0x04004A1E RID: 18974
			public TextMeshPro NameText;
		}
	}
}
