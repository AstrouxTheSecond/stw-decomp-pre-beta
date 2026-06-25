using System;
using System.Collections;
using System.Net.Cache;
using System.Net.Security;
using System.Runtime.Serialization;
using System.Security.Principal;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Makes a request to a Uniform Resource Identifier (URI). This is an <see langword="abstract" /> class.</summary>
	// Token: 0x02000183 RID: 387
	[Token(Token = "0x2000183")]
	[Serializable]
	public abstract class WebRequest : MarshalByRefObject, ISerializable
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015C")]
		private static object InternalSyncObject
		{
			[Token(Token = "0x600084B")]
			[Address(RVA = "0x5595A0", Offset = "0x5589A0", VA = "0x105595A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084C")]
		[Address(RVA = "0x558D40", Offset = "0x558140", VA = "0x10558D40")]
		private static WebRequest Create(Uri requestUri, bool useUriBase)
		{
			return null;
		}

		/// <summary>Initializes a new <see cref="T:System.Net.WebRequest" /> instance for the specified URI scheme.</summary>
		/// <param name="requestUriString">The URI that identifies the Internet resource.</param>
		/// <returns>A <see cref="T:System.Net.WebRequest" /> descendant for the specific URI scheme.</returns>
		/// <exception cref="T:System.NotSupportedException">The request scheme specified in <paramref name="requestUriString" /> has not been registered.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="requestUriString" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have <see cref="T:System.Net.WebPermissionAttribute" /> permission to connect to the requested URI or a URI that the request is redirected to.</exception>
		/// <exception cref="T:System.UriFormatException">In the .NET for Windows Store apps or the Portable Class Library, catch the base class exception, <see cref="T:System.FormatException" />, instead.  
		///
		///
		///
		///
		///  The URI specified in <paramref name="requestUriString" /> is not a valid URI.</exception>
		// Token: 0x0600084D RID: 2125 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084D")]
		[Address(RVA = "0x558BF0", Offset = "0x557FF0", VA = "0x10558BF0")]
		public static WebRequest Create(string requestUriString)
		{
			return null;
		}

		/// <summary>Initializes a new <see cref="T:System.Net.WebRequest" /> instance for the specified URI scheme.</summary>
		/// <param name="requestUri">A <see cref="T:System.Uri" /> containing the URI of the requested resource.</param>
		/// <returns>A <see cref="T:System.Net.WebRequest" /> descendant for the specified URI scheme.</returns>
		/// <exception cref="T:System.NotSupportedException">The request scheme specified in <paramref name="requestUri" /> is not registered.</exception>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="requestUri" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Security.SecurityException">The caller does not have <see cref="T:System.Net.WebPermissionAttribute" /> permission to connect to the requested URI or a URI that the request is redirected to.</exception>
		// Token: 0x0600084E RID: 2126 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600084E")]
		[Address(RVA = "0x558C90", Offset = "0x558090", VA = "0x10558C90")]
		public static WebRequest Create(Uri requestUri)
		{
			return null;
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700015D")]
		internal static ArrayList PrefixList
		{
			[Token(Token = "0x600084F")]
			[Address(RVA = "0x5596B0", Offset = "0x558AB0", VA = "0x105596B0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000850")]
		[Address(RVA = "0x559040", Offset = "0x558440", VA = "0x10559040")]
		private static ArrayList PopulatePrefixList()
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebRequest" /> class.</summary>
		// Token: 0x06000851 RID: 2129 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000851")]
		[Address(RVA = "0x559270", Offset = "0x558670", VA = "0x10559270")]
		protected WebRequest()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.WebRequest" /> class from the specified instances of the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> and <see cref="T:System.Runtime.Serialization.StreamingContext" /> classes.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that contains the information required to serialize the new <see cref="T:System.Net.WebRequest" /> instance.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that indicates the source of the serialized stream associated with the new <see cref="T:System.Net.WebRequest" /> instance.</param>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the constructor, when the constructor is not overridden in a descendant class.</exception>
		// Token: 0x06000852 RID: 2130 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000852")]
		[Address(RVA = "0x435B70", Offset = "0x434F70", VA = "0x10435B70")]
		protected WebRequest(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>When overridden in a descendant class, populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> instance with the data needed to serialize the <see cref="T:System.Net.WebRequest" />.</summary>
		/// <param name="serializationInfo">A <see cref="T:System.Runtime.Serialization.SerializationInfo" />, which holds the serialized data for the <see cref="T:System.Net.WebRequest" />.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains the destination of the serialized stream associated with the new <see cref="T:System.Net.WebRequest" />.</param>
		/// <exception cref="T:System.NotImplementedException">An attempt is made to serialize the object, when the interface is not overridden in a descendant class.</exception>
		// Token: 0x06000853 RID: 2131 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000853")]
		[Address(RVA = "0x5591C0", Offset = "0x5585C0", VA = "0x105591C0", Slot = "6")]
		void ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Populates a <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with the data needed to serialize the target object.</summary>
		/// <param name="serializationInfo">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to populate with data.</param>
		/// <param name="streamingContext">A <see cref="T:System.Runtime.Serialization.StreamingContext" /> that specifies the destination for this serialization.</param>
		// Token: 0x06000854 RID: 2132 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000854")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
		protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext)
		{
		}

		/// <summary>Gets or sets the cache policy for this request.</summary>
		/// <returns>A <see cref="T:System.Net.Cache.RequestCachePolicy" /> object that defines a cache policy.</returns>
		// Token: 0x1700015E RID: 350
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015E")]
		public virtual RequestCachePolicy CachePolicy
		{
			[Token(Token = "0x6000855")]
			[Address(RVA = "0x558FB0", Offset = "0x5583B0", VA = "0x10558FB0", Slot = "8")]
			set
			{
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000856")]
		[Address(RVA = "0x558FB0", Offset = "0x5583B0", VA = "0x10558FB0")]
		private void InternalSetCachePolicy(RequestCachePolicy policy)
		{
		}

		/// <summary>When overridden in a descendant class, gets or sets the protocol method to use in this request.</summary>
		/// <returns>The protocol method to use in this request.</returns>
		/// <exception cref="T:System.NotImplementedException">If the property is not overridden in a descendant class, any attempt is made to get or set the property.</exception>
		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700015F")]
		public virtual string Method
		{
			[Token(Token = "0x6000857")]
			[Address(RVA = "0x559670", Offset = "0x558A70", VA = "0x10559670", Slot = "9")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000858")]
			[Address(RVA = "0x559B10", Offset = "0x558F10", VA = "0x10559B10", Slot = "10")]
			set
			{
			}
		}

		/// <summary>When overridden in a descendant class, gets the URI of the Internet resource associated with the request.</summary>
		/// <returns>A <see cref="T:System.Uri" /> representing the resource associated with the request</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to get or set the property, when the property is not overridden in a descendant class.</exception>
		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000160")]
		public virtual Uri RequestUri
		{
			[Token(Token = "0x6000859")]
			[Address(RVA = "0x559A50", Offset = "0x558E50", VA = "0x10559A50", Slot = "11")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a descendant class, gets or sets the collection of header name/value pairs associated with the request.</summary>
		/// <returns>A <see cref="T:System.Net.WebHeaderCollection" /> containing the header name/value pairs associated with this request.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to get or set the property, when the property is not overridden in a descendant class.</exception>
		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000161")]
		public virtual WebHeaderCollection Headers
		{
			[Token(Token = "0x600085A")]
			[Address(RVA = "0x559370", Offset = "0x558770", VA = "0x10559370", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>When overridden in a descendant class, gets or sets the content length of the request data being sent.</summary>
		/// <returns>The number of bytes of request data being sent.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to get or set the property, when the property is not overridden in a descendant class.</exception>
		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00004F98 File Offset: 0x00003198
		[Token(Token = "0x17000162")]
		public virtual long ContentLength
		{
			[Token(Token = "0x600085B")]
			[Address(RVA = "0x5592A0", Offset = "0x5586A0", VA = "0x105592A0", Slot = "13")]
			get
			{
				return 0L;
			}
		}

		/// <summary>When overridden in a descendant class, gets or sets the network credentials used for authenticating the request with the Internet resource.</summary>
		/// <returns>An <see cref="T:System.Net.ICredentials" /> containing the authentication credentials associated with the request. The default is <see langword="null" />.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to get or set the property, when the property is not overridden in a descendant class.</exception>
		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000163")]
		public virtual ICredentials Credentials
		{
			[Token(Token = "0x600085C")]
			[Address(RVA = "0x5592E0", Offset = "0x5586E0", VA = "0x105592E0", Slot = "14")]
			get
			{
				return null;
			}
			[Token(Token = "0x600085D")]
			[Address(RVA = "0x559AD0", Offset = "0x558ED0", VA = "0x10559AD0", Slot = "15")]
			set
			{
			}
		}

		/// <summary>When overridden in a descendant class, gets or sets the network proxy to use to access this Internet resource.</summary>
		/// <returns>The <see cref="T:System.Net.IWebProxy" /> to use to access the Internet resource.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to get or set the property, when the property is not overridden in a descendant class.</exception>
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000164")]
		public virtual IWebProxy Proxy
		{
			[Token(Token = "0x600085E")]
			[Address(RVA = "0x559A10", Offset = "0x558E10", VA = "0x10559A10", Slot = "16")]
			get
			{
				return null;
			}
			[Token(Token = "0x600085F")]
			[Address(RVA = "0x559B50", Offset = "0x558F50", VA = "0x10559B50", Slot = "17")]
			set
			{
			}
		}

		/// <summary>Gets or sets the length of time, in milliseconds, before the request times out.</summary>
		/// <returns>The length of time, in milliseconds, until the request times out, or the value <see cref="F:System.Threading.Timeout.Infinite" /> to indicate that the request does not time out. The default value is defined by the descendant class.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to get or set the property, when the property is not overridden in a descendant class.</exception>
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00004FB0 File Offset: 0x000031B0
		[Token(Token = "0x17000165")]
		public virtual int Timeout
		{
			[Token(Token = "0x6000860")]
			[Address(RVA = "0x559A90", Offset = "0x558E90", VA = "0x10559A90", Slot = "18")]
			get
			{
				return 0;
			}
		}

		/// <summary>When overridden in a descendant class, returns a response to an Internet request.</summary>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> containing the response to the Internet request.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method, when the method is not overridden in a descendant class.</exception>
		// Token: 0x06000861 RID: 2145 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000861")]
		[Address(RVA = "0x558F70", Offset = "0x558370", VA = "0x10558F70", Slot = "19")]
		public virtual WebResponse GetResponse()
		{
			return null;
		}

		/// <summary>When overridden in a descendant class, begins an asynchronous request for an Internet resource.</summary>
		/// <param name="callback">The <see cref="T:System.AsyncCallback" /> delegate.</param>
		/// <param name="state">An object containing state information for this asynchronous request.</param>
		/// <returns>An <see cref="T:System.IAsyncResult" /> that references the asynchronous request.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method, when the method is not overridden in a descendant class.</exception>
		// Token: 0x06000862 RID: 2146 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000862")]
		[Address(RVA = "0x558BB0", Offset = "0x557FB0", VA = "0x10558BB0", Slot = "20")]
		public virtual IAsyncResult BeginGetResponse(AsyncCallback callback, object state)
		{
			return null;
		}

		/// <summary>When overridden in a descendant class, returns a <see cref="T:System.Net.WebResponse" />.</summary>
		/// <param name="asyncResult">An <see cref="T:System.IAsyncResult" /> that references a pending request for a response.</param>
		/// <returns>A <see cref="T:System.Net.WebResponse" /> that contains a response to the Internet request.</returns>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method, when the method is not overridden in a descendant class.</exception>
		// Token: 0x06000863 RID: 2147 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000863")]
		[Address(RVA = "0x558F30", Offset = "0x558330", VA = "0x10558F30", Slot = "21")]
		public virtual WebResponse EndGetResponse(IAsyncResult asyncResult)
		{
			return null;
		}

		/// <summary>Aborts the request.</summary>
		/// <exception cref="T:System.NotImplementedException">Any attempt is made to access the method, when the method is not overridden in a descendant class.</exception>
		// Token: 0x06000864 RID: 2148 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000864")]
		[Address(RVA = "0x558B70", Offset = "0x557F70", VA = "0x10558B70", Slot = "22")]
		public virtual void Abort()
		{
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000866 RID: 2150 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000166")]
		internal RequestCacheProtocol CacheProtocol
		{
			[Token(Token = "0x6000865")]
			[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000866")]
			[Address(RVA = "0x211350", Offset = "0x210750", VA = "0x10211350")]
			set
			{
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000167")]
		internal static IWebProxy InternalDefaultWebProxy
		{
			[Token(Token = "0x6000867")]
			[Address(RVA = "0x5593B0", Offset = "0x5587B0", VA = "0x105593B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the global HTTP proxy.</summary>
		/// <returns>An <see cref="T:System.Net.IWebProxy" /> used by every call to instances of <see cref="T:System.Net.WebRequest" />.</returns>
		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000168")]
		public static IWebProxy DefaultWebProxy
		{
			[Token(Token = "0x6000868")]
			[Address(RVA = "0x559320", Offset = "0x558720", VA = "0x10559320")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000869 RID: 2153 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000869")]
		[Address(RVA = "0x5591F0", Offset = "0x5585F0", VA = "0x105591F0")]
		static WebRequest()
		{
		}

		// Token: 0x040005CC RID: 1484
		[Token(Token = "0x40005CC")]
		private static ArrayList s_PrefixList;

		// Token: 0x040005CD RID: 1485
		[Token(Token = "0x40005CD")]
		private static object s_InternalSyncObject;

		// Token: 0x040005CE RID: 1486
		[Token(Token = "0x40005CE")]
		private static TimerThread.Queue s_DefaultTimerQueue;

		// Token: 0x040005CF RID: 1487
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40005CF")]
		private AuthenticationLevel m_AuthenticationLevel;

		// Token: 0x040005D0 RID: 1488
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40005D0")]
		private TokenImpersonationLevel m_ImpersonationLevel;

		// Token: 0x040005D1 RID: 1489
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x40005D1")]
		private RequestCachePolicy m_CachePolicy;

		// Token: 0x040005D2 RID: 1490
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40005D2")]
		private RequestCacheProtocol m_CacheProtocol;

		// Token: 0x040005D3 RID: 1491
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40005D3")]
		private RequestCacheBinding m_CacheBinding;

		// Token: 0x040005D4 RID: 1492
		[Token(Token = "0x40005D4")]
		private static WebRequest.DesignerWebRequestCreate webRequestCreate;

		// Token: 0x040005D5 RID: 1493
		[Token(Token = "0x40005D5")]
		private static IWebProxy s_DefaultWebProxy;

		// Token: 0x040005D6 RID: 1494
		[Token(Token = "0x40005D6")]
		private static bool s_DefaultWebProxyInitialized;

		// Token: 0x02000184 RID: 388
		[Token(Token = "0x2000184")]
		internal class DesignerWebRequestCreate : IWebRequestCreate
		{
			// Token: 0x0600086A RID: 2154 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600086A")]
			[Address(RVA = "0x546620", Offset = "0x545A20", VA = "0x10546620", Slot = "4")]
			public WebRequest Create(Uri uri)
			{
				return null;
			}

			// Token: 0x0600086B RID: 2155 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x600086B")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			public DesignerWebRequestCreate()
			{
			}
		}

		// Token: 0x02000185 RID: 389
		[Token(Token = "0x2000185")]
		internal class WebProxyWrapperOpaque : IWebProxy
		{
			// Token: 0x0600086C RID: 2156 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600086C")]
			[Address(RVA = "0x557130", Offset = "0x556530", VA = "0x10557130", Slot = "4")]
			public Uri GetProxy(Uri destination)
			{
				return null;
			}

			// Token: 0x0600086D RID: 2157 RVA: 0x00004FC8 File Offset: 0x000031C8
			[Token(Token = "0x600086D")]
			[Address(RVA = "0x557160", Offset = "0x556560", VA = "0x10557160", Slot = "5")]
			public bool IsBypassed(Uri host)
			{
				return default(bool);
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x0600086E RID: 2158 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000169")]
			public ICredentials Credentials
			{
				[Token(Token = "0x600086E")]
				[Address(RVA = "0x557280", Offset = "0x556680", VA = "0x10557280", Slot = "6")]
				get
				{
					return null;
				}
			}

			// Token: 0x040005D7 RID: 1495
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40005D7")]
			protected readonly WebProxy webProxy;
		}

		// Token: 0x02000186 RID: 390
		[Token(Token = "0x2000186")]
		internal class WebProxyWrapper : WebRequest.WebProxyWrapperOpaque
		{
			// Token: 0x1700016A RID: 362
			// (get) Token: 0x0600086F RID: 2159 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x1700016A")]
			internal WebProxy WebProxy
			{
				[Token(Token = "0x600086F")]
				[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
				get
				{
					return null;
				}
			}
		}
	}
}
