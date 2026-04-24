using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Infrastructure.UI.Common.Scripts.ToggleNS
{
	// Token: 0x0200016B RID: 363
	public class RadioToggleAnimation : MonoBehaviour
	{
		// Token: 0x060008A1 RID: 2209 RVA: 0x00003F34 File Offset: 0x00002134
		private void Awake()
		{
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00003F36 File Offset: 0x00002136
		public void PlayOnAnimation()
		{
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00003F38 File Offset: 0x00002138
		public void PlayOnIdleAnimation()
		{
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00003F3A File Offset: 0x0000213A
		public void PlayOffAnimation()
		{
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00003F3C File Offset: 0x0000213C
		[Button]
		public void PlayOffIdleAnimation()
		{
		}

		// Token: 0x0400048C RID: 1164
		[SerializeField]
		private Transform _switchButton;

		// Token: 0x0400048D RID: 1165
		[SerializeField]
		private SpriteRenderer _greenBackground;

		// Token: 0x0400048E RID: 1166
		[SerializeField]
		private GameObject _onText;

		// Token: 0x0400048F RID: 1167
		[SerializeField]
		private Transform _onPosition;

		// Token: 0x04000490 RID: 1168
		[SerializeField]
		private Transform _offPosition;

		// Token: 0x04000491 RID: 1169
		[SerializeField]
		private Transform _nameDisablePosition;

		// Token: 0x04000492 RID: 1170
		[SerializeField]
		private SpriteRenderer _smallGreenBackground;

		// Token: 0x04000493 RID: 1171
		private Vector2 _greenBackgroundSize;

		// Token: 0x04000494 RID: 1172
		private Tween _switchButtonTween;

		// Token: 0x04000495 RID: 1173
		private Tween _greenBackgroundTween;
	}
}
