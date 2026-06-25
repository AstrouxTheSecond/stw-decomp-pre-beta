using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.ExceptionServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents one or more errors that occur during application execution.</summary>
	// Token: 0x0200008A RID: 138
	[Token(Token = "0x200008A")]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x3BF60", Offset = "0x3B360")]
	[Serializable]
	public class AggregateException : Exception
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.AggregateException" /> class with a system-supplied message that describes the error.</summary>
		// Token: 0x060003EF RID: 1007 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003EF")]
		[Address(RVA = "0x921AD0", Offset = "0x920ED0", VA = "0x10921AD0")]
		public AggregateException()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AggregateException" /> class with references to the inner exceptions that are the cause of this exception.</summary>
		/// <param name="innerExceptions">The exceptions that are the cause of the current exception.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="innerExceptions" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element of <paramref name="innerExceptions" /> is null.</exception>
		// Token: 0x060003F0 RID: 1008 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F0")]
		[Address(RVA = "0x9213C0", Offset = "0x9207C0", VA = "0x109213C0")]
		public AggregateException(IEnumerable<Exception> innerExceptions)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AggregateException" /> class with references to the inner exceptions that are the cause of this exception.</summary>
		/// <param name="innerExceptions">The exceptions that are the cause of the current exception.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="innerExceptions" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element of <paramref name="innerExceptions" /> is null.</exception>
		// Token: 0x060003F1 RID: 1009 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F1")]
		[Address(RVA = "0x9216C0", Offset = "0x920AC0", VA = "0x109216C0")]
		public AggregateException(params Exception[] innerExceptions)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AggregateException" /> class with a specified error message and references to the inner exceptions that are the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerExceptions">The exceptions that are the cause of the current exception.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="innerExceptions" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element of <paramref name="innerExceptions" /> is null.</exception>
		// Token: 0x060003F2 RID: 1010 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F2")]
		[Address(RVA = "0x921B70", Offset = "0x920F70", VA = "0x10921B70")]
		public AggregateException(string message, IEnumerable<Exception> innerExceptions)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AggregateException" /> class with a specified error message and references to the inner exceptions that are the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerExceptions">The exceptions that are the cause of the current exception.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="innerExceptions" /> argument is null.</exception>
		/// <exception cref="T:System.ArgumentException">An element of <paramref name="innerExceptions" /> is null.</exception>
		// Token: 0x060003F3 RID: 1011 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F3")]
		[Address(RVA = "0x9217C0", Offset = "0x920BC0", VA = "0x109217C0")]
		public AggregateException(string message, params Exception[] innerExceptions)
		{
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F4")]
		[Address(RVA = "0x921470", Offset = "0x920870", VA = "0x10921470")]
		private AggregateException(string message, IList<Exception> innerExceptions)
		{
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F5")]
		[Address(RVA = "0x921710", Offset = "0x920B10", VA = "0x10921710")]
		internal AggregateException(IEnumerable<ExceptionDispatchInfo> innerExceptionInfos)
		{
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F6")]
		[Address(RVA = "0x921640", Offset = "0x920A40", VA = "0x10921640")]
		internal AggregateException(string message, IEnumerable<ExceptionDispatchInfo> innerExceptionInfos)
		{
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F7")]
		[Address(RVA = "0x9217D0", Offset = "0x920BD0", VA = "0x109217D0")]
		private AggregateException(string message, IList<ExceptionDispatchInfo> innerExceptionInfos)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AggregateException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> argument is null.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The exception could not be deserialized correctly.</exception>
		// Token: 0x060003F8 RID: 1016 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F8")]
		[Address(RVA = "0x9219A0", Offset = "0x920DA0", VA = "0x109219A0")]
		protected AggregateException(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.AggregateException" /> class with serialized data.</summary>
		/// <param name="info">The object that holds the serialized object data.</param>
		/// <param name="context">The contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> argument is null.</exception>
		// Token: 0x060003F9 RID: 1017 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003F9")]
		[Address(RVA = "0x920F30", Offset = "0x920330", VA = "0x10920F30", Slot = "10")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets a read-only collection of the <see cref="T:System.Exception" /> instances that caused the current exception.</summary>
		/// <returns>A read-only collection of the <see cref="T:System.Exception" /> instances that caused the current exception.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700007A")]
		public ReadOnlyCollection<Exception> InnerExceptions
		{
			[Token(Token = "0x60003FA")]
			[Address(RVA = "0x1DD2D0", Offset = "0x1DC6D0", VA = "0x101DD2D0")]
			get
			{
				return null;
			}
		}

		/// <summary>Invokes a handler on each <see cref="T:System.Exception" /> contained by this <see cref="T:System.AggregateException" />.</summary>
		/// <param name="predicate">The predicate to execute for each exception. The predicate accepts as an argument the <see cref="T:System.Exception" /> to be processed and returns a Boolean to indicate whether the exception was handled.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="predicate" /> argument is null.</exception>
		/// <exception cref="T:System.AggregateException">An exception contained by this <see cref="T:System.AggregateException" /> was not handled.</exception>
		// Token: 0x060003FB RID: 1019 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60003FB")]
		[Address(RVA = "0x921030", Offset = "0x920430", VA = "0x10921030")]
		public void Handle(Func<Exception, bool> predicate)
		{
		}

		/// <summary>Flattens an <see cref="T:System.AggregateException" /> instances into a single, new instance.</summary>
		/// <returns>A new, flattened <see cref="T:System.AggregateException" />.</returns>
		// Token: 0x060003FC RID: 1020 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003FC")]
		[Address(RVA = "0x920DB0", Offset = "0x9201B0", VA = "0x10920DB0")]
		public AggregateException Flatten()
		{
			return null;
		}

		/// <summary>Creates and returns a string representation of the current <see cref="T:System.AggregateException" />.</summary>
		/// <returns>A string representation of the current exception.</returns>
		// Token: 0x060003FD RID: 1021 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60003FD")]
		[Address(RVA = "0x921180", Offset = "0x920580", VA = "0x10921180", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x040001D3 RID: 467
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40001D3")]
		private ReadOnlyCollection<Exception> m_innerExceptions;
	}
}
