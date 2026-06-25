using System;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x0200001E RID: 30
	[Token(Token = "0x200001E")]
	public class ValidationResult
	{
		// Token: 0x060000C7 RID: 199 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C7")]
		[Address(RVA = "0xC0BE40", Offset = "0xC0B240", VA = "0x10C0BE40")]
		public ValidationResult(bool trusted, bool user_denied, int error_code, MonoSslPolicyErrors? policy_errors)
		{
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x17000038")]
		public bool Trusted
		{
			[Token(Token = "0x60000C8")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x17000039")]
		public bool UserDenied
		{
			[Token(Token = "0x60000C9")]
			[Address(RVA = "0x2A2760", Offset = "0x2A1B60", VA = "0x102A2760")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000091 RID: 145
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000091")]
		private bool trusted;

		// Token: 0x04000092 RID: 146
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000092")]
		private bool user_denied;

		// Token: 0x04000093 RID: 147
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000093")]
		private int error_code;

		// Token: 0x04000094 RID: 148
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000094")]
		private MonoSslPolicyErrors? policy_errors;
	}
}
