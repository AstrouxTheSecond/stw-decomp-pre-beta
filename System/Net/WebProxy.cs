using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Contains HTTP proxy settings for the <see cref="T:System.Net.WebRequest" /> class.</summary>
	// Token: 0x020001AD RID: 429
	[Token(Token = "0x20001AD")]
	[Serializable]
	public class WebProxy : IWebProxy, ISerializable
	{
		/// <summary>Initializes an empty instance of the <see cref="T:System.Net.WebProxy" /> class.</summary>
		// Token: 0x06000952 RID: 2386 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000952")]
		[Address(RVA = "0x5588B0", Offset = "0x557CB0", VA = "0x105588B0")]
		public WebProxy()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebProxy" /> class with the specified <see cref="T:System.Uri" /> instance, bypass setting, list of URIs to bypass, and credentials.</summary>
		/// <param name="Address">A <see cref="T:System.Uri" /> instance that contains the address of the proxy server.</param>
		/// <param name="BypassOnLocal">
		///   <see langword="true" /> to bypass the proxy for local addresses; otherwise, <see langword="false" />.</param>
		/// <param name="BypassList">An array of regular expression strings that contains the URIs of the servers to bypass.</param>
		/// <param name="Credentials">An <see cref="T:System.Net.ICredentials" /> instance to submit to the proxy server for authentication.</param>
		// Token: 0x06000953 RID: 2387 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000953")]
		[Address(RVA = "0x558550", Offset = "0x557950", VA = "0x10558550")]
		public WebProxy(Uri Address, bool BypassOnLocal, string[] BypassList, ICredentials Credentials)
		{
		}

		/// <summary>Gets or sets the credentials to submit to the proxy server for authentication.</summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> instance that contains the credentials to submit to the proxy server for authentication.</returns>
		/// <exception cref="T:System.InvalidOperationException">You attempted to set this property when the <see cref="P:System.Net.WebProxy.UseDefaultCredentials" /> property was set to <see langword="true" />.</exception>
		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001AA")]
		public ICredentials Credentials
		{
			[Token(Token = "0x6000954")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that controls whether the <see cref="P:System.Net.CredentialCache.DefaultCredentials" /> are sent with requests.</summary>
		/// <returns>
		///   <see langword="true" /> if the default credentials are used; otherwise, <see langword="false" />. The default value is <see langword="false" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">You attempted to set this property when the <see cref="P:System.Net.WebProxy.Credentials" /> property contains credentials other than the default credentials.</exception>
		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00005418 File Offset: 0x00003618
		// (set) Token: 0x06000956 RID: 2390 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x170001AB")]
		public bool UseDefaultCredentials
		{
			[Token(Token = "0x6000955")]
			[Address(RVA = "0x558900", Offset = "0x557D00", VA = "0x10558900")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000956")]
			[Address(RVA = "0x558960", Offset = "0x557D60", VA = "0x10558960")]
			set
			{
			}
		}

		/// <summary>Returns the proxied URI for a request.</summary>
		/// <param name="destination">The <see cref="T:System.Uri" /> instance of the requested Internet resource.</param>
		/// <returns>The <see cref="T:System.Uri" /> instance of the Internet resource, if the resource is on the bypass list; otherwise, the <see cref="T:System.Uri" /> instance of the proxy.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="destination" /> parameter is <see langword="null" />.</exception>
		// Token: 0x06000957 RID: 2391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000957")]
		[Address(RVA = "0x557710", Offset = "0x556B10", VA = "0x10557710", Slot = "4")]
		public Uri GetProxy(Uri destination)
		{
			return null;
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000958")]
		[Address(RVA = "0x558340", Offset = "0x557740", VA = "0x10558340")]
		private void UpdateRegExList(bool canThrow)
		{
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00005430 File Offset: 0x00003630
		[Token(Token = "0x6000959")]
		[Address(RVA = "0x558150", Offset = "0x557550", VA = "0x10558150")]
		private bool IsMatchInBypassList(Uri input)
		{
			return default(bool);
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x00005448 File Offset: 0x00003648
		[Token(Token = "0x600095A")]
		[Address(RVA = "0x558000", Offset = "0x557400", VA = "0x10558000")]
		private bool IsLocal(Uri host)
		{
			return default(bool);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00005460 File Offset: 0x00003660
		[Token(Token = "0x600095B")]
		[Address(RVA = "0x557F30", Offset = "0x557330", VA = "0x10557F30")]
		private bool IsLocalInProxyHash(Uri host)
		{
			return default(bool);
		}

		/// <summary>Indicates whether to use the proxy server for the specified host.</summary>
		/// <param name="host">The <see cref="T:System.Uri" /> instance of the host to check for proxy use.</param>
		/// <returns>
		///   <see langword="true" /> if the proxy server should not be used for <paramref name="host" />; otherwise, <see langword="false" />.</returns>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="host" /> parameter is <see langword="null" />.</exception>
		// Token: 0x0600095C RID: 2396 RVA: 0x00005478 File Offset: 0x00003678
		[Token(Token = "0x600095C")]
		[Address(RVA = "0x557E20", Offset = "0x557220", VA = "0x10557E20", Slot = "5")]
		public bool IsBypassed(Uri host)
		{
			return default(bool);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x00005490 File Offset: 0x00003690
		[Token(Token = "0x600095D")]
		[Address(RVA = "0x557A50", Offset = "0x556E50", VA = "0x10557A50")]
		private bool IsBypassedManual(Uri host)
		{
			return default(bool);
		}

		/// <summary>Initializes an instance of the <see cref="T:System.Net.WebProxy" /> class using previously serialized content.</summary>
		/// <param name="serializationInfo">The serialization data.</param>
		/// <param name="streamingContext">The context for the serialized data.</param>
		// Token: 0x0600095E RID: 2398 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600095E")]
		[Address(RVA = "0x5585F0", Offset = "0x5579F0", VA = "0x105585F0")]
		protected WebProxy(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Creates the serialization data and context that are used by the system to serialize a <see cref="T:System.Net.WebProxy" /> object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> structure that indicates the destination for this serialization.</param>
		// Token: 0x0600095F RID: 2399 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600095F")]
		[Address(RVA = "0x558310", Offset = "0x557710", VA = "0x10558310", Slot = "7")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data that is needed to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000960 RID: 2400 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000960")]
		[Address(RVA = "0x557470", Offset = "0x556870", VA = "0x10557470", Slot = "8")]
		protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001AC")]
		internal AutoWebProxyScriptEngine ScriptEngine
		{
			[Token(Token = "0x6000961")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000962")]
		[Address(RVA = "0x557420", Offset = "0x556820", VA = "0x10557420")]
		public static IWebProxy CreateDefaultProxy()
		{
			return null;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000963")]
		[Address(RVA = "0x5585D0", Offset = "0x5579D0", VA = "0x105585D0")]
		internal WebProxy(bool enableAutoproxy)
		{
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000964")]
		[Address(RVA = "0x48ADD0", Offset = "0x48A1D0", VA = "0x1048ADD0")]
		internal void UnsafeUpdateFromRegistry()
		{
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x000054A8 File Offset: 0x000036A8
		[Token(Token = "0x6000965")]
		[Address(RVA = "0x557570", Offset = "0x556970", VA = "0x10557570")]
		private bool GetProxyAuto(Uri destination, out Uri proxyUri)
		{
			return default(bool);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000054C0 File Offset: 0x000036C0
		[Token(Token = "0x6000966")]
		[Address(RVA = "0x5579B0", Offset = "0x556DB0", VA = "0x105579B0")]
		private bool IsBypassedAuto(Uri destination, out bool isBypassed)
		{
			return default(bool);
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x000054D8 File Offset: 0x000036D8
		[Token(Token = "0x6000967")]
		[Address(RVA = "0x5572A0", Offset = "0x5566A0", VA = "0x105572A0")]
		private static bool AreAllBypassed(IEnumerable<string> proxies, bool checkFirstOnly)
		{
			return default(bool);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000968")]
		[Address(RVA = "0x5582A0", Offset = "0x5576A0", VA = "0x105582A0")]
		private static Uri ProxyUri(string proxyName)
		{
			return null;
		}

		// Token: 0x0400067D RID: 1661
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400067D")]
		private bool _UseRegistry;

		// Token: 0x0400067E RID: 1662
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x400067E")]
		private bool _BypassOnLocal;

		// Token: 0x0400067F RID: 1663
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x400067F")]
		private bool m_EnableAutoproxy;

		// Token: 0x04000680 RID: 1664
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000680")]
		private Uri _ProxyAddress;

		// Token: 0x04000681 RID: 1665
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000681")]
		private ArrayList _BypassList;

		// Token: 0x04000682 RID: 1666
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000682")]
		private ICredentials _Credentials;

		// Token: 0x04000683 RID: 1667
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000683")]
		private Regex[] _RegExBypassList;

		// Token: 0x04000684 RID: 1668
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000684")]
		private Hashtable _ProxyHostAddresses;

		// Token: 0x04000685 RID: 1669
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000685")]
		private AutoWebProxyScriptEngine m_ScriptEngine;
	}
}
