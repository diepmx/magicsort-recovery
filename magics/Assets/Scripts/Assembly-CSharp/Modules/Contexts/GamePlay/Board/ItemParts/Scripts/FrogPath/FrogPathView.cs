using System;
using Modules.Contexts.GamePlay.Board.Items.Scripts.Frog;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.ItemParts.Scripts.FrogPath
{
	// Token: 0x02000486 RID: 1158
	public class FrogPathView : AItemPartView
	{
		// Token: 0x06001FDB RID: 8155 RVA: 0x0000AE3F File Offset: 0x0000903F
		public override void Initialize()
		{
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x0000AE41 File Offset: 0x00009041
		public override void Spawn()
		{
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x0000AE43 File Offset: 0x00009043
		public void Prepare(FrogType frogType)
		{
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x0000AE45 File Offset: 0x00009045
		private void SetType(FrogType frogType)
		{
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x0000AE47 File Offset: 0x00009047
		public override void Recycle()
		{
		}

		// Token: 0x0400113D RID: 4413
		[SerializeField]
		private SpriteRenderer _spriteRenderer;
	}
}
