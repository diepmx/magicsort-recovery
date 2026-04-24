using System;

namespace I2.Loc
{
	// Token: 0x02000C33 RID: 3123
	public static class PersistentStorage
	{
		// Token: 0x06006DEB RID: 28139 RVA: 0x000234FF File Offset: 0x000216FF
		public static void SetSetting_String(string key, string value)
		{
		}

		// Token: 0x06006DEC RID: 28140 RVA: 0x00023501 File Offset: 0x00021701
		public static string GetSetting_String(string key, string defaultValue)
		{
			return null;
		}

		// Token: 0x06006DED RID: 28141 RVA: 0x00023504 File Offset: 0x00021704
		public static void DeleteSetting(string key)
		{
		}

		// Token: 0x06006DEE RID: 28142 RVA: 0x00023506 File Offset: 0x00021706
		public static bool HasSetting(string key)
		{
			return false;
		}

		// Token: 0x06006DEF RID: 28143 RVA: 0x00023509 File Offset: 0x00021709
		public static void ForceSaveSettings()
		{
		}

		// Token: 0x06006DF0 RID: 28144 RVA: 0x0002350B File Offset: 0x0002170B
		public static bool CanAccessFiles()
		{
			return false;
		}

		// Token: 0x06006DF1 RID: 28145 RVA: 0x0002350E File Offset: 0x0002170E
		public static bool SaveFile(PersistentStorage.eFileType fileType, string fileName, string data, bool logExceptions = true)
		{
			return false;
		}

		// Token: 0x06006DF2 RID: 28146 RVA: 0x00023511 File Offset: 0x00021711
		public static string LoadFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			return null;
		}

		// Token: 0x06006DF3 RID: 28147 RVA: 0x00023514 File Offset: 0x00021714
		public static bool DeleteFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			return false;
		}

		// Token: 0x06006DF4 RID: 28148 RVA: 0x00023517 File Offset: 0x00021717
		public static bool HasFile(PersistentStorage.eFileType fileType, string fileName, bool logExceptions = true)
		{
			return false;
		}

		// Token: 0x04003ED6 RID: 16086
		private static I2CustomPersistentStorage mStorage;

		// Token: 0x02001259 RID: 4697
		public enum eFileType
		{
			// Token: 0x0400551E RID: 21790
			Raw,
			// Token: 0x0400551F RID: 21791
			Persistent,
			// Token: 0x04005520 RID: 21792
			Temporal,
			// Token: 0x04005521 RID: 21793
			Streaming
		}
	}
}
