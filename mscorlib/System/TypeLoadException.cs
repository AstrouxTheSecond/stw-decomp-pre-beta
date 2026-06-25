using System;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>The exception that is thrown when type-loading failures occur.</summary>
	// Token: 0x02000149 RID: 329
	[Token(Token = "0x2000149")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class TypeLoadException : SystemException, ISerializable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.TypeLoadException" /> class.</summary>
		// Token: 0x06000D0D RID: 3341 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D0D")]
		[Address(RVA = "0xFF49C0", Offset = "0xFF3DC0", VA = "0x10FF49C0")]
		public TypeLoadException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.TypeLoadException" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x06000D0E RID: 3342 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D0E")]
		[Address(RVA = "0xFF4990", Offset = "0xFF3D90", VA = "0x10FF4990")]
		public TypeLoadException(string message)
		{
		}

		/// <summary>Gets the error message for this exception.</summary>
		/// <returns>The error message string.</returns>
		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000139")]
		public override string Message
		{
			[Token(Token = "0x6000D0F")]
			[Address(RVA = "0xFF4A10", Offset = "0xFF3E10", VA = "0x10FF4A10", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000D10 RID: 3344 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D10")]
		[Address(RVA = "0xFF4760", Offset = "0xFF3B60", VA = "0x10FF4760")]
		private void SetMessageField()
		{
		}

		// Token: 0x06000D11 RID: 3345 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D11")]
		[Address(RVA = "0xFF4830", Offset = "0xFF3C30", VA = "0x10FF4830")]
		private TypeLoadException(string className, string assemblyName)
		{
		}

		// Token: 0x06000D12 RID: 3346 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D12")]
		[Address(RVA = "0xFF4880", Offset = "0xFF3C80", VA = "0x10FF4880")]
		private TypeLoadException(string className, string assemblyName, string messageArg, int resourceId)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.TypeLoadException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> object is <see langword="null" />.</exception>
		// Token: 0x06000D13 RID: 3347 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D13")]
		[Address(RVA = "0xFF48D0", Offset = "0xFF3CD0", VA = "0x10FF48D0")]
		protected TypeLoadException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> object with the class name, method name, resource ID, and additional exception information.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> object is <see langword="null" />.</exception>
		// Token: 0x06000D14 RID: 3348 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D14")]
		[Address(RVA = "0xFF4650", Offset = "0xFF3A50", VA = "0x10FF4650", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x04000548 RID: 1352
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000548")]
		private string ClassName;

		// Token: 0x04000549 RID: 1353
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000549")]
		private string AssemblyName;

		// Token: 0x0400054A RID: 1354
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400054A")]
		private string MessageArg;

		// Token: 0x0400054B RID: 1355
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400054B")]
		internal int ResourceId;
	}
}
