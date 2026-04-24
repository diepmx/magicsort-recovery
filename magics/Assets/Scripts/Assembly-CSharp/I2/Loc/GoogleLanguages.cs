using System;
using System.Collections.Generic;

namespace I2.Loc
{
	// Token: 0x02000C3A RID: 3130
	public static class GoogleLanguages
	{
		// Token: 0x06006E11 RID: 28177 RVA: 0x00023580 File Offset: 0x00021780
		public static string GetLanguageCode(string Filter, bool ShowWarnings = false)
		{
			return null;
		}

		// Token: 0x06006E12 RID: 28178 RVA: 0x00023583 File Offset: 0x00021783
		public static List<string> GetLanguagesForDropdown(string Filter, string CodesToExclude)
		{
			return null;
		}

		// Token: 0x06006E13 RID: 28179 RVA: 0x00023586 File Offset: 0x00021786
		private static bool LanguageMatchesFilter(string Language, string[] Filters)
		{
			return false;
		}

		// Token: 0x06006E14 RID: 28180 RVA: 0x00023589 File Offset: 0x00021789
		public static string GetFormatedLanguageName(string Language)
		{
			return null;
		}

		// Token: 0x06006E15 RID: 28181 RVA: 0x0002358C File Offset: 0x0002178C
		public static string GetCodedLanguage(string Language, string code)
		{
			return null;
		}

		// Token: 0x06006E16 RID: 28182 RVA: 0x0002358F File Offset: 0x0002178F
		public static void UnPackCodeFromLanguageName(string CodedLanguage, out string Language, out string code)
		{
			Language = null;
			code = null;
		}

		// Token: 0x06006E17 RID: 28183 RVA: 0x00023597 File Offset: 0x00021797
		public static string GetGoogleLanguageCode(string InternationalCode)
		{
			return null;
		}

		// Token: 0x06006E18 RID: 28184 RVA: 0x0002359A File Offset: 0x0002179A
		public static string GetLanguageName(string code, bool useParenthesesForRegion = false, bool allowDiscardRegion = true)
		{
			return null;
		}

		// Token: 0x06006E19 RID: 28185 RVA: 0x0002359D File Offset: 0x0002179D
		public static List<string> GetAllInternationalCodes()
		{
			return null;
		}

		// Token: 0x06006E1A RID: 28186 RVA: 0x000235A0 File Offset: 0x000217A0
		public static bool LanguageCode_HasJoinedWord(string languageCode)
		{
			return false;
		}

		// Token: 0x06006E1B RID: 28187 RVA: 0x000235A3 File Offset: 0x000217A3
		private static int GetPluralRule(string langCode)
		{
			return 0;
		}

		// Token: 0x06006E1C RID: 28188 RVA: 0x000235A6 File Offset: 0x000217A6
		public static bool LanguageHasPluralType(string langCode, string pluralType)
		{
			return false;
		}

		// Token: 0x06006E1D RID: 28189 RVA: 0x0002AD8C File Offset: 0x00028F8C
		public static ePluralType GetPluralType(string langCode, int n)
		{
			return ePluralType.Zero;
		}

		// Token: 0x06006E1E RID: 28190 RVA: 0x000235A9 File Offset: 0x000217A9
		public static int GetPluralTestNumber(string langCode, ePluralType pluralType)
		{
			return 0;
		}

		// Token: 0x06006E1F RID: 28191 RVA: 0x000235AC File Offset: 0x000217AC
		private static bool inRange(int amount, int min, int max)
		{
			return false;
		}

		// Token: 0x04003EE3 RID: 16099
		public static Dictionary<string, GoogleLanguages.LanguageCodeDef> mLanguageDef;

		// Token: 0x0200125A RID: 4698
		public struct LanguageCodeDef
		{
			// Token: 0x04005522 RID: 21794
			public string Code;

			// Token: 0x04005523 RID: 21795
			public string GoogleCode;

			// Token: 0x04005524 RID: 21796
			public bool HasJoinedWords;

			// Token: 0x04005525 RID: 21797
			public int PluralRule;
		}
	}
}
