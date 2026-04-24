using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x02000C4A RID: 3146
	public class LocalizationReader
	{
		// Token: 0x06006EB7 RID: 28343 RVA: 0x00023759 File Offset: 0x00021959
		public static Dictionary<string, string> ReadTextAsset(TextAsset asset)
		{
			return null;
		}

		// Token: 0x06006EB8 RID: 28344 RVA: 0x0002375C File Offset: 0x0002195C
		public static bool TextAsset_ReadLine(string line, out string key, out string value, out string category, out string comment, out string termType)
		{
			key = null;
			value = null;
			category = null;
			comment = null;
			termType = null;
			return false;
		}

		// Token: 0x06006EB9 RID: 28345 RVA: 0x00023770 File Offset: 0x00021970
		public static string ReadCSVfile(string Path, Encoding encoding)
		{
			return null;
		}

		// Token: 0x06006EBA RID: 28346 RVA: 0x00023773 File Offset: 0x00021973
		public static List<string[]> ReadCSV(string Text, char Separator = ',')
		{
			return null;
		}

		// Token: 0x06006EBB RID: 28347 RVA: 0x00023776 File Offset: 0x00021976
		private static string[] ParseCSVline(string Line, ref int iStart, char Separator)
		{
			return null;
		}

		// Token: 0x06006EBC RID: 28348 RVA: 0x00023779 File Offset: 0x00021979
		private static void AddCSVtoken(ref List<string> list, ref string Line, int iEnd, ref int iWordStart)
		{
		}

		// Token: 0x06006EBD RID: 28349 RVA: 0x0002377B File Offset: 0x0002197B
		public static List<string[]> ReadI2CSV(string Text)
		{
			return null;
		}

		// Token: 0x06006EBE RID: 28350 RVA: 0x0002377E File Offset: 0x0002197E
		public static void ValidateFullTerm(ref string Term)
		{
		}

		// Token: 0x06006EBF RID: 28351 RVA: 0x00023780 File Offset: 0x00021980
		public static string EncodeString(string str)
		{
			return null;
		}

		// Token: 0x06006EC0 RID: 28352 RVA: 0x00023783 File Offset: 0x00021983
		public static string DecodeString(string str)
		{
			return null;
		}
	}
}
