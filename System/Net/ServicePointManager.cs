using System;
using System.Collections.Specialized;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Manages the collection of <see cref="T:System.Net.ServicePoint" /> objects.</summary>
	// Token: 0x020001D6 RID: 470
	[Token(Token = "0x20001D6")]
	public class ServicePointManager
	{
		// Token: 0x06000ACD RID: 2765 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ACD")]
		[Address(RVA = "0x7437C0", Offset = "0x742BC0", VA = "0x107437C0")]
		static ServicePointManager()
		{
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000ACE")]
		[Address(RVA = "0x743770", Offset = "0x742B70", VA = "0x10743770")]
		internal static ICertificatePolicy GetLegacyCertificatePolicy()
		{
			return null;
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that indicates whether the certificate is checked against the certificate authority revocation list.</summary>
		/// <returns>
		///   <see langword="true" /> if the certificate revocation list is checked; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00005CD0 File Offset: 0x00003ED0
		[Token(Token = "0x17000214")]
		[MonoTODO]
		public static bool CheckCertificateRevocationList
		{
			[Token(Token = "0x6000ACF")]
			[Address(RVA = "0x743870", Offset = "0x742C70", VA = "0x10743870")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a value that indicates how long a Domain Name Service (DNS) resolution is considered valid.</summary>
		/// <returns>The time-out value, in milliseconds. A value of -1 indicates an infinite time-out period. The default value is 120,000 milliseconds (two minutes).</returns>
		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00005CE8 File Offset: 0x00003EE8
		[Token(Token = "0x17000215")]
		public static int DnsRefreshTimeout
		{
			[Token(Token = "0x6000AD0")]
			[Address(RVA = "0x7438C0", Offset = "0x742CC0", VA = "0x107438C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets or sets the security protocol used by the <see cref="T:System.Net.ServicePoint" /> objects managed by the <see cref="T:System.Net.ServicePointManager" /> object.</summary>
		/// <returns>One of the values defined in the <see cref="T:System.Net.SecurityProtocolType" /> enumeration.</returns>
		/// <exception cref="T:System.NotSupportedException">The value specified to set the property is not a valid <see cref="T:System.Net.SecurityProtocolType" /> enumeration value.</exception>
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000AD1 RID: 2769 RVA: 0x00005D00 File Offset: 0x00003F00
		[Token(Token = "0x17000216")]
		public static SecurityProtocolType SecurityProtocol
		{
			[Token(Token = "0x6000AD1")]
			[Address(RVA = "0x743910", Offset = "0x742D10", VA = "0x10743910")]
			get
			{
				return SecurityProtocolType.SystemDefault;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000217")]
		internal static ServerCertValidationCallback ServerCertValidationCallback
		{
			[Token(Token = "0x6000AD2")]
			[Address(RVA = "0x743960", Offset = "0x742D60", VA = "0x10743960")]
			get
			{
				return null;
			}
		}

		/// <summary>Finds an existing <see cref="T:System.Net.ServicePoint" /> object or creates a new <see cref="T:System.Net.ServicePoint" /> object to manage communications with the specified <see cref="T:System.Uri" /> object.</summary>
		/// <param name="address">A <see cref="T:System.Uri" /> object that contains the address of the Internet resource to contact.</param>
		/// <param name="proxy">The proxy data for this request.</param>
		/// <returns>The <see cref="T:System.Net.ServicePoint" /> object that manages communications for the request.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="address" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.InvalidOperationException">The maximum number of <see cref="T:System.Net.ServicePoint" /> objects defined in <see cref="P:System.Net.ServicePointManager.MaxServicePoints" /> has been reached.</exception>
		// Token: 0x06000AD3 RID: 2771 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AD3")]
		[Address(RVA = "0x743090", Offset = "0x742490", VA = "0x10743090")]
		public static ServicePoint FindServicePoint(Uri address, IWebProxy proxy)
		{
			return null;
		}

		// Token: 0x04000763 RID: 1891
		[Token(Token = "0x4000763")]
		private static HybridDictionary servicePoints;

		// Token: 0x04000764 RID: 1892
		[Token(Token = "0x4000764")]
		private static ICertificatePolicy policy;

		// Token: 0x04000765 RID: 1893
		[Token(Token = "0x4000765")]
		private static int defaultConnectionLimit;

		// Token: 0x04000766 RID: 1894
		[Token(Token = "0x4000766")]
		private static int maxServicePointIdleTime;

		// Token: 0x04000767 RID: 1895
		[Token(Token = "0x4000767")]
		private static int maxServicePoints;

		// Token: 0x04000768 RID: 1896
		[Token(Token = "0x4000768")]
		private static int dnsRefreshTimeout;

		// Token: 0x04000769 RID: 1897
		[Token(Token = "0x4000769")]
		private static bool _checkCRL;

		// Token: 0x0400076A RID: 1898
		[Token(Token = "0x400076A")]
		private static SecurityProtocolType _securityProtocol;

		// Token: 0x0400076B RID: 1899
		[Token(Token = "0x400076B")]
		private static bool expectContinue;

		// Token: 0x0400076C RID: 1900
		[Token(Token = "0x400076C")]
		private static bool useNagle;

		// Token: 0x0400076D RID: 1901
		[Token(Token = "0x400076D")]
		private static ServerCertValidationCallback server_cert_cb;

		// Token: 0x0400076E RID: 1902
		[Token(Token = "0x400076E")]
		private static bool tcp_keepalive;

		// Token: 0x0400076F RID: 1903
		[Token(Token = "0x400076F")]
		private static int tcp_keepalive_time;

		// Token: 0x04000770 RID: 1904
		[Token(Token = "0x4000770")]
		private static int tcp_keepalive_interval;

		// Token: 0x020001D7 RID: 471
		[Token(Token = "0x20001D7")]
		private class SPKey
		{
			// Token: 0x06000AD4 RID: 2772 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000AD4")]
			[Address(RVA = "0x358650", Offset = "0x357A50", VA = "0x10358650")]
			public SPKey(Uri uri, Uri proxy, bool use_connect)
			{
			}

			// Token: 0x17000218 RID: 536
			// (get) Token: 0x06000AD5 RID: 2773 RVA: 0x00005D18 File Offset: 0x00003F18
			[Token(Token = "0x17000218")]
			public bool UsesProxy
			{
				[Token(Token = "0x6000AD5")]
				[Address(RVA = "0x742540", Offset = "0x741940", VA = "0x10742540")]
				get
				{
					return default(bool);
				}
			}

			// Token: 0x06000AD6 RID: 2774 RVA: 0x00005D30 File Offset: 0x00003F30
			[Token(Token = "0x6000AD6")]
			[Address(RVA = "0x742470", Offset = "0x741870", VA = "0x10742470", Slot = "2")]
			public override int GetHashCode()
			{
				return 0;
			}

			// Token: 0x06000AD7 RID: 2775 RVA: 0x00005D48 File Offset: 0x00003F48
			[Token(Token = "0x6000AD7")]
			[Address(RVA = "0x742390", Offset = "0x741790", VA = "0x10742390", Slot = "0")]
			public override bool Equals(object obj)
			{
				return default(bool);
			}

			// Token: 0x04000771 RID: 1905
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4000771")]
			private Uri uri;

			// Token: 0x04000772 RID: 1906
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4000772")]
			private Uri proxy;

			// Token: 0x04000773 RID: 1907
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4000773")]
			private bool use_connect;
		}
	}
}
