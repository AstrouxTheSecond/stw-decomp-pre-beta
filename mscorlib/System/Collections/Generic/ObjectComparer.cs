using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x020005A1 RID: 1441
	[Token(Token = "0x20005A1")]
	[Serializable]
	internal class ObjectComparer<T> : Comparer<T>
	{
		// Token: 0x06002A79 RID: 10873 RVA: 0x00016A28 File Offset: 0x00014C28
		[Token(Token = "0x6002A79")]
		[Address(RVA = "0xBD7780", Offset = "0xBD6B80", VA = "0x10BD7780", Slot = "6")]
		public override int Compare(T x, T y)
		{
			return 0;
		}

		// Token: 0x06002A7A RID: 10874 RVA: 0x00016A40 File Offset: 0x00014C40
		[Token(Token = "0x6002A7A")]
		[Address(RVA = "0xBD88D0", Offset = "0xBD7CD0", VA = "0x10BD88D0", Slot = "0")]
		public override bool Equals(object obj)
		{
			return default(bool);
		}

		// Token: 0x06002A7B RID: 10875 RVA: 0x00016A58 File Offset: 0x00014C58
		[Token(Token = "0x6002A7B")]
		[Address(RVA = "0xBD8910", Offset = "0xBD7D10", VA = "0x10BD8910", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x06002A7C RID: 10876 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A7C")]
		[Address(RVA = "0xAF6030", Offset = "0xAF5430", VA = "0x10AF6030")]
		public ObjectComparer()
		{
		}
	}
}
