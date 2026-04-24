using System;
using System.Collections.Generic;
using BakedFluid;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle
{
	// Token: 0x020003FF RID: 1023
	[CreateAssetMenu(fileName = "ConfigsByBottleHeight", menuName = "Configs/ConfigsByBottleHeight")]
	public class ConfigsByBottleHeight : ScriptableObject
	{
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000088CF File Offset: 0x00006ACF
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x000088D7 File Offset: 0x00006AD7
		public List<BottleAnimationConfig> BottleAnimationConfigs { get; private set; }

		// Token: 0x060018FA RID: 6394 RVA: 0x000088E0 File Offset: 0x00006AE0
		public BottleAnimationConfig GetConfigByHeightAndVariant(int height, int variant)
		{
			return null;
		}
	}
}
