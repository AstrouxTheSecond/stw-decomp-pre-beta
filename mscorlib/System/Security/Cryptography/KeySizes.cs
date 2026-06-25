using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Determines the set of valid key sizes for the symmetric cryptographic algorithms.</summary>
	// Token: 0x0200039B RID: 923
	[Token(Token = "0x200039B")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class KeySizes
	{
		/// <summary>Specifies the minimum key size in bits.</summary>
		/// <returns>The minimum key size in bits.</returns>
		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001EBF RID: 7871 RVA: 0x00013650 File Offset: 0x00011850
		[Token(Token = "0x1700042C")]
		public int MinSize
		{
			[Token(Token = "0x6001EBF")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Specifies the maximum key size in bits.</summary>
		/// <returns>The maximum key size in bits.</returns>
		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001EC0 RID: 7872 RVA: 0x00013668 File Offset: 0x00011868
		[Token(Token = "0x1700042D")]
		public int MaxSize
		{
			[Token(Token = "0x6001EC0")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return 0;
			}
		}

		/// <summary>Specifies the interval between valid key sizes in bits.</summary>
		/// <returns>The interval between valid key sizes in bits.</returns>
		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001EC1 RID: 7873 RVA: 0x00013680 File Offset: 0x00011880
		[Token(Token = "0x1700042E")]
		public int SkipSize
		{
			[Token(Token = "0x6001EC1")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return 0;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.KeySizes" /> class with the specified key values.</summary>
		/// <param name="minSize">The minimum valid key size.</param>
		/// <param name="maxSize">The maximum valid key size.</param>
		/// <param name="skipSize">The interval between valid key sizes.</param>
		// Token: 0x06001EC2 RID: 7874 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001EC2")]
		[Address(RVA = "0x2A1560", Offset = "0x2A0960", VA = "0x102A1560")]
		public KeySizes(int minSize, int maxSize, int skipSize)
		{
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x00013698 File Offset: 0x00011898
		[Token(Token = "0x6001EC3")]
		[Address(RVA = "0x9CAE60", Offset = "0x9CA260", VA = "0x109CAE60")]
		internal bool IsLegal(int keySize)
		{
			return default(bool);
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x000136B0 File Offset: 0x000118B0
		[Token(Token = "0x6001EC4")]
		[Address(RVA = "0x9CADD0", Offset = "0x9CA1D0", VA = "0x109CADD0")]
		internal static bool IsLegalKeySize(KeySizes[] legalKeys, int size)
		{
			return default(bool);
		}

		// Token: 0x0400117C RID: 4476
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400117C")]
		private int m_minSize;

		// Token: 0x0400117D RID: 4477
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400117D")]
		private int m_maxSize;

		// Token: 0x0400117E RID: 4478
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400117E")]
		private int m_skipSize;
	}
}
