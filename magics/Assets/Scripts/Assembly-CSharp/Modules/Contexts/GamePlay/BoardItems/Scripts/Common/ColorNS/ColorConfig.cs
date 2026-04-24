using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS
{
	// Token: 0x0200041D RID: 1053
	[CreateAssetMenu(fileName = "ColorConfig", menuName = "Configs/ColorConfig")]
	public class ColorConfig : ScriptableObject
	{
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x00008C55 File Offset: 0x00006E55
		public ColorAndColorId ColorAndColorId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04000DCC RID: 3532
		[SerializeField]
		private ColorAndColorId _colorAndColorId;
	}
}
