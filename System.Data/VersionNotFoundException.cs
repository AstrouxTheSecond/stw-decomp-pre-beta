using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you try to return a version of a <see cref="T:System.Data.DataRow" /> that has been deleted.</summary>
	// Token: 0x02000022 RID: 34
	[Token(Token = "0x2000022")]
	[Serializable]
	public class VersionNotFoundException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.VersionNotFoundException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000153 RID: 339 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000153")]
		[Address(RVA = "0x252DA0", Offset = "0x2521A0", VA = "0x10252DA0")]
		protected VersionNotFoundException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.VersionNotFoundException" /> class.</summary>
		// Token: 0x06000154 RID: 340 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000154")]
		[Address(RVA = "0x252E00", Offset = "0x252200", VA = "0x10252E00")]
		public VersionNotFoundException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.VersionNotFoundException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000155 RID: 341 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000155")]
		[Address(RVA = "0x252D80", Offset = "0x252180", VA = "0x10252D80")]
		public VersionNotFoundException(string s)
		{
		}
	}
}
