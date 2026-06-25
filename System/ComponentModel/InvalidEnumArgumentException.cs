using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.ComponentModel
{
	/// <summary>The exception thrown when using invalid arguments that are enumerators.</summary>
	// Token: 0x020000F1 RID: 241
	[Token(Token = "0x20000F1")]
	[Serializable]
	public class InvalidEnumArgumentException : ArgumentException
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class without a message.</summary>
		// Token: 0x0600051A RID: 1306 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600051A")]
		[Address(RVA = "0x7A3D40", Offset = "0x7A3140", VA = "0x107A3D40")]
		public InvalidEnumArgumentException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class with the specified message.</summary>
		/// <param name="message">The message to display with this exception.</param>
		// Token: 0x0600051B RID: 1307 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600051B")]
		[Address(RVA = "0x7A3D10", Offset = "0x7A3110", VA = "0x107A3D10")]
		public InvalidEnumArgumentException(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.InvalidEnumArgumentException" /> class using the specified serialization data and context.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> to be used for deserialization.</param>
		/// <param name="context">The destination to be used for deserialization.</param>
		// Token: 0x0600051C RID: 1308 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600051C")]
		[Address(RVA = "0x7A3D20", Offset = "0x7A3120", VA = "0x107A3D20")]
		protected InvalidEnumArgumentException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
