using System;
using System.Collections;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Cpp2IlInjected;

namespace System
{
	/// <summary>Represents errors that occur during application execution.</summary>
	// Token: 0x020000DF RID: 223
	[Token(Token = "0x20000DF")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x45E20", Offset = "0x45220")]
	[ComDefaultInterface(typeof(_Exception))]
	[Attribute(Name = "ClassInterfaceAttribute", RVA = "0x45E20", Offset = "0x45220")]
	[Serializable]
	[StructLayout(0)]
	public class Exception : ISerializable, _Exception
	{
		// Token: 0x06000808 RID: 2056 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000808")]
		[Address(RVA = "0x3DF940", Offset = "0x3DED40", VA = "0x103DF940")]
		private void Init()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class.</summary>
		// Token: 0x06000809 RID: 2057 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000809")]
		[Address(RVA = "0x3DFEA0", Offset = "0x3DF2A0", VA = "0x103DFEA0")]
		public Exception()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class with a specified error message.</summary>
		/// <param name="message">The message that describes the error.</param>
		// Token: 0x0600080A RID: 2058 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600080A")]
		[Address(RVA = "0x3DFEF0", Offset = "0x3DF2F0", VA = "0x103DFEF0")]
		public Exception(string message)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class with a specified error message and a reference to the inner exception that is the cause of this exception.</summary>
		/// <param name="message">The error message that explains the reason for the exception.</param>
		/// <param name="innerException">The exception that is the cause of the current exception, or a null reference (<see langword="Nothing" /> in Visual Basic) if no inner exception is specified.</param>
		// Token: 0x0600080B RID: 2059 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600080B")]
		[Address(RVA = "0x3DFEC0", Offset = "0x3DF2C0", VA = "0x103DFEC0")]
		public Exception(string message, Exception innerException)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Exception" /> class with serialized data.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="info" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.Runtime.Serialization.SerializationException">The class name is <see langword="null" /> or <see cref="P:System.Exception.HResult" /> is zero (0).</exception>
		// Token: 0x0600080C RID: 2060 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600080C")]
		[Address(RVA = "0x3DFF20", Offset = "0x3DF320", VA = "0x103DFF20")]
		protected Exception(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets a message that describes the current exception.</summary>
		/// <returns>The error message that explains the reason for the exception, or an empty string ("").</returns>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600080D RID: 2061 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000B3")]
		public virtual string Message
		{
			[Token(Token = "0x600080D")]
			[Address(RVA = "0x3E01F0", Offset = "0x3DF5F0", VA = "0x103E01F0", Slot = "5")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a collection of key/value pairs that provide additional user-defined information about the exception.</summary>
		/// <returns>An object that implements the <see cref="T:System.Collections.IDictionary" /> interface and contains a collection of user-defined key/value pairs. The default is an empty collection.</returns>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600080E RID: 2062 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000B4")]
		public virtual IDictionary Data
		{
			[Token(Token = "0x600080E")]
			[Address(RVA = "0x3E0180", Offset = "0x3DF580", VA = "0x103E0180", Slot = "6")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x000077D0 File Offset: 0x000059D0
		[Token(Token = "0x600080F")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0")]
		private static bool IsImmutableAgileException(Exception e)
		{
			return default(bool);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000810")]
		[Address(RVA = "0x3DF500", Offset = "0x3DE900", VA = "0x103DF500")]
		private string GetClassName()
		{
			return null;
		}

		/// <summary>Gets the <see cref="T:System.Exception" /> instance that caused the current exception.</summary>
		/// <returns>An object that describes the error that caused the current exception. The <see cref="P:System.Exception.InnerException" /> property returns the same value as was passed into the <see cref="M:System.Exception.#ctor(System.String,System.Exception)" /> constructor, or <see langword="null" /> if the inner exception value was not supplied to the constructor. This property is read-only.</returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000811 RID: 2065 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000B5")]
		public Exception InnerException
		{
			[Token(Token = "0x6000811")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570", Slot = "7")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a string representation of the immediate frames on the call stack.</summary>
		/// <returns>A string that describes the immediate frames of the call stack.</returns>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000B6")]
		public virtual string StackTrace
		{
			[Token(Token = "0x6000812")]
			[Address(RVA = "0x3E03E0", Offset = "0x3DF7E0", VA = "0x103E03E0", Slot = "8")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000813")]
		[Address(RVA = "0x3DF8A0", Offset = "0x3DECA0", VA = "0x103DF8A0")]
		private string GetStackTrace(bool needFileInfo)
		{
			return null;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000814")]
		[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
		[FriendAccessAllowed]
		internal void SetErrorCode(int hr)
		{
		}

		/// <summary>Gets or sets the name of the application or the object that causes the error.</summary>
		/// <returns>The name of the application or the object that causes the error.</returns>
		/// <exception cref="T:System.ArgumentException">The object must be a runtime <see cref="N:System.Reflection" /> object.</exception>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000815 RID: 2069 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x170000B7")]
		public virtual string Source
		{
			[Token(Token = "0x6000815")]
			[Address(RVA = "0x3E02C0", Offset = "0x3DF6C0", VA = "0x103E02C0", Slot = "9")]
			get
			{
				return null;
			}
		}

		/// <summary>Creates and returns a string representation of the current exception.</summary>
		/// <returns>A string representation of the current exception.</returns>
		// Token: 0x06000816 RID: 2070 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000816")]
		[Address(RVA = "0x3DFE30", Offset = "0x3DF230", VA = "0x103DFE30", Slot = "3")]
		public override string ToString()
		{
			return null;
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000817")]
		[Address(RVA = "0x3DFAB0", Offset = "0x3DEEB0", VA = "0x103DFAB0")]
		private string ToString(bool needFileLineInfo, bool needMessage)
		{
			return null;
		}

		/// <summary>When overridden in a derived class, sets the <see cref="T:System.Runtime.Serialization.SerializationInfo" /> with information about the exception.</summary>
		/// <param name="info">The <see cref="T:System.Runtime.Serialization.SerializationInfo" /> that holds the serialized object data about the exception being thrown.</param>
		/// <param name="context">The <see cref="T:System.Runtime.Serialization.StreamingContext" /> that contains contextual information about the source or destination.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="info" /> parameter is a null reference (<see langword="Nothing" /> in Visual Basic).</exception>
		// Token: 0x06000818 RID: 2072 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000818")]
		[Address(RVA = "0x3DF580", Offset = "0x3DE980", VA = "0x103DF580", Slot = "10")]
		public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000819")]
		[Address(RVA = "0x3DF9B0", Offset = "0x3DEDB0", VA = "0x103DF9B0")]
		[OnDeserialized]
		private void OnDeserialized(StreamingContext context)
		{
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600081A")]
		[Address(RVA = "0x3DFAA0", Offset = "0x3DEEA0", VA = "0x103DFAA0")]
		private string StripFileInfo(string stackTrace, bool isRemoteStackTrace)
		{
			return null;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600081B")]
		[Address(RVA = "0x3DFA30", Offset = "0x3DEE30", VA = "0x103DFA30")]
		internal void RestoreExceptionDispatchInfo(ExceptionDispatchInfo exceptionDispatchInfo)
		{
		}

		/// <summary>Gets or sets HRESULT, a coded numerical value that is assigned to a specific exception.</summary>
		/// <returns>The HRESULT value.</returns>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x000077E8 File Offset: 0x000059E8
		// (set) Token: 0x0600081D RID: 2077 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000B8")]
		public int HResult
		{
			[Token(Token = "0x600081C")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return 0;
			}
			[Token(Token = "0x600081D")]
			[Address(RVA = "0x2799B0", Offset = "0x278DB0", VA = "0x102799B0")]
			protected set
			{
			}
		}

		/// <summary>Gets the runtime type of the current instance.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the exact runtime type of the current instance.</returns>
		// Token: 0x0600081E RID: 2078 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600081E")]
		[Address(RVA = "0x3DF930", Offset = "0x3DED30", VA = "0x103DF930", Slot = "11")]
		public new Type GetType()
		{
			return null;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600081F")]
		[Address(RVA = "0x3DF540", Offset = "0x3DE940", VA = "0x103DF540")]
		internal static string GetMessageFromNativeResources(Exception.ExceptionMessageKind kind)
		{
			return null;
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6000820")]
		[Address(RVA = "0x3DF420", Offset = "0x3DE820", VA = "0x103DF420")]
		internal Exception FixRemotingException()
		{
			return null;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000821")]
		[Address(RVA = "0x3DFA20", Offset = "0x3DEE20", VA = "0x103DFA20")]
		internal static void ReportUnhandledException(Exception exception)
		{
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000822")]
		[Address(RVA = "0x3DFE50", Offset = "0x3DF250", VA = "0x103DFE50")]
		static Exception()
		{
		}

		// Token: 0x04000345 RID: 837
		[Token(Token = "0x4000345")]
		[OptionalField]
		private static object s_EDILock;

		// Token: 0x04000346 RID: 838
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000346")]
		private string _className;

		// Token: 0x04000347 RID: 839
		[Cpp2IlInjected.FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000347")]
		internal string _message;

		// Token: 0x04000348 RID: 840
		[Cpp2IlInjected.FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000348")]
		private IDictionary _data;

		// Token: 0x04000349 RID: 841
		[Cpp2IlInjected.FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000349")]
		private Exception _innerException;

		// Token: 0x0400034A RID: 842
		[Cpp2IlInjected.FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400034A")]
		private string _helpURL;

		// Token: 0x0400034B RID: 843
		[Cpp2IlInjected.FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400034B")]
		private object _stackTrace;

		// Token: 0x0400034C RID: 844
		[Cpp2IlInjected.FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400034C")]
		private string _stackTraceString;

		// Token: 0x0400034D RID: 845
		[Cpp2IlInjected.FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400034D")]
		private string _remoteStackTraceString;

		// Token: 0x0400034E RID: 846
		[Cpp2IlInjected.FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400034E")]
		private int _remoteStackIndex;

		// Token: 0x0400034F RID: 847
		[Cpp2IlInjected.FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400034F")]
		private object _dynamicMethods;

		// Token: 0x04000350 RID: 848
		[Cpp2IlInjected.FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000350")]
		internal int _HResult;

		// Token: 0x04000351 RID: 849
		[Cpp2IlInjected.FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000351")]
		private string _source;

		// Token: 0x04000352 RID: 850
		[Cpp2IlInjected.FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000352")]
		[OptionalField]
		private SafeSerializationManager _safeSerializationManager;

		// Token: 0x04000353 RID: 851
		[Cpp2IlInjected.FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000353")]
		internal StackTrace[] captured_traces;

		// Token: 0x04000354 RID: 852
		[Cpp2IlInjected.FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000354")]
		private IntPtr[] native_trace_ips;

		// Token: 0x04000355 RID: 853
		[Token(Token = "0x4000355")]
		private const int _COMPlusExceptionCode = -532462766;

		// Token: 0x020000E0 RID: 224
		[Token(Token = "0x20000E0")]
		internal enum ExceptionMessageKind
		{
			// Token: 0x04000357 RID: 855
			[Token(Token = "0x4000357")]
			ThreadAbort = 1,
			// Token: 0x04000358 RID: 856
			[Token(Token = "0x4000358")]
			ThreadInterrupted,
			// Token: 0x04000359 RID: 857
			[Token(Token = "0x4000359")]
			OutOfMemory
		}
	}
}
