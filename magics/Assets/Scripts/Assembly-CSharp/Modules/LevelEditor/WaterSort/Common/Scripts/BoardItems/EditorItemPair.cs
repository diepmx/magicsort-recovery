using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Generation;

namespace Modules.LevelEditor.WaterSort.Common.Scripts.BoardItems
{
	// Token: 0x02000080 RID: 128
	[Serializable]
	public class EditorItemPair
	{
		// Token: 0x040001E5 RID: 485
		public ItemType _type;

		// Token: 0x040001E6 RID: 486
		public EditorAItemView _prefab;

		// Token: 0x040001E7 RID: 487
		public int _size;
	}
}
