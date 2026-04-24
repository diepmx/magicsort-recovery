using System;
using System.Reflection;

namespace UnityEngine.Purchasing
{
	internal class BuildConfigInterface
	{
		private static Type s_typeCache;

		internal static Type GetClassType()
		{
			return null;
		}

		private static FieldInfo GetApiEndpointField()
		{
			return null;
		}

		internal static string GetApiEndpoint()
		{
			return null;
		}

		private static FieldInfo GetIdEndpointField()
		{
			return null;
		}

		internal static string GetIdEndpoint()
		{
			return null;
		}

		private static FieldInfo GetUdpEndpointField()
		{
			return null;
		}

		internal static string GetUdpEndpoint()
		{
			return null;
		}

		private static FieldInfo GetVersionField()
		{
			return null;
		}

		internal static string GetVersion()
		{
			return null;
		}
	}
}
