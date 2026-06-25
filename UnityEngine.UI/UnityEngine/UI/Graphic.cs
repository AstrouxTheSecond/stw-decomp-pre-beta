using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI.CoroutineTween;

namespace UnityEngine.UI
{
	// Token: 0x0200001C RID: 28
	[Token(Token = "0x2000011")]
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[RequireComponent(typeof(CanvasRenderer))]
	[RequireComponent(typeof(RectTransform))]
	public abstract class Graphic : UIBehaviour, ICanvasElement
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700002B")]
		public static Material defaultGraphicMaterial
		{
			[Token(Token = "0x60000B3")]
			[Address(RVA = "0x8009A0", Offset = "0x7FFDA0", VA = "0x108009A0")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000DE RID: 222 RVA: 0x00002400 File Offset: 0x00000600
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700002C")]
		public virtual Color color
		{
			[Token(Token = "0x60000B4")]
			[Address(RVA = "0x48FAC0", Offset = "0x48EEC0", VA = "0x1048FAC0", Slot = "22")]
			get
			{
				return default(Color);
			}
			[Token(Token = "0x60000B5")]
			[Address(RVA = "0x800F20", Offset = "0x800320", VA = "0x10800F20", Slot = "23")]
			set
			{
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00002418 File Offset: 0x00000618
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700002D")]
		public virtual bool raycastTarget
		{
			[Token(Token = "0x60000B6")]
			[Address(RVA = "0x7AAE90", Offset = "0x7AA290", VA = "0x107AAE90", Slot = "24")]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000B7")]
			[Address(RVA = "0x800FE0", Offset = "0x8003E0", VA = "0x10800FE0", Slot = "25")]
			set
			{
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00002430 File Offset: 0x00000630
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x1700002E")]
		protected bool useLegacyMeshGeneration
		{
			[Token(Token = "0x60000B8")]
			[Address(RVA = "0x301A20", Offset = "0x300E20", VA = "0x10301A20")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000B9")]
			[Address(RVA = "0x800FF0", Offset = "0x8003F0", VA = "0x10800FF0")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BA")]
		[Address(RVA = "0x800850", Offset = "0x7FFC50", VA = "0x10800850")]
		protected Graphic()
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BB")]
		[Address(RVA = "0x800310", Offset = "0x7FF710", VA = "0x10800310", Slot = "26")]
		public virtual void SetAllDirty()
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BC")]
		[Address(RVA = "0x800370", Offset = "0x7FF770", VA = "0x10800370", Slot = "27")]
		public virtual void SetLayoutDirty()
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BD")]
		[Address(RVA = "0x8004C0", Offset = "0x7FF8C0", VA = "0x108004C0", Slot = "28")]
		public virtual void SetVerticesDirty()
		{
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BE")]
		[Address(RVA = "0x800430", Offset = "0x7FF830", VA = "0x10800430", Slot = "29")]
		public virtual void SetMaterialDirty()
		{
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000BF")]
		[Address(RVA = "0x7FFB50", Offset = "0x7FEF50", VA = "0x107FFB50", Slot = "10")]
		protected override void OnRectTransformDimensionsChange()
		{
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C0")]
		[Address(RVA = "0x7FF160", Offset = "0x7FE560", VA = "0x107FF160", Slot = "11")]
		protected override void OnBeforeTransformParentChanged()
		{
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C1")]
		[Address(RVA = "0x7FFC00", Offset = "0x7FF000", VA = "0x107FFC00", Slot = "12")]
		protected override void OnTransformParentChanged()
		{
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00002448 File Offset: 0x00000648
		[Token(Token = "0x1700002F")]
		public int depth
		{
			[Token(Token = "0x60000C2")]
			[Address(RVA = "0x800AC0", Offset = "0x7FFEC0", VA = "0x10800AC0")]
			get
			{
				return 0;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000030")]
		public RectTransform rectTransform
		{
			[Token(Token = "0x60000C3")]
			[Address(RVA = "0x800DA0", Offset = "0x8001A0", VA = "0x10800DA0", Slot = "30")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000031")]
		public Canvas canvas
		{
			[Token(Token = "0x60000C4")]
			[Address(RVA = "0x800930", Offset = "0x7FFD30", VA = "0x10800930")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000C5")]
		[Address(RVA = "0x7FE350", Offset = "0x7FD750", VA = "0x107FE350")]
		private void CacheCanvas()
		{
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000032")]
		public CanvasRenderer canvasRenderer
		{
			[Token(Token = "0x60000C6")]
			[Address(RVA = "0x8008E0", Offset = "0x7FFCE0", VA = "0x108008E0")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000033")]
		public virtual Material defaultMaterial
		{
			[Token(Token = "0x60000C7")]
			[Address(RVA = "0x800A70", Offset = "0x7FFE70", VA = "0x10800A70", Slot = "31")]
			get
			{
				return null;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x17000034")]
		public virtual Material material
		{
			[Token(Token = "0x60000C8")]
			[Address(RVA = "0x800D20", Offset = "0x800120", VA = "0x10800D20", Slot = "32")]
			get
			{
				return null;
			}
			[Token(Token = "0x60000C9")]
			[Address(RVA = "0x800F60", Offset = "0x800360", VA = "0x10800F60", Slot = "33")]
			set
			{
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000035")]
		public virtual Material materialForRendering
		{
			[Token(Token = "0x60000CA")]
			[Address(RVA = "0x800B70", Offset = "0x7FFF70", VA = "0x10800B70", Slot = "34")]
			get
			{
				return null;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000036")]
		public virtual Texture mainTexture
		{
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0x800B20", Offset = "0x7FFF20", VA = "0x10800B20", Slot = "35")]
			get
			{
				return null;
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CC")]
		[Address(RVA = "0x7FF660", Offset = "0x7FEA60", VA = "0x107FF660", Slot = "5")]
		protected override void OnEnable()
		{
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CD")]
		[Address(RVA = "0x7FF4B0", Offset = "0x7FE8B0", VA = "0x107FF4B0", Slot = "7")]
		protected override void OnDisable()
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CE")]
		[Address(RVA = "0x7FF3F0", Offset = "0x7FE7F0", VA = "0x107FF3F0", Slot = "8")]
		protected override void OnDestroy()
		{
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000CF")]
		[Address(RVA = "0x7FF230", Offset = "0x7FE630", VA = "0x107FF230", Slot = "15")]
		protected override void OnCanvasHierarchyChanged()
		{
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D0")]
		[Address(RVA = "0x7FF340", Offset = "0x7FE740", VA = "0x107FF340", Slot = "36")]
		public virtual void OnCullingChanged()
		{
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D1")]
		[Address(RVA = "0x8000C0", Offset = "0x7FF4C0", VA = "0x108000C0", Slot = "37")]
		public virtual void Rebuild(CanvasUpdate update)
		{
		}

		// Token: 0x060000FC RID: 252 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D2")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "38")]
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D3")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "39")]
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D4")]
		[Address(RVA = "0x8006A0", Offset = "0x7FFAA0", VA = "0x108006A0", Slot = "40")]
		protected virtual void UpdateMaterial()
		{
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D5")]
		[Address(RVA = "0x800670", Offset = "0x7FFA70", VA = "0x10800670", Slot = "41")]
		protected virtual void UpdateGeometry()
		{
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D6")]
		[Address(RVA = "0x7FEBB0", Offset = "0x7FDFB0", VA = "0x107FEBB0")]
		private void DoMeshGeneration()
		{
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x7FE7D0", Offset = "0x7FDBD0", VA = "0x107FE7D0")]
		private void DoLegacyMeshGeneration()
		{
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000037")]
		protected static Mesh workerMesh
		{
			[Token(Token = "0x60000D8")]
			[Address(RVA = "0x800DF0", Offset = "0x8001F0", VA = "0x10800DF0")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000D9")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "42")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x244F0", Offset = "0x238F0")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x244F0", Offset = "0x238F0")]
		protected virtual void OnFillVBO(List<UIVertex> vbo)
		{
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000DA")]
		[Address(RVA = "0x7FFAC0", Offset = "0x7FEEC0", VA = "0x107FFAC0", Slot = "43")]
		[Obsolete]
		protected virtual void OnPopulateMesh(Mesh m)
		{
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000DB")]
		[Address(RVA = "0x7FF770", Offset = "0x7FEB70", VA = "0x107FF770", Slot = "44")]
		protected virtual void OnPopulateMesh(VertexHelper vh)
		{
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000DC")]
		[Address(RVA = "0x7FF490", Offset = "0x7FE890", VA = "0x107FF490", Slot = "13")]
		protected override void OnDidApplyAnimationProperties()
		{
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000DD")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "45")]
		public virtual void SetNativeSize()
		{
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00002460 File Offset: 0x00000660
		[Token(Token = "0x60000DE")]
		[Address(RVA = "0x7FFDF0", Offset = "0x7FF1F0", VA = "0x107FFDF0", Slot = "46")]
		public virtual bool Raycast(Vector2 sp, Camera eventCamera)
		{
			return default(bool);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00002478 File Offset: 0x00000678
		[Token(Token = "0x60000DF")]
		[Address(RVA = "0x7FFCB0", Offset = "0x7FF0B0", VA = "0x107FFCB0")]
		public Vector2 PixelAdjustPoint(Vector2 point)
		{
			return default(Vector2);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00002490 File Offset: 0x00000690
		[Token(Token = "0x60000E0")]
		[Address(RVA = "0x7FEFC0", Offset = "0x7FE3C0", VA = "0x107FEFC0")]
		public Rect GetPixelAdjustedRect()
		{
			return default(Rect);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E1")]
		[Address(RVA = "0x7FE790", Offset = "0x7FDB90", VA = "0x107FE790", Slot = "47")]
		public virtual void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
		{
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E2")]
		[Address(RVA = "0x7FE550", Offset = "0x7FD950", VA = "0x107FE550", Slot = "48")]
		public virtual void CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha, bool useRGB)
		{
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000024A8 File Offset: 0x000006A8
		[Token(Token = "0x60000E3")]
		[Address(RVA = "0x7FE470", Offset = "0x7FD870", VA = "0x107FE470")]
		private static Color CreateColorFromAlpha(float alpha)
		{
			return default(Color);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E4")]
		[Address(RVA = "0x7FE4B0", Offset = "0x7FD8B0", VA = "0x107FE4B0", Slot = "49")]
		public virtual void CrossFadeAlpha(float alpha, float duration, bool ignoreTimeScale)
		{
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E5")]
		[Address(RVA = "0x8001F0", Offset = "0x7FF5F0", VA = "0x108001F0")]
		public void RegisterDirtyLayoutCallback(UnityAction action)
		{
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E6")]
		[Address(RVA = "0x800550", Offset = "0x7FF950", VA = "0x10800550")]
		public void UnregisterDirtyLayoutCallback(UnityAction action)
		{
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E7")]
		[Address(RVA = "0x8002B0", Offset = "0x7FF6B0", VA = "0x108002B0")]
		public void RegisterDirtyVerticesCallback(UnityAction action)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E8")]
		[Address(RVA = "0x800610", Offset = "0x7FFA10", VA = "0x10800610")]
		public void UnregisterDirtyVerticesCallback(UnityAction action)
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000E9")]
		[Address(RVA = "0x800250", Offset = "0x7FF650", VA = "0x10800250")]
		public void RegisterDirtyMaterialCallback(UnityAction action)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x60000EA")]
		[Address(RVA = "0x8005B0", Offset = "0x7FF9B0", VA = "0x108005B0")]
		public void UnregisterDirtyMaterialCallback(UnityAction action)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60000EB")]
		[Address(RVA = "0x8007E0", Offset = "0x7FFBE0", VA = "0x108007E0")]
		static Graphic()
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000EC")]
		[Address(RVA = "0x3409C0", Offset = "0x33FDC0", VA = "0x103409C0", Slot = "18")]
		Transform ICanvasElement.get_transform()
		{
			return null;
		}

		// Token: 0x04000067 RID: 103
		[Token(Token = "0x400004D")]
		protected static Material s_DefaultUI;

		// Token: 0x04000068 RID: 104
		[Token(Token = "0x400004E")]
		protected static Texture2D s_WhiteTexture;

		// Token: 0x04000069 RID: 105
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400004F")]
		[SerializeField]
		[Attribute(Name = "FormerlySerializedAsAttribute", RVA = "0x24200", Offset = "0x23600")]
		protected Material m_Material;

		// Token: 0x0400006A RID: 106
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000050")]
		[SerializeField]
		private Color m_Color;

		// Token: 0x0400006B RID: 107
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000051")]
		[NonSerialized]
		protected bool m_SkipLayoutUpdate;

		// Token: 0x0400006C RID: 108
		[FieldOffset(Offset = "0x21")]
		[Token(Token = "0x4000052")]
		[NonSerialized]
		protected bool m_SkipMaterialUpdate;

		// Token: 0x0400006D RID: 109
		[FieldOffset(Offset = "0x22")]
		[Token(Token = "0x4000053")]
		[SerializeField]
		private bool m_RaycastTarget;

		// Token: 0x0400006E RID: 110
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000054")]
		[NonSerialized]
		private RectTransform m_RectTransform;

		// Token: 0x0400006F RID: 111
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000055")]
		[NonSerialized]
		private CanvasRenderer m_CanvasRenderer;

		// Token: 0x04000070 RID: 112
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000056")]
		[NonSerialized]
		private Canvas m_Canvas;

		// Token: 0x04000071 RID: 113
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000057")]
		[NonSerialized]
		private bool m_VertsDirty;

		// Token: 0x04000072 RID: 114
		[FieldOffset(Offset = "0x31")]
		[Token(Token = "0x4000058")]
		[NonSerialized]
		private bool m_MaterialDirty;

		// Token: 0x04000073 RID: 115
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000059")]
		[NonSerialized]
		protected UnityAction m_OnDirtyLayoutCallback;

		// Token: 0x04000074 RID: 116
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x400005A")]
		[NonSerialized]
		protected UnityAction m_OnDirtyVertsCallback;

		// Token: 0x04000075 RID: 117
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x400005B")]
		[NonSerialized]
		protected UnityAction m_OnDirtyMaterialCallback;

		// Token: 0x04000076 RID: 118
		[Token(Token = "0x400005C")]
		[NonSerialized]
		protected static Mesh s_Mesh;

		// Token: 0x04000077 RID: 119
		[Token(Token = "0x400005D")]
		[NonSerialized]
		private static readonly VertexHelper s_VertexHelper;

		// Token: 0x04000078 RID: 120
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400005E")]
		[NonSerialized]
		protected Mesh m_CachedMesh;

		// Token: 0x04000079 RID: 121
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x400005F")]
		[NonSerialized]
		protected Vector2[] m_CachedUvs;

		// Token: 0x0400007A RID: 122
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000060")]
		[NonSerialized]
		private readonly TweenRunner<ColorTween> m_ColorTweenRunner;

		// Token: 0x0400007B RID: 123
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x4000061")]
		[CompilerGenerated]
		private bool <useLegacyMeshGeneration>k__BackingField;
	}
}
