using System;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Profile.Scripts
{
	// Token: 0x0200073A RID: 1850
	public class ProfileTokenSpriteSelectionFrame : MonoBehaviour
	{
		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06003A03 RID: 14851 RVA: 0x00013268 File Offset: 0x00011468
		// (set) Token: 0x06003A04 RID: 14852 RVA: 0x00013270 File Offset: 0x00011470
		public ProfileTokenSprite TokenSprite { get; private set; }

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06003A05 RID: 14853 RVA: 0x00013279 File Offset: 0x00011479
		// (set) Token: 0x06003A06 RID: 14854 RVA: 0x00013281 File Offset: 0x00011481
		public string Id { get; private set; }

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06003A07 RID: 14855 RVA: 0x0001328A File Offset: 0x0001148A
		// (set) Token: 0x06003A08 RID: 14856 RVA: 0x00013292 File Offset: 0x00011492
		public bool IsLocked { get; private set; }

		// Token: 0x06003A09 RID: 14857 RVA: 0x0001329B File Offset: 0x0001149B
		public void Initialize(ProfileTokenSprite profileTokenSprite, bool isLocked)
		{
		}

		// Token: 0x06003A0A RID: 14858 RVA: 0x0001329D File Offset: 0x0001149D
		private void Awake()
		{
		}

		// Token: 0x06003A0B RID: 14859 RVA: 0x0001329F File Offset: 0x0001149F
		private void OnDestroy()
		{
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x000132A1 File Offset: 0x000114A1
		private void OnFrameClicked()
		{
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x000132A3 File Offset: 0x000114A3
		public void SetFrameActive(bool isActive)
		{
		}

		// Token: 0x04002131 RID: 8497
		[SerializeField]
		private Button _button;

		// Token: 0x04002132 RID: 8498
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04002133 RID: 8499
		[SerializeField]
		private SpriteRenderer _frameSpriteRenderer;

		// Token: 0x04002134 RID: 8500
		[SerializeField]
		private Transform _lock;

		// Token: 0x04002135 RID: 8501
		[SerializeField]
		private Color _lockColor;

		// Token: 0x04002139 RID: 8505
		public Action<string> OnFrameSelected;
	}
}
