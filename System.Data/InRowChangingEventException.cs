using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents the exception that is thrown when you call the <see cref="M:System.Data.DataRow.EndEdit" /> method within the <see cref="E:System.Data.DataTable.RowChanging" /> event.</summary>
	// Token: 0x0200001D RID: 29
	[Token(Token = "0x200001D")]
	[Serializable]
	public class InRowChangingEventException : DataException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InRowChangingEventException" /> class with serialization information.</summary>
		/// <param name="info">The data that is required to serialize or deserialize an object.</param>
		/// <param name="context">Description of the source and destination of the specified serialized stream.</param>
		// Token: 0x06000144 RID: 324 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000144")]
		[Address(RVA = "0x4CC340", Offset = "0x4CB740", VA = "0x104CC340")]
		protected InRowChangingEventException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InRowChangingEventException" /> class.</summary>
		// Token: 0x06000145 RID: 325 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000145")]
		[Address(RVA = "0x4CC2E0", Offset = "0x4CB6E0", VA = "0x104CC2E0")]
		public InRowChangingEventException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Data.InRowChangingEventException" /> class with the specified string.</summary>
		/// <param name="s">The string to display when the exception is thrown.</param>
		// Token: 0x06000146 RID: 326 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000146")]
		[Address(RVA = "0x4CC320", Offset = "0x4CB720", VA = "0x104CC320")]
		public InRowChangingEventException(string s)
		{
		}
	}
}
