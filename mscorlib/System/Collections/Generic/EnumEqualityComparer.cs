using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005AA RID: 1450
	[Token(Token = "0x20005AA")]
	[Serializable]
	internal class EnumEqualityComparer<T> : EqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06002AA2 RID: 10914 RVA: 0x00016D10 File Offset: 0x00014F10
		[Token(Token = "0x6002AA2")]
		[Address(RVA = "0xEB5CB0", Offset = "0xEB50B0", VA = "0x10EB5CB0", Slot = "8")]
		public override bool Equals(T x, T y)
		{
			return default(bool);
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x00016D28 File Offset: 0x00014F28
		[Token(Token = "0x6002AA3")]
		[Address(RVA = "0xEB5CF0", Offset = "0xEB50F0", VA = "0x10EB5CF0", Slot = "9")]
		public override int GetHashCode(T obj)
		{
			return 0;
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AA4")]
		[Address(RVA = "0x8715C0", Offset = "0x8709C0", VA = "0x108715C0")]
		public EnumEqualityComparer()
		{
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AA5")]
		[Address(RVA = "0xEB5E00", Offset = "0xEB5200", VA = "0x10EB5E00")]
		protected EnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AA6")]
		[Address(RVA = "0xEB5D20", Offset = "0xEB5120", VA = "0x10EB5D20", Slot = "12")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x00016D40 File Offset: 0x00014F40
		[Token(Token = "0x6002AA7")]
		[Address(RVA = "0xEB5C70", Offset = "0xEB5070", VA = "0x10EB5C70", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x00016D58 File Offset: 0x00014F58
		[Token(Token = "0x6002AA8")]
		[Address(RVA = "0xBD8910", Offset = "0xBD7D10", VA = "0x10BD8910", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}
	}
}
