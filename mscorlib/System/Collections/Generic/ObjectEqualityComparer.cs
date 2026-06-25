using System;
using Cpp2IlInjected;

namespace System.Collections.Generic
{
	// Token: 0x0200059D RID: 1437
	[Token(Token = "0x200059D")]
	internal sealed class ObjectEqualityComparer : IEqualityComparer
	{
		// Token: 0x06002A68 RID: 10856 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002A68")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		private ObjectEqualityComparer()
		{
		}

		// Token: 0x06002A69 RID: 10857 RVA: 0x00016950 File Offset: 0x00014B50
		[Token(Token = "0x6002A69")]
		[Address(RVA = "0x7349B0", Offset = "0x733DB0", VA = "0x107349B0", Slot = "5")]
		int IEqualityComparer.GetHashCode(object obj)
		{
			return 0;
		}

		// Token: 0x06002A6A RID: 10858 RVA: 0x00016968 File Offset: 0x00014B68
		[Token(Token = "0x6002A6A")]
		[Address(RVA = "0x7367C0", Offset = "0x735BC0", VA = "0x107367C0", Slot = "4")]
		bool IEqualityComparer.Equals(object x, object y)
		{
			return default(bool);
		}

		// Token: 0x06002A6B RID: 10859 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002A6B")]
		[Address(RVA = "0x736800", Offset = "0x735C00", VA = "0x10736800")]
		static ObjectEqualityComparer()
		{
		}

		// Token: 0x04001821 RID: 6177
		[Token(Token = "0x4001821")]
		internal static readonly ObjectEqualityComparer Default;
	}
}
