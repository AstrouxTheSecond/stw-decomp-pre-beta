using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides a container class for Internet host address information.</summary>
	// Token: 0x02000170 RID: 368
	[Token(Token = "0x2000170")]
	public class IPHostEntry
	{
		/// <summary>Gets or sets the DNS name of the host.</summary>
		/// <returns>A string that contains the primary host name for the server.</returns>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000149")]
		public string HostName
		{
			[Token(Token = "0x60007E1")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007E2")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets a list of aliases that are associated with a host.</summary>
		/// <returns>An array of strings that contain DNS names that resolve to the IP addresses in the <see cref="P:System.Net.IPHostEntry.AddressList" /> property.</returns>
		// Token: 0x1700014A RID: 330
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014A")]
		public string[] Aliases
		{
			[Token(Token = "0x60007E3")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		/// <summary>Gets or sets a list of IP addresses that are associated with a host.</summary>
		/// <returns>An array of type <see cref="T:System.Net.IPAddress" /> that contains IP addresses that resolve to the host names that are contained in the <see cref="P:System.Net.IPHostEntry.Aliases" /> property.</returns>
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700014B")]
		public IPAddress[] AddressList
		{
			[Token(Token = "0x60007E4")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007E5")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.IPHostEntry" /> class.</summary>
		// Token: 0x060007E6 RID: 2022 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007E6")]
		[Address(RVA = "0x73D1A0", Offset = "0x73C5A0", VA = "0x1073D1A0")]
		public IPHostEntry()
		{
		}

		// Token: 0x04000579 RID: 1401
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000579")]
		private string hostName;

		// Token: 0x0400057A RID: 1402
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400057A")]
		private string[] aliases;

		// Token: 0x0400057B RID: 1403
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400057B")]
		private IPAddress[] addressList;

		// Token: 0x0400057C RID: 1404
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400057C")]
		internal bool isTrustedHost;
	}
}
