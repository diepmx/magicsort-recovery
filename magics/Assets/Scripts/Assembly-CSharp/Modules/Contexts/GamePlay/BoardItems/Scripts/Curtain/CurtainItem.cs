using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Curtain
{
	// Token: 0x020003EA RID: 1002
	public class CurtainItem : ABlockerItem
	{
		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06001769 RID: 5993 RVA: 0x000082FA File Offset: 0x000064FA
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600176A RID: 5994 RVA: 0x000082FD File Offset: 0x000064FD
		protected override void OnInitialize()
		{
		}

		// Token: 0x0600176B RID: 5995 RVA: 0x000082FF File Offset: 0x000064FF
		protected override void OnSpawn()
		{
		}

		// Token: 0x0600176C RID: 5996 RVA: 0x00008301 File Offset: 0x00006501
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, ColorAndColorId colorAndColorId, int blockerVariant)
		{
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x00008303 File Offset: 0x00006503
		protected override void OnRecycle()
		{
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x00008305 File Offset: 0x00006505
		public override void Show()
		{
		}

		// Token: 0x0600176F RID: 5999 RVA: 0x00008307 File Offset: 0x00006507
		public override void Hide()
		{
		}

		// Token: 0x06001770 RID: 6000 RVA: 0x00008309 File Offset: 0x00006509
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001771 RID: 6001 RVA: 0x0000830C File Offset: 0x0000650C
		public override bool IsSelectableAsTarget(BottleItem bottleItem, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001772 RID: 6002 RVA: 0x0000830F File Offset: 0x0000650F
		public override void OnAnyBottleCompleted(BottleItem completedBottle, ColorId waterColorId)
		{
		}

		// Token: 0x06001773 RID: 6003 RVA: 0x00008311 File Offset: 0x00006511
		private void Complete(bool withAnimation, float revealDelay = 0.2f)
		{
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00008313 File Offset: 0x00006513
		private void PlayCompleteAnimation(bool withAnimation, float revealDelay = 0.2f)
		{
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00008315 File Offset: 0x00006515
		public ColorAndColorId GetColorAndColorId()
		{
			return null;
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x000288DC File Offset: 0x00026ADC
		public ColorId GetColorId()
		{
			return ColorId.LBLUE;
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x00008318 File Offset: 0x00006518
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x0000831B File Offset: 0x0000651B
		public override bool IsSelectableAsSnitchTarget()
		{
			return false;
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x0000831E File Offset: 0x0000651E
		public override void OnSnitchPerformed()
		{
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x000288F4 File Offset: 0x00026AF4
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x0600177B RID: 6011 RVA: 0x00008320 File Offset: 0x00006520
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x0600177C RID: 6012 RVA: 0x00008323 File Offset: 0x00006523
		public override bool IsRevealable()
		{
			return false;
		}

		// Token: 0x04000CAA RID: 3242
		private CurtainView _curtainView;

		// Token: 0x04000CAB RID: 3243
		private BottleItem _belongingBottle;

		// Token: 0x04000CAC RID: 3244
		private ColorAndColorId _colorAndColorId;

		// Token: 0x04000CAD RID: 3245
		private Tween _animationLockTween;
	}
}
