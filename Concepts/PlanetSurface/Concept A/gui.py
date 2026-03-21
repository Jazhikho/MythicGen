"""
GUI with legend panel, context-sensitive scrolling, export dialog.
"""
import tkinter as tk
from tkinter import ttk, filedialog, messagebox
from PIL import ImageTk, Image
import traceback

from parameters import PlanetParameters, PARAM_RANGES
from generator import PlanetGenerator
from spherical_terrain import SphericalTerrain
from biomes import BiomeClassifier, BIOME_COLORS, BIOME_NAMES, Biome
from feature_analysis import FeatureAnalyzer
from renderer import MapRenderer
from projections import ProjectionExporter


class ScrollPanel(ttk.Frame):
    """Scrollable frame with visible scrollbar, context-sensitive."""
    def __init__(self, parent, **kw):
        super().__init__(parent, **kw)
        self.canvas = tk.Canvas(self, highlightthickness=0, bg='#2a2a3a', width=10)
        self.vsb = ttk.Scrollbar(self, orient='vertical', command=self.canvas.yview)
        self.inner = ttk.Frame(self.canvas)
        self.inner.bind('<Configure>', lambda e: self.canvas.configure(
            scrollregion=self.canvas.bbox('all')))
        self.canvas.create_window((0, 0), window=self.inner, anchor='nw')
        self.canvas.configure(yscrollcommand=self.vsb.set)
        self.vsb.pack(side='right', fill='y')
        self.canvas.pack(side='left', fill='both', expand=True)
        self._bound = False
        self.canvas.bind('<Enter>', self._enter)
        self.canvas.bind('<Leave>', self._leave)
        self.inner.bind('<Enter>', self._enter)
    
    def _enter(self, e):
        if not self._bound:
            self._bound = True
            self.bind_all('<MouseWheel>', self._scroll)
            self.bind_all('<Button-4>', lambda e: self.canvas.yview_scroll(-3, 'units'))
            self.bind_all('<Button-5>', lambda e: self.canvas.yview_scroll(3, 'units'))
    
    def _leave(self, e):
        x, y = self.winfo_pointerxy()
        wx, wy = self.winfo_rootx(), self.winfo_rooty()
        if not (wx <= x <= wx + self.winfo_width() and wy <= y <= wy + self.winfo_height()):
            self._bound = False
            self.unbind_all('<MouseWheel>')
            self.unbind_all('<Button-4>')
            self.unbind_all('<Button-5>')
    
    def _scroll(self, e):
        self.canvas.yview_scroll(int(-1 * (e.delta / 120)), 'units')


class ParamPanel(ttk.Frame):
    def __init__(self, parent, **kw):
        super().__init__(parent, **kw)
        self.entries = {}
        self._build()
    
    def _build(self):
        self.sp = ScrollPanel(self)
        self.sp.pack(fill='both', expand=True)
        f = self.sp.inner
        
        self._section(f, "Core")
        self._entry(f, 'seed', 'Seed', 'int')
        self._entry(f, 'name', 'Name', 'str')
        self._combo(f, 'planet_type', 'Type',
                   ['', 'terrestrial', 'desert', 'ocean', 'ice', 'lava', 'barren'])
        self._entry(f, 'planet_mass_earth', 'Mass (M⊕)', 'float')
        self._entry(f, 'planet_radius_earth', 'Radius (R⊕)', 'float')
        self._entry(f, 'rotation_period_hours', 'Day (hrs)', 'float')
        self._entry(f, 'axial_tilt_deg', 'Tilt (°)', 'float')
        self._entry(f, 'age_gyr', 'Age (Gyr)', 'float')
        self._entry(f, 'mean_surface_temp_k', 'Temp (K)', 'float')
        self._entry(f, 'volcanism_level', 'Volcanism', 'float')
        
        self._section(f, "Star & Orbit")
        self._entry(f, 'orbital.host_star_mass', 'Star Mass', 'float')
        self._entry(f, 'orbital.semi_major_axis_au', 'Dist (AU)', 'float')
        
        self._section(f, "Terrain")
        self._entry(f, 'terrain.roughness', 'Roughness', 'float')
        self._entry(f, 'terrain.crater_density', 'Craters', 'float')
        self._entry(f, 'terrain.tectonic_activity', 'Tectonics', 'float')
        self._entry(f, 'terrain.erosion_level', 'Erosion', 'float')
        self._entry(f, 'terrain.continent_fragmentation', 'Fragmentation', 'float')
        
        self._section(f, "Atmosphere")
        self._combo(f, 'atmosphere.has_atmosphere', 'Has Atmo', ['', 'True', 'False'])
        self._entry(f, 'atmosphere.surface_pressure_atm', 'Pressure', 'float')
        
        self._section(f, "Water")
        self._entry(f, 'hydrosphere.ocean_coverage', 'Ocean Cov.', 'float')
        self._combo(f, 'hydrosphere.liquid_type', 'Liquid', 
                   ['', 'water', 'methane', 'ammonia', 'none'])
        
        self._section(f, "Ice")
        self._entry(f, 'cryosphere.polar_ice_coverage', 'Polar Ice', 'float')
        
        self._section(f, "Life")
        self._combo(f, 'has_life', 'Life', ['', 'True', 'False'])
        
        self._section(f, "Map")
        self._combo(f, 'map_width', 'Width', ['512', '768', '1024', '1536', '2048'], '1024')
        self._combo(f, 'map_height', 'Height', ['256', '384', '512', '768', '1024'], '512')
    
    def _section(self, p, t):
        ttk.Label(p, text=f"━━ {t} ━━", font=('TkDefaultFont', 10, 'bold'),
                 foreground='#88aaff').pack(fill='x', padx=5, pady=(10, 3))
    
    def _entry(self, p, k, l, d):
        fr = ttk.Frame(p); fr.pack(fill='x', padx=5, pady=1)
        ttk.Label(fr, text=l, width=14, anchor='w').pack(side='left')
        e = ttk.Entry(fr, width=12); e.pack(side='left', padx=2)
        self.entries[k] = {'w': e, 'd': d}
    
    def _combo(self, p, k, l, v, df=''):
        fr = ttk.Frame(p); fr.pack(fill='x', padx=5, pady=1)
        ttk.Label(fr, text=l, width=14, anchor='w').pack(side='left')
        c = ttk.Combobox(fr, values=v, width=10, state='readonly'); c.set(df)
        c.pack(side='left', padx=2)
        self.entries[k] = {'w': c, 'd': 'combo'}
    
    def get_params(self):
        p = PlanetParameters()
        for k, info in self.entries.items():
            raw = info['w'].get().strip()
            if not raw: continue
            try:
                d = info['d']
                if d == 'int': val = int(raw)
                elif d == 'float': val = float(raw)
                elif d == 'combo':
                    if raw == 'True': val = True
                    elif raw == 'False': val = False
                    elif raw == '': continue
                    else:
                        try: val = int(raw)
                        except: val = raw
                else: val = raw
            except: continue
            parts = k.split('.')
            obj = p
            for pt in parts[:-1]: obj = getattr(obj, pt)
            setattr(obj, parts[-1], val)
        return p
    
    def clear(self):
        for k, info in self.entries.items():
            w = info['w']
            if isinstance(w, ttk.Combobox):
                w.set('1024' if k == 'map_width' else '512' if k == 'map_height' else '')
            else: w.delete(0, tk.END)
    
    def load(self, params):
        self.clear()
        for k, info in self.entries.items():
            parts = k.split('.')
            obj = params
            for pt in parts[:-1]: obj = getattr(obj, pt)
            val = getattr(obj, parts[-1])
            if val is None: continue
            w = info['w']
            if isinstance(w, ttk.Combobox): w.set(str(val))
            else:
                w.delete(0, tk.END)
                w.insert(0, f"{val:.6g}" if isinstance(val, float) else str(val))


class ExportDialog(tk.Toplevel):
    def __init__(self, parent, renderer, params):
        super().__init__(parent)
        self.title("Export Map")
        self.renderer = renderer
        self.params = params
        self.geometry("400x340")
        self.resizable(False, False)
        self.transient(parent)
        self.grab_set()
        
        f = ttk.Frame(self, padding=20); f.pack(fill='both', expand=True)
        
        ttk.Label(f, text="Projection:", font=('TkDefaultFont', 10, 'bold')).pack(anchor='w')
        self.proj = tk.StringVar(value='equirectangular')
        for val, txt in [('equirectangular', 'Equirectangular (sphere UV)'),
                         ('cubemap_cross', 'Cubemap Cross'),
                         ('cubemap_strip', 'Cubemap Strip'),
                         ('cubemap_faces', 'Individual Faces')]:
            ttk.Radiobutton(f, text=txt, variable=self.proj, value=val).pack(anchor='w', padx=20)
        
        ttk.Separator(f).pack(fill='x', pady=10)
        ttk.Label(f, text="View:", font=('TkDefaultFont', 10, 'bold')).pack(anchor='w')
        self.view = tk.StringVar(value='biome')
        vf = ttk.Frame(f); vf.pack(fill='x', padx=20)
        for v in ['biome', 'satellite', 'elevation']:
            ttk.Radiobutton(vf, text=v.title(), variable=self.view, value=v).pack(side='left')
        
        ttk.Separator(f).pack(fill='x', pady=10)
        sf = ttk.Frame(f); sf.pack(fill='x')
        ttk.Label(sf, text="Face size:").pack(side='left')
        self.fsize = tk.StringVar(value='512')
        ttk.Combobox(sf, textvariable=self.fsize, values=['256', '512', '1024', '2048'],
                    width=8, state='readonly').pack(side='left', padx=10)
        
        bf = ttk.Frame(f); bf.pack(fill='x', pady=(15, 0))
        ttk.Button(bf, text="Export", command=self._export).pack(side='right', padx=5)
        ttk.Button(bf, text="Cancel", command=self.destroy).pack(side='right')
    
    def _export(self):
        proj = self.proj.get()
        view = self.view.get()
        fs = int(self.fsize.get())
        img = self.renderer.render(view)
        ex = ProjectionExporter(img)
        
        if proj == 'equirectangular':
            path = filedialog.asksaveasfilename(defaultextension='.png',
                initialfile=f"{self.params.name}_equirect.png")
            if path: ex.export_equirectangular().save(path)
        elif proj == 'cubemap_cross':
            path = filedialog.asksaveasfilename(defaultextension='.png',
                initialfile=f"{self.params.name}_cubecross.png")
            if path: ex.export_cubemap_cross(fs).save(path)
        elif proj == 'cubemap_strip':
            path = filedialog.asksaveasfilename(defaultextension='.png',
                initialfile=f"{self.params.name}_cubestrip.png")
            if path: ex.export_cubemap_strip(fs).save(path)
        elif proj == 'cubemap_faces':
            d = filedialog.askdirectory(title="Output folder")
            if d:
                for name, fimg in ex.export_cubemap_faces(fs).items():
                    fimg.save(f"{d}/{self.params.name}_{name}.png")
        self.destroy()


class App:
    def __init__(self):
        self.root = tk.Tk()
        self.root.title("Planetary Surface Generator")
        self.root.geometry("1550x920")
        self.root.minsize(1200, 700)
        
        style = ttk.Style()
        style.theme_use('clam')
        for s in ['.', 'TFrame', 'TLabel']:
            style.configure(s, background='#2a2a3a', foreground='#e0e0e0')
        style.configure('TButton', background='#3a3a5a', foreground='#e0e0e0')
        style.configure('TEntry', fieldbackground='#1a1a2a', foreground='#e0e0e0')
        style.configure('TCombobox', fieldbackground='#1a1a2a', foreground='#e0e0e0')
        style.configure('TRadiobutton', background='#2a2a3a', foreground='#e0e0e0')
        style.map('TButton', background=[('active', '#4a4a6a')])
        self.root.configure(bg='#2a2a3a')
        
        self.renderer = None
        self.current_view = 'biome'
        self._build()
    
    def _build(self):
        main = ttk.Frame(self.root)
        main.pack(fill='both', expand=True, padx=5, pady=5)
        
        # LEFT - params
        left = ttk.Frame(main, width=280)
        left.pack(side='left', fill='y', padx=(0, 5))
        left.pack_propagate(False)
        
        ttk.Label(left, text="Parameters", font=('TkDefaultFont', 12, 'bold')).pack(pady=(5, 0))
        ttk.Label(left, text="(blank = random)", foreground='#888').pack(pady=(0, 5))
        
        self.params = ParamPanel(left)
        self.params.pack(fill='both', expand=True)
        
        bf = ttk.Frame(left); bf.pack(fill='x', pady=5)
        ttk.Button(bf, text="🌍 Generate", command=self._generate).pack(fill='x', padx=5, pady=2)
        ttk.Button(bf, text="🎲 Random", command=self._random).pack(fill='x', padx=5, pady=2)
        ttk.Button(bf, text="🗑 Clear", command=self.params.clear).pack(fill='x', padx=5, pady=2)
        ttk.Button(bf, text="💾 Export...", command=self._export).pack(fill='x', padx=5, pady=2)
        
        # CENTER - map + legend below
        center = ttk.Frame(main)
        center.pack(side='left', fill='both', expand=True, padx=5)
        
        # View buttons
        vf = ttk.Frame(center); vf.pack(fill='x', pady=(0, 5))
        for mode, lbl in [('biome', '🗺 Biome'), ('satellite', '🛰 Satellite'),
                          ('elevation', '⛰ Elevation'), ('temperature', '🌡 Temp'),
                          ('moisture', '💧 Moisture')]:
            ttk.Button(vf, text=lbl, command=lambda m=mode: self._view(m)).pack(side='left', padx=2)
        
        # Map canvas
        self.canvas = tk.Canvas(center, bg='#1a1a2a', highlightthickness=1,
                               highlightbackground='#3a3a5a')
        self.canvas.pack(fill='both', expand=True)
        
        # Legend panel below map
        legend_frame = ttk.Frame(center, height=180)
        legend_frame.pack(fill='x', pady=(5, 0))
        legend_frame.pack_propagate(False)
        
        ttk.Label(legend_frame, text="Biome Legend", font=('TkDefaultFont', 10, 'bold')).pack(pady=(3, 2))
        
        self.legend_canvas = tk.Canvas(legend_frame, bg='#1a1a2a', highlightthickness=0)
        self.legend_canvas.pack(fill='both', expand=True)
        
        # Status
        self.status = tk.StringVar(value="Ready")
        ttk.Label(center, textvariable=self.status, foreground='#888').pack(fill='x', pady=(5, 0))
        
        # RIGHT - summary
        right = ttk.Frame(main, width=400)
        right.pack(side='right', fill='y', padx=(5, 0))
        right.pack_propagate(False)
        
        ttk.Label(right, text="Summary", font=('TkDefaultFont', 12, 'bold')).pack(pady=(5, 5))
        
        sf = ttk.Frame(right); sf.pack(fill='both', expand=True)
        
        self.summary = tk.Text(sf, wrap=tk.WORD, bg='#1a1a2a', fg='#e0e0e0',
                              font=('Consolas', 9), state='disabled', width=48)
        ssb = ttk.Scrollbar(sf, orient='vertical', command=self.summary.yview)
        self.summary.configure(yscrollcommand=ssb.set)
        ssb.pack(side='right', fill='y')
        self.summary.pack(side='left', fill='both', expand=True)
        
        self._summary_bound = False
        self.summary.bind('<Enter>', self._sum_enter)
        self.summary.bind('<Leave>', self._sum_leave)
        
        self.summary.tag_configure('title', foreground='#ffdc64', font=('Consolas', 10, 'bold'))
        self.summary.tag_configure('section', foreground='#64b4ff', font=('Consolas', 9, 'bold'))
        self.summary.tag_configure('warn', foreground='#ff9632')
        self.summary.tag_configure('normal', foreground='#e0e0e0')
        self.summary.tag_configure('dim', foreground='#a8a8b0')
    
    def _sum_enter(self, e):
        if not self._summary_bound:
            self._summary_bound = True
            self.root.bind_all('<MouseWheel>', lambda e: self.summary.yview_scroll(
                int(-1*(e.delta/120)), 'units'))
            self.root.bind_all('<Button-4>', lambda e: self.summary.yview_scroll(-3, 'units'))
            self.root.bind_all('<Button-5>', lambda e: self.summary.yview_scroll(3, 'units'))
    
    def _sum_leave(self, e):
        x, y = self.root.winfo_pointerxy()
        wx, wy = self.summary.winfo_rootx(), self.summary.winfo_rooty()
        ww, wh = self.summary.winfo_width(), self.summary.winfo_height()
        if not (wx <= x <= wx + ww and wy <= y <= wy + wh):
            self._summary_bound = False
            self.root.unbind_all('<MouseWheel>')
            self.root.unbind_all('<Button-4>')
            self.root.unbind_all('<Button-5>')
    
    def _generate(self):
        self.status.set("Generating...")
        self.root.update_idletasks()
        try:
            self._run(self.params.get_params())
        except Exception as e:
            messagebox.showerror("Error", traceback.format_exc())
            self.status.set(f"Error: {e}")
    
    def _random(self):
        self.params.clear()
        self.status.set("Generating random planet...")
        self.root.update_idletasks()
        try:
            self._run(PlanetParameters())
        except Exception as e:
            messagebox.showerror("Error", traceback.format_exc())
            self.status.set(f"Error: {e}")
    
    def _run(self, p):
        self.status.set("1/5 Parameters..."); self.root.update_idletasks()
        p = PlanetGenerator(p).generate()
        
        self.status.set("2/5 Terrain (3D sphere)..."); self.root.update_idletasks()
        td = SphericalTerrain(p).build()
        
        self.status.set("3/5 Biomes..."); self.root.update_idletasks()
        bd = BiomeClassifier(p, td).classify()
        
        self.status.set("4/5 Analyzing..."); self.root.update_idletasks()
        fd = FeatureAnalyzer(p, td, bd).analyze()
        
        self.status.set("5/5 Rendering..."); self.root.update_idletasks()
        self.renderer = MapRenderer(p, td, bd, fd)
        self._params_obj = p
        self.td = td
        self.bd = bd
        self.fd = fd
        
        self._show_map()
        self._show_legend()
        self._show_summary(fd['summary'])
        self.params.load(p)
        
        self.status.set(f"{p.name} | Seed {p.seed} | {p.planet_type} | {p.map_width}×{p.map_height}")
    
    def _show_map(self):
        if not self.renderer: return
        img = self.renderer.render(self.current_view)
        
        cw = self.canvas.winfo_width()
        ch = self.canvas.winfo_height()
        if cw < 50: cw = 600
        if ch < 50: ch = 400
        
        iw, ih = img.size
        scale = min(cw / iw, ch / ih, 2)
        nw, nh = max(1, int(iw * scale)), max(1, int(ih * scale))
        
        img_r = img.resize((nw, nh), Image.LANCZOS)
        self._photo = ImageTk.PhotoImage(img_r)
        self.canvas.delete('all')
        self.canvas.create_image(cw // 2, ch // 2, image=self._photo, anchor='center')
    
    def _show_legend(self):
        """Display biome legend in the legend canvas."""
        if not self.renderer: return
        
        stats = self.bd['biome_stats']
        legend_img = self.renderer.render_legend(stats, max_items=25)
        
        # Resize to fit
        cw = self.legend_canvas.winfo_width()
        ch = self.legend_canvas.winfo_height()
        if cw < 50: cw = 600
        if ch < 50: ch = 160
        
        iw, ih = legend_img.size
        scale = min(cw / iw, ch / ih, 1.5)
        nw, nh = max(1, int(iw * scale)), max(1, int(ih * scale))
        
        legend_r = legend_img.resize((nw, nh), Image.LANCZOS)
        self._legend_photo = ImageTk.PhotoImage(legend_r)
        self.legend_canvas.delete('all')
        self.legend_canvas.create_image(cw // 2, ch // 2, image=self._legend_photo, anchor='center')
    
    def _show_summary(self, text):
        self.summary.configure(state='normal')
        self.summary.delete(1.0, tk.END)
        for line in text.split('\n'):
            if '═' in line:
                self.summary.insert(tk.END, line + '\n', 'title')
            elif line.startswith('───'):
                self.summary.insert(tk.END, line + '\n', 'section')
            elif '⚠' in line:
                self.summary.insert(tk.END, line + '\n', 'warn')
            elif line.startswith('    '):
                self.summary.insert(tk.END, line + '\n', 'dim')
            else:
                self.summary.insert(tk.END, line + '\n', 'normal')
        self.summary.configure(state='disabled')
    
    def _view(self, mode):
        self.current_view = mode
        if self.renderer:
            self._show_map()
            self.status.set(f"View: {mode}")
    
    def _export(self):
        if not self.renderer:
            messagebox.showinfo("Info", "Generate a planet first.")
            return
        ExportDialog(self.root, self.renderer, self._params_obj)
    
    def run(self):
        self.canvas.bind('<Configure>', lambda e: (
            self.root.after(100, self._show_map) if self.renderer else None))
        self.legend_canvas.bind('<Configure>', lambda e: (
            self.root.after(100, self._show_legend) if self.renderer else None))
        self.root.mainloop()
