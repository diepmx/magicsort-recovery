using System;
using Newtonsoft.Json;

namespace Modules.Contexts.GamePlay.Levels.Scripts.Serialization
{
	// Token: 0x02000394 RID: 916
	public static class LevelModelUtils
	{
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x00006FB5 File Offset: 0x000051B5
		public static JsonSerializerSettings GetSerializerSettings
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00006FB8 File Offset: 0x000051B8
		public static string GetFileName(string levelId, string difficulty, string seed)
		{
			return null;
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00006FBB File Offset: 0x000051BB
		public static string GetFileName(string seed)
		{
			return null;
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00006FBE File Offset: 0x000051BE
		public static string GetLevelDifficultySetByBot(string levelId)
		{
			return null;
		}

		// Token: 0x04000AB0 RID: 2736
		private static JsonSerializerSettings _cachedSerializerSettings;
	}
}
