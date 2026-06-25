using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200044A RID: 1098
	[Token(Token = "0x200044A")]
	internal sealed class SerStack
	{
		// Token: 0x0600231B RID: 8987 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600231B")]
		[Address(RVA = "0x358960", Offset = "0x357D60", VA = "0x10358960")]
		internal SerStack(string stackId)
		{
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600231C")]
		[Address(RVA = "0x358890", Offset = "0x357C90", VA = "0x10358890")]
		internal void Push(object obj)
		{
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600231D")]
		[Address(RVA = "0x358830", Offset = "0x357C30", VA = "0x10358830")]
		internal object Pop()
		{
			return null;
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600231E")]
		[Address(RVA = "0x358730", Offset = "0x357B30", VA = "0x10358730")]
		internal void IncreaseCapacity()
		{
		}

		// Token: 0x0600231F RID: 8991 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600231F")]
		[Address(RVA = "0x3587F0", Offset = "0x357BF0", VA = "0x103587F0")]
		internal object Peek()
		{
			return null;
		}

		// Token: 0x06002320 RID: 8992 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002320")]
		[Address(RVA = "0x3587B0", Offset = "0x357BB0", VA = "0x103587B0")]
		internal object PeekPeek()
		{
			return null;
		}

		// Token: 0x06002321 RID: 8993 RVA: 0x00014A18 File Offset: 0x00012C18
		[Token(Token = "0x6002321")]
		[Address(RVA = "0x3587A0", Offset = "0x357BA0", VA = "0x103587A0")]
		internal bool IsEmpty()
		{
			return default(bool);
		}

		// Token: 0x040014C9 RID: 5321
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014C9")]
		internal object[] objects;

		// Token: 0x040014CA RID: 5322
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014CA")]
		internal string stackId;

		// Token: 0x040014CB RID: 5323
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40014CB")]
		internal int top;
	}
}
