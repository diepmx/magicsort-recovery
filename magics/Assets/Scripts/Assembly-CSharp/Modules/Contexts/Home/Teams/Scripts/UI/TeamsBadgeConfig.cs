using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000580 RID: 1408
	[CreateAssetMenu(fileName = "TeamBadgeConfig", menuName = "Configs/TeamsBadgeConfig")]
	public class TeamsBadgeConfig : ScriptableObject
	{
		// Token: 0x06002A82 RID: 10882 RVA: 0x0000E33C File Offset: 0x0000C53C
		public bool TryGetBadgeSprite(int id, out Sprite sprite)
		{
			sprite = null;
			return false;
		}

		// Token: 0x06002A83 RID: 10883 RVA: 0x0000E342 File Offset: 0x0000C542
		public int GetBadgeCount()
		{
			return 0;
		}

		// Token: 0x06002A84 RID: 10884 RVA: 0x0000E345 File Offset: 0x0000C545
		[Button]
		private void UpdateConfig()
		{
		}

		// Token: 0x04001733 RID: 5939
		[SerializeField]
		private TeamsBadgeConfig.BadgeConfig[] _configs;

		// Token: 0x04001734 RID: 5940
		[SerializeField]
		private Sprite[] _sprite;

		// Token: 0x02000EF5 RID: 3829
		[Serializable]
		private class BadgeConfig
		{
			// Token: 0x0400474F RID: 18255
			public int Id;

			// Token: 0x04004750 RID: 18256
			public Sprite Sprite;
		}
	}
}
