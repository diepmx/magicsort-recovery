using System;
using System.Runtime.CompilerServices;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.ToggleNS
{
	// Token: 0x0200016D RID: 365
	public class SimpleToggle : UITouchableElement, ISelectable
	{
		// Token: 0x14000019 RID: 25
		// (add) Token: 0x060008B0 RID: 2224 RVA: 0x00003F60 File Offset: 0x00002160
		// (remove) Token: 0x060008B1 RID: 2225 RVA: 0x00003F62 File Offset: 0x00002162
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

		// Token: 0x060008B2 RID: 2226 RVA: 0x00003F64 File Offset: 0x00002164
		public override void OnTouchDown(Vector2 position)
		{
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x00003F66 File Offset: 0x00002166
		public override void OnTouchUp(Vector2 position)
		{
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x00003F68 File Offset: 0x00002168
		public override void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00003F6A File Offset: 0x0000216A
		private void EndTouchAnimation()
		{
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x00003F6C File Offset: 0x0000216C
		public void OnSelectSuccess()
		{
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00003F6E File Offset: 0x0000216E
		public void SetToggle(bool isToggleOn)
		{
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x00003F70 File Offset: 0x00002170
		private void UpdateView()
		{
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x00003F72 File Offset: 0x00002172
		public void ClearAllEvents()
		{
		}

		// Token: 0x04000498 RID: 1176
		[SerializeField]
		private Transform _toggleButton;

		// Token: 0x0400049A RID: 1178
		private bool _isTouchSuccess;

		// Token: 0x0400049B RID: 1179
		private bool _isToggleOn;

		// Token: 0x0400049C RID: 1180
		[SerializeField]
		private GameObject _toggleOffGameObject;
	}
}
