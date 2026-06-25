using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	// Token: 0x020000D6 RID: 214
	[Token(Token = "0x20000D6")]
	[Serializable]
	internal sealed class Empty : ISerializable
	{
		// Token: 0x060007B4 RID: 1972 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007B4")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private Empty()
		{
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60007B5")]
		[Address(RVA = "0x3D94F0", Offset = "0x3D88F0", VA = "0x103D94F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60007B6")]
		[Address(RVA = "0x3D9480", Offset = "0x3D8880", VA = "0x103D9480", Slot = "4")]
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60007B7")]
		[Address(RVA = "0x3D9520", Offset = "0x3D8920", VA = "0x103D9520")]
		static Empty()
		{
		}

		// Token: 0x04000332 RID: 818
		[Token(Token = "0x4000332")]
		public static readonly Empty Value;
	}
}
