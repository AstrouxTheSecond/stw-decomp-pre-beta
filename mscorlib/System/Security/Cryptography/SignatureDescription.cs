using System;
using Cpp2IlInjected;

namespace System.Security.Cryptography
{
	/// <summary>Contains information about the properties of a digital signature.</summary>
	// Token: 0x020003CC RID: 972
	[Token(Token = "0x20003CC")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public class SignatureDescription
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Security.Cryptography.SignatureDescription" /> class.</summary>
		// Token: 0x06001FE7 RID: 8167 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001FE7")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public SignatureDescription()
		{
		}

		/// <summary>Gets or sets the key algorithm for the signature description.</summary>
		/// <returns>The key algorithm for the signature description.</returns>
		// Token: 0x17000454 RID: 1108
		// (set) Token: 0x06001FE8 RID: 8168 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000454")]
		public string KeyAlgorithm
		{
			[Token(Token = "0x6001FE8")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the digest algorithm for the signature description.</summary>
		/// <returns>The digest algorithm for the signature description.</returns>
		// Token: 0x17000455 RID: 1109
		// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000455")]
		public string DigestAlgorithm
		{
			[Token(Token = "0x6001FE9")]
			[Address(RVA = "0x1AC430", Offset = "0x1AB830", VA = "0x101AC430")]
			set
			{
			}
		}

		/// <summary>Gets or sets the formatter algorithm for the signature description.</summary>
		/// <returns>The formatter algorithm for the signature description.</returns>
		// Token: 0x17000456 RID: 1110
		// (set) Token: 0x06001FEA RID: 8170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000456")]
		public string FormatterAlgorithm
		{
			[Token(Token = "0x6001FEA")]
			[Address(RVA = "0x1AC4F0", Offset = "0x1AB8F0", VA = "0x101AC4F0")]
			set
			{
			}
		}

		/// <summary>Gets or sets the deformatter algorithm for the signature description.</summary>
		/// <returns>The deformatter algorithm for the signature description.</returns>
		// Token: 0x17000457 RID: 1111
		// (set) Token: 0x06001FEB RID: 8171 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000457")]
		public string DeformatterAlgorithm
		{
			[Token(Token = "0x6001FEB")]
			[Address(RVA = "0x2B00B0", Offset = "0x2AF4B0", VA = "0x102B00B0")]
			set
			{
			}
		}

		// Token: 0x04001224 RID: 4644
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001224")]
		private string _strKey;

		// Token: 0x04001225 RID: 4645
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001225")]
		private string _strDigest;

		// Token: 0x04001226 RID: 4646
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001226")]
		private string _strFormatter;

		// Token: 0x04001227 RID: 4647
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4001227")]
		private string _strDeformatter;
	}
}
