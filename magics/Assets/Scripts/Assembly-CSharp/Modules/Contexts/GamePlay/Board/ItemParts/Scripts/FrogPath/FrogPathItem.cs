using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Frog;
using Modules.Infrastructure.Common.Scripts.Component;

namespace Modules.Contexts.GamePlay.Board.ItemParts.Scripts.FrogPath
{
	// Token: 0x02000485 RID: 1157
	public class FrogPathItem : AItemPart
	{
		// Token: 0x06001FD6 RID: 8150 RVA: 0x0000AE2F File Offset: 0x0000902F
		protected override void OnInitialize()
		{
		}

		// Token: 0x06001FD7 RID: 8151 RVA: 0x0000AE31 File Offset: 0x00009031
		protected override void OnSpawn()
		{
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x0000AE33 File Offset: 0x00009033
		protected override void OnRecycle()
		{
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x0000AE35 File Offset: 0x00009035
		public void Prepare(FrogType frogType)
		{
		}

		// Token: 0x0400113C RID: 4412
		private FrogPathView _view;
	}
}
