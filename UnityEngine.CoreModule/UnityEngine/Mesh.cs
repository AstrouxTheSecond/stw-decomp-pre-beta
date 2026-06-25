using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000077 RID: 119
	[Token(Token = "0x2000077")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x51DB0", Offset = "0x511B0")]
	public sealed class Mesh : Object
	{
		// Token: 0x0600023F RID: 575 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600023F")]
		[Address(RVA = "0xA22340", Offset = "0xA21740", VA = "0x10A22340")]
		[FreeFunction]
		private static void Internal_Create([Writable] Mesh mono)
		{
		}

		// Token: 0x06000240 RID: 576 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000240")]
		[Address(RVA = "0xA23240", Offset = "0xA22640", VA = "0x10A23240")]
		[RequiredByNativeCode]
		public Mesh()
		{
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000241")]
		[Address(RVA = "0xA22180", Offset = "0xA21580", VA = "0x10A22180")]
		[FreeFunction]
		private int[] GetIndicesImpl(int submesh, bool applyBaseVertex)
		{
			return null;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000242")]
		[Address(RVA = "0xA22780", Offset = "0xA21B80", VA = "0x10A22780")]
		[FreeFunction]
		private void SetIndicesImpl(int submesh, MeshTopology topology, IndexFormat indicesFormat, Array indices, int arrayStart, int arraySize, bool calculateBounds, int baseVertex)
		{
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000243")]
		[Address(RVA = "0xA223F0", Offset = "0xA217F0", VA = "0x10A223F0")]
		[FreeFunction]
		private void PrintErrorCantAccessChannel(VertexAttribute ch)
		{
		}

		// Token: 0x06000244 RID: 580 RVA: 0x00003288 File Offset: 0x00001488
		[Token(Token = "0x6000244")]
		[Address(RVA = "0xA22310", Offset = "0xA21710", VA = "0x10A22310")]
		[FreeFunction]
		public bool HasVertexAttribute(VertexAttribute attr)
		{
			return default(bool);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000245")]
		[Address(RVA = "0xA22670", Offset = "0xA21A70", VA = "0x10A22670")]
		[FreeFunction]
		private void SetArrayForChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int arraySize, int valuesStart, int valuesCount)
		{
		}

		// Token: 0x06000246 RID: 582 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000246")]
		[Address(RVA = "0xA22140", Offset = "0xA21540", VA = "0x10A22140")]
		[FreeFunction]
		private Array GetAllocArrayFromChannelImpl(VertexAttribute channel, VertexAttributeFormat format, int dim)
		{
			return null;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000247 RID: 583 RVA: 0x000032A0 File Offset: 0x000014A0
		[Token(Token = "0x17000095")]
		internal bool canAccess
		{
			[Token(Token = "0x6000247")]
			[Address(RVA = "0xA23320", Offset = "0xA22720", VA = "0x10A23320")]
			[NativeMethod]
			get
			{
				return default(bool);
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000248 RID: 584 RVA: 0x000032B8 File Offset: 0x000014B8
		[Token(Token = "0x17000096")]
		public int subMeshCount
		{
			[Token(Token = "0x6000248")]
			[Address(RVA = "0xA23410", Offset = "0xA22810", VA = "0x10A23410")]
			[NativeMethod]
			get
			{
				return 0;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000249 RID: 585 RVA: 0x000032D0 File Offset: 0x000014D0
		// (set) Token: 0x0600024A RID: 586 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000097")]
		public Bounds bounds
		{
			[Token(Token = "0x6000249")]
			[Address(RVA = "0xA232E0", Offset = "0xA226E0", VA = "0x10A232E0")]
			get
			{
				return default(Bounds);
			}
			[Token(Token = "0x600024A")]
			[Address(RVA = "0xA235F0", Offset = "0xA229F0", VA = "0x10A235F0")]
			set
			{
			}
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024B")]
		[Address(RVA = "0xA22050", Offset = "0xA21450", VA = "0x10A22050")]
		[NativeMethod]
		private void ClearImpl(bool keepVertexLayout)
		{
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024C")]
		[Address(RVA = "0xA22490", Offset = "0xA21890", VA = "0x10A22490")]
		[NativeMethod]
		private void RecalculateBoundsImpl()
		{
		}

		// Token: 0x0600024D RID: 589 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024D")]
		[Address(RVA = "0xA22580", Offset = "0xA21980", VA = "0x10A22580")]
		[NativeMethod]
		private void RecalculateNormalsImpl()
		{
		}

		// Token: 0x0600024E RID: 590 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024E")]
		[Address(RVA = "0xA22370", Offset = "0xA21770", VA = "0x10A22370")]
		[NativeMethod]
		private void MarkDynamicImpl()
		{
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600024F")]
		[Address(RVA = "0xA231B0", Offset = "0xA225B0", VA = "0x10A231B0")]
		[NativeMethod]
		private void UploadMeshDataImpl(bool markNoLongerReadable)
		{
		}

		// Token: 0x06000250 RID: 592 RVA: 0x000032E8 File Offset: 0x000014E8
		[Token(Token = "0x6000250")]
		[Address(RVA = "0xA222A0", Offset = "0xA216A0", VA = "0x10A222A0")]
		internal VertexAttribute GetUVChannel(int uvIndex)
		{
			return VertexAttribute.Position;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00003300 File Offset: 0x00001500
		[Token(Token = "0x6000251")]
		[Address(RVA = "0xA220B0", Offset = "0xA214B0", VA = "0x10A220B0")]
		internal static int DefaultDimensionForChannel(VertexAttribute channel)
		{
			return 0;
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000252")]
		[Address(RVA = "0xBE1610", Offset = "0xBE0A10", VA = "0x10BE1610")]
		private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim)
		{
			return null;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000253")]
		[Address(RVA = "0xBE16E0", Offset = "0xBE0AE0", VA = "0x10BE16E0")]
		private T[] GetAllocArrayFromChannel<T>(VertexAttribute channel)
		{
			return null;
		}

		// Token: 0x06000254 RID: 596 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000254")]
		[Address(RVA = "0xA22AA0", Offset = "0xA21EA0", VA = "0x10A22AA0")]
		private void SetSizedArrayForChannel(VertexAttribute channel, VertexAttributeFormat format, int dim, Array values, int valuesArrayLength, int valuesStart, int valuesCount)
		{
		}

		// Token: 0x06000255 RID: 597 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000255")]
		[Address(RVA = "0x271160", Offset = "0x270560", VA = "0x10271160")]
		private void SetArrayForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, T[] values)
		{
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000256")]
		[Address(RVA = "0x2711A0", Offset = "0x2705A0", VA = "0x102711A0")]
		private void SetArrayForChannel<T>(VertexAttribute channel, T[] values)
		{
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000257")]
		[Address(RVA = "0x2711F0", Offset = "0x2705F0", VA = "0x102711F0")]
		private void SetListForChannel<T>(VertexAttribute channel, VertexAttributeFormat format, int dim, List<T> values, int start, int length)
		{
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000258")]
		[Address(RVA = "0x271240", Offset = "0x270640", VA = "0x10271240")]
		private void SetListForChannel<T>(VertexAttribute channel, List<T> values, int start, int length)
		{
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600025A RID: 602 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000098")]
		public Vector3[] vertices
		{
			[Token(Token = "0x6000259")]
			[Address(RVA = "0xA23580", Offset = "0xA22980", VA = "0x10A23580")]
			get
			{
				return null;
			}
			[Token(Token = "0x600025A")]
			[Address(RVA = "0xA23850", Offset = "0xA22C50", VA = "0x10A23850")]
			set
			{
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600025C RID: 604 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000099")]
		public Vector3[] normals
		{
			[Token(Token = "0x600025B")]
			[Address(RVA = "0xA233D0", Offset = "0xA227D0", VA = "0x10A233D0")]
			get
			{
				return null;
			}
			[Token(Token = "0x600025C")]
			[Address(RVA = "0xA236A0", Offset = "0xA22AA0", VA = "0x10A236A0")]
			set
			{
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x0600025E RID: 606 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009A")]
		public Vector4[] tangents
		{
			[Token(Token = "0x600025D")]
			[Address(RVA = "0xA23440", Offset = "0xA22840", VA = "0x10A23440")]
			get
			{
				return null;
			}
			[Token(Token = "0x600025E")]
			[Address(RVA = "0xA236E0", Offset = "0xA22AE0", VA = "0x10A236E0")]
			set
			{
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000260 RID: 608 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009B")]
		public Vector2[] uv
		{
			[Token(Token = "0x600025F")]
			[Address(RVA = "0xA23540", Offset = "0xA22940", VA = "0x10A23540")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000260")]
			[Address(RVA = "0xA23810", Offset = "0xA22C10", VA = "0x10A23810")]
			set
			{
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000262 RID: 610 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009C")]
		public Vector2[] uv2
		{
			[Token(Token = "0x6000261")]
			[Address(RVA = "0xA23480", Offset = "0xA22880", VA = "0x10A23480")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000262")]
			[Address(RVA = "0xA237D0", Offset = "0xA22BD0", VA = "0x10A237D0")]
			set
			{
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700009D")]
		public Vector2[] uv3
		{
			[Token(Token = "0x6000263")]
			[Address(RVA = "0xA234C0", Offset = "0xA228C0", VA = "0x10A234C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700009E")]
		public Vector2[] uv4
		{
			[Token(Token = "0x6000264")]
			[Address(RVA = "0xA23500", Offset = "0xA22900", VA = "0x10A23500")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000266 RID: 614 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700009F")]
		public Color[] colors
		{
			[Token(Token = "0x6000265")]
			[Address(RVA = "0xA23390", Offset = "0xA22790", VA = "0x10A23390")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000266")]
			[Address(RVA = "0xA23660", Offset = "0xA22A60", VA = "0x10A23660")]
			set
			{
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00002052 File Offset: 0x00000252
		// (set) Token: 0x06000268 RID: 616 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A0")]
		public Color32[] colors32
		{
			[Token(Token = "0x6000267")]
			[Address(RVA = "0xA23350", Offset = "0xA22750", VA = "0x10A23350")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000268")]
			[Address(RVA = "0xA23620", Offset = "0xA22A20", VA = "0x10A23620")]
			set
			{
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000269")]
		[Address(RVA = "0xA23100", Offset = "0xA22500", VA = "0x10A23100")]
		public void SetVertices(List<Vector3> inVertices)
		{
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026A")]
		[Address(RVA = "0xA23170", Offset = "0xA22570", VA = "0x10A23170")]
		public void SetVertices(List<Vector3> inVertices, int start, int length)
		{
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026B")]
		[Address(RVA = "0xA22A30", Offset = "0xA21E30", VA = "0x10A22A30")]
		public void SetNormals(List<Vector3> inNormals)
		{
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026C")]
		[Address(RVA = "0xA229F0", Offset = "0xA21DF0", VA = "0x10A229F0")]
		public void SetNormals(List<Vector3> inNormals, int start, int length)
		{
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026D")]
		[Address(RVA = "0xA22CC0", Offset = "0xA220C0", VA = "0x10A22CC0")]
		public void SetTangents(List<Vector4> inTangents)
		{
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026E")]
		[Address(RVA = "0xA22C80", Offset = "0xA22080", VA = "0x10A22C80")]
		public void SetTangents(List<Vector4> inTangents, int start, int length)
		{
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600026F")]
		[Address(RVA = "0xA226B0", Offset = "0xA21AB0", VA = "0x10A226B0")]
		public void SetColors(List<Color32> inColors)
		{
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000270")]
		[Address(RVA = "0xA22730", Offset = "0xA21B30", VA = "0x10A22730")]
		public void SetColors(List<Color32> inColors, int start, int length)
		{
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000271")]
		[Address(RVA = "0x2712A0", Offset = "0x2706A0", VA = "0x102712A0")]
		private void SetUvsImpl<T>(int uvIndex, int dim, List<T> uvs, int start, int length)
		{
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000272")]
		[Address(RVA = "0xA23030", Offset = "0xA22430", VA = "0x10A23030")]
		public void SetUVs(int channel, List<Vector2> uvs)
		{
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000273")]
		[Address(RVA = "0xA230B0", Offset = "0xA224B0", VA = "0x10A230B0")]
		public void SetUVs(int channel, List<Vector2> uvs, int start, int length)
		{
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000274")]
		[Address(RVA = "0xA22420", Offset = "0xA21820", VA = "0x10A22420")]
		private void PrintErrorCantAccessIndices()
		{
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00003318 File Offset: 0x00001518
		[Token(Token = "0x6000275")]
		[Address(RVA = "0xA21E10", Offset = "0xA21210", VA = "0x10A21E10")]
		private bool CheckCanAccessSubmesh(int submesh, bool errorAboutTriangles)
		{
			return default(bool);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00003330 File Offset: 0x00001530
		[Token(Token = "0x6000276")]
		[Address(RVA = "0xA21DF0", Offset = "0xA211F0", VA = "0x10A21DF0")]
		private bool CheckCanAccessSubmeshTriangles(int submesh)
		{
			return default(bool);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00003348 File Offset: 0x00001548
		[Token(Token = "0x6000277")]
		[Address(RVA = "0xA21DD0", Offset = "0xA211D0", VA = "0x10A21DD0")]
		private bool CheckCanAccessSubmeshIndices(int submesh)
		{
			return default(bool);
		}

		// Token: 0x170000A1 RID: 161
		// (set) Token: 0x06000278 RID: 632 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000A1")]
		public int[] triangles
		{
			[Token(Token = "0x6000278")]
			[Address(RVA = "0xA23720", Offset = "0xA22B20", VA = "0x10A23720")]
			set
			{
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x6000279")]
		[Address(RVA = "0xA221B0", Offset = "0xA215B0", VA = "0x10A221B0")]
		[ExcludeFromDocs]
		public int[] GetIndices(int submesh)
		{
			return null;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x600027A")]
		[Address(RVA = "0xA22220", Offset = "0xA21620", VA = "0x10A22220")]
		public int[] GetIndices(int submesh, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool applyBaseVertex)
		{
			return null;
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027B")]
		[Address(RVA = "0xA21F10", Offset = "0xA21310", VA = "0x10A21F10")]
		private void CheckIndicesArrayRange(int valuesLength, int start, int length)
		{
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027C")]
		[Address(RVA = "0xA22D30", Offset = "0xA22130", VA = "0x10A22D30")]
		private void SetTrianglesImpl(int submesh, IndexFormat indicesFormat, Array triangles, int trianglesArrayLength, int start, int length, bool calculateBounds, int baseVertex)
		{
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027D")]
		[Address(RVA = "0xA22E80", Offset = "0xA22280", VA = "0x10A22E80")]
		[ExcludeFromDocs]
		public void SetTriangles(List<int> triangles, int submesh)
		{
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027E")]
		[Address(RVA = "0xA22D90", Offset = "0xA22190", VA = "0x10A22D90")]
		public void SetTriangles(List<int> triangles, int submesh, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool calculateBounds, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E140", Offset = "0x1D540")] int baseVertex)
		{
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600027F")]
		[Address(RVA = "0xA22F70", Offset = "0xA22370", VA = "0x10A22F70")]
		public void SetTriangles(List<int> triangles, int trianglesStart, int trianglesLength, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000280")]
		[Address(RVA = "0xA227C0", Offset = "0xA21BC0", VA = "0x10A227C0")]
		[ExcludeFromDocs]
		public void SetIndices(int[] indices, MeshTopology topology, int submesh)
		{
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000281")]
		[Address(RVA = "0xA228D0", Offset = "0xA21CD0", VA = "0x10A228D0")]
		[ExcludeFromDocs]
		public void SetIndices(int[] indices, MeshTopology topology, int submesh, bool calculateBounds)
		{
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000282")]
		[Address(RVA = "0xA22960", Offset = "0xA21D60", VA = "0x10A22960")]
		public void SetIndices(int[] indices, MeshTopology topology, int submesh, [Attribute(Name = "DefaultValueAttribute", RVA = "0x2560", Offset = "0x1960")] bool calculateBounds, [Attribute(Name = "DefaultValueAttribute", RVA = "0x1E140", Offset = "0x1D540")] int baseVertex)
		{
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000283")]
		[Address(RVA = "0xA22850", Offset = "0xA21C50", VA = "0x10A22850")]
		public void SetIndices(int[] indices, int indicesStart, int indicesLength, MeshTopology topology, int submesh, bool calculateBounds = true, int baseVertex = 0)
		{
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000284")]
		[Address(RVA = "0xA22080", Offset = "0xA21480", VA = "0x10A22080")]
		[ExcludeFromDocs]
		public void Clear()
		{
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000285")]
		[Address(RVA = "0xA224C0", Offset = "0xA218C0", VA = "0x10A224C0")]
		public void RecalculateBounds()
		{
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000286")]
		[Address(RVA = "0xA225B0", Offset = "0xA219B0", VA = "0x10A225B0")]
		public void RecalculateNormals()
		{
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000287")]
		[Address(RVA = "0xA223A0", Offset = "0xA217A0", VA = "0x10A223A0")]
		public void MarkDynamic()
		{
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000288")]
		[Address(RVA = "0xA231E0", Offset = "0xA225E0", VA = "0x10A231E0")]
		public void UploadMeshData(bool markNoLongerReadable)
		{
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000289")]
		[Address(RVA = "0xA232B0", Offset = "0xA226B0", VA = "0x10A232B0")]
		private void get_bounds_Injected(out Bounds ret)
		{
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600028A")]
		[Address(RVA = "0xA235C0", Offset = "0xA229C0", VA = "0x10A235C0")]
		private void set_bounds_Injected(ref Bounds value)
		{
		}
	}
}
