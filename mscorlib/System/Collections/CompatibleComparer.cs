using System;
using Cpp2IlInjected;

namespace System.Collections
{
	// Token: 0x02000551 RID: 1361
	[Token(Token = "0x2000551")]
	[Serializable]
	internal class CompatibleComparer : IEqualityComparer
	{
		// Token: 0x060027E9 RID: 10217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60027E9")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider)
		{
		}

		// Token: 0x060027EA RID: 10218 RVA: 0x00015A38 File Offset: 0x00013C38
		[Token(Token = "0x60027EA")]
		[Address(RVA = "0x99BC70", Offset = "0x99B070", VA = "0x1099BC70")]
		public int Compare(object a, object b)
		{
			return 0;
		}

		// Token: 0x060027EB RID: 10219 RVA: 0x00015A50 File Offset: 0x00013C50
		[Token(Token = "0x60027EB")]
		[Address(RVA = "0x99BD40", Offset = "0x99B140", VA = "0x1099BD40", Slot = "4")]
		public bool Equals(object a, object b)
		{
			return default(bool);
		}

		// Token: 0x060027EC RID: 10220 RVA: 0x00015A68 File Offset: 0x00013C68
		[Token(Token = "0x60027EC")]
		[Address(RVA = "0x99BE30", Offset = "0x99B230", VA = "0x1099BE30", Slot = "5")]
		public int GetHashCode(object obj)
		{
			return 0;
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060027ED RID: 10221 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005DB")]
		internal IComparer Comparer
		{
			[Token(Token = "0x60027ED")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060027EE RID: 10222 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170005DC")]
		internal IHashCodeProvider HashCodeProvider
		{
			[Token(Token = "0x60027EE")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x04001759 RID: 5977
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001759")]
		private IComparer _comparer;

		// Token: 0x0400175A RID: 5978
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400175A")]
		private IHashCodeProvider _hcp;
	}
}
