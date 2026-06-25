using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Xml.Linq
{
	/// <summary>Represents a node that can contain other nodes.</summary>
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000D")]
	public abstract class XContainer : XNode
	{
		/// <summary>Gets the last child node of this node.</summary>
		/// <returns>An <see cref="T:System.Xml.Linq.XNode" /> containing the last child node of the <see cref="T:System.Xml.Linq.XContainer" />.</returns>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700000E")]
		public XNode LastNode
		{
			[Token(Token = "0x6000042")]
			[Address(RVA = "0x10497F0", Offset = "0x1048BF0", VA = "0x110497F0")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns a collection of the child nodes of this element or document, in document order.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerable`1" /> of <see cref="T:System.Xml.Linq.XNode" /> containing the contents of this <see cref="T:System.Xml.Linq.XContainer" />, in document order.</returns>
		// Token: 0x06000043 RID: 67 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000043")]
		[Address(RVA = "0x1049660", Offset = "0x1048A60", VA = "0x11049660")]
		public IEnumerable<XNode> Nodes()
		{
			return null;
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000044")]
		[Address(RVA = "0x1049240", Offset = "0x1048640", VA = "0x11049240")]
		internal static string GetDateTimeString(DateTime value)
		{
			return null;
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000045")]
		[Address(RVA = "0x10492A0", Offset = "0x10486A0", VA = "0x110492A0")]
		internal static string GetStringValue(object value)
		{
			return null;
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000046")]
		[Address(RVA = "0x10496C0", Offset = "0x1048AC0", VA = "0x110496C0")]
		internal void WriteContentTo(XmlWriter writer)
		{
		}

		// Token: 0x0400001A RID: 26
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400001A")]
		internal object content;

		// Token: 0x0200000E RID: 14
		[Token(Token = "0x200000E")]
		[CompilerGenerated]
		private sealed class <Nodes>d__18 : IEnumerable<XNode>, IEnumerable, IEnumerator<XNode>, IDisposable, IEnumerator
		{
			// Token: 0x06000047 RID: 71 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000047")]
			[Address(RVA = "0x436EC0", Offset = "0x4362C0", VA = "0x10436EC0")]
			[DebuggerHidden]
			public <Nodes>d__18(int <>1__state)
			{
			}

			// Token: 0x06000048 RID: 72 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6000048")]
			[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "7")]
			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000049 RID: 73 RVA: 0x000021F0 File Offset: 0x000003F0
			[Token(Token = "0x6000049")]
			[Address(RVA = "0x1048890", Offset = "0x1047C90", VA = "0x11048890", Slot = "8")]
			private bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600004A RID: 74 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x1700000F")]
			XNode IEnumerator<XNode>.Current
			{
				[Token(Token = "0x600004A")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "6")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600004B RID: 75 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x600004B")]
			[Address(RVA = "0x1048A90", Offset = "0x1047E90", VA = "0x11048A90", Slot = "10")]
			[DebuggerHidden]
			void IEnumerator.Reset()
			{
			}

			// Token: 0x17000010 RID: 16
			// (get) Token: 0x0600004C RID: 76 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x17000010")]
			object IEnumerator.Current
			{
				[Token(Token = "0x600004C")]
				[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560", Slot = "9")]
				[DebuggerHidden]
				get
				{
					return null;
				}
			}

			// Token: 0x0600004D RID: 77 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600004D")]
			[Address(RVA = "0x1048A10", Offset = "0x1047E10", VA = "0x11048A10", Slot = "4")]
			[DebuggerHidden]
			IEnumerator<XNode> IEnumerable<XNode>.GetEnumerator()
			{
				return null;
			}

			// Token: 0x0600004E RID: 78 RVA: 0x00002052 File Offset: 0x00000252
			[Token(Token = "0x600004E")]
			[Address(RVA = "0x1048A10", Offset = "0x1047E10", VA = "0x11048A10", Slot = "5")]
			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return null;
			}

			// Token: 0x0400001B RID: 27
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x400001B")]
			private int <>1__state;

			// Token: 0x0400001C RID: 28
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x400001C")]
			private XNode <>2__current;

			// Token: 0x0400001D RID: 29
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x400001D")]
			private int <>l__initialThreadId;

			// Token: 0x0400001E RID: 30
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x400001E")]
			public XContainer <>4__this;

			// Token: 0x0400001F RID: 31
			[FieldOffset(Offset = "0x18")]
			[Token(Token = "0x400001F")]
			private XNode <n>5__1;
		}
	}
}
