using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json
{
	// Token: 0x0200002B RID: 43
	[Token(Token = "0x200002B")]
	[Attribute(Name = "NullableAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	[Attribute(Name = "NullableContextAttribute", RVA = "0x13BD0", Offset = "0x12FD0")]
	public abstract class JsonWriter : IDisposable
	{
		// Token: 0x060000B7 RID: 183 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x60000B7")]
		[Address(RVA = "0x2A7C10", Offset = "0x2A7010", VA = "0x102A7C10")]
		internal static JsonWriter.State[][] BuildStateArray()
		{
			return null;
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000B8")]
		[Address(RVA = "0x2AA450", Offset = "0x2A9850", VA = "0x102AA450")]
		static JsonWriter()
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000022C8 File Offset: 0x000004C8
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003A")]
		public bool CloseOutput
		{
			[Token(Token = "0x60000B9")]
			[Address(RVA = "0x1AC060", Offset = "0x1AB460", VA = "0x101AC060")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000BA")]
			[Address(RVA = "0x1AC440", Offset = "0x1AB840", VA = "0x101AC440")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000BB RID: 187 RVA: 0x000022E0 File Offset: 0x000004E0
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700003B")]
		public bool AutoCompleteOnClose
		{
			[Token(Token = "0x60000BB")]
			[Address(RVA = "0x2AA7F0", Offset = "0x2A9BF0", VA = "0x102AA7F0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000BC")]
			[Address(RVA = "0x2AAB10", Offset = "0x2A9F10", VA = "0x102AAB10")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000022F8 File Offset: 0x000004F8
		[Token(Token = "0x1700003C")]
		protected internal int Top
		{
			[Token(Token = "0x60000BD")]
			[Address(RVA = "0x2AA9C0", Offset = "0x2A9DC0", VA = "0x102AA9C0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00002310 File Offset: 0x00000510
		[Token(Token = "0x1700003D")]
		public WriteState WriteState
		{
			[Token(Token = "0x60000BE")]
			[Address(RVA = "0x2AAA10", Offset = "0x2A9E10", VA = "0x102AAA10")]
			get
			{
				return WriteState.Error;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700003E")]
		internal string ContainerPath
		{
			[Token(Token = "0x60000BF")]
			[Address(RVA = "0x2AA800", Offset = "0x2A9C00", VA = "0x102AA800")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700003F")]
		public string Path
		{
			[Token(Token = "0x60000C0")]
			[Address(RVA = "0x2AA8E0", Offset = "0x2A9CE0", VA = "0x102AA8E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00002328 File Offset: 0x00000528
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000040")]
		public Formatting Formatting
		{
			[Token(Token = "0x60000C1")]
			[Address(RVA = "0x1A9270", Offset = "0x1A8670", VA = "0x101A9270")]
			get
			{
				return Formatting.None;
			}
			[Token(Token = "0x60000C2")]
			[Address(RVA = "0x2AAC40", Offset = "0x2AA040", VA = "0x102AAC40")]
			set
			{
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00002340 File Offset: 0x00000540
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000041")]
		public DateFormatHandling DateFormatHandling
		{
			[Token(Token = "0x60000C3")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return DateFormatHandling.IsoDateFormat;
			}
			[Token(Token = "0x60000C4")]
			[Address(RVA = "0x2AAB20", Offset = "0x2A9F20", VA = "0x102AAB20")]
			set
			{
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00002358 File Offset: 0x00000558
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000042")]
		public DateTimeZoneHandling DateTimeZoneHandling
		{
			[Token(Token = "0x60000C5")]
			[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0")]
			get
			{
				return DateTimeZoneHandling.Local;
			}
			[Token(Token = "0x60000C6")]
			[Address(RVA = "0x2AAB80", Offset = "0x2A9F80", VA = "0x102AAB80")]
			set
			{
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00002370 File Offset: 0x00000570
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000043")]
		public StringEscapeHandling StringEscapeHandling
		{
			[Token(Token = "0x60000C7")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return StringEscapeHandling.Default;
			}
			[Token(Token = "0x60000C8")]
			[Address(RVA = "0x2AACA0", Offset = "0x2AA0A0", VA = "0x102AACA0")]
			set
			{
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000C9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "5")]
		internal virtual void OnStringEscapeHandlingChanged()
		{
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00002388 File Offset: 0x00000588
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000044")]
		public FloatFormatHandling FloatFormatHandling
		{
			[Token(Token = "0x60000CA")]
			[Address(RVA = "0x1CE980", Offset = "0x1CDD80", VA = "0x101CE980")]
			get
			{
				return FloatFormatHandling.String;
			}
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0x2AABE0", Offset = "0x2A9FE0", VA = "0x102AABE0")]
			set
			{
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000045")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		public string DateFormatString
		{
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0x1CE970", Offset = "0x1CDD70", VA = "0x101CE970")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000CD")]
			[Address(RVA = "0x279A50", Offset = "0x278E50", VA = "0x10279A50")]
			[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
			set
			{
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000046")]
		public CultureInfo Culture
		{
			[Token(Token = "0x60000CE")]
			[Address(RVA = "0x2AA880", Offset = "0x2A9C80", VA = "0x102AA880")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000CF")]
			[Address(RVA = "0x1CE990", Offset = "0x1CDD90", VA = "0x101CE990")]
			set
			{
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x2AA7C0", Offset = "0x2A9BC0", VA = "0x102AA7C0")]
		protected JsonWriter()
		{
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x2A8750", Offset = "0x2A7B50", VA = "0x102A8750")]
		internal void UpdateScopeWithFinishedValue()
		{
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x2A8270", Offset = "0x2A7670", VA = "0x102A8270")]
		private void Push(JsonContainerType value)
		{
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000023A0 File Offset: 0x000005A0
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x2A81C0", Offset = "0x2A75C0", VA = "0x102A81C0")]
		private JsonContainerType Pop()
		{
			return JsonContainerType.None;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000023B8 File Offset: 0x000005B8
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x1A2560", Offset = "0x1A1960", VA = "0x101A2560")]
		private JsonContainerType Peek()
		{
			return JsonContainerType.None;
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x2A7EA0", Offset = "0x2A72A0", VA = "0x102A7EA0", Slot = "6")]
		public virtual void Close()
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x2A8A10", Offset = "0x2A7E10", VA = "0x102A8A10", Slot = "7")]
		public virtual void WriteStartObject()
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x2A87D0", Offset = "0x2A7BD0", VA = "0x102A87D0", Slot = "8")]
		public virtual void WriteEndObject()
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x2A89F0", Offset = "0x2A7DF0", VA = "0x102A89F0", Slot = "9")]
		public virtual void WriteStartArray()
		{
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x2A8790", Offset = "0x2A7B90", VA = "0x102A8790", Slot = "10")]
		public virtual void WriteEndArray()
		{
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x2A87B0", Offset = "0x2A7BB0", VA = "0x102A87B0", Slot = "11")]
		public virtual void WriteEndConstructor()
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x2A80B0", Offset = "0x2A74B0", VA = "0x102A80B0", Slot = "12")]
		public virtual void WritePropertyName(string name)
		{
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x2A89D0", Offset = "0x2A7DD0", VA = "0x102A89D0", Slot = "13")]
		public virtual void WritePropertyName(string name, bool escape)
		{
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x2A87F0", Offset = "0x2A7BF0", VA = "0x102A87F0", Slot = "14")]
		public virtual void WriteEnd()
		{
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x2A88D0", Offset = "0x2A7CD0", VA = "0x102A88D0")]
		private void WriteEnd(JsonContainerType type)
		{
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000DF")]
		[Address(RVA = "0x2A7730", Offset = "0x2A6B30", VA = "0x102A7730")]
		private void AutoCompleteAll()
		{
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000023D0 File Offset: 0x000005D0
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x2A7FD0", Offset = "0x2A73D0", VA = "0x102A7FD0")]
		private JsonToken GetCloseTokenForType(JsonContainerType type)
		{
			return JsonToken.None;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x2A7790", Offset = "0x2A6B90", VA = "0x102A7790")]
		private void AutoCompleteClose(JsonContainerType type)
		{
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000023E8 File Offset: 0x000005E8
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x2A7DA0", Offset = "0x2A71A0", VA = "0x102A7DA0")]
		private int CalculateLevelsToComplete(JsonContainerType type)
		{
			return 0;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x2A8680", Offset = "0x2A7A80", VA = "0x102A8680")]
		private void UpdateCurrentState()
		{
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "15")]
		protected virtual void WriteEnd(JsonToken token)
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "16")]
		protected virtual void WriteIndent()
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "17")]
		protected virtual void WriteValueDelimiter()
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "18")]
		protected virtual void WriteIndentSpace()
		{
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x2A7A20", Offset = "0x2A6E20", VA = "0x102A7A20")]
		internal void AutoComplete(JsonToken tokenBeingWritten)
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x2A89B0", Offset = "0x2A7DB0", VA = "0x102A89B0", Slot = "19")]
		public virtual void WriteNull()
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x2A8A30", Offset = "0x2A7E30", VA = "0x102A8A30", Slot = "20")]
		public virtual void WriteUndefined()
		{
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x2AA2D0", Offset = "0x2A96D0", VA = "0x102AA2D0", Slot = "21")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public virtual void WriteValue(string value)
		{
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x2A8A50", Offset = "0x2A7E50", VA = "0x102A8A50", Slot = "22")]
		public virtual void WriteValue(int value)
		{
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000ED")]
		[Address(RVA = "0x2A8A50", Offset = "0x2A7E50", VA = "0x102A8A50", Slot = "23")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(uint value)
		{
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EE")]
		[Address(RVA = "0x2A8AB0", Offset = "0x2A7EB0", VA = "0x102A8AB0", Slot = "24")]
		public virtual void WriteValue(long value)
		{
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EF")]
		[Address(RVA = "0x2A8AB0", Offset = "0x2A7EB0", VA = "0x102A8AB0", Slot = "25")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(ulong value)
		{
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F0")]
		[Address(RVA = "0x2AA0C0", Offset = "0x2A94C0", VA = "0x102AA0C0", Slot = "26")]
		public virtual void WriteValue(float value)
		{
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F1")]
		[Address(RVA = "0x2A8D10", Offset = "0x2A8110", VA = "0x102A8D10", Slot = "27")]
		public virtual void WriteValue(double value)
		{
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F2")]
		[Address(RVA = "0x2A8A80", Offset = "0x2A7E80", VA = "0x102A8A80", Slot = "28")]
		public virtual void WriteValue(bool value)
		{
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F3")]
		[Address(RVA = "0x2A8A50", Offset = "0x2A7E50", VA = "0x102A8A50", Slot = "29")]
		public virtual void WriteValue(short value)
		{
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F4")]
		[Address(RVA = "0x2A8A50", Offset = "0x2A7E50", VA = "0x102A8A50", Slot = "30")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(ushort value)
		{
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F5")]
		[Address(RVA = "0x2AA2D0", Offset = "0x2A96D0", VA = "0x102AA2D0", Slot = "31")]
		public virtual void WriteValue(char value)
		{
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F6")]
		[Address(RVA = "0x2A8A50", Offset = "0x2A7E50", VA = "0x102A8A50", Slot = "32")]
		public virtual void WriteValue(byte value)
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F7")]
		[Address(RVA = "0x2A8A50", Offset = "0x2A7E50", VA = "0x102A8A50", Slot = "33")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(sbyte value)
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F8")]
		[Address(RVA = "0x2A8D10", Offset = "0x2A8110", VA = "0x102A8D10", Slot = "34")]
		public virtual void WriteValue(decimal value)
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000F9")]
		[Address(RVA = "0x2A8AD0", Offset = "0x2A7ED0", VA = "0x102A8AD0", Slot = "35")]
		public virtual void WriteValue(DateTime value)
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FA")]
		[Address(RVA = "0x2A8AD0", Offset = "0x2A7ED0", VA = "0x102A8AD0", Slot = "36")]
		public virtual void WriteValue(DateTimeOffset value)
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FB")]
		[Address(RVA = "0x2A8DF0", Offset = "0x2A81F0", VA = "0x102A8DF0", Slot = "37")]
		public virtual void WriteValue(Guid value)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FC")]
		[Address(RVA = "0x2A8DF0", Offset = "0x2A81F0", VA = "0x102A8DF0", Slot = "38")]
		public virtual void WriteValue(TimeSpan value)
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FD")]
		[Address(RVA = "0x2A8ED0", Offset = "0x2A82D0", VA = "0x102A8ED0", Slot = "39")]
		public virtual void WriteValue(int? value)
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FE")]
		[Address(RVA = "0x2A8F30", Offset = "0x2A8330", VA = "0x102A8F30", Slot = "40")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(uint? value)
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000FF")]
		[Address(RVA = "0x2AA3F0", Offset = "0x2A97F0", VA = "0x102AA3F0", Slot = "41")]
		public virtual void WriteValue(long? value)
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000100")]
		[Address(RVA = "0x2A8C50", Offset = "0x2A8050", VA = "0x102A8C50", Slot = "42")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(ulong? value)
		{
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000101")]
		[Address(RVA = "0x2A8D90", Offset = "0x2A8190", VA = "0x102A8D90", Slot = "43")]
		public virtual void WriteValue(float? value)
		{
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000102")]
		[Address(RVA = "0x2AA260", Offset = "0x2A9660", VA = "0x102AA260", Slot = "44")]
		public virtual void WriteValue(double? value)
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000103")]
		[Address(RVA = "0x2AA1A0", Offset = "0x2A95A0", VA = "0x102AA1A0", Slot = "45")]
		public virtual void WriteValue(bool? value)
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000104")]
		[Address(RVA = "0x2A8E10", Offset = "0x2A8210", VA = "0x102A8E10", Slot = "46")]
		public virtual void WriteValue(short? value)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000105")]
		[Address(RVA = "0x2AA200", Offset = "0x2A9600", VA = "0x102AA200", Slot = "47")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(ushort? value)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000106")]
		[Address(RVA = "0x2A8F90", Offset = "0x2A8390", VA = "0x102A8F90", Slot = "48")]
		public virtual void WriteValue(char? value)
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000107")]
		[Address(RVA = "0x2AA300", Offset = "0x2A9700", VA = "0x102AA300", Slot = "49")]
		public virtual void WriteValue(byte? value)
		{
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000108")]
		[Address(RVA = "0x2A8E70", Offset = "0x2A8270", VA = "0x102A8E70", Slot = "50")]
		[Attribute(Name = "CLSCompliantAttribute", RVA = "0x2490", Offset = "0x1890")]
		public virtual void WriteValue(sbyte? value)
		{
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000109")]
		[Address(RVA = "0x2A8D30", Offset = "0x2A8130", VA = "0x102A8D30", Slot = "51")]
		public virtual void WriteValue(decimal? value)
		{
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010A")]
		[Address(RVA = "0x2A8BF0", Offset = "0x2A7FF0", VA = "0x102A8BF0", Slot = "52")]
		public virtual void WriteValue(DateTime? value)
		{
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010B")]
		[Address(RVA = "0x2AA140", Offset = "0x2A9540", VA = "0x102AA140", Slot = "53")]
		public virtual void WriteValue(DateTimeOffset? value)
		{
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010C")]
		[Address(RVA = "0x2A8CB0", Offset = "0x2A80B0", VA = "0x102A8CB0", Slot = "54")]
		public virtual void WriteValue(Guid? value)
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010D")]
		[Address(RVA = "0x2A9000", Offset = "0x2A8400", VA = "0x102A9000", Slot = "55")]
		public virtual void WriteValue(TimeSpan? value)
		{
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010E")]
		[Address(RVA = "0x2AA0F0", Offset = "0x2A94F0", VA = "0x102AA0F0", Slot = "56")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public virtual void WriteValue(byte[] value)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600010F")]
		[Address(RVA = "0x2AA360", Offset = "0x2A9760", VA = "0x102AA360", Slot = "57")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public virtual void WriteValue(Uri value)
		{
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000110")]
		[Address(RVA = "0x2A8AF0", Offset = "0x2A7EF0", VA = "0x102A8AF0", Slot = "58")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public virtual void WriteValue(object value)
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000111")]
		[Address(RVA = "0x2A8770", Offset = "0x2A7B70", VA = "0x102A8770", Slot = "59")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x13F50", Offset = "0x13350")]
		public virtual void WriteComment(string text)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000112")]
		[Address(RVA = "0x2A8610", Offset = "0x2A7A10", VA = "0x102A8610", Slot = "4")]
		void IDisposable.Dispose()
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000113")]
		[Address(RVA = "0x2A7FA0", Offset = "0x2A73A0", VA = "0x102A7FA0", Slot = "60")]
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000114")]
		[Address(RVA = "0x2A9060", Offset = "0x2A8460", VA = "0x102A9060")]
		internal static void WriteValue(JsonWriter writer, PrimitiveTypeCode typeCode, object value)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000115")]
		[Address(RVA = "0x2A8310", Offset = "0x2A7710", VA = "0x102A8310")]
		private static void ResolveConvertibleValue(IConvertible convertible, out PrimitiveTypeCode typeCode, out object value)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000116")]
		[Address(RVA = "0x2A7F10", Offset = "0x2A7310", VA = "0x102A7F10")]
		private static JsonWriterException CreateUnsupportedTypeException(JsonWriter writer, object value)
		{
			return null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000117")]
		[Address(RVA = "0x2A8450", Offset = "0x2A7850", VA = "0x102A8450")]
		protected void SetWriteState(JsonToken token, object value)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000118")]
		[Address(RVA = "0x2A80A0", Offset = "0x2A74A0", VA = "0x102A80A0")]
		internal void InternalWriteEnd(JsonContainerType container)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000119")]
		[Address(RVA = "0x2A80B0", Offset = "0x2A74B0", VA = "0x102A80B0")]
		internal void InternalWritePropertyName(string name)
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011A")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150")]
		internal void InternalWriteRaw()
		{
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011B")]
		[Address(RVA = "0x2A80E0", Offset = "0x2A74E0", VA = "0x102A80E0")]
		internal void InternalWriteStart(JsonToken token, JsonContainerType container)
		{
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011C")]
		[Address(RVA = "0x2A81A0", Offset = "0x2A75A0", VA = "0x102A81A0")]
		internal void InternalWriteValue(JsonToken token)
		{
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600011D")]
		[Address(RVA = "0x2A8080", Offset = "0x2A7480", VA = "0x102A8080")]
		internal void InternalWriteComment()
		{
		}

		// Token: 0x040000C8 RID: 200
		[Token(Token = "0x40000C8")]
		private static readonly JsonWriter.State[][] StateArray;

		// Token: 0x040000C9 RID: 201
		[Token(Token = "0x40000C9")]
		internal static readonly JsonWriter.State[][] StateArrayTemplate;

		// Token: 0x040000CA RID: 202
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40000CA")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private List<JsonPosition> _stack;

		// Token: 0x040000CB RID: 203
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40000CB")]
		private JsonPosition _currentPosition;

		// Token: 0x040000CC RID: 204
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40000CC")]
		private JsonWriter.State _currentState;

		// Token: 0x040000CD RID: 205
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40000CD")]
		private Formatting _formatting;

		// Token: 0x040000CE RID: 206
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x40000CE")]
		[CompilerGenerated]
		private bool <CloseOutput>k__BackingField;

		// Token: 0x040000CF RID: 207
		[FieldOffset(Offset = "0x25")]
		[Token(Token = "0x40000CF")]
		[CompilerGenerated]
		private bool <AutoCompleteOnClose>k__BackingField;

		// Token: 0x040000D0 RID: 208
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40000D0")]
		private DateFormatHandling _dateFormatHandling;

		// Token: 0x040000D1 RID: 209
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40000D1")]
		private DateTimeZoneHandling _dateTimeZoneHandling;

		// Token: 0x040000D2 RID: 210
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40000D2")]
		private StringEscapeHandling _stringEscapeHandling;

		// Token: 0x040000D3 RID: 211
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x40000D3")]
		private FloatFormatHandling _floatFormatHandling;

		// Token: 0x040000D4 RID: 212
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40000D4")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private string _dateFormatString;

		// Token: 0x040000D5 RID: 213
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x40000D5")]
		[Attribute(Name = "NullableAttribute", RVA = "0x11210", Offset = "0x10610")]
		private CultureInfo _culture;

		// Token: 0x0200002C RID: 44
		[Token(Token = "0x200002C")]
		[Attribute(Name = "NullableContextAttribute", RVA = "0x2A10", Offset = "0x1E10")]
		internal enum State
		{
			// Token: 0x040000D7 RID: 215
			[Token(Token = "0x40000D7")]
			Start,
			// Token: 0x040000D8 RID: 216
			[Token(Token = "0x40000D8")]
			Property,
			// Token: 0x040000D9 RID: 217
			[Token(Token = "0x40000D9")]
			ObjectStart,
			// Token: 0x040000DA RID: 218
			[Token(Token = "0x40000DA")]
			Object,
			// Token: 0x040000DB RID: 219
			[Token(Token = "0x40000DB")]
			ArrayStart,
			// Token: 0x040000DC RID: 220
			[Token(Token = "0x40000DC")]
			Array,
			// Token: 0x040000DD RID: 221
			[Token(Token = "0x40000DD")]
			ConstructorStart,
			// Token: 0x040000DE RID: 222
			[Token(Token = "0x40000DE")]
			Constructor,
			// Token: 0x040000DF RID: 223
			[Token(Token = "0x40000DF")]
			Closed,
			// Token: 0x040000E0 RID: 224
			[Token(Token = "0x40000E0")]
			Error
		}
	}
}
