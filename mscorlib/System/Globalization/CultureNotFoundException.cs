using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System.Globalization
{
	/// <summary>The exception that is thrown when a method attempts to construct a culture that is not available.</summary>
	// Token: 0x020002B8 RID: 696
	[Token(Token = "0x20002B8")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class CultureNotFoundException : ArgumentException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureNotFoundException" /> class with its message string set to a system-supplied message.</summary>
		// Token: 0x060018BD RID: 6333 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018BD")]
		[Address(RVA = "0xA6F5E0", Offset = "0xA6E9E0", VA = "0x10A6F5E0")]
		public CultureNotFoundException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureNotFoundException" /> class with a specified error message and the name of the parameter that is the cause this exception.</summary>
		/// <param name="paramName">The name of the parameter that is the cause of the current exception.</param>
		/// <param name="message">The error message to display with this exception.</param>
		// Token: 0x060018BE RID: 6334 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018BE")]
		[Address(RVA = "0xA6F740", Offset = "0xA6EB40", VA = "0x10A6F740")]
		public CultureNotFoundException(string paramName, string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureNotFoundException" /> class with a specified error message, the invalid Culture Name, and the name of the parameter that is the cause this exception.</summary>
		/// <param name="paramName">The name of the parameter that is the cause the current exception.</param>
		/// <param name="invalidCultureName">The Culture Name that cannot be found.</param>
		/// <param name="message">The error message to display with this exception.</param>
		// Token: 0x060018BF RID: 6335 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018BF")]
		[Address(RVA = "0xA6F5B0", Offset = "0xA6E9B0", VA = "0x10A6F5B0")]
		public CultureNotFoundException(string paramName, string invalidCultureName, string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Globalization.CultureNotFoundException" /> class using the specified serialization data and context.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		// Token: 0x060018C0 RID: 6336 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C0")]
		[Address(RVA = "0xA6F620", Offset = "0xA6EA20", VA = "0x10A6F620")]
		protected CultureNotFoundException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the parameter name and additional exception information.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		// Token: 0x060018C1 RID: 6337 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60018C1")]
		[Address(RVA = "0xA6F4B0", Offset = "0xA6E8B0", VA = "0x10A6F4B0", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the culture identifier that cannot be found.</summary>
		/// <returns>The invalid culture identifier.</returns>
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060018C2 RID: 6338 RVA: 0x00010A10 File Offset: 0x0000EC10
		[Token(Token = "0x170002EE")]
		public virtual int? InvalidCultureId
		{
			[Token(Token = "0x60018C2")]
			[Address(RVA = "0xA6F870", Offset = "0xA6EC70", VA = "0x10A6F870", Slot = "12")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the culture name that cannot be found.</summary>
		/// <returns>The invalid culture name.</returns>
		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002EF")]
		public virtual string InvalidCultureName
		{
			[Token(Token = "0x60018C3")]
			[Address(RVA = "0x1DD2E0", Offset = "0x1DC6E0", VA = "0x101DD2E0", Slot = "13")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060018C4 RID: 6340 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F0")]
		private static string DefaultMessage
		{
			[Token(Token = "0x60018C4")]
			[Address(RVA = "0xA6F760", Offset = "0xA6EB60", VA = "0x10A6F760")]
			get
			{
				return null;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F1")]
		private string FormatedInvalidCultureId
		{
			[Token(Token = "0x60018C5")]
			[Address(RVA = "0xA6F790", Offset = "0xA6EB90", VA = "0x10A6F790")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets the error message that explains the reason for the exception.</summary>
		/// <returns>A text string describing the details of the exception.</returns>
		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060018C6 RID: 6342 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170002F2")]
		public override string Message
		{
			[Token(Token = "0x60018C6")]
			[Address(RVA = "0xA6F880", Offset = "0xA6EC80", VA = "0x10A6F880", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x04000D17 RID: 3351
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000D17")]
		private string m_invalidCultureName;

		// Token: 0x04000D18 RID: 3352
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000D18")]
		private int? m_invalidCultureId;
	}
}
