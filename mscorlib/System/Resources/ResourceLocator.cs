using System;
using Cpp2IlInjected;

namespace System.Resources
{
	// Token: 0x020001F2 RID: 498
	[Token(Token = "0x20001F2")]
	internal struct ResourceLocator
	{
		// Token: 0x0600126A RID: 4714 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600126A")]
		[Address(RVA = "0x35D100", Offset = "0x35C500", VA = "0x1035D100")]
		internal ResourceLocator(int dataPos, object value)
		{
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x0000E490 File Offset: 0x0000C690
		[Token(Token = "0x170001D4")]
		internal int DataPosition
		{
			[Token(Token = "0x600126B")]
			[Address(RVA = "0x31E5B0", Offset = "0x31D9B0", VA = "0x1031E5B0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170001D5")]
		internal object Value
		{
			[Token(Token = "0x600126C")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return null;
			}
			[Token(Token = "0x600126D")]
			[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
			set
			{
			}
		}

		// Token: 0x0600126E RID: 4718 RVA: 0x0000E4A8 File Offset: 0x0000C6A8
		[Token(Token = "0x600126E")]
		[Address(RVA = "0x696FB0", Offset = "0x6963B0", VA = "0x10696FB0")]
		internal static bool CanCache(ResourceTypeCode value)
		{
			return default(bool);
		}

		// Token: 0x040009AF RID: 2479
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40009AF")]
		internal object _value;

		// Token: 0x040009B0 RID: 2480
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40009B0")]
		internal int _dataPos;
	}
}
