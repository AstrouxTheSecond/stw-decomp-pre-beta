using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200009E RID: 158
	[Token(Token = "0x200009E")]
	[UsedByNativeCode]
	public struct PropertyName : IEquatable<PropertyName>
	{
		// Token: 0x060004BF RID: 1215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004BF")]
		[Address(RVA = "0xA292F0", Offset = "0xA286F0", VA = "0x10A292F0")]
		public PropertyName(string name)
		{
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004C0")]
		[Address(RVA = "0x306670", Offset = "0x305A70", VA = "0x10306670")]
		public PropertyName(PropertyName other)
		{
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00004F80 File Offset: 0x00003180
		[Token(Token = "0x60004C1")]
		[Address(RVA = "0x2C3090", Offset = "0x2C2490", VA = "0x102C3090")]
		public static bool operator ==(PropertyName lhs, PropertyName rhs)
		{
			return default(bool);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00004F98 File Offset: 0x00003198
		[Token(Token = "0x60004C2")]
		[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00004FB0 File Offset: 0x000031B0
		[Token(Token = "0x60004C3")]
		[Address(RVA = "0xA29230", Offset = "0xA28630", VA = "0x10A29230", Slot = "0")]
		public override bool Equals(object other)
		{
			return default(bool);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00004FC8 File Offset: 0x000031C8
		[Token(Token = "0x60004C4")]
		[Address(RVA = "0x82E9D0", Offset = "0x82DDD0", VA = "0x1082E9D0", Slot = "4")]
		public bool Equals(PropertyName other)
		{
			return default(bool);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60004C5")]
		[Address(RVA = "0xA292A0", Offset = "0xA286A0", VA = "0x10A292A0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x0400035C RID: 860
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400035C")]
		internal int id;
	}
}
