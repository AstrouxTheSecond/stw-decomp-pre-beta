using System;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Provides data for the event that is raised when there is an exception that is not handled in any application domain.</summary>
	// Token: 0x0200014E RID: 334
	[Token(Token = "0x200014E")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	[Serializable]
	public class UnhandledExceptionEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.UnhandledExceptionEventArgs" /> class with the exception object and a common language runtime termination flag.</summary>
		/// <param name="exception">The exception that is not handled.</param>
		/// <param name="isTerminating">
		///   <see langword="true" /> if the runtime is terminating; otherwise, <see langword="false" />.</param>
		// Token: 0x06000D6F RID: 3439 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000D6F")]
		[Address(RVA = "0xFF8960", Offset = "0xFF7D60", VA = "0x10FF8960")]
		public UnhandledExceptionEventArgs(object exception, bool isTerminating)
		{
		}

		/// <summary>Gets the unhandled exception object.</summary>
		/// <returns>The unhandled exception object.</returns>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000D70 RID: 3440 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x1700013A")]
		public object ExceptionObject
		{
			[Token(Token = "0x6000D70")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Indicates whether the common language runtime is terminating.</summary>
		/// <returns>
		///   <see langword="true" /> if the runtime is terminating; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x0000BA90 File Offset: 0x00009C90
		[Token(Token = "0x1700013B")]
		public bool IsTerminating
		{
			[Token(Token = "0x6000D71")]
			[Address(RVA = "0x31F630", Offset = "0x31EA30", VA = "0x1031F630")]
			[Attribute(Name = "ReliabilityContractAttribute", RVA = "0x1B2B0", Offset = "0x1A6B0")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x04000555 RID: 1365
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000555")]
		private object _Exception;

		// Token: 0x04000556 RID: 1366
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000556")]
		private bool _IsTerminating;
	}
}
