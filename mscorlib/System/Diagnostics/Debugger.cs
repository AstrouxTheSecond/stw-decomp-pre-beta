using System;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Enables communication with a debugger. This class cannot be inherited.</summary>
	// Token: 0x020005C6 RID: 1478
	[Token(Token = "0x20005C6")]
	[MonoTODO]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x37000", Offset = "0x36400")]
	[Attribute(Name = "MonoTODOAttribute", RVA = "0x37000", Offset = "0x36400")]
	public sealed class Debugger
	{
		/// <summary>Gets a value that indicates whether a debugger is attached to the process.</summary>
		/// <returns>
		///   <see langword="true" /> if a debugger is attached; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06002B1F RID: 11039 RVA: 0x00016FF8 File Offset: 0x000151F8
		[Token(Token = "0x1700069E")]
		public static bool IsAttached
		{
			[Token(Token = "0x6002B1F")]
			[Address(RVA = "0x423400", Offset = "0x422800", VA = "0x10423400")]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x00017010 File Offset: 0x00015210
		[Token(Token = "0x6002B20")]
		[Address(RVA = "0x4233A0", Offset = "0x4227A0", VA = "0x104233A0")]
		private static bool IsAttached_internal()
		{
			return default(bool);
		}

		/// <summary>Posts a message for the attached debugger.</summary>
		/// <param name="level">A description of the importance of the message.</param>
		/// <param name="category">The category of the message.</param>
		/// <param name="message">The message to show.</param>
		// Token: 0x06002B21 RID: 11041 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B21")]
		[Address(RVA = "0x4233B0", Offset = "0x4227B0", VA = "0x104233B0")]
		public static void Log(int level, string category, string message)
		{
		}

		/// <summary>Notifies a debugger that execution is about to enter a path that involves a cross-thread dependency.</summary>
		// Token: 0x06002B22 RID: 11042 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B22")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		public static void NotifyOfCrossThreadDependency()
		{
		}

		// Token: 0x06002B23 RID: 11043 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6002B23")]
		[Address(RVA = "0x4233D0", Offset = "0x4227D0", VA = "0x104233D0")]
		static Debugger()
		{
		}

		/// <summary>Represents the default category of message with a constant.</summary>
		// Token: 0x0400183F RID: 6207
		[Token(Token = "0x400183F")]
		public static readonly string DefaultCategory;
	}
}
