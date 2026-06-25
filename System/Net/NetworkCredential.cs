using System;
using System.Security;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Provides credentials for password-based authentication schemes such as basic, digest, NTLM, and Kerberos authentication.</summary>
	// Token: 0x02000178 RID: 376
	[Token(Token = "0x2000178")]
	public class NetworkCredential : ICredentials
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkCredential" /> class with the specified user name and password.</summary>
		/// <param name="userName">The user name associated with the credentials.</param>
		/// <param name="password">The password for the user name associated with the credentials.</param>
		// Token: 0x060007FB RID: 2043 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007FB")]
		[Address(RVA = "0x73FF10", Offset = "0x73F310", VA = "0x1073FF10")]
		public NetworkCredential(string userName, string password)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Net.NetworkCredential" /> class with the specified user name, password, and domain.</summary>
		/// <param name="userName">The user name associated with the credentials.</param>
		/// <param name="password">The password for the user name associated with the credentials.</param>
		/// <param name="domain">The domain associated with these credentials.</param>
		// Token: 0x060007FC RID: 2044 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007FC")]
		[Address(RVA = "0x73FFD0", Offset = "0x73F3D0", VA = "0x1073FFD0")]
		public NetworkCredential(string userName, string password, string domain)
		{
		}

		/// <summary>Gets or sets the user name associated with the credentials.</summary>
		/// <returns>The user name associated with the credentials.</returns>
		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060007FE RID: 2046 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000152")]
		public string UserName
		{
			[Token(Token = "0x60007FD")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
			[Token(Token = "0x60007FE")]
			[Address(RVA = "0x7400C0", Offset = "0x73F4C0", VA = "0x107400C0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the password for the user name associated with the credentials.</summary>
		/// <returns>The password associated with the credentials. If this <see cref="T:System.Net.NetworkCredential" /> instance was initialized with the <paramref name="password" /> parameter set to <see langword="null" />, then the <see cref="P:System.Net.NetworkCredential.Password" /> property will return an empty string.</returns>
		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000800 RID: 2048 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000153")]
		public string Password
		{
			[Token(Token = "0x60007FF")]
			[Address(RVA = "0x73FEF0", Offset = "0x73F2F0", VA = "0x1073FEF0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000800")]
			[Address(RVA = "0x7400A0", Offset = "0x73F4A0", VA = "0x107400A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the domain or computer name that verifies the credentials.</summary>
		/// <returns>The name of the domain associated with the credentials.</returns>
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000802 RID: 2050 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000154")]
		public string Domain
		{
			[Token(Token = "0x6000801")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000802")]
			[Address(RVA = "0x740060", Offset = "0x73F460", VA = "0x10740060")]
			set
			{
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000803")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
		internal string InternalGetUserName()
		{
			return null;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000804")]
		[Address(RVA = "0x73FEF0", Offset = "0x73F2F0", VA = "0x1073FEF0")]
		internal string InternalGetPassword()
		{
			return null;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000805")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
		internal string InternalGetDomain()
		{
			return null;
		}

		/// <summary>Returns an instance of the <see cref="T:System.Net.NetworkCredential" /> class for the specified Uniform Resource Identifier (URI) and authentication type.</summary>
		/// <param name="uri">The URI that the client provides authentication for.</param>
		/// <param name="authType">The type of authentication requested, as defined in the <see cref="P:System.Net.IAuthenticationModule.AuthenticationType" /> property.</param>
		/// <returns>A <see cref="T:System.Net.NetworkCredential" /> object.</returns>
		// Token: 0x06000806 RID: 2054 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000806")]
		[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "4")]
		public NetworkCredential GetCredential(Uri uri, string authType)
		{
			return null;
		}

		// Token: 0x04000586 RID: 1414
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000586")]
		private string m_domain;

		// Token: 0x04000587 RID: 1415
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000587")]
		private string m_userName;

		// Token: 0x04000588 RID: 1416
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000588")]
		private SecureString m_password;
	}
}
