using System;
using Cpp2IlInjected;

namespace System.Net
{
	/// <summary>Contains an authentication message for an Internet server.</summary>
	// Token: 0x02000162 RID: 354
	[Token(Token = "0x2000162")]
	public class Authorization
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Net.Authorization" /> class with the specified authorization message.</summary>
		/// <param name="token">The encrypted authorization message expected by the server.</param>
		// Token: 0x060007B2 RID: 1970 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B2")]
		[Address(RVA = "0x8424F0", Offset = "0x8418F0", VA = "0x108424F0")]
		public Authorization(string token)
		{
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Net.Authorization" /> class with the specified authorization message and completion status.</summary>
		/// <param name="token">The encrypted authorization message expected by the server.</param>
		/// <param name="finished">The completion status of the authorization attempt. <see langword="true" /> if the authorization attempt is complete; otherwise, <see langword="false" />.</param>
		// Token: 0x060007B3 RID: 1971 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60007B3")]
		[Address(RVA = "0x842560", Offset = "0x841960", VA = "0x10842560")]
		public Authorization(string token, bool finished)
		{
		}

		/// <summary>Gets the message returned to the server in response to an authentication challenge.</summary>
		/// <returns>The message that will be returned to the server in response to an authentication challenge.</returns>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700013D")]
		public string Message
		{
			[Token(Token = "0x60007B4")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the completion status of the authorization.</summary>
		/// <returns>
		///   <see langword="true" /> if the authentication process is complete; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060007B5 RID: 1973 RVA: 0x00004CB0 File Offset: 0x00002EB0
		[Token(Token = "0x1700013E")]
		public bool Complete
		{
			[Token(Token = "0x60007B5")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x040004DB RID: 1243
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40004DB")]
		private string m_Message;

		// Token: 0x040004DC RID: 1244
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40004DC")]
		private bool m_Complete;

		// Token: 0x040004DD RID: 1245
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40004DD")]
		internal string ModuleAuthenticationType;
	}
}
