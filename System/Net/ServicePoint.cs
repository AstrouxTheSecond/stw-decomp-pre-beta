using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides connection management for HTTP connections.</summary>
	// Token: 0x020001D5 RID: 469
	[Token(Token = "0x20001D5")]
	public class ServicePoint
	{
		// Token: 0x06000AB1 RID: 2737 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AB1")]
		[Address(RVA = "0x7449C0", Offset = "0x743DC0", VA = "0x107449C0")]
		internal ServicePoint(Uri uri, int connectionLimit, int maxIdleTime)
		{
		}

		/// <summary>Gets the Uniform Resource Identifier (URI) of the server that this <see cref="T:System.Net.ServicePoint" /> object connects to.</summary>
		/// <returns>An instance of the <see cref="T:System.Uri" /> class that contains the URI of the Internet server that this <see cref="T:System.Net.ServicePoint" /> object connects to.</returns>
		/// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Net.ServicePoint" /> is in host mode.</exception>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700020A")]
		public Uri Address
		{
			[Token(Token = "0x6000AB2")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the maximum number of connections allowed on this <see cref="T:System.Net.ServicePoint" /> object.</summary>
		/// <returns>The maximum number of connections allowed on this <see cref="T:System.Net.ServicePoint" /> object.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The connection limit is equal to or less than 0.</exception>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00005C10 File Offset: 0x00003E10
		[Token(Token = "0x1700020B")]
		public int ConnectionLimit
		{
			[Token(Token = "0x6000AB3")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the version of the HTTP protocol that the <see cref="T:System.Net.ServicePoint" /> object uses.</summary>
		/// <returns>A <see cref="T:System.Version" /> object that contains the HTTP protocol version that the <see cref="T:System.Net.ServicePoint" /> object uses.</returns>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700020C")]
		public virtual Version ProtocolVersion
		{
			[Token(Token = "0x6000AB4")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220", Slot = "4")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that determines whether 100-Continue behavior is used.</summary>
		/// <returns>
		///   <see langword="true" /> to expect 100-Continue responses for <see langword="POST" /> requests; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x1700020D RID: 525
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700020D")]
		public bool Expect100Continue
		{
			[Token(Token = "0x6000AB5")]
			[Address(RVA = "0x392E00", Offset = "0x392200", VA = "0x10392E00")]
			set
			{
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that determines whether the Nagle algorithm is used on connections managed by this <see cref="T:System.Net.ServicePoint" /> object.</summary>
		/// <returns>
		///   <see langword="true" /> to use the Nagle algorithm; otherwise, <see langword="false" />. The default value is <see langword="true" />.</returns>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x00005C28 File Offset: 0x00003E28
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700020E")]
		public bool UseNagleAlgorithm
		{
			[Token(Token = "0x6000AB6")]
			[Address(RVA = "0x4A2000", Offset = "0x4A1400", VA = "0x104A2000")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000AB7")]
			[Address(RVA = "0x4A2010", Offset = "0x4A1410", VA = "0x104A2010")]
			set
			{
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00005C40 File Offset: 0x00003E40
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700020F")]
		internal bool SendContinue
		{
			[Token(Token = "0x6000AB8")]
			[Address(RVA = "0x744FC0", Offset = "0x7443C0", VA = "0x10744FC0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000AB9")]
			[Address(RVA = "0x392E00", Offset = "0x392200", VA = "0x10392E00")]
			set
			{
			}
		}

		/// <summary>Enables or disables the keep-alive option on a TCP connection.</summary>
		/// <param name="enabled">If set to true, then the TCP keep-alive option on a TCP connection will be enabled using the specified <paramref name="keepAliveTime" /> and <paramref name="keepAliveInterval" /> values.  
		///  If set to false, then the TCP keep-alive option is disabled and the remaining parameters are ignored.  
		///  The default value is false.</param>
		/// <param name="keepAliveTime">Specifies the timeout, in milliseconds, with no activity until the first keep-alive packet is sent.  
		///  The value must be greater than 0.  If a value of less than or equal to zero is passed an <see cref="T:System.ArgumentOutOfRangeException" /> is thrown.</param>
		/// <param name="keepAliveInterval">Specifies the interval, in milliseconds, between when successive keep-alive packets are sent if no acknowledgement is received.  
		///  The value must be greater than 0.  If a value of less than or equal to zero is passed an <see cref="T:System.ArgumentOutOfRangeException" /> is thrown.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value specified for <paramref name="keepAliveTime" /> or <paramref name="keepAliveInterval" /> parameter is less than or equal to 0.</exception>
		// Token: 0x06000ABA RID: 2746 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ABA")]
		[Address(RVA = "0x7448C0", Offset = "0x743CC0", VA = "0x107448C0")]
		public void SetTcpKeepAlive(bool enabled, int keepAliveTime, int keepAliveInterval)
		{
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ABB")]
		[Address(RVA = "0x7442D0", Offset = "0x7436D0", VA = "0x107442D0")]
		internal void KeepAliveSetup(Socket socket)
		{
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ABC")]
		[Address(RVA = "0x744460", Offset = "0x743860", VA = "0x10744460")]
		private static void PutBytes(byte[] bytes, uint v, int offset)
		{
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00005C58 File Offset: 0x00003E58
		// (set) Token: 0x06000ABE RID: 2750 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000210")]
		internal bool UsesProxy
		{
			[Token(Token = "0x6000ABD")]
			[Address(RVA = "0x4262E0", Offset = "0x4256E0", VA = "0x104262E0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000ABE")]
			[Address(RVA = "0x745090", Offset = "0x744490", VA = "0x10745090")]
			set
			{
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00005C70 File Offset: 0x00003E70
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000211")]
		internal bool UseConnect
		{
			[Token(Token = "0x6000ABF")]
			[Address(RVA = "0x1EF4C0", Offset = "0x1EE8C0", VA = "0x101EF4C0")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x6000AC0")]
			[Address(RVA = "0x745080", Offset = "0x744480", VA = "0x10745080")]
			set
			{
			}
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AC1")]
		[Address(RVA = "0x7441A0", Offset = "0x7435A0", VA = "0x107441A0")]
		private WebConnectionGroup GetConnectionGroup(string name)
		{
			return null;
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AC2")]
		[Address(RVA = "0x7445B0", Offset = "0x7439B0", VA = "0x107445B0")]
		private void RemoveConnectionGroup(WebConnectionGroup group)
		{
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00005C88 File Offset: 0x00003E88
		[Token(Token = "0x6000AC3")]
		[Address(RVA = "0x743C30", Offset = "0x743030", VA = "0x10743C30")]
		private bool CheckAvailableForRecycling(out DateTime outIdleSince)
		{
			return default(bool);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AC4")]
		[Address(RVA = "0x7442A0", Offset = "0x7436A0", VA = "0x107442A0")]
		private void IdleTimerCallback(object obj)
		{
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00005CA0 File Offset: 0x00003EA0
		[Token(Token = "0x17000212")]
		private bool HasTimedOut
		{
			[Token(Token = "0x6000AC5")]
			[Address(RVA = "0x744A60", Offset = "0x743E60", VA = "0x10744A60")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000213")]
		internal IPHostEntry HostEntry
		{
			[Token(Token = "0x6000AC6")]
			[Address(RVA = "0x744B90", Offset = "0x743F90", VA = "0x10744B90")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AC7")]
		[Address(RVA = "0x2C1E10", Offset = "0x2C1210", VA = "0x102C1E10")]
		internal void SetVersion(Version version)
		{
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AC8")]
		[Address(RVA = "0x744640", Offset = "0x743A40", VA = "0x10744640")]
		internal EventHandler SendRequest(HttpWebRequest request, string groupName)
		{
			return null;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AC9")]
		[Address(RVA = "0x744990", Offset = "0x743D90", VA = "0x10744990")]
		internal void UpdateServerCertificate(X509Certificate certificate)
		{
		}

		// Token: 0x06000ACA RID: 2762 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ACA")]
		[Address(RVA = "0x744960", Offset = "0x743D60", VA = "0x10744960")]
		internal void UpdateClientCertificate(X509Certificate certificate)
		{
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00005CB8 File Offset: 0x00003EB8
		[Token(Token = "0x6000ACB")]
		[Address(RVA = "0x7439B0", Offset = "0x742DB0", VA = "0x107439B0")]
		internal bool CallEndPointDelegate(Socket sock, IPEndPoint remote)
		{
			return default(bool);
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000ACC")]
		[Address(RVA = "0x6D5C90", Offset = "0x6D5090", VA = "0x106D5C90")]
		[CompilerGenerated]
		private void <GetConnectionGroup>b__66_0(object s, EventArgs e)
		{
		}

		// Token: 0x0400074E RID: 1870
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400074E")]
		private readonly Uri uri;

		// Token: 0x0400074F RID: 1871
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400074F")]
		private int connectionLimit;

		// Token: 0x04000750 RID: 1872
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000750")]
		private int maxIdleTime;

		// Token: 0x04000751 RID: 1873
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000751")]
		private int currentConnections;

		// Token: 0x04000752 RID: 1874
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000752")]
		private DateTime idleSince;

		// Token: 0x04000753 RID: 1875
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000753")]
		private DateTime lastDnsResolve;

		// Token: 0x04000754 RID: 1876
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000754")]
		private Version protocolVersion;

		// Token: 0x04000755 RID: 1877
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000755")]
		private IPHostEntry host;

		// Token: 0x04000756 RID: 1878
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000756")]
		private bool usesProxy;

		// Token: 0x04000757 RID: 1879
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000757")]
		private Dictionary<string, WebConnectionGroup> groups;

		// Token: 0x04000758 RID: 1880
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000758")]
		private bool sendContinue;

		// Token: 0x04000759 RID: 1881
		[FieldOffset(Offset = "0x39")]
		[Token(Token = "0x4000759")]
		private bool useConnect;

		// Token: 0x0400075A RID: 1882
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400075A")]
		private object hostE;

		// Token: 0x0400075B RID: 1883
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400075B")]
		private bool useNagle;

		// Token: 0x0400075C RID: 1884
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400075C")]
		private BindIPEndPoint endPointCallback;

		// Token: 0x0400075D RID: 1885
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400075D")]
		private bool tcp_keepalive;

		// Token: 0x0400075E RID: 1886
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400075E")]
		private int tcp_keepalive_time;

		// Token: 0x0400075F RID: 1887
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400075F")]
		private int tcp_keepalive_interval;

		// Token: 0x04000760 RID: 1888
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x4000760")]
		private Timer idleTimer;

		// Token: 0x04000761 RID: 1889
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000761")]
		private object m_ServerCertificateOrBytes;

		// Token: 0x04000762 RID: 1890
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000762")]
		private object m_ClientCertificateOrBytes;
	}
}
