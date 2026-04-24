using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C37 RID: 3127
	public class SpecializationManager : BaseSpecializationManager
	{
		// Token: 0x06006E07 RID: 28167 RVA: 0x0002355B File Offset: 0x0002175B
		private SpecializationManager()
		{
		}

		// Token: 0x06006E08 RID: 28168 RVA: 0x00023563 File Offset: 0x00021763
		public static string GetSpecializedText(string text, string specialization = null)
		{
			return null;
		}

		// Token: 0x06006E09 RID: 28169 RVA: 0x00023566 File Offset: 0x00021766
		public static string SetSpecializedText(string text, string newText, string specialization)
		{
			return null;
		}

		// Token: 0x06006E0A RID: 28170 RVA: 0x00023569 File Offset: 0x00021769
		public static string SetSpecializedText(Dictionary<string, string> specializations)
		{
			return null;
		}

		// Token: 0x06006E0B RID: 28171 RVA: 0x0002356C File Offset: 0x0002176C
		public static Dictionary<string, string> GetSpecializations(string text, Dictionary<string, string> buffer = null)
		{
			return null;
		}

		// Token: 0x06006E0C RID: 28172 RVA: 0x0002356F File Offset: 0x0002176F
		public static void AppendSpecializations(string text, List<string> list = null)
		{
		}

		// Token: 0x04003ED9 RID: 16089
		public static SpecializationManager Singleton;
	}
}
