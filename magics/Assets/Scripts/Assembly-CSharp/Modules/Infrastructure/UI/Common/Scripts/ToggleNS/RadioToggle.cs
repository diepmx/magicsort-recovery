using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.ToggleNS
{
	// Token: 0x0200016A RID: 362
	public class RadioToggle : UITouchableElement, ISelectable
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x00003F18 File Offset: 0x00002118
		private void PlayOnAnimation()
		{
		}

		// Token: 0x06000897 RID: 2199 RVA: 0x00003F1A File Offset: 0x0000211A
		internal void SetToggle(bool toggle)
		{
		}

		// Token: 0x06000898 RID: 2200 RVA: 0x00003F1C File Offset: 0x0000211C
		private void PlayOffAnimation()
		{
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x00003F1E File Offset: 0x0000211E
		private void UpdateView()
		{
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x00003F20 File Offset: 0x00002120
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00003F22 File Offset: 0x00002122
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x0600089C RID: 2204 RVA: 0x00003F24 File Offset: 0x00002124
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00003F26 File Offset: 0x00002126
		public void OnSelectSuccess()
		{
		}

		// Token: 0x04000486 RID: 1158
		[SerializeField]
		private RadioToggleAnimation _radioToggleAnimation;

		// Token: 0x04000487 RID: 1159
		private bool _isToggleOn;

		// Token: 0x04000488 RID: 1160
		private bool _isTouchSuccess;

		// Token: 0x04000489 RID: 1161
		private bool _isAnimCompleted;

		// Token: 0x0400048A RID: 1162
		private Tween _animTween;

		// Token: 0x0400048B RID: 1163
		public Action<bool> OnToggleChanged;
	}
}
