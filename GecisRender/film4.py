# Kafa Nereye Biz Oraya — dünya geçiş filmleri (EEVEE, 9 sn = 216 kare, 24 fps)
# World transition films (EEVEE, 9 s = 216 frames, 24 fps).
# Defter eski dünyadan kalkar, evin koridorundan uçar, yeni dünyaya iner; BEDEN defterin kenarına tutunur.
# The notebook lifts off the old world, flies down the house corridor and lands in the new one; BEDEN hangs on to its edge.
# Kullanım / usage:  blender -b --factory-startup --python film4.py -- --set Mutfak --m <modeller> --cikti <klasor> [--ornek 48] [--onizle 10,200]
import bpy, math, sys, os, random
from mathutils import Vector, Matrix

ARG = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(ad, n=1, vars=None):
    if ad not in ARG: return vars
    i = ARG.index(ad); return ARG[i + 1] if n == 1 else ARG[i + 1:i + 1 + n]

SET = arg("--set", vars="Mutfak")
M = arg("--m", vars="/tmp/i3/m/").rstrip("/\\") + os.sep
CIKTI = arg("--cikti", vars="/tmp/i3/cikti").rstrip("/\\") + os.sep
ONIZ = arg("--onizle", vars=None)
COZ = [int(v) for v in arg("--cozunurluk", 2, ["1920", "1080"])]
FPS = 24
random.seed(7)

# Çekimlerin global kare aralıkları — global frame ranges of the shots
a, b = 1, 216

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene; sc.render.fps = FPS

# ============================== Yardımcılar — Helpers ==============================
def lin(h):
    h = h.lstrip('#'); return tuple(((int(h[i:i + 2], 16) / 255) ** 2.2) for i in (0, 2, 4))

def mat(ad, h, rough=0.6, metal=0.0, emis=0.0, alfa=1.0):
    m = bpy.data.materials.get(ad)
    if m: return m
    m = bpy.data.materials.new(ad)
    try: m.use_nodes = True
    except Exception: pass
    p = m.node_tree.nodes.get("Principled BSDF")
    c = lin(h) if isinstance(h, str) else h
    p.inputs["Base Color"].default_value = (*c, 1); p.inputs["Roughness"].default_value = rough; p.inputs["Metallic"].default_value = metal
    if emis > 0:
        p.inputs["Emission Color"].default_value = (*c, 1); p.inputs["Emission Strength"].default_value = emis
    if alfa < 1:
        p.inputs["Alpha"].default_value = alfa
        m.surface_render_method = 'BLENDED'
    m.diffuse_color = (*c, 1)
    return m

def emis_anim(m, kareler):
    """Işıma gücünü karelere göre anahtarla — keyframe emission strength"""
    i = m.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"]
    for f, v in kareler: i.default_value = v; i.keyframe_insert("default_value", frame=f)

CIZGI = 0.03                          # dünya biriminde kontur kalınlığı — outline thickness in world units
def kontur(o, kalin=None):
    """Ters kabuk kontur (oyundaki çizgi görünümü) — inverted-hull outline (the in-game ink look)"""
    if o.type != 'MESH' or not o.data.polygons: return
    if any(m.type == 'SOLIDIFY' for m in o.modifiers): return
    s = max(1e-6, o.matrix_world.to_scale()[0])
    cm = mat("Kontur", "#1C1820", 0.9)
    cm.use_backface_culling = True; cm.use_backface_culling_shadow = True
    n = len(o.material_slots)
    if n == 0: o.data.materials.append(mat("Duz", "#CCCCCC")); n = 1
    o.data.materials.append(cm)
    md = o.modifiers.new("Kontur", 'SOLIDIFY')
    md.thickness = (kalin or CIZGI) / s; md.offset = 1.0; md.use_flip_normals = True
    md.use_rim = False; md.material_offset = n; md.use_even_offset = False

def al(ad, p=(0, 0, 0), yaw=0, s=1.0, ebeveyn=None, cizgi=True, golge=True):
    once = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=M + ad + ".fbx")
    yeni = [o for o in bpy.data.objects if o not in once]
    kok = bpy.data.objects.new(ad + "_kok", None); sc.collection.objects.link(kok)
    for o in yeni:
        if o.parent is None: o.parent = kok
        if o.type == 'MESH':
            for sl in o.material_slots:
                if sl.material and sl.material.name.startswith("Cizgi"):
                    sl.material.use_backface_culling = True; sl.material.use_backface_culling_shadow = True
            if not golge: o.visible_shadow = False
    kok.location = p; kok.rotation_euler = (0, 0, math.radians(yaw)); kok.scale = (s, s, s)
    if ebeveyn: kok.parent = ebeveyn
    if cizgi:
        bpy.context.view_layer.update()
        for o in yeni: kontur(o)
    return kok

def kutu(ad, p, boy, m, bevel=0.0, ebeveyn=None):
    bpy.ops.mesh.primitive_cube_add(location=p); o = bpy.context.active_object; o.name = ad
    o.scale = (boy[0] / 2, boy[1] / 2, boy[2] / 2); o.data.materials.append(m)
    if bevel or ebeveyn is None:
        bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bevel:
        md = o.modifiers.new("b", 'BEVEL'); md.width = bevel; md.segments = 3
    if ebeveyn: o.parent = ebeveyn
    return o

def silindir(ad, p, r, h, m, v=48, rot=(0, 0, 0)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=h, location=p, rotation=rot); o = bpy.context.active_object; o.name = ad
    o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o

def kure(ad, p, r, m, seg=24):
    bpy.ops.mesh.primitive_uv_sphere_add(radius=r, location=p, segments=seg, ring_count=seg // 2); o = bpy.context.active_object; o.name = ad
    o.data.materials.append(m); bpy.ops.object.shade_smooth(); return o

def fcs(o):
    """Blender 5 katmanlı eylem eğrileri — fcurves of layered actions"""
    ad_ = o.animation_data
    if not ad_ or not ad_.action: return []
    act = ad_.action
    if hasattr(act, "fcurves"): return list(act.fcurves)
    out = []
    for ly in act.layers:
        for st in ly.strips:
            for cb in st.channelbags: out += list(cb.fcurves)
    return out

def kf(o, f, loc=None, rot=None, scale=None):
    if loc is not None: o.location = loc; o.keyframe_insert("location", frame=f)
    if rot is not None: o.rotation_euler = [math.radians(v) for v in rot]; o.keyframe_insert("rotation_euler", frame=f)
    if scale is not None:
        o.scale = scale if isinstance(scale, (tuple, list)) else (scale, scale, scale); o.keyframe_insert("scale", frame=f)

def enerji(l, kareler):
    for f, v in kareler: l.data.energy = v; l.data.keyframe_insert("energy", frame=f)

def isik(tip, ad, p, guc, renk="#FFFFFF", boy=1.0, hedef=None, aci=50):
    d = bpy.data.lights.new(ad, tip); d.energy = guc; d.color = lin(renk)
    if tip == 'AREA': d.size = boy
    if tip == 'SPOT': d.spot_size = math.radians(aci); d.spot_blend = 0.45
    if tip in ('POINT', 'SPOT'): d.shadow_soft_size = boy
    if tip == 'SUN': d.angle = math.radians(boy)
    o = bpy.data.objects.new(ad, d); sc.collection.objects.link(o); o.location = p
    if hedef is not None:
        o.rotation_euler = (Vector(hedef) - Vector(p)).to_track_quat('-Z', 'Y').to_euler()
    return o

def sil_malzeme(kok, adlar):
    """Belirtilen malzemeli yüzleri sil — delete faces that use the given materials"""
    import bmesh
    for o in kok.children_recursive:
        if o.type != 'MESH': continue
        idx = {i for i, sl in enumerate(o.material_slots) if sl.material and sl.material.name.split('.')[0] in adlar}
        if not idx: continue
        bm = bmesh.new(); bm.from_mesh(o.data)
        bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in idx], context='FACES')
        bm.to_mesh(o.data); bm.free()

def isiltili_saydam(ad, h, guc, opak):
    """Işıktan etkilenmeyen yarı saydam ışıma (huzme) — unlit semi-transparent glow (light beam)"""
    m = bpy.data.materials.new(ad); m.use_nodes = True; nt = m.node_tree
    for n in list(nt.nodes): nt.nodes.remove(n)
    out = nt.nodes.new("ShaderNodeOutputMaterial"); mix = nt.nodes.new("ShaderNodeMixShader")
    tr = nt.nodes.new("ShaderNodeBsdfTransparent"); em = nt.nodes.new("ShaderNodeEmission")
    em.inputs[0].default_value = (*lin(h), 1); em.inputs[1].default_value = guc; mix.inputs[0].default_value = opak
    nt.links.new(tr.outputs[0], mix.inputs[1]); nt.links.new(em.outputs[0], mix.inputs[2]); nt.links.new(mix.outputs[0], out.inputs[0])
    m.surface_render_method = 'BLENDED'; m.use_backface_culling = False
    return m

def yon(dx, dy):
    """+Y önlü modeli (dx,dy) yönüne çeviren yaw — yaw turning a +Y-front model toward (dx,dy)"""
    return math.degrees(math.atan2(-dx, dy))

# ---------------- Karakterler — Characters ----------------
RENK = {"Kafa": "#F6A33C", "Kulaklik": "#2B2E36", "Kas": "#5B3A24", "Yanak": "#F28C8C", "Gozbebek": "#1B1B22",
        "Cizgi": "#15151C", "Beden": "#4F86E0", "Karin": "#F3EFE6", "BedenKoyu": "#3963B4", "Ayakkabi": "#E24C4C",
        "Taban": "#F3EFE6", "Goz": "#FFFFFF", "Parlama": "#FFFFFF"}
def karakter(ad, p, yaw, kulak, s=1.0, ebeveyn=None):
    k = al("Karakter", p, yaw, s, ebeveyn, cizgi=False); k.name = ad
    for c in k.children: c.location.z += 1.008      # orijin ayak hizasına — origin to the feet
    renk = dict(RENK); renk["KulaklikRenk"] = kulak
    for o in k.children_recursive:
        if o.type != 'MESH': continue
        for i, sl in enumerate(o.material_slots):
            if sl.material is None: continue
            t = sl.material.name.split('.')[0]
            if t in renk:
                m = mat(ad + "_" + t, renk[t], 0.15 if t in ("Goz", "Parlama") else 0.5)
                if t == "Cizgi": m.use_backface_culling = True; m.use_backface_culling_shadow = True
                o.material_slots[i].material = m
    return k

def parca(k, ad):
    for o in k.children_recursive:
        if o.name.split('.')[0] == ad: return o

def yuru(k, f0, f1, adim=7, genlik=28):
    bs, bl, ks, kl, kafa = (parca(k, n) for n in ("BacakSag", "BacakSol", "KolSag", "KolSol", "Kafa"))
    n = max(1, (f1 - f0) // adim)
    for i in range(n + 1):
        f = f0 + i * adim; v = (genlik if i % 2 else -genlik) if i < n else 0
        for o, s in ((bs, 1), (bl, -1), (ks, -0.8), (kl, 0.8)):
            if o: kf(o, f, rot=(v * s, 0, 0))
        if kafa: kf(kafa, f, rot=(0, 0, (4 if i % 2 else -4) if i < n else 0))

def nefes(k, f0, f1, aci=4):
    kafa = parca(k, "Kafa")
    if kafa:
        for f in range(f0, f1, 16): kf(kafa, f, rot=(0, 0, aci if (f // 16) % 2 else -aci))

def el_salla(k, f0, f1, kol="KolSag"):
    o = parca(k, kol); yon_ = 1 if kol == "KolSag" else -1
    if not o: return
    kf(o, f0 - 4, rot=(0, 0, 0))
    for i, f in enumerate(range(f0, f1, 6)): kf(o, f, rot=(0, 0, yon_ * (150 if i % 2 else 115)))
    kf(o, f1 + 4, rot=(0, 0, 0))

def isaret_et(k, f0, f1):
    o = parca(k, "KolSag")
    if not o: return
    kf(o, f0 - 5, rot=(0, 0, 0)); kf(o, f0 + 3, rot=(0, 0, 160)); kf(o, f1, rot=(0, 0, 160)); kf(o, f1 + 6, rot=(0, 0, 0))

def it(k, f0, f1):
    """İtme pozu: iki kol önde — pushing pose: both arms forward"""
    for n in ("KolSag", "KolSol"):
        o = parca(k, n)
        if o: kf(o, f0 - 4, rot=(0, 0, 0)); kf(o, f0, rot=(-80, 0, 0)); kf(o, f1, rot=(-80, 0, 0)); kf(o, f1 + 5, rot=(0, 0, 0))

def zipla(o, f0, p0, p1, yuk, sure=12):
    p0 = Vector(p0); p1 = Vector(p1)
    for i in range(sure + 1):
        t = i / sure; kf(o, f0 + i, loc=p0.lerp(p1, t) + Vector((0, 0, yuk * 4 * t * (1 - t))))

# ---------------- Render ayarları — Render settings ----------------
sc.render.engine = 'BLENDER_EEVEE'
ev = sc.eevee
ev.taa_render_samples = int(arg("--ornek", vars="48"))
for ad_, v in (("use_shadows", True), ("use_raytracing", False), ("shadow_ray_count", 2), ("shadow_step_count", 6),
               ("use_volumetric_shadows", False), ("clamp_surface_indirect", 10.0)):
    try: setattr(ev, ad_, v)
    except Exception: pass
sc.render.resolution_x, sc.render.resolution_y = COZ
sc.render.film_transparent = False
sc.view_settings.view_transform = 'AgX'
try: sc.view_settings.look = 'AgX - Medium High Contrast'
except Exception: pass
w = bpy.data.worlds.new("Dunya"); sc.world = w
try: w.use_nodes = True
except Exception: pass
bg = w.node_tree.nodes.get("Background")
def dunya(h, guc): bg.inputs[0].default_value = (*lin(h), 1); bg.inputs[1].default_value = guc

cam_d = bpy.data.cameras.new("Kam"); cam_d.lens = 35; cam_d.clip_start = 0.05; cam_d.clip_end = 3000
cam = bpy.data.objects.new("Kam", cam_d); sc.collection.objects.link(cam); sc.camera = cam
hedef = bpy.data.objects.new("Hedef", None); sc.collection.objects.link(hedef)
tc = cam.constraints.new('TRACK_TO'); tc.target = hedef; tc.track_axis = 'TRACK_NEGATIVE_Z'; tc.up_axis = 'UP_Y'
cam_d.dof.focus_object = hedef
KESME = set()
def kam(f, p, h, lens=None, fstop=None, kesme=False):
    """Kamera anahtarı; kesme=True ise bu karede sert kesme — camera key; kesme=True makes a hard cut here"""
    kf(cam, f, loc=Vector(p)); kf(hedef, f, loc=Vector(h))
    if lens: cam_d.lens = lens; cam_d.keyframe_insert("lens", frame=f)
    if fstop is not None:
        cam_d.dof.use_dof = fstop > 0; cam_d.dof.aperture_fstop = max(fstop, 0.1)
        cam_d.dof.keyframe_insert("use_dof", frame=f); cam_d.dof.keyframe_insert("aperture_fstop", frame=f)
    if kesme: KESME.add(f)

def kamera_egrileri():
    """Çekim içinde yumuşak, kesmelerde sabit — smooth within shots, constant across cuts"""
    for o in (cam, hedef, cam_d, cam_d.dof):
        hedefler = [o]
        for x in hedefler:
            ad_ = getattr(x, "animation_data", None)
            if not ad_ or not ad_.action: continue
            for fc in fcs(x):
                pts = fc.keyframe_points
                for i, k in enumerate(pts):
                    son = pts[i + 1].co[0] if i + 1 < len(pts) else None
                    k.interpolation = 'CONSTANT' if (son is not None and int(round(son)) in KESME) else 'BEZIER'

def kurgu_bitir():
    kamera_egrileri()
    sc.frame_start = a; sc.frame_end = b
    os.makedirs(CIKTI, exist_ok=True)
    if ONIZ:
        for f in [int(v) for v in ONIZ.split(",")]:
            sc.frame_set(f); sc.render.filepath = CIKTI + "%s_%04d.png" % (SET, f)
            sc.render.image_settings.file_format = 'PNG'; bpy.ops.render.render(write_still=True)
        return
    r = sc.render; r.image_settings.media_type = 'VIDEO'; r.image_settings.file_format = 'FFMPEG'
    ff = r.ffmpeg; ff.format = 'MPEG4'; ff.codec = 'H264'; ff.constant_rate_factor = 'HIGH'
    ff.ffmpeg_preset = 'GOOD'; ff.gopsize = 12; ff.use_max_b_frames = False; ff.audio_codec = 'NONE'
    r.filepath = CIKTI + "%s_" % SET
    bpy.ops.render.render(animation=True)
    open(CIKTI + "bitti_%s.txt" % SET, "w").write("ok")

# ---------------- Oda kabuğu — Room shell ----------------
def oda(gen, der, yuk, duvar, zemin, arka_y=None, sol=True, sag=False, supurgelik="#F4EFE6"):
    arka_y = der / 2 if arka_y is None else arka_y
    kutu("Zemin", (0, arka_y - der / 2, -0.1), (gen, der, 0.2), zemin)
    kutu("DuvarArka", (0, arka_y + 0.15, yuk / 2), (gen, 0.3, yuk), duvar)
    sm = mat("Supurgelik", supurgelik, 0.5)
    kutu("SupArka", (0, arka_y - 0.12, 0.3), (gen, 0.25, 0.6), sm)
    for kenar, x in (("Sol", -gen / 2), ("Sag", gen / 2)):
        if (kenar == "Sol" and sol) or (kenar == "Sag" and sag):
            kutu("Duvar" + kenar, (x, arka_y - der / 2, yuk / 2), (0.3, der, yuk), duvar)
            kutu("Sup" + kenar, (x + (0.12 if x < 0 else -0.12), arka_y - der / 2, 0.3), (0.25, der, 0.6), sm)

def uc_isik(merkez, sicak="#FFE4C2", soguk="#BFD3FF", guc=1.0, yuk=14):
    c = Vector(merkez)
    isik('AREA', "Ana", c + Vector((-9, -12, yuk)), 3200 * guc, sicak, 6, c + Vector((0, 1, 1)))
    isik('AREA', "Dolgu", c + Vector((12, -9, 7)), 900 * guc, soguk, 9, c)
    isik('AREA', "Arka", c + Vector((4, 10, yuk + 2)), 1500 * guc, "#FFF4E0", 6, c)

def sabit_karakter_bekle(k, f0, f1): nefes(k, f0, f1)


# =========================================================================================
#   DÜNYA GEÇİŞİ — WORLD TRANSITION  (1 birim ≈ 1 cm; defter 29 x 20)
# =========================================================================================
CIZGI = 0.035
ESKI = Vector((0, 0, 0)); YENI = Vector((4000, 0, 0)); KOR = Vector((0, 4000, 0))
GECIS = {"Mutfak": ("masa", "mutfak"), "Cocuk": ("mutfak", "cocuk"), "Bahce": ("cocuk", "bahce"), "Banyo": ("bahce", "banyo"),
         "OyunOdasi": ("banyo", "oyun"), "CatiKati": ("oyun", "cati"), "SonSayfa": ("cati", "masa")}
ESKI_AD, YENI_AD = GECIS[SET]

def V(o, x, y, z): return o + Vector((x, y, z))

def zemin(o, gen, der, renk, rough=0.5, y0=-10):
    kutu("Zemin", V(o, 0, y0, -1.0), (gen, der, 2.0), mat("Zemin" + renk, renk, rough))

def duvar(o, y, renk, gen=600, yuk=300, z0=-1):
    kutu("Duvar", V(o, 0, y + 1, z0 + yuk / 2), (gen, 2, yuk), mat("Duvar" + renk, renk, 0.85))

def fayans(o, y, x0, x1, z0, z1, a_, b_, boy=8.0):
    ma, mb = mat("Fay" + a_, a_, 0.25), mat("Fay" + b_, b_, 0.25)
    x = x0; i = 0
    while x < x1:
        z = z0; j = 0
        while z < z1:
            kutu("Fayans", V(o, x + boy / 2, y - 0.2, z + boy / 2), (boy - 0.5, 0.4, boy - 0.5), ma if (i + j) % 2 else mb)
            z += boy; j += 1
        x += boy; i += 1

def dunya_kur(ad, o):
    """Defterin oturduğu yüzey ve çevresi; dünya rengi döner — surface and surroundings of the notebook; returns the world colour"""
    if ad == "masa":
        kutu("MasaUst", V(o, 0, -6, -2), (130, 76, 4), mat("Masa", "#B57A45", 0.45), 0.4)
        duvar(o, 46, "#2C3E73")
        kutu("GeceGok", V(o, -36, 45.2, 46), (34, 0.5, 44), mat("GeceGok", "#2A3D80", 0.8, emis=0.8))
        kure("Ay", V(o, -44, 44.6, 58), 4.5, mat("AyMat", "#FFF2CF", 0.5, emis=8))
        pc = mat("PencereCerceve", "#EDE6D6", 0.5)
        for dx, dz, bx, bz in ((0, 23, 37, 2.5), (0, -23, 37, 2.5), (-18, 0, 2.5, 48), (18, 0, 2.5, 48), (0, 0, 1.5, 46)):
            kutu("PC", V(o, -36 + dx, 44.2, 46 + dz), (bx, 2.2, bz), pc)
        lamba = al("Lamba", V(o, -17, -14, 0), -58)
        for x in lamba.children_recursive:
            if x.type == 'MESH': x.visible_shadow = False
        al("Kitaplar", V(o, -32, -4, 0), 8); al("Kalem", V(o, 14, -24, 0), 8); al("Kupa", V(o, 28, -8, 0), -20)
        al("Silgi", V(o, -18, -24, 0), -20)
        isik('AREA', "AyIsigi", V(o, -36, 38, 50), 60000, "#9DB6FF", 30, V(o, 0, -6, 0))
        isik('AREA', "OdaIsigi", V(o, 20, -110, 120), 150000, "#FFE0B8", 90, V(o, 0, -10, -10))
        isik('SPOT', "LambaSpot", V(o, -12.5, -11, 8.6), 22000, "#FFD9A0", 0.35, V(o, 8, 0, 4), 46)
        isik('AREA', "Dolgu", V(o, 40, -60, 25), 15000, "#8C9EEA", 30, V(o, 0, -4, 4))
        return "#16214A"
    if ad == "mutfak":
        kutu("Tezgah", V(o, 0, -4, -2.5), (170, 84, 5), mat("Mermer", "#EFE6D6", 0.25), 0.5)
        kutu("TezgahOn", V(o, 0, -46.5, -12), (170, 2, 20), mat("DolapNane", "#9FD3C2", 0.5))
        duvar(o, 40, "#F1D6A2")
        fayans(o, 40, -85, 85, 0, 34, "#F7E7C6", "#EBD3A6")
        al("Mutfak_Pencere", V(o, -42, 40, 34), 0, 30)
        al("Mutfak_Raf", V(o, 34, 40, 52), 0, 26)
        al("Mutfak_KepceAskisi", V(o, 36, 40, 34), 0, 18)
        al("Mutfak_Semaver", V(o, 36, 8, 0), -20, 15)
        isik('AREA', "Gunes", V(o, -42, 20, 60), 90000, "#FFF1D2", 40, V(o, 0, -10, 0))
        isik('AREA', "Ana", V(o, 30, -110, 110), 120000, "#FFE6C8", 90, V(o, 0, -6, 0))
        isik('AREA', "Dolgu", V(o, -60, -60, 30), 20000, "#CFE3FF", 40, V(o, 0, 0, 5))
        return "#F3E2C4"
    if ad == "cocuk":
        zemin(o, 500, 400, "#D9B98C", 0.5)
        hali = al("Cocuk_Hali", V(o, 0, -20, 0.02), 0, 34, cizgi=False); hali.scale = (34, 34, 1)
        duvar(o, 70, "#A9D8BD")
        al("Cocuk_Pencere", V(o, -50, 70, 45), 0, 26)
        al("Cocuk_Raf", V(o, 50, 70, 60), 0, 34)
        al("Cocuk_SallananAt", V(o, 52, 18, 0), -30, 34)
        al("Cocuk_Bloklar", V(o, -38, -6, 0), 20, 10)
        al("Cocuk_TrenLokomotif", V(o, -26, -30, 0), 60, 11)
        al("Oyuncak_Top", V(o, 34, -28, 0), 0, 8)
        isik('AREA', "Gunes", V(o, -50, 40, 80), 90000, "#FFF4DE", 50, V(o, 0, -10, 0))
        isik('AREA', "Ana", V(o, 30, -120, 110), 130000, "#FFE9CF", 90, V(o, 0, -6, 0))
        isik('AREA', "Dolgu", V(o, 60, -40, 30), 20000, "#CFE8FF", 40, V(o, 0, 0, 5))
        return "#E3F1E8"
    if ad == "bahce":
        zemin(o, 800, 800, "#4E8C42", 0.9, y0=50)
        al("Bahce_AlcakCit", V(o, -30, 70, 0), 0, 24)
        al("Bahce_AlcakCit", V(o, 380, 70, 0), 0, 24)
        al("Bahce_Aycicegi", V(o, -48, 28, 0), 0, 30)
        al("Bahce_Saksi_1", V(o, 38, 14, 0), 0, 20)
        al("Bahce_Fener", V(o, 52, -6, 0), 0, 26)
        ay = al("Bahce_Ay", V(o, -70, 260, 110), 0, 18, cizgi=False)
        for x in ay.children_recursive:
            if x.type == 'MESH':
                for sl in x.material_slots: sl.material = mat("AyIsilti", "#FFF1C9", 0.5, emis=6)
        isik('POINT', "FenerIsik", V(o, 52, -6, 47), 60000, "#FFC774", 3)
        bm = mat("AtesBocegi", "#FFF08A", 0.4, emis=25)
        for i in range(18):
            p0 = V(o, random.uniform(-70, 70), random.uniform(-20, 60), random.uniform(5, 50))
            bc = kure("Bocek%d" % i, tuple(p0), 0.45, bm, 8); bc.visible_shadow = False
            for f in range(a, b + 40, 40): kf(bc, f, loc=p0 + Vector((random.uniform(-5, 5), random.uniform(-3, 3), random.uniform(-3, 3))))
        isik('SUN', "AyIsigi", V(o, 0, 0, 300), 2.2, "#B4C6FF", 2, V(o, 40, -80, 0))
        isik('AREA', "Dolgu", V(o, -20, -110, 60), 150000, "#D6CCEE", 90, V(o, 0, 0, 5))
        isik('AREA', "Sicak", V(o, 60, -40, 40), 40000, "#FFC98A", 40, V(o, 0, 0, 5))
        return "#33497F"
    if ad == "banyo":
        kutu("ZeminA", V(o, 0, -10, -1), (500, 400, 2), mat("BanyoZemin", "#F2F3EF", 0.3))
        for i in range(-12, 13):
            for j in range(-10, 4):
                if (i + j) % 2 == 0: kutu("ZFay", V(o, i * 16, j * 16, 0.05), (15.4, 15.4, 0.1), mat("ZFay", "#BFE2EF", 0.25))
        duvar(o, 64, "#BFE2EF")
        fayans(o, 64, -120, 160, 0, 120, "#D7EFF7", "#C4E6F2", 12)
        al("Banyo_Kuvet", V(o, 100, 24, 0), 0, 45)
        pas = al("Banyo_Paspas", V(o, 4, -26, 0.12), 0, 24, cizgi=False); pas.scale = (24, 24, 1)
        al("Banyo_Ordek", V(o, -34, -14, 4), 30, 14)
        al("Banyo_HavluAskisi", V(o, -40, 64, 50), 0, 30)
        al("Banyo_Pencere", V(o, 20, 64, 75), 0, 26)
        isik('AREA', "Gunes", V(o, 20, 40, 120), 90000, "#F4FAFF", 50, V(o, 0, -10, 0))
        isik('AREA', "Ana", V(o, -30, -120, 110), 120000, "#F4F8FF", 90, V(o, 0, -6, 0))
        isik('AREA', "Dolgu", V(o, 70, -50, 30), 20000, "#FFE9D6", 40, V(o, 0, 0, 5))
        return "#DDEFF5"
    if ad == "oyun":
        zemin(o, 500, 400, "#D8B489", 0.5)
        hali = al("Oyun_Hali", V(o, 0, -20, 0.02), 0, 34, cizgi=False); hali.scale = (34, 34, 1)
        duvar(o, 70, "#F5C3D6")
        al("Oyun_Pencere", V(o, 40, 70, 40), 0, 24)
        al("Oyun_UzayPosteri", V(o, -50, 70, 50), 0, 24)
        al("Oyun_Hediye", V(o, -42, 10, 0), 20, 26); al("Oyun_Hediye2", V(o, -58, -14, 0), -10, 22)
        al("Oyuncak_Bloklar", V(o, 42, -2, 0), -15, 12)
        al("Oyun_Roket", V(o, 62, 26, 0), 0, 20)
        bal = al("Balon", V(o, 28, 26, 30), 0, 10)
        for f in range(a, b + 30, 30): kf(bal, f, loc=V(o, 28, 26, 30 + (2 if (f // 30) % 2 else -2)))
        isik('AREA', "Gunes", V(o, 40, 40, 80), 90000, "#FFF4E4", 50, V(o, 0, -10, 0))
        isik('AREA', "Ana", V(o, -30, -120, 110), 130000, "#FFE9DC", 90, V(o, 0, -6, 0))
        isik('AREA', "Dolgu", V(o, 60, -40, 30), 20000, "#E3D6FF", 40, V(o, 0, 0, 5))
        return "#FBE5EE"
    if ad == "cati":
        zemin(o, 500, 400, "#6E4A2F", 0.6)
        for i in range(-12, 13): kutu("Tahta", V(o, i * 20, -10, 0.05), (0.6, 400, 0.12), mat("TahtaArasi", "#4A3020", 0.7))
        duvar(o, 70, "#7A5638")
        for x in range(-150, 151, 60): kutu("Kiris", V(o, x, 69, 100), (6, 3, 200), mat("Kiris", "#4A3020", 0.7))
        al("Cati_Bavul", V(o, -52, 14, 0), 15, 40)
        al("Cati_SandikGovde", V(o, 56, 26, 0), -20, 26)
        al("Cati_Kitaplar", V(o, 36, -18, 0), 30, 18)
        al("Cati_Lamba", V(o, -60, -16, 0), 0, 26)
        isik('POINT', "AbajurIsik", V(o, -60, -16, 42), 30000, "#FFB45E", 4)
        isik('SPOT', "PencereIsik", V(o, -20, 70, 130), 260000, "#FFE6B0", 2, V(o, -5, -10, 0), 34)
        tm = mat("Toz", "#FFE9C4", 0.4, emis=6)
        for i in range(30):
            p0 = V(o, random.uniform(-40, 20), random.uniform(-20, 60), random.uniform(10, 80))
            t_ = kure("Toz%d" % i, tuple(p0), 0.18, tm, 6); t_.visible_shadow = False
            for f in range(a, b + 60, 60): kf(t_, f, loc=p0 + Vector((random.uniform(-3, 3), random.uniform(-3, 3), random.uniform(-2, 2))))
        isik('AREA', "Ana", V(o, 20, -120, 100), 110000, "#FFD6A0", 90, V(o, 0, -6, 0))
        isik('AREA', "Dolgu", V(o, -70, -50, 30), 12000, "#9CA9D9", 40, V(o, 0, 0, 5))
        return "#2E2219"

def koridor_kur(o):
    zemin(o, 1600, 400, "#8A5E3C", 0.5, y0=0)
    for i in range(-40, 41): kutu("Parke", V(o, i * 20, 0, 0.05), (0.5, 400, 0.12), mat("ParkeArasi", "#6B442A", 0.6))
    duvar(o, 90, "#E8D3B0", gen=1600, yuk=300)
    kutu("Supurgelik", V(o, 0, 88, 6), (1600, 2, 12), mat("Supurgelik", "#F4EFE6", 0.5))
    renkler = ["#9FD3C2", "#A9D8BD", "#F5C3D6", "#BFE2EF", "#F1D6A2", "#C9B6E8", "#F6B28A"]
    for k, x in enumerate(range(-700, 701, 170)):
        al("Kapi_Cerceve", V(o, x, 89, 0), 0, 85)
        kp = al("Kapi_Panel", V(o, x - 0.64 * 85, 88, 0), 0, 85)
        kp.rotation_euler = (0, 0, math.radians(180 + 35))
        for c in kp.children_recursive:
            if c.type == 'MESH':
                for sl in c.material_slots:
                    if sl.material and sl.material.name.startswith("Kapi"): sl.material = mat("KapiR%d" % k, renkler[k % len(renkler)], 0.5)
        kutu("KapiIsik", V(o, x, 89.6, 103), (118, 0.5, 206), mat("KapiIsik", "#FFD79A", 0.4, emis=2.0))
        isik('POINT', "Aplik%d" % k, V(o, x + 85, 80, 170), 40000, "#FFD6A0", 6)
    isik('AREA', "KorAna", V(o, 0, -150, 160), 300000, "#FFE6C8", 300, V(o, 0, 60, 40))
    return "#3A2A20"

r_eski = dunya_kur(ESKI_AD, ESKI)
r_yeni = dunya_kur(YENI_AD, YENI)
r_kor = koridor_kur(KOR)
for f, h in ((1, r_eski), (82, r_eski), (83, r_kor), (122, r_kor), (123, r_yeni), (216, r_yeni)):
    bg.inputs[0].default_value = (*lin(h), 1); bg.inputs[0].keyframe_insert("default_value", frame=f)
bg.inputs[1].default_value = 0.6
for fc in (w.node_tree.animation_data.action and fcs(w.node_tree) or []):
    for k in fc.keyframe_points: k.interpolation = 'CONSTANT'

# --- Defter düzeneği: defter + sayfa çerçevesi + KAFA — the notebook rig: notebook + page frame + KAFA ---
rig = bpy.data.objects.new("DefterRig", None); sc.collection.objects.link(rig)
al("Defter", (0, 0, 0), 0, 1, rig, cizgi=False)
sayfa = bpy.data.objects.new("Sayfa", None); sc.collection.objects.link(sayfa); sayfa.parent = rig
sayfa.location = (2.0, 0.714, 0); sayfa.rotation_euler = (0, 0, math.radians(-10.0))
mMur = mat("Murekkep", "#2A3352", 0.7)
kutu("CizgiZemin", (5.6, -0.05, 1.94), (13.6, 0.04, 0.12), mMur, ebeveyn=sayfa)
kafa = karakter("KAFA", (4.5, -0.28, 2.0), 180, "#FF6B3D", 1.0, ebeveyn=sayfa)
kafa.scale = (1.0, 0.42, 1.0)

def kolay_gir(t): return t * t
def kolay_cik(t): return 1 - (1 - t) ** 2
def rig_konum(f):
    """Defterin her karedeki yeri ve eğimi — the notebook's position and tilt for each frame"""
    rnd = random.Random(f)
    if f < 34: return ESKI.copy(), 0.0
    if f < 48: return ESKI + Vector((rnd.uniform(-0.3, 0.3), rnd.uniform(-0.15, 0.15), rnd.uniform(0, 0.25))), rnd.uniform(-1.2, 1.2)
    if f <= 82:
        t = (f - 48) / 34; return ESKI + Vector((0, 0, 75 * kolay_gir(t))), 6 * t
    if f <= 122:
        t = (f - 83) / 39; return KOR + Vector((-260 + 520 * t, 0, 55 + 3 * math.sin(t * 9))), 8 + 3 * math.sin(t * 6)
    if f <= 146:
        t = (f - 123) / 23; return YENI + Vector((0, 0, 75 * (1 - kolay_cik(t)))), 6 * (1 - t)
    if f <= 154: return YENI + Vector((0, 0, 2.5 * math.sin(math.pi * (f - 146) / 8))), 0.0
    return YENI.copy(), 0.0
for f in range(a, b + 1):
    p, egim = rig_konum(f); kf(rig, f, loc=p, rot=(egim, 0, 0))
for fc in fcs(rig):
    for k in fc.keyframe_points: k.interpolation = 'LINEAR'

# --- BEDEN: defterin önünde durur, kalkarken alt kenara tutunur, inişte düşer — BEDEN stands in front, grabs the bottom edge, drops on landing ---
beden = karakter("BEDEN", ESKI + Vector((-7, -1.7, 0)), 0, "#4FA3FF", 1.0)
BOFS = Vector((-7, -1.7, 0))
def kollar_yukari(k, f0, f1):
    for n, z in (("KolSag", 168), ("KolSol", -168)):
        o = parca(k, n)
        if o: kf(o, f0 - 4, rot=(0, 0, 0)); kf(o, f0, rot=(0, 0, z)); kf(o, f1, rot=(0, 0, z)); kf(o, f1 + 5, rot=(0, 0, 0))
for f in range(a, b + 1):
    p, _ = rig_konum(f)
    if f < 46: hedefp = ESKI + BOFS; yaw = 0 if f < 36 else 180
    elif f <= 82: hedefp = Vector((p.x + BOFS.x, p.y + BOFS.y, max(0.0, p.z - 2.55))); yaw = 180
    elif f <= 122: hedefp = Vector((p.x + BOFS.x, p.y + BOFS.y, p.z - 2.55)); yaw = 180
    elif f <= 141: hedefp = Vector((p.x + BOFS.x, p.y + BOFS.y, max(0.0, p.z - 2.55))); yaw = 180
    else: hedefp = YENI + BOFS + Vector((-1.5, -1.2, 0)); yaw = 180 if f < 158 else 200
    kf(beden, f, loc=hedefp, rot=(0, 0, yaw))
for fc in fcs(beden):
    for k in fc.keyframe_points: k.interpolation = 'LINEAR'
# Eski dünyada: defteri izler, sallanınca irkilir — in the old world: watches, startles at the rumble
nefes(beden, 1, 34)
zipla(beden, 36, ESKI + BOFS, ESKI + BOFS, 1.2, 8)
for f in range(36, 46): kf(beden, f, rot=(0, 0, 0 if f < 40 else 180))
kollar_yukari(beden, 46, 141)
for i, f in enumerate(range(60, 140, 6)):
    for n, s_ in (("BacakSag", 1), ("BacakSol", -1)):
        o = parca(beden, n)
        if o: kf(o, f, rot=(18 * s_ if i % 2 else -18 * s_, 0, 0))
for n in ("BacakSag", "BacakSol"):
    o = parca(beden, n)
    if o: kf(o, 144, rot=(0, 0, 0))
kf(beden, 142, scale=1.0); kf(beden, 145, scale=(1.15, 1.15, 0.78)); kf(beden, 151, scale=1.0)
el_salla(beden, 178, 206, "KolSag")
# KAFA: el sallar, irkilir, uçuşta tutunur, yeni dünyada etrafa bakar — KAFA waves, startles, holds on in flight, looks around
el_salla(kafa, 6, 28)
zipla(kafa, 36, (4.5, -0.28, 2.0), (4.5, -0.28, 2.0), 1.0, 8)
kollar_yukari(kafa, 50, 146)
nefes(kafa, 150, 216, 8)
el_salla(kafa, 184, 208, "KolSol")

# --- Kamera — camera ---
def rp(f, z=6.0):
    p, _ = rig_konum(f); return p + Vector((1.5, 0, z))
kam(1, V(ESKI, -8, -40, 10), V(ESKI, 0, -2, 6), 35, 0)
kam(30, V(ESKI, -3, -28, 6.5), V(ESKI, -0.5, -2, 4.2), 35, 0)
kam(46, V(ESKI, -1.5, -23, 5.5), V(ESKI, -0.5, -2, 4.0), 35, 0)
kam(64, V(ESKI, -2, -28, 14), rp(64, 1.5), 35, 0)
kam(82, V(ESKI, -2, -36, 52), rp(82, 0), 35, 0)
for f in range(83, 123, 6):
    p, _ = rig_konum(f); kam(f, p + Vector((-16, -40, 6)), p + Vector((2, 0, 2)), 35, 0, kesme=(f == 83))
p, _ = rig_konum(122); kam(122, p + Vector((-16, -40, 6)), p + Vector((2, 0, 2)), 35, 0)
kam(123, V(YENI, -4, -32, 24), rp(123, -2), 35, 0, kesme=True)
kam(146, V(YENI, -2, -25, 6.5), V(YENI, -0.5, -2, 4.2), 35, 0)
kam(160, V(YENI, -1.5, -23, 5.8), V(YENI, -0.5, -2, 4.2), 35, 0)
kam(216, V(YENI, -8, -58, 20), V(YENI, 1, 3, 10), 35, 0)
kurgu_bitir()
