using System;
using Cpp2IlInjected;

namespace System.Collections.Specialized
{
	// Token: 0x0200022B RID: 555
	[Token(Token = "0x200022B")]
	[Serializable]
	internal class CompatibleComparer : IEqualityComparer
	{
		// Token: 0x06000D38 RID: 3384 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000D38")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal CompatibleComparer(IComparer comparer, IHashCodeProvider hashCodeProvider)
		{
		}

		// Token: 0x06000D39 RID: 3385 RVA: 0x00006C78 File Offset: 0x00004E78
		[Token(Token = "0x6000D39")]
		[Address(RVA = "0x79D7E0", Offset = "0x79CBE0", VA = "0x1079D7E0", Slot = "4")]
		public bool Equals(object a, object b)
		{
			return default(bool);
		}

		// Token: 0x06000D3A RID: 3386 RVA: 0x00006C90 File Offset: 0x00004E90
		[Token(Token = "0x6000D3A")]
		[Address(RVA = "0x79D950", Offset = "0x79CD50", VA = "0x1079D950", Slot = "5")]
		public int GetHashCode(object obj)
		{
			return 0;
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002AA")]
		public IComparer Comparer
		{
			[Token(Token = "0x6000D3B")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002AB")]
		public IHashCodeProvider HashCodeProvider
		{
			[Token(Token = "0x6000D3C")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000D3D RID: 3389 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002AC")]
		public static IComparer DefaultComparer
		{
			[Token(Token = "0x6000D3D")]
			[Address(RVA = "0x79D9E0", Offset = "0x79CDE0", VA = "0x1079D9E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002AD")]
		public static IHashCodeProvider DefaultHashCodeProvider
		{
			[Token(Token = "0x6000D3E")]
			[Address(RVA = "0x79DA80", Offset = "0x79CE80", VA = "0x1079DA80")]
			get
			{
				return null;
			}
		}

		// Token: 0x040009AD RID: 2477
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009AD")]
		private IComparer _comparer;

		// Token: 0x040009AE RID: 2478
		[Token(Token = "0x40009AE")]
		private static IComparer defaultComparer;

		// Token: 0x040009AF RID: 2479
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009AF")]
		private IHashCodeProvider _hcp;

		// Token: 0x040009B0 RID: 2480
		[Token(Token = "0x40009B0")]
		private static IHashCodeProvider defaultHashProvider;
	}
}
