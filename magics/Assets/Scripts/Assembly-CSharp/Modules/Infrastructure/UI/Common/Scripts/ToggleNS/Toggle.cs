using System;
using System.Runtime.CompilerServices;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.ToggleNS
{
	// Token: 0x0200016E RID: 366
	public class Toggle : UITouchableElement, ISelectable
	{
		// Token: 0x1400001A RID: 26
		// (add) Token: 0x060008BB RID: 2235 RVA: 0x00003F7C File Offset: 0x0000217C
		// (remove) Token: 0x060008BC RID: 2236 RVA: 0x00003F7E File Offset: 0x0000217E
		public event Action<bool> OnToggleChanged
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

		// Token: 0x060008BD RID: 2237 RVA: 0x00003F80 File Offset: 0x00002180
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00003F82 File Offset: 0x00002182
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x00003F84 File Offset: 0x00002184
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00003F86 File Offset: 0x00002186
		private void EndTouchAnimation()
		{
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00003F88 File Offset: 0x00002188
		public void OnSelectSuccess()
		{
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x00003F8A File Offset: 0x0000218A
		public void SetToggle(bool isToggleOn)
		{
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x00003F8C File Offset: 0x0000218C
		private void UpdateView()
		{
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x00003F8E File Offset: 0x0000218E
		public void ClearAllEvents()
		{
		}

		// Token: 0x0400049D RID: 1181
		[SerializeField]
		private Transform _toggleOnPosition;

		// Token: 0x0400049E RID: 1182
		[SerializeField]
		private Transform _toggleOffPosition;

		// Token: 0x0400049F RID: 1183
		[SerializeField]
		private Transform _toggleButton;

		// Token: 0x040004A1 RID: 1185
		private bool _isTouchSuccess;

		// Token: 0x040004A2 RID: 1186
		private bool _isToggleOn;
	}
}
