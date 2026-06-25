using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Cpp2IlInjected;

namespace System.Diagnostics
{
	/// <summary>Provides information about a <see cref="T:System.Diagnostics.StackFrame" />, which represents a function call on the call stack for the current thread.</summary>
	// Token: 0x020005C7 RID: 1479
	[Token(Token = "0x20005C7")]
	[MonoTODO]
	[Attribute(Name = "MonoTODOAttribute", RVA = "0x37040", Offset = "0x36440")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x37040", Offset = "0x36440")]
	[Serializable]
	[StructLayout(0)]
	public class StackFrame
	{
		// Token: 0x06002B24 RID: 11044 RVA: 0x00017028 File Offset: 0x00015228
		[Token(Token = "0x6002B24")]
		[Address(RVA = "0x435E90", Offset = "0x435290", VA = "0x10435E90")]
		private static bool get_frame_info(int skip, bool needFileInfo, out MethodBase method, out int iloffset, out int native_offset, out string file, out int line, out int column)
		{
			return default(bool);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackFrame" /> class.</summary>
		// Token: 0x06002B25 RID: 11045 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B25")]
		[Address(RVA = "0x435DF0", Offset = "0x4351F0", VA = "0x10435DF0")]
		public StackFrame()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Diagnostics.StackFrame" /> class that corresponds to a frame above the current stack frame, optionally capturing source information.</summary>
		/// <param name="skipFrames">The number of frames up the stack to skip.</param>
		/// <param name="fNeedFileInfo">
		///   <see langword="true" /> to capture the file name, line number, and column number of the stack frame; otherwise, <see langword="false" />.</param>
		// Token: 0x06002B26 RID: 11046 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002B26")]
		[Address(RVA = "0x435E40", Offset = "0x435240", VA = "0x10435E40")]
		public StackFrame(int skipFrames, bool fNeedFileInfo)
		{
		}

		/// <summary>Gets the line number in the file that contains the code that is executing. This information is typically extracted from the debugging symbols for the executable.</summary>
		/// <returns>The file line number, or 0 (zero) if the file line number cannot be determined.</returns>
		// Token: 0x06002B27 RID: 11047 RVA: 0x00017040 File Offset: 0x00015240
		[Token(Token = "0x6002B27")]
		[Address(RVA = "0x1A90D0", Offset = "0x1A84D0", VA = "0x101A90D0", Slot = "4")]
		public virtual int GetFileLineNumber()
		{
			return 0;
		}

		/// <summary>Gets the file name that contains the code that is executing. This information is typically extracted from the debugging symbols for the executable.</summary>
		/// <returns>The file name, or <see langword="null" /> if the file name cannot be determined.</returns>
		// Token: 0x06002B28 RID: 11048 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B28")]
		[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270", Slot = "5")]
		public virtual string GetFileName()
		{
			return null;
		}

		// Token: 0x06002B29 RID: 11049 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B29")]
		[Address(RVA = "0x435B90", Offset = "0x434F90", VA = "0x10435B90")]
		internal string GetSecureFileName()
		{
			return null;
		}

		/// <summary>Gets the offset from the start of the Microsoft intermediate language (MSIL) code for the method that is executing. This offset might be an approximation depending on whether or not the just-in-time (JIT) compiler is generating debugging code. The generation of this debugging information is controlled by the <see cref="T:System.Diagnostics.DebuggableAttribute" />.</summary>
		/// <returns>The offset from the start of the MSIL code for the method that is executing.</returns>
		// Token: 0x06002B2A RID: 11050 RVA: 0x00017058 File Offset: 0x00015258
		[Token(Token = "0x6002B2A")]
		[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
		public virtual int GetILOffset()
		{
			return 0;
		}

		/// <summary>Gets the method in which the frame is executing.</summary>
		/// <returns>The method in which the frame is executing.</returns>
		// Token: 0x06002B2B RID: 11051 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B2B")]
		[Address(RVA = "0x1A9B00", Offset = "0x1A8F00", VA = "0x101A9B00", Slot = "7")]
		public virtual MethodBase GetMethod()
		{
			return null;
		}

		/// <summary>Gets the offset from the start of the native just-in-time (JIT)-compiled code for the method that is being executed. The generation of this debugging information is controlled by the <see cref="T:System.Diagnostics.DebuggableAttribute" /> class.</summary>
		/// <returns>The offset from the start of the JIT-compiled code for the method that is being executed.</returns>
		// Token: 0x06002B2C RID: 11052 RVA: 0x00017070 File Offset: 0x00015270
		[Token(Token = "0x6002B2C")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "8")]
		public virtual int GetNativeOffset()
		{
			return 0;
		}

		// Token: 0x06002B2D RID: 11053 RVA: 0x00017088 File Offset: 0x00015288
		[Token(Token = "0x6002B2D")]
		[Address(RVA = "0x368E60", Offset = "0x368260", VA = "0x10368E60")]
		internal long GetMethodAddress()
		{
			return 0L;
		}

		// Token: 0x06002B2E RID: 11054 RVA: 0x000170A0 File Offset: 0x000152A0
		[Token(Token = "0x6002B2E")]
		[Address(RVA = "0x1A9B10", Offset = "0x1A8F10", VA = "0x101A9B10")]
		internal uint GetMethodIndex()
		{
			return 0U;
		}

		// Token: 0x06002B2F RID: 11055 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B2F")]
		[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
		internal string GetInternalMethodName()
		{
			return null;
		}

		/// <summary>Builds a readable representation of the stack trace.</summary>
		/// <returns>A readable representation of the stack trace.</returns>
		// Token: 0x06002B30 RID: 11056 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002B30")]
		[Address(RVA = "0x435C70", Offset = "0x435070", VA = "0x10435C70", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		/// <summary>Defines the value that is returned from the <see cref="M:System.Diagnostics.StackFrame.GetNativeOffset" /> or <see cref="M:System.Diagnostics.StackFrame.GetILOffset" /> method when the native or Microsoft intermediate language (MSIL) offset is unknown. This field is constant.</summary>
		// Token: 0x04001840 RID: 6208
		[Token(Token = "0x4001840")]
		public const int OFFSET_UNKNOWN = -1;

		// Token: 0x04001841 RID: 6209
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001841")]
		private int ilOffset;

		// Token: 0x04001842 RID: 6210
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001842")]
		private int nativeOffset;

		// Token: 0x04001843 RID: 6211
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001843")]
		private long methodAddress;

		// Token: 0x04001844 RID: 6212
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4001844")]
		private uint methodIndex;

		// Token: 0x04001845 RID: 6213
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4001845")]
		private MethodBase methodBase;

		// Token: 0x04001846 RID: 6214
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4001846")]
		private string fileName;

		// Token: 0x04001847 RID: 6215
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4001847")]
		private int lineNumber;

		// Token: 0x04001848 RID: 6216
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4001848")]
		private int columnNumber;

		// Token: 0x04001849 RID: 6217
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4001849")]
		private string internalMethodName;
	}
}
