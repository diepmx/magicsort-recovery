using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Ice
{
	// Token: 0x0200045F RID: 1119
	public class IceView : AItemView
	{
		// Token: 0x06001D70 RID: 7536 RVA: 0x0000A022 File Offset: 0x00008222
		public override void Initialize()
		{
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x0000A024 File Offset: 0x00008224
		public override void Spawn()
		{
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0000A026 File Offset: 0x00008226
		public void Prepare(Sorting sorting, int width, bool useShadow)
		{
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x0000A028 File Offset: 0x00008228
		public void SetIceSpriteTransformValuesForWidth(int width)
		{
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0000A02A File Offset: 0x0000822A
		public void PlayParticleAtIndex(int index)
		{
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x0000A02C File Offset: 0x0000822C
		public void ToggleLeftMask(bool toggle)
		{
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0000A02E File Offset: 0x0000822E
		public void ToggleRightMask(bool toggle)
		{
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x0000A030 File Offset: 0x00008230
		public void SetLeftMaskPosition(Vector3 targetLocalPosition)
		{
		}

		// Token: 0x06001D78 RID: 7544 RVA: 0x0000A032 File Offset: 0x00008232
		public void SetRightMaskPosition(Vector3 targetLocalPosition)
		{
		}

		// Token: 0x06001D79 RID: 7545 RVA: 0x0000A034 File Offset: 0x00008234
		public void SetLeftMaskXScale(float xScale)
		{
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x0000A036 File Offset: 0x00008236
		public void SetRightMaskXScale(float xScale)
		{
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x0000A038 File Offset: 0x00008238
		public override void Recycle()
		{
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x0000A03A File Offset: 0x0000823A
		public override void Show()
		{
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x0000A03C File Offset: 0x0000823C
		public override void Hide()
		{
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x0000A03E File Offset: 0x0000823E
		public void HideView()
		{
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x0000A040 File Offset: 0x00008240
		public void SetSorting(Sorting sorting)
		{
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x00028E3C File Offset: 0x0002703C
		public Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x04000FEE RID: 4078
		[SerializeField]
		private SortingGroup _sortingGroup;

		// Token: 0x04000FEF RID: 4079
		[SerializeField]
		private SpriteRenderer _iceRenderer;

		// Token: 0x04000FF0 RID: 4080
		[SerializeField]
		private Sprite[] _widths;

		// Token: 0x04000FF1 RID: 4081
		[SerializeField]
		private GameObject[] _widthsShadowGameObjects;

		// Token: 0x04000FF2 RID: 4082
		[SerializeField]
		private SpriteMask _maskLeft;

		// Token: 0x04000FF3 RID: 4083
		[SerializeField]
		private SpriteMask _maskRight;

		// Token: 0x04000FF4 RID: 4084
		[SerializeField]
		private List<GameObject> _fxContainers;

		// Token: 0x04000FF5 RID: 4085
		[SerializeField]
		private List<ParticleSystem> _indexParticles;

		// Token: 0x04000FF6 RID: 4086
		[SerializeField]
		private Transform _snitchPivot;

		// Token: 0x04000FF7 RID: 4087
		private bool _useShadow;
	}
}
