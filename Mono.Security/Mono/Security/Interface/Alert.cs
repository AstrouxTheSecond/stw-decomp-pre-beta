using System;
using Cpp2IlInjected;

namespace Mono.Security.Interface
{
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x200001D")]
	public class Alert
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000022C8 File Offset: 0x000004C8
		[Token(Token = "0x17000036")]
		public AlertLevel Level
		{
			[Token(Token = "0x60000C2")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			get
			{
				return (AlertLevel)0;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x000022E0 File Offset: 0x000004E0
		[Token(Token = "0x17000037")]
		public AlertDescription Description
		{
			[Token(Token = "0x60000C3")]
			[Address(RVA = "0x2A2760", Offset = "0x2A1B60", VA = "0x102A2760")]
			get
			{
				return AlertDescription.CloseNotify;
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C4")]
		[Address(RVA = "0xBF8F40", Offset = "0xBF8340", VA = "0x10BF8F40")]
		public Alert(AlertDescription description)
		{
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0xBF8FC0", Offset = "0xBF83C0", VA = "0x10BF8FC0")]
		private void inferAlertLevel()
		{
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C6")]
		[Address(RVA = "0xBF8ED0", Offset = "0xBF82D0", VA = "0x10BF8ED0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400008F RID: 143
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400008F")]
		private AlertLevel level;

		// Token: 0x04000090 RID: 144
		[FieldOffset(Offset = "0x9")]
		[Token(Token = "0x4000090")]
		private AlertDescription description;
	}
}
