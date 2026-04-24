using System;

namespace Modules.Contexts.Application.FirebaseNS.Scripts
{
	// Token: 0x02000BDB RID: 3035
	public static class FirebaseConfigValueParser
	{
		// Token: 0x060068BA RID: 26810 RVA: 0x0002AC9C File Offset: 0x00028E9C
		public static T Deserialize<T>(string key, T defaultValue = default(T))
		{
			return default(T);
		}

		// Token: 0x060068BB RID: 26811 RVA: 0x0002ACB4 File Offset: 0x00028EB4
		public static T Get<T>(string key, T defaultValue = default(T))
		{
			return default(T);
		}

		// Token: 0x060068BC RID: 26812 RVA: 0x00021E99 File Offset: 0x00020099
		public static string GetString(string key, string defaultValue = "")
		{
			return null;
		}

		// Token: 0x060068BD RID: 26813 RVA: 0x00021E9C File Offset: 0x0002009C
		public static int GetInt(string key, int defaultValue = 0)
		{
			return 0;
		}

		// Token: 0x060068BE RID: 26814 RVA: 0x00021E9F File Offset: 0x0002009F
		public static float GetFloat(string key, float defaultValue = 0f)
		{
			return 0f;
		}

		// Token: 0x060068BF RID: 26815 RVA: 0x00021EA6 File Offset: 0x000200A6
		public static bool GetBool(string key, bool defaultValue = false)
		{
			return false;
		}

		// Token: 0x060068C0 RID: 26816 RVA: 0x00021EA9 File Offset: 0x000200A9
		public static double GetDouble(string key, double defaultValue = 0.0)
		{
			return 0.0;
		}

		// Token: 0x060068C1 RID: 26817 RVA: 0x00021EB4 File Offset: 0x000200B4
		public static long GetLong(string key, long defaultValue = 0L)
		{
			return 0L;
		}

		// Token: 0x060068C2 RID: 26818 RVA: 0x00021EB8 File Offset: 0x000200B8
		public static byte GetByte(string key, byte defaultValue = 0)
		{
			return 0;
		}

		// Token: 0x060068C3 RID: 26819 RVA: 0x0002ACCC File Offset: 0x00028ECC
		public static DateTime GetDateTime(string key, DateTime defaultValue)
		{
			return default(DateTime);
		}

		// Token: 0x060068C4 RID: 26820 RVA: 0x0002ACE4 File Offset: 0x00028EE4
		public static T GetEnum<T>(string key, T defaultValue) where T : struct
		{
			return default(T);
		}
	}
}
