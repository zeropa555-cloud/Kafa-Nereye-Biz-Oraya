# İki filmi uç uca ekler (Blender video düzenleyicisi), H264 olarak yazar — joins two films end to end (Blender's video editor), writes H264
import bpy, sys, os
a, b, hedef = sys.argv[sys.argv.index("--") + 1:][:3]
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
sc.render.fps = 24; sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.render.resolution_percentage = 100
sed = sc.sequence_editor_create()
seritler = sed.strips if hasattr(sed, "strips") else sed.sequences
s1 = seritler.new_movie("Ortak", a, channel=1, frame_start=1)
s2 = seritler.new_movie("Kapanis", b, channel=1, frame_start=1 + s1.frame_final_duration)
sc.frame_start = 1; sc.frame_end = s1.frame_final_duration + s2.frame_final_duration
r = sc.render; r.image_settings.media_type = 'VIDEO'; r.image_settings.file_format = 'FFMPEG'
ff = r.ffmpeg; ff.format = 'MPEG4'; ff.codec = 'H264'; ff.constant_rate_factor = 'HIGH'; ff.ffmpeg_preset = 'GOOD'
ff.gopsize = 12; ff.use_max_b_frames = False; ff.audio_codec = 'NONE'
sc.view_settings.view_transform = 'Standard'   # Film zaten renklendirildi: ikinci kez AgX uygulanmasın — already graded: no second AgX
r.use_sequencer = True
tmp = hedef[:-4] + "_"
r.filepath = tmp
bpy.ops.render.render(animation=True)
uret = tmp + "%04d-%04d.mp4" % (sc.frame_start, sc.frame_end)
if os.path.exists(hedef): os.remove(hedef)
os.replace(uret, hedef)
