using System;
using Cpp2IlInjected;

namespace System.Runtime.ExceptionServices
{
	/// <summary>Represents an exception whose state is captured at a certain point in code.</summary>
	// Token: 0x020004DD RID: 1245
	[Token(Token = "0x20004DD")]
	public sealed class ExceptionDispatchInfo
	{
		// Token: 0x06002646 RID: 9798 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002646")]
		[Address(RVA = "0x691BA0", Offset = "0x690FA0", VA = "0x10691BA0")]
		private ExceptionDispatchInfo(Exception exception)
		{
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06002647 RID: 9799 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700059E")]
		internal object BinaryStackTraceArray
		{
			[Token(Token = "0x6002647")]
			[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates an <see cref="T:System.Runtime.ExceptionServices.ExceptionDispatchInfo" /> object that represents the specified exception at the current point in code.</summary>
		/// <param name="source">The exception whose state is captured, and which is represented by the returned object.</param>
		/// <returns>An object that represents the specified exception at the current point in code.</returns>
		/// <exception cref="T:System.ArgumentException">
		///   <paramref name="source" /> is <see langword="null" />.</exception>
		// Token: 0x06002648 RID: 9800 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002648")]
		[Address(RVA = "0x6919A0", Offset = "0x690DA0", VA = "0x106919A0")]
		public static ExceptionDispatchInfo Capture(Exception source)
		{
			return null;
		}

		/// <summary>Gets the exception that is represented by the current instance.</summary>
		/// <returns>The exception that is represented by the current instance.</returns>
		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06002649 RID: 9801 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700059F")]
		public Exception SourceException
		{
			[Token(Token = "0x6002649")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		/// <summary>Throws the exception that is represented by the current <see cref="T:System.Runtime.ExceptionServices.ExceptionDispatchInfo" /> object, after restoring the state that was saved when the exception was captured.</summary>
		// Token: 0x0600264A RID: 9802 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600264A")]
		[Address(RVA = "0x691B10", Offset = "0x690F10", VA = "0x10691B10")]
		public void Throw()
		{
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600264B")]
		[Address(RVA = "0x691B70", Offset = "0x690F70", VA = "0x10691B70")]
		public static void Throw(Exception source)
		{
		}

		// Token: 0x04001650 RID: 5712
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001650")]
		private Exception m_Exception;

		// Token: 0x04001651 RID: 5713
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001651")]
		private object m_stackTrace;
	}
}
