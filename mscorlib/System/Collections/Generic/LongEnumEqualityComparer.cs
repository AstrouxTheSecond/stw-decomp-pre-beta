using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005AD RID: 1453
	[Token(Token = "0x20005AD")]
	[Serializable]
	internal sealed class LongEnumEqualityComparer<T> : EqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06002AAF RID: 10927 RVA: 0x00016DA0 File Offset: 0x00014FA0
		[Token(Token = "0x6002AAF")]
		[Address(Slot = "8")]
		public override bool Equals(T x, T y)
		{
			return default(bool);
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x00016DB8 File Offset: 0x00014FB8
		[Token(Token = "0x6002AB0")]
		[Address(Slot = "9")]
		public override int GetHashCode(T obj)
		{
			return 0;
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x00016DD0 File Offset: 0x00014FD0
		[Token(Token = "0x6002AB1")]
		[Address(Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x00016DE8 File Offset: 0x00014FE8
		[Token(Token = "0x6002AB2")]
		[Address(Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AB3")]
		public LongEnumEqualityComparer()
		{
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AB4")]
		public LongEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AB5")]
		[Address(Slot = "12")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
