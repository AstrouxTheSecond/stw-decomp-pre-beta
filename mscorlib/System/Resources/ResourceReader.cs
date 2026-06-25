using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using Cpp2IlInjected;

namespace System.Resources
{
	/// <summary>Enumerates the resources in a binary resources (.resources) file by reading sequential resource name/value pairs.</summary>
	// Token: 0x020001F3 RID: 499
	[Token(Token = "0x20001F3")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public sealed class ResourceReader : IResourceReader, IEnumerable, IDisposable
	{
		// Token: 0x0600126F RID: 4719 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600126F")]
		[Address(RVA = "0x69C9B0", Offset = "0x69BDB0", VA = "0x1069C9B0")]
		internal ResourceReader(Stream stream, Dictionary<string, ResourceLocator> resCache)
		{
		}

		/// <summary>Releases all operating system resources associated with this <see cref="T:System.Resources.ResourceReader" /> object.</summary>
		// Token: 0x06001270 RID: 4720 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001270")]
		[Address(RVA = "0x699A90", Offset = "0x698E90", VA = "0x10699A90", Slot = "4")]
		public void Close()
		{
		}

		/// <summary>Releases all resources used by the current instance of the <see cref="T:System.Resources.ResourceReader" /> class.</summary>
		// Token: 0x06001271 RID: 4721 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001271")]
		[Address(RVA = "0x69A030", Offset = "0x699430", VA = "0x1069A030", Slot = "7")]
		public void Dispose()
		{
		}

		// Token: 0x06001272 RID: 4722 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001272")]
		[Address(RVA = "0x699FC0", Offset = "0x6993C0", VA = "0x10699FC0")]
		private void Dispose(bool disposing)
		{
		}

		// Token: 0x06001273 RID: 4723 RVA: 0x0000E4C0 File Offset: 0x0000C6C0
		[Token(Token = "0x6001273")]
		[Address(RVA = "0x69B340", Offset = "0x69A740", VA = "0x1069B340")]
		internal unsafe static int ReadUnalignedI4(int* p)
		{
			return 0;
		}

		// Token: 0x06001274 RID: 4724 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001274")]
		[Address(RVA = "0x69B370", Offset = "0x69A770", VA = "0x1069B370")]
		private void SkipString()
		{
		}

		// Token: 0x06001275 RID: 4725 RVA: 0x0000E4D8 File Offset: 0x0000C6D8
		[Token(Token = "0x6001275")]
		[Address(RVA = "0x69A8E0", Offset = "0x699CE0", VA = "0x1069A8E0")]
		private int GetNameHash(int index)
		{
			return 0;
		}

		// Token: 0x06001276 RID: 4726 RVA: 0x0000E4F0 File Offset: 0x0000C6F0
		[Token(Token = "0x6001276")]
		[Address(RVA = "0x69A940", Offset = "0x699D40", VA = "0x1069A940")]
		private int GetNamePosition(int index)
		{
			return 0;
		}

		/// <summary>Returns an enumerator for this <see cref="T:System.Resources.ResourceReader" /> object.</summary>
		/// <returns>An enumerator for this <see cref="T:System.Resources.ResourceReader" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">The reader has already been closed and cannot be accessed.</exception>
		// Token: 0x06001277 RID: 4727 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001277")]
		[Address(RVA = "0x69A850", Offset = "0x699C50", VA = "0x1069A850", Slot = "6")]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		/// <summary>Returns an enumerator for this <see cref="T:System.Resources.ResourceReader" /> object.</summary>
		/// <returns>An enumerator for this <see cref="T:System.Resources.ResourceReader" /> object.</returns>
		/// <exception cref="T:System.InvalidOperationException">The reader has been closed or disposed, and cannot be accessed.</exception>
		// Token: 0x06001278 RID: 4728 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001278")]
		[Address(RVA = "0x69A850", Offset = "0x699C50", VA = "0x1069A850", Slot = "5")]
		public IDictionaryEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x06001279 RID: 4729 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001279")]
		[Address(RVA = "0x69A7F0", Offset = "0x699BF0", VA = "0x1069A7F0")]
		internal ResourceReader.ResourceEnumerator GetEnumeratorInternal()
		{
			return null;
		}

		// Token: 0x0600127A RID: 4730 RVA: 0x0000E508 File Offset: 0x0000C708
		[Token(Token = "0x600127A")]
		[Address(RVA = "0x69A040", Offset = "0x699440", VA = "0x1069A040")]
		internal int FindPosForResource(string name)
		{
			return 0;
		}

		// Token: 0x0600127B RID: 4731 RVA: 0x0000E520 File Offset: 0x0000C720
		[Token(Token = "0x600127B")]
		[Address(RVA = "0x699AF0", Offset = "0x698EF0", VA = "0x10699AF0")]
		private bool CompareStringEqualsName(string name)
		{
			return default(bool);
		}

		// Token: 0x0600127C RID: 4732 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600127C")]
		[Address(RVA = "0x6993E0", Offset = "0x6987E0", VA = "0x106993E0")]
		private string AllocateStringForNameIndex(int index, out int dataOffset)
		{
			return null;
		}

		// Token: 0x0600127D RID: 4733 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600127D")]
		[Address(RVA = "0x69AA60", Offset = "0x699E60", VA = "0x1069AA60")]
		private object GetValueForNameIndex(int index)
		{
			return null;
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600127E")]
		[Address(RVA = "0x69AFC0", Offset = "0x69A3C0", VA = "0x1069AFC0")]
		internal string LoadString(int pos)
		{
			return null;
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x600127F")]
		[Address(RVA = "0x69AF00", Offset = "0x69A300", VA = "0x1069AF00")]
		internal object LoadObject(int pos)
		{
			return null;
		}

		// Token: 0x06001280 RID: 4736 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001280")]
		[Address(RVA = "0x69AF40", Offset = "0x69A340", VA = "0x1069AF40")]
		internal object LoadObject(int pos, out ResourceTypeCode typeCode)
		{
			return null;
		}

		// Token: 0x06001281 RID: 4737 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001281")]
		[Address(RVA = "0x69ACE0", Offset = "0x69A0E0", VA = "0x1069ACE0")]
		internal object LoadObjectV1(int pos)
		{
			return null;
		}

		// Token: 0x06001282 RID: 4738 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001282")]
		[Address(RVA = "0x69B430", Offset = "0x69A830", VA = "0x1069B430")]
		private object _LoadObjectV1(int pos)
		{
			return null;
		}

		// Token: 0x06001283 RID: 4739 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001283")]
		[Address(RVA = "0x69ADF0", Offset = "0x69A1F0", VA = "0x1069ADF0")]
		internal object LoadObjectV2(int pos, out ResourceTypeCode typeCode)
		{
			return null;
		}

		// Token: 0x06001284 RID: 4740 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001284")]
		[Address(RVA = "0x69BBA0", Offset = "0x69AFA0", VA = "0x1069BBA0")]
		private object _LoadObjectV2(int pos, out ResourceTypeCode typeCode)
		{
			return null;
		}

		// Token: 0x06001285 RID: 4741 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001285")]
		[Address(RVA = "0x699E60", Offset = "0x699260", VA = "0x10699E60")]
		private object DeserializeObject(int typeIndex)
		{
			return null;
		}

		// Token: 0x06001286 RID: 4742 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001286")]
		[Address(RVA = "0x69B200", Offset = "0x69A600", VA = "0x1069B200")]
		private void ReadResources()
		{
		}

		// Token: 0x06001287 RID: 4743 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001287")]
		[Address(RVA = "0x69C2B0", Offset = "0x69B6B0", VA = "0x1069C2B0")]
		private void _ReadResources()
		{
		}

		// Token: 0x06001288 RID: 4744 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001288")]
		[Address(RVA = "0x69A460", Offset = "0x699860", VA = "0x1069A460")]
		private RuntimeType FindType(int typeIndex)
		{
			return null;
		}

		// Token: 0x040009B1 RID: 2481
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40009B1")]
		private BinaryReader _store;

		// Token: 0x040009B2 RID: 2482
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40009B2")]
		internal Dictionary<string, ResourceLocator> _resCache;

		// Token: 0x040009B3 RID: 2483
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40009B3")]
		private long _nameSectionOffset;

		// Token: 0x040009B4 RID: 2484
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40009B4")]
		private long _dataSectionOffset;

		// Token: 0x040009B5 RID: 2485
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40009B5")]
		private int[] _nameHashes;

		// Token: 0x040009B6 RID: 2486
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40009B6")]
		private unsafe int* _nameHashesPtr;

		// Token: 0x040009B7 RID: 2487
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40009B7")]
		private int[] _namePositions;

		// Token: 0x040009B8 RID: 2488
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40009B8")]
		private unsafe int* _namePositionsPtr;

		// Token: 0x040009B9 RID: 2489
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40009B9")]
		private RuntimeType[] _typeTable;

		// Token: 0x040009BA RID: 2490
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40009BA")]
		private int[] _typeNamePositions;

		// Token: 0x040009BB RID: 2491
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40009BB")]
		private BinaryFormatter _objFormatter;

		// Token: 0x040009BC RID: 2492
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40009BC")]
		private int _numResources;

		// Token: 0x040009BD RID: 2493
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40009BD")]
		private UnmanagedMemoryStream _ums;

		// Token: 0x040009BE RID: 2494
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x40009BE")]
		private int _version;

		// Token: 0x020001F4 RID: 500
		[Token(Token = "0x20001F4")]
		internal sealed class ResourceEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x06001289 RID: 4745 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001289")]
			[Address(RVA = "0x696960", Offset = "0x695D60", VA = "0x10696960")]
			internal ResourceEnumerator(ResourceReader reader)
			{
			}

			// Token: 0x0600128A RID: 4746 RVA: 0x0000E538 File Offset: 0x0000C738
			[Token(Token = "0x600128A")]
			[Address(RVA = "0x696890", Offset = "0x695C90", VA = "0x10696890", Slot = "7")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x170001D6 RID: 470
			// (get) Token: 0x0600128B RID: 4747 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001D6")]
			public object Key
			{
				[Token(Token = "0x600128B")]
				[Address(RVA = "0x696CF0", Offset = "0x6960F0", VA = "0x10696CF0", Slot = "4")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001D7 RID: 471
			// (get) Token: 0x0600128C RID: 4748 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001D7")]
			public object Current
			{
				[Token(Token = "0x600128C")]
				[Address(RVA = "0x696990", Offset = "0x695D90", VA = "0x10696990", Slot = "8")]
				get
				{
					return null;
				}
			}

			// Token: 0x170001D8 RID: 472
			// (get) Token: 0x0600128D RID: 4749 RVA: 0x0000E550 File Offset: 0x0000C750
			[Token(Token = "0x170001D8")]
			internal int DataPosition
			{
				[Token(Token = "0x600128D")]
				[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
				get
				{
					return 0;
				}
			}

			// Token: 0x170001D9 RID: 473
			// (get) Token: 0x0600128E RID: 4750 RVA: 0x0000E568 File Offset: 0x0000C768
			[Token(Token = "0x170001D9")]
			public DictionaryEntry Entry
			{
				[Token(Token = "0x600128E")]
				[Address(RVA = "0x6969E0", Offset = "0x695DE0", VA = "0x106969E0", Slot = "6")]
				get
				{
					return default(DictionaryEntry);
				}
			}

			// Token: 0x170001DA RID: 474
			// (get) Token: 0x0600128F RID: 4751 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x170001DA")]
			public object Value
			{
				[Token(Token = "0x600128F")]
				[Address(RVA = "0x696DF0", Offset = "0x6961F0", VA = "0x10696DF0", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x06001290 RID: 4752 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001290")]
			[Address(RVA = "0x6968E0", Offset = "0x695CE0", VA = "0x106968E0", Slot = "9")]
			public void Reset()
			{
			}

			// Token: 0x040009BF RID: 2495
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x40009BF")]
			private ResourceReader _reader;

			// Token: 0x040009C0 RID: 2496
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x40009C0")]
			private bool _currentIsValid;

			// Token: 0x040009C1 RID: 2497
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x40009C1")]
			private int _currentName;

			// Token: 0x040009C2 RID: 2498
			[FieldOffset(Offset = "0x14")]
			[Token(Token = "0x40009C2")]
			private int _dataPosition;
		}
	}
}
