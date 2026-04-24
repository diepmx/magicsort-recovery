using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Duck
{
	// Token: 0x0200046F RID: 1135
	[CreateAssetMenu(fileName = "DuckHouseCoverConfig", menuName = "Configs/DuckHouseCoverConfig")]
	public class DuckHouseColorConfig : ScriptableObject
	{
		// Token: 0x06001E91 RID: 7825 RVA: 0x0000A738 File Offset: 0x00008938
		public bool TryGetDuckCoverConfig(DuckType duckType, out DuckHouseCoverData coverData)
		{
			coverData = default(DuckHouseCoverData);
			return false;
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x0000A742 File Offset: 0x00008942
		public bool TryGetDuckColor(DuckType duckType, out DuckHouseColorData colorData)
		{
			colorData = default(DuckHouseColorData);
			return false;
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0000A74C File Offset: 0x0000894C
		public bool TryGetDuckParticleTextures(DuckType duckType, out DuckHouseParticleTextureData textureData)
		{
			textureData = default(DuckHouseParticleTextureData);
			return false;
		}

		// Token: 0x04001089 RID: 4233
		[SerializeField]
		private DuckHouseCoverData[] _covers;

		// Token: 0x0400108A RID: 4234
		[SerializeField]
		private DuckHouseColorData[] _colors;

		// Token: 0x0400108B RID: 4235
		[SerializeField]
		private DuckHouseParticleTextureData[] _particleTextures;
	}
}
