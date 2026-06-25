using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000443 RID: 1091
	[Token(Token = "0x2000443")]
	internal sealed class TypeInformation
	{
		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x060022A2 RID: 8866 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004AB")]
		internal string FullTypeName
		{
			[Token(Token = "0x60022A2")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x060022A3 RID: 8867 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170004AC")]
		internal string AssemblyString
		{
			[Token(Token = "0x60022A3")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x060022A4 RID: 8868 RVA: 0x000147A8 File Offset: 0x000129A8
		[Token(Token = "0x170004AD")]
		internal bool HasTypeForwardedFrom
		{
			[Token(Token = "0x60022A4")]
			[Address(RVA = "0x1C96A0", Offset = "0x1C8AA0", VA = "0x101C96A0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x060022A5 RID: 8869 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60022A5")]
		[Address(RVA = "0x358650", Offset = "0x357A50", VA = "0x10358650")]
		internal TypeInformation(string fullTypeName, string assemblyString, bool hasTypeForwardedFrom)
		{
		}

		// Token: 0x04001454 RID: 5204
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001454")]
		private string fullTypeName;

		// Token: 0x04001455 RID: 5205
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001455")]
		private string assemblyString;

		// Token: 0x04001456 RID: 5206
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001456")]
		private bool hasTypeForwardedFrom;
	}
}
