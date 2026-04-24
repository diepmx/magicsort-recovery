using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.Application.Sound.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.ButtonNS
{
	// Token: 0x0200019A RID: 410
	public class Button : UITouchableElement, ISelectable
	{
		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06000A2B RID: 2603 RVA: 0x0000437C File Offset: 0x0000257C
		// (remove) Token: 0x06000A2C RID: 2604 RVA: 0x0000437E File Offset: 0x0000257E
		public event Action OnSelectSuccessEvent
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x00028054 File Offset: 0x00026254
		protected SoundType GetSfxTypeForButton()
		{
			return SoundType.None;
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x00004380 File Offset: 0x00002580
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x00004382 File Offset: 0x00002582
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00004384 File Offset: 0x00002584
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00004386 File Offset: 0x00002586
		protected void EndTouchAnimation()
		{
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00004388 File Offset: 0x00002588
		public virtual void OnSelectSuccess()
		{
		}

		// Token: 0x06000A33 RID: 2611 RVA: 0x0000438A File Offset: 0x0000258A
		public void ClearAllEvents()
		{
		}

		// Token: 0x04000557 RID: 1367
		[SerializeField]
		protected TouchAnimationConfig _touchAnimationConfig;

		// Token: 0x04000558 RID: 1368
		public ButtonSfxType buttonSfxType;

		// Token: 0x0400055A RID: 1370
		protected bool _isTouchSuccess;
	}
}
