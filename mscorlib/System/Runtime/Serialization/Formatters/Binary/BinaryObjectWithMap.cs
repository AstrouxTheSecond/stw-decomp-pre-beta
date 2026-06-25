using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000425 RID: 1061
	[Token(Token = "0x2000425")]
	internal sealed class BinaryObjectWithMap
	{
		// Token: 0x060021FB RID: 8699 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021FB")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		internal BinaryObjectWithMap()
		{
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021FC")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal BinaryObjectWithMap(BinaryHeaderEnum binaryHeaderEnum)
		{
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021FD")]
		[Address(RVA = "0x6602E0", Offset = "0x65F6E0", VA = "0x106602E0")]
		internal void Set(int objectId, string name, int numMembers, string[] memberNames, int assemId)
		{
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021FE")]
		[Address(RVA = "0x660320", Offset = "0x65F720", VA = "0x10660320", Slot = "4")]
		public void Write(__BinaryWriter sout)
		{
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60021FF")]
		[Address(RVA = "0x6601E0", Offset = "0x65F5E0", VA = "0x106601E0", Slot = "5")]
		public void Read(__BinaryParser input)
		{
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002200")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public void Dump()
		{
		}

		// Token: 0x04001321 RID: 4897
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001321")]
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04001322 RID: 4898
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001322")]
		internal int objectId;

		// Token: 0x04001323 RID: 4899
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001323")]
		internal string name;

		// Token: 0x04001324 RID: 4900
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001324")]
		internal int numMembers;

		// Token: 0x04001325 RID: 4901
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001325")]
		internal string[] memberNames;

		// Token: 0x04001326 RID: 4902
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001326")]
		internal int assemId;
	}
}
