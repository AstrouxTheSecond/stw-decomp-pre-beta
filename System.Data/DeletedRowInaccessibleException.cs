using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when an action is tried on a <see cref="T:System.Data.DataRow" /> that has been deleted.</summary>
	// Token: 0x0200001B RID: 27
	[Token(Token = "0x200001B")]
	[Serializable]
	public class DeletedRowInaccessibleException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DeletedRowInaccessibleException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x0600013E RID: 318 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600013E")]
		[Address(RVA = "0x7733B0", Offset = "0x7727B0", VA = "0x107733B0")]
		protected DeletedRowInaccessibleException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DeletedRowInaccessibleException" /> class.</summary>
		// Token: 0x0600013F RID: 319 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600013F")]
		[Address(RVA = "0x773370", Offset = "0x772770", VA = "0x10773370")]
		public DeletedRowInaccessibleException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.DeletedRowInaccessibleException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000140 RID: 320 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000140")]
		[Address(RVA = "0x773410", Offset = "0x772810", VA = "0x10773410")]
		public DeletedRowInaccessibleException(string s)
		{
		}
	}
}
