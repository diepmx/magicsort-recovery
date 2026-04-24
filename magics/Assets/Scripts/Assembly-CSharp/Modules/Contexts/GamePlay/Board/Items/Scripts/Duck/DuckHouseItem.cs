using System;
using System.Collections.Generic;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using Modules.Infrastructure.Common.Scripts.Component;
using Modules.Infrastructure.UI.Common.Scripts;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x02000471 RID: 1137
	public class DuckHouseItem : ABlockerItem
	{
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001E97 RID: 7831 RVA: 0x0000A768 File Offset: 0x00008968
		public override bool IsOverlay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x0000A76B File Offset: 0x0000896B
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0000A76D File Offset: 0x0000896D
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x0000A76F File Offset: 0x0000896F
		public void Prepare(Vector3 viewOffset, Sorting sorting, BottleItem belongingBottle, List<BottleItem> belongingBottles, DuckType duckType)
		{
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0000A771 File Offset: 0x00008971
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x0000A773 File Offset: 0x00008973
		public override bool IsSelectableAsOrigin()
		{
			return false;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x0000A776 File Offset: 0x00008976
		public override bool IsSelectableAsTarget(BottleItem bottleItem, ColorId waterColorId)
		{
			return false;
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x0000A779 File Offset: 0x00008979
		public override void Show()
		{
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x0000A77B File Offset: 0x0000897B
		public override void Hide()
		{
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x00028E9C File Offset: 0x0002709C
		public Vector3 GetKeyTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x0000A77D File Offset: 0x0000897D
		public void TryComplete(DuckItem duckItem, bool isKeyOnQuestionMark, float revealDelay, bool immediate = false)
		{
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x0000A77F File Offset: 0x0000897F
		private void PlayCompleteAnimation(float revealDelay, bool immediate = false)
		{
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x0000A781 File Offset: 0x00008981
		public override bool IsParentedToBottle()
		{
			return false;
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x0000A784 File Offset: 0x00008984
		public int GetBelongingBottleCount()
		{
			return 0;
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x00028EB4 File Offset: 0x000270B4
		public override Vector3 GetSnitchTargetPosition()
		{
			return default(Vector3);
		}

		// Token: 0x06001EA6 RID: 7846 RVA: 0x0000A787 File Offset: 0x00008987
		public override BottleItem GetBelongingBottle()
		{
			return null;
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x0000A78A File Offset: 0x0000898A
		public void AddDuckItem(DuckItem duckItem)
		{
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x0000A78C File Offset: 0x0000898C
		public void HideInnerItems()
		{
		}

		// Token: 0x04001092 RID: 4242
		private DuckHouseView _view;

		// Token: 0x04001093 RID: 4243
		private BottleItem _belongingBottle;

		// Token: 0x04001094 RID: 4244
		private List<BottleItem> _belongingBottles;

		// Token: 0x04001095 RID: 4245
		private List<DuckItem> _duckItems;

		// Token: 0x04001096 RID: 4246
		private DuckType _duckType;
	}
}
