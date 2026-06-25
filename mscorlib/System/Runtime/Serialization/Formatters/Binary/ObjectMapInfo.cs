using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200043E RID: 1086
	[Token(Token = "0x200043E")]
	internal sealed class ObjectMapInfo
	{
		// Token: 0x06002276 RID: 8822 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002276")]
		[Address(RVA = "0x3E6490", Offset = "0x3E5890", VA = "0x103E6490")]
		internal ObjectMapInfo(int objectId, int numMembers, string[] memberNames, Type[] memberTypes)
		{
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x00014778 File Offset: 0x00012978
		[Token(Token = "0x6002277")]
		[Address(RVA = "0x665920", Offset = "0x664D20", VA = "0x10665920")]
		internal bool isCompatible(int numMembers, string[] memberNames, Type[] memberTypes)
		{
			return default(bool);
		}

		// Token: 0x04001424 RID: 5156
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001424")]
		internal int objectId;

		// Token: 0x04001425 RID: 5157
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001425")]
		private int numMembers;

		// Token: 0x04001426 RID: 5158
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001426")]
		private string[] memberNames;

		// Token: 0x04001427 RID: 5159
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001427")]
		private Type[] memberTypes;
	}
}
