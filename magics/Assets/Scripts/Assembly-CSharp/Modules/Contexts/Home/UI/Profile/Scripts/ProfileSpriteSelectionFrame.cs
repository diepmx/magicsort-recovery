using System;
using System.Collections.Generic;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x02000736 RID: 1846
	public class ProfileSpriteSelectionFrame : MonoBehaviour
	{
		// Token: 0x17000A83 RID: 2691
		// (get) Token: 0x060039E3 RID: 14819 RVA: 0x000131F1 File Offset: 0x000113F1
		// (set) Token: 0x060039E4 RID: 14820 RVA: 0x000131F9 File Offset: 0x000113F9
		public string Id { get; private set; }

		// Token: 0x060039E5 RID: 14821 RVA: 0x00013202 File Offset: 0x00011402
		public void Initialize(ProfileSprite profileSprite)
		{
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x00013204 File Offset: 0x00011404
		private void OnFrameClicked()
		{
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x00013206 File Offset: 0x00011406
		private void Awake()
		{
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x00013208 File Offset: 0x00011408
		private void OnDestroy()
		{
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x0001320A File Offset: 0x0001140A
		public void ActivateGreenFrame()
		{
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x0001320C File Offset: 0x0001140C
		public void DeactivateGreenFrame()
		{
		}

		// Token: 0x04002119 RID: 8473
		[SerializeField]
		private Button _button;

		// Token: 0x0400211A RID: 8474
		[SerializeField]
		public SpriteRenderer _spriteRenderer;

		// Token: 0x0400211B RID: 8475
		[SerializeField]
		private List<GameObject> activeObjects;

		// Token: 0x0400211C RID: 8476
		[SerializeField]
		private List<GameObject> deactiveObjects;

		// Token: 0x0400211E RID: 8478
		public Action<string> OnFrameSelected;
	}
}
