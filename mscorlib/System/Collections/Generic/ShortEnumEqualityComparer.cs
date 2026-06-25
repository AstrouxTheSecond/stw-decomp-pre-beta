using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005AC RID: 1452
	[Token(Token = "0x20005AC")]
	[Serializable]
	internal sealed class ShortEnumEqualityComparer<T> : EnumEqualityComparer<T>, ISerializable where T : struct
	{
		// Token: 0x06002AAC RID: 10924 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AAC")]
		public ShortEnumEqualityComparer()
		{
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002AAD")]
		public ShortEnumEqualityComparer(SerializationInfo information, StreamingContext context)
		{
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x00016D88 File Offset: 0x00014F88
		[Token(Token = "0x6002AAE")]
		[Address(Slot = "9")]
		public override int GetHashCode(T obj)
		{
			return 0;
		}
	}
}
