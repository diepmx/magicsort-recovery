using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine.Networking;

namespace I2.Loc
{
	// Token: 0x02000C3B RID: 3131
	public static class GoogleTranslation
	{
		// Token: 0x06006E21 RID: 28193 RVA: 0x000235B1 File Offset: 0x000217B1
		public static bool CanTranslate()
		{
			return false;
		}

		// Token: 0x06006E22 RID: 28194 RVA: 0x000235B4 File Offset: 0x000217B4
		public static void Translate(string text, string LanguageCodeFrom, string LanguageCodeTo, GoogleTranslation.fnOnTranslated OnTranslationReady)
		{
		}

		// Token: 0x06006E23 RID: 28195 RVA: 0x000235B6 File Offset: 0x000217B6
		public static string ForceTranslate(string text, string LanguageCodeFrom, string LanguageCodeTo)
		{
			return null;
		}

		// Token: 0x06006E24 RID: 28196 RVA: 0x000235B9 File Offset: 0x000217B9
		public static void Translate(Dictionary<string, TranslationQuery> requests, GoogleTranslation.fnOnTranslationReady OnTranslationReady, bool usePOST = true)
		{
		}

		// Token: 0x06006E25 RID: 28197 RVA: 0x000235BB File Offset: 0x000217BB
		public static bool ForceTranslate(Dictionary<string, TranslationQuery> requests, bool usePOST = true)
		{
			return false;
		}

		// Token: 0x06006E26 RID: 28198 RVA: 0x000235BE File Offset: 0x000217BE
		public static List<string> ConvertTranslationRequest(Dictionary<string, TranslationQuery> requests, bool encodeGET)
		{
			return null;
		}

		// Token: 0x06006E27 RID: 28199 RVA: 0x000235C1 File Offset: 0x000217C1
		private static void AddTranslationJob(TranslationJob job)
		{
		}

		// Token: 0x06006E28 RID: 28200 RVA: 0x000235C3 File Offset: 0x000217C3
		private static IEnumerator WaitForTranslations()
		{
			return null;
		}

		// Token: 0x06006E29 RID: 28201 RVA: 0x000235C6 File Offset: 0x000217C6
		public static string ParseTranslationResult(string html, Dictionary<string, TranslationQuery> requests)
		{
			return null;
		}

		// Token: 0x06006E2A RID: 28202 RVA: 0x000235C9 File Offset: 0x000217C9
		public static bool IsTranslating()
		{
			return false;
		}

		// Token: 0x06006E2B RID: 28203 RVA: 0x000235CC File Offset: 0x000217CC
		public static void CancelCurrentGoogleTranslations()
		{
		}

		// Token: 0x06006E2C RID: 28204 RVA: 0x000235CE File Offset: 0x000217CE
		public static void CreateQueries(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
		{
		}

		// Token: 0x06006E2D RID: 28205 RVA: 0x000235D0 File Offset: 0x000217D0
		private static void CreateQueries_Plurals(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
		{
		}

		// Token: 0x06006E2E RID: 28206 RVA: 0x000235D2 File Offset: 0x000217D2
		public static void AddQuery(string text, string LanguageCodeFrom, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
		{
		}

		// Token: 0x06006E2F RID: 28207 RVA: 0x000235D4 File Offset: 0x000217D4
		private static string GetTranslation(string text, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
		{
			return null;
		}

		// Token: 0x06006E30 RID: 28208 RVA: 0x0002ADA4 File Offset: 0x00028FA4
		private static TranslationQuery FindQueryFromOrigText(string origText, Dictionary<string, TranslationQuery> dict)
		{
			return default(TranslationQuery);
		}

		// Token: 0x06006E31 RID: 28209 RVA: 0x000235D7 File Offset: 0x000217D7
		public static bool HasParameters(string text)
		{
			return false;
		}

		// Token: 0x06006E32 RID: 28210 RVA: 0x000235DA File Offset: 0x000217DA
		public static string GetPluralParameter(string text, bool forceTag)
		{
			return null;
		}

		// Token: 0x06006E33 RID: 28211 RVA: 0x000235DD File Offset: 0x000217DD
		public static string GetPluralText(string text, string pluralType)
		{
			return null;
		}

		// Token: 0x06006E34 RID: 28212 RVA: 0x000235E0 File Offset: 0x000217E0
		private static int FindClosingTag(string tag, MatchCollection matches, int startIndex)
		{
			return 0;
		}

		// Token: 0x06006E35 RID: 28213 RVA: 0x000235E3 File Offset: 0x000217E3
		private static string GetGoogleNoTranslateTag(int tagNumber)
		{
			return null;
		}

		// Token: 0x06006E36 RID: 28214 RVA: 0x000235E6 File Offset: 0x000217E6
		private static void ParseNonTranslatableElements(ref TranslationQuery query)
		{
		}

		// Token: 0x06006E37 RID: 28215 RVA: 0x000235E8 File Offset: 0x000217E8
		public static string GetQueryResult(string text, string LanguageCodeTo, Dictionary<string, TranslationQuery> dict)
		{
			return null;
		}

		// Token: 0x06006E38 RID: 28216 RVA: 0x000235EB File Offset: 0x000217EB
		public static string RebuildTranslation(string text, Dictionary<string, TranslationQuery> dict, string LanguageCodeTo)
		{
			return null;
		}

		// Token: 0x06006E39 RID: 28217 RVA: 0x000235EE File Offset: 0x000217EE
		private static string RebuildTranslation_Plural(string text, Dictionary<string, TranslationQuery> dict, string LanguageCodeTo)
		{
			return null;
		}

		// Token: 0x06006E3A RID: 28218 RVA: 0x000235F1 File Offset: 0x000217F1
		public static string UppercaseFirst(string s)
		{
			return null;
		}

		// Token: 0x06006E3B RID: 28219 RVA: 0x000235F4 File Offset: 0x000217F4
		public static string TitleCase(string s)
		{
			return null;
		}

		// Token: 0x04003EE4 RID: 16100
		private static List<UnityWebRequest> mCurrentTranslations;

		// Token: 0x04003EE5 RID: 16101
		private static List<TranslationJob> mTranslationJobs;

		// Token: 0x0200125B RID: 4699
		// (Invoke) Token: 0x06008624 RID: 34340
		public delegate void fnOnTranslated(string Translation, string Error);

		// Token: 0x0200125C RID: 4700
		// (Invoke) Token: 0x06008628 RID: 34344
		public delegate void fnOnTranslationReady(Dictionary<string, TranslationQuery> dict, string error);
	}
}
