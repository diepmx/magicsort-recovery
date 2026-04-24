using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200072A RID: 1834
	public class ProfileFrameView : MonoBehaviour
	{
		// Token: 0x0600399E RID: 14750 RVA: 0x000130E2 File Offset: 0x000112E2
		public void Initialize(string frameId)
		{
		}

		// Token: 0x0600399F RID: 14751 RVA: 0x000130E4 File Offset: 0x000112E4
		public void ShowOwnProfileFrame()
		{
		}

		// Token: 0x060039A0 RID: 14752 RVA: 0x000130E6 File Offset: 0x000112E6
		public void ShowDefaultProfileFrame()
		{
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x000130E8 File Offset: 0x000112E8
		public SpriteRenderer GetActiveRenderer()
		{
			return null;
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x000130EB File Offset: 0x000112EB
		public SpriteRenderer GetDefaultRenderer()
		{
			return null;
		}

		// Token: 0x040020E1 RID: 8417
		[SerializeField]
		private List<ProfileFrameView.FrameObjectView> _frames;

		// Token: 0x02000FA0 RID: 4000
		[Serializable]
		public class FrameObjectView
		{
			// Token: 0x04004A18 RID: 18968
			public string FrameId;

			// Token: 0x04004A19 RID: 18969
			public GameObject FrameObject;

			// Token: 0x04004A1A RID: 18970
			public SpriteRenderer FrameRenderer;
		}
	}
}
