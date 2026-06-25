using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005AB RID: 1451
	[Token(Token = "0x20005AB")]
	[Serializable]
	internal sealed class SByteEnumEqualityComparer<T> : EnumEqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06002AA9 RID: 10921 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AA9")]
		public SByteEnumEqualityComparer()
		{
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AAA")]
		public SByteEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06002AAB RID: 10923 RVA: 0x00016D70 File Offset: 0x00014F70
		[Token(Token = "0x6002AAB")]
		[Address(Slot = "9")]
		public override int GetHashCode(T obj)
		{
			return 0;
		}
	}
}
