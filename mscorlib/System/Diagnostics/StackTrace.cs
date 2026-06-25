using System;
using System.Reflection;
using System.Text;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Represents a stack trace, which is an ordered collection of one or more stack frames.</summary>
	// Token: 0x020005C8 RID: 1480
	[Token(Token = "0x20005C8")]
	[MonoTODO]
	[Attribute(Name = "MonoTODOAttribute", RVA = "0x37110", Offset = "0x36510")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x37110", Offset = "0x36510")]
	[Serializable]
	public class StackTrace
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackTrace" /> class from the caller's frame.</summary>
		// Token: 0x06002B31 RID: 11057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B31")]
		[Address(RVA = "0x436930", Offset = "0x435D30", VA = "0x10436930")]
		public StackTrace()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackTrace" /> class from the caller's frame, optionally capturing source information.</summary>
		/// <param name="fNeedFileInfo">
		///   <see langword="true" /> to capture the file name, line number, and column number; otherwise, <see langword="false" />.</param>
		// Token: 0x06002B32 RID: 11058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B32")]
		[Address(RVA = "0x436970", Offset = "0x435D70", VA = "0x10436970")]
		public StackTrace(bool fNeedFileInfo)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackTrace" /> class from the caller's frame, skipping the specified number of frames and optionally capturing source information.</summary>
		/// <param name="skipFrames">The number of frames up the stack from which to start the trace.</param>
		/// <param name="fNeedFileInfo">
		///   <see langword="true" /> to capture the file name, line number, and column number; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="skipFrames" /> parameter is negative.</exception>
		// Token: 0x06002B33 RID: 11059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B33")]
		[Address(RVA = "0x436950", Offset = "0x435D50", VA = "0x10436950")]
		public StackTrace(int skipFrames, bool fNeedFileInfo)
		{
		}

		// Token: 0x06002B34 RID: 11060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B34")]
		[Address(RVA = "0x4369E0", Offset = "0x435DE0", VA = "0x104369E0")]
		private void init_frames(int skipFrames, bool fNeedFileInfo)
		{
		}

		// Token: 0x06002B35 RID: 11061 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B35")]
		[Address(RVA = "0x4369C0", Offset = "0x435DC0", VA = "0x104369C0")]
		private static StackFrame[] get_trace(Exception e, int skipFrames, bool fNeedFileInfo)
		{
			return null;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackTrace" /> class, using the provided exception object and optionally capturing source information.</summary>
		/// <param name="e">The exception object from which to construct the stack trace. </param>
		/// <param name="fNeedFileInfo">
		///   <see langword="true" /> to capture the file name, line number, and column number; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The parameter <paramref name="e" /> is <see langword="null" />.</exception>
		// Token: 0x06002B36 RID: 11062 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B36")]
		[Address(RVA = "0x4367F0", Offset = "0x435BF0", VA = "0x104367F0")]
		public StackTrace(Exception e, bool fNeedFileInfo)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackTrace" /> class using the provided exception object, skipping the specified number of frames and optionally capturing source information.</summary>
		/// <param name="e">The exception object from which to construct the stack trace.</param>
		/// <param name="skipFrames">The number of frames up the stack from which to start the trace.</param>
		/// <param name="fNeedFileInfo">
		///   <see langword="true" /> to capture the file name, line number, and column number; otherwise, <see langword="false" />.</param>
		/// <exception cref="T:System.ArgumentNullException">The parameter <paramref name="e" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The <paramref name="skipFrames" /> parameter is negative.</exception>
		// Token: 0x06002B37 RID: 11063 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B37")]
		[Address(RVA = "0x436870", Offset = "0x435C70", VA = "0x10436870")]
		public StackTrace(Exception e, int skipFrames, bool fNeedFileInfo)
		{
		}

		/// <summary>Gets the number of frames in the stack trace.</summary>
		/// <returns>The number of frames in the stack trace.</returns>
		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06002B38 RID: 11064 RVA: 0x000170B8 File Offset: 0x000152B8
		[Token(Token = "0x1700069F")]
		public virtual int FrameCount
		{
			[Token(Token = "0x6002B38")]
			[Address(RVA = "0x4369A0", Offset = "0x435DA0", VA = "0x104369A0", Slot = "4")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the specified stack frame.</summary>
		/// <param name="index">The index of the stack frame requested.</param>
		/// <returns>The specified stack frame.</returns>
		// Token: 0x06002B39 RID: 11065 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B39")]
		[Address(RVA = "0x436310", Offset = "0x435710", VA = "0x10436310", Slot = "5")]
		public virtual StackFrame GetFrame(int index)
		{
			return null;
		}

		// Token: 0x06002B3A RID: 11066 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B3A")]
		[Address(RVA = "0x436250", Offset = "0x435650", VA = "0x10436250")]
		private static string GetAotId()
		{
			return null;
		}

		// Token: 0x06002B3B RID: 11067 RVA: 0x000170D0 File Offset: 0x000152D0
		[Token(Token = "0x6002B3B")]
		[Address(RVA = "0x435EC0", Offset = "0x4352C0", VA = "0x10435EC0")]
		private bool AddFrames(StringBuilder sb)
		{
			return default(bool);
		}

		// Token: 0x06002B3C RID: 11068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B3C")]
		[Address(RVA = "0x436370", Offset = "0x435770", VA = "0x10436370")]
		internal void GetFullNameForStackTrace(StringBuilder sb, MethodBase mi)
		{
		}

		/// <summary>Builds a readable representation of the stack trace.</summary>
		/// <returns>A readable representation of the stack trace.</returns>
		// Token: 0x06002B3D RID: 11069 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B3D")]
		[Address(RVA = "0x4366F0", Offset = "0x435AF0", VA = "0x104366F0", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B3E")]
		[Address(RVA = "0x3DD2E0", Offset = "0x3DC6E0", VA = "0x103DD2E0")]
		internal string ToString(StackTrace.TraceFormat traceFormat)
		{
			return null;
		}

		/// <summary>Defines the default for the number of methods to omit from the stack trace. This field is constant.</summary>
		// Token: 0x0400184A RID: 6218
		[Token(Token = "0x400184A")]
		public const int METHODS_TO_SKIP = 0;

		// Token: 0x0400184B RID: 6219
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400184B")]
		private StackFrame[] frames;

		// Token: 0x0400184C RID: 6220
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400184C")]
		private readonly StackTrace[] captured_traces;

		// Token: 0x0400184D RID: 6221
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400184D")]
		private bool debug_info;

		// Token: 0x0400184E RID: 6222
		[Token(Token = "0x400184E")]
		private static bool isAotidSet;

		// Token: 0x0400184F RID: 6223
		[Token(Token = "0x400184F")]
		private static string aotid;

		// Token: 0x020005C9 RID: 1481
		[Token(Token = "0x20005C9")]
		internal enum TraceFormat
		{
			// Token: 0x04001851 RID: 6225
			[Token(Token = "0x4001851")]
			Normal,
			// Token: 0x04001852 RID: 6226
			[Token(Token = "0x4001852")]
			TrailingNewLine,
			// Token: 0x04001853 RID: 6227
			[Token(Token = "0x4001853")]
			NoResourceLookup
		}
	}
}
