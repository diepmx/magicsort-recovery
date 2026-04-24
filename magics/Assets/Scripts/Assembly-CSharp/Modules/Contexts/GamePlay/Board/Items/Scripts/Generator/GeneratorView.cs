using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Infrastructure.UI.Common.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Generator
{
	// Token: 0x02000462 RID: 1122
	public class GeneratorView : AItemView
	{
		// Token: 0x06001DA8 RID: 7592 RVA: 0x0000A0B4 File Offset: 0x000082B4
		public override void Initialize()
		{
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x0000A0B6 File Offset: 0x000082B6
		public override void Spawn()
		{
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x0000A0B8 File Offset: 0x000082B8
		public void Prepare(Sorting frontSorting, Sorting backSorting, string countText)
		{
		}

		// Token: 0x06001DAB RID: 7595 RVA: 0x0000A0BA File Offset: 0x000082BA
		public override void Recycle()
		{
		}

		// Token: 0x06001DAC RID: 7596 RVA: 0x0000A0BC File Offset: 0x000082BC
		public void SetFrontText(string text)
		{
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x0000A0BE File Offset: 0x000082BE
		public void SetHiddenText(string text)
		{
		}

		// Token: 0x06001DAE RID: 7598 RVA: 0x0000A0C0 File Offset: 0x000082C0
		private void ShowStaticView()
		{
		}

		// Token: 0x06001DAF RID: 7599 RVA: 0x0000A0C2 File Offset: 0x000082C2
		public void SetSorting(Sorting frontSorting, Sorting backSorting)
		{
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x0000A0C4 File Offset: 0x000082C4
		private void SetActiveMask(bool isActive)
		{
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x0000A0C6 File Offset: 0x000082C6
		public void SetFrontSorting(Sorting sorting)
		{
		}

		// Token: 0x06001DB2 RID: 7602 RVA: 0x0000A0C8 File Offset: 0x000082C8
		public void SetBackSorting(Sorting sorting)
		{
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x0000A0CA File Offset: 0x000082CA
		public void PlayFillAnimation()
		{
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x0000A0CC File Offset: 0x000082CC
		public void PlayExplosionAnimation()
		{
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x0000A0CE File Offset: 0x000082CE
		public void PlayShuffleAnimation()
		{
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x0000A0D0 File Offset: 0x000082D0
		public override void Show()
		{
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x0000A0D2 File Offset: 0x000082D2
		public override void Hide()
		{
		}

		// Token: 0x04000FFE RID: 4094
		[SerializeField]
		private SortingGroup _sortingGroupFront;

		// Token: 0x04000FFF RID: 4095
		[SerializeField]
		private SortingGroup _sortingGroupBack;

		// Token: 0x04001000 RID: 4096
		[SerializeField]
		private TextMeshPro _textFront;

		// Token: 0x04001001 RID: 4097
		[SerializeField]
		private TextMeshPro _textHidden;

		// Token: 0x04001002 RID: 4098
		[SerializeField]
		private Transform _textPivot;

		// Token: 0x04001003 RID: 4099
		[SerializeField]
		private Animation _animation;

		// Token: 0x04001004 RID: 4100
		[SerializeField]
		private GameObject _mask;

		// Token: 0x04001005 RID: 4101
		[SerializeField]
		private GameObject _frontView;

		// Token: 0x04001006 RID: 4102
		[SerializeField]
		private GameObject _backView;
	}
}
