using System;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.Services.Authentication.PlayerAccounts
{
	internal class UnityPlayerAccountSettings : ScriptableObject
	{
		[Flags]
		public enum SupportedScopesEnum
		{
			OpenId = 1,
			Email = 2,
			OfflineAccess = 4
		}

		private const string k_DeepLinkUriScheme = "unitydl";

		private const string k_DeepLinkUriHostPrefix = "com.unityplayeraccounts.";

		[SerializeField]
		[HideInInspector]
		[Tooltip("Unity Player Account Client ID.")]
		internal string clientId;

		[SerializeField]
		[HideInInspector]
		internal int scopeMask;

		[HideInInspector]
		[SerializeField]
		[Tooltip("Override the default redirect uri")]
		internal bool useCustomDeepLinkUri;

		[HideInInspector]
		[SerializeField]
		[Tooltip("Custom Deep Link URI Scheme")]
		internal string customScheme;

		[Tooltip("Custom Deep Link URI Host Prefix")]
		[HideInInspector]
		[SerializeField]
		internal string customHost;

		private static readonly Dictionary<SupportedScopesEnum, string> k_SupportedScopesDictionary;

		public SupportedScopesEnum ScopeFlags
		{
			get
			{
				return default(SupportedScopesEnum);
			}
			set
			{
			}
		}

		public string ClientId
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public string Scope => null;

		public bool UseCustomUri => false;

		public string DeepLinkUriScheme => null;

		public string DeepLinkUriHostPrefix => null;

		public static UnityPlayerAccountSettings Load()
		{
			return null;
		}
	}
}
