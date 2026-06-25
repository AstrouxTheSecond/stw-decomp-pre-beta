using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when attempting an action that violates a constraint.</summary>
	// Token: 0x0200001A RID: 26
	[Token(Token = "0x200001A")]
	[Serializable]
	public class ConstraintException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ConstraintException" /> class using the specified serialization and stream context.</summary>
		/// <param name="info">The data necessary to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x0600013B RID: 315 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600013B")]
		[Address(RVA = "0x95FE60", Offset = "0x95F260", VA = "0x1095FE60")]
		protected ConstraintException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ConstraintException" /> class. This is the default constructor.</summary>
		// Token: 0x0600013C RID: 316 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600013C")]
		[Address(RVA = "0x95FE00", Offset = "0x95F200", VA = "0x1095FE00")]
		public ConstraintException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.ConstraintException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x0600013D RID: 317 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600013D")]
		[Address(RVA = "0x95FE40", Offset = "0x95F240", VA = "0x1095FE40")]
		public ConstraintException(string s)
		{
		}
	}
}
