"""
Analyzes generated terrain to discover and name features.
Distinguishes between surface and submarine features.
"""
import numpy as np
from scipy.ndimage import label, gaussian_filter
from parameters import PlanetParameters
from biomes import Biome, BIOME_NAMES, BIOME_COLORS


class FeatureAnalyzer:
    """Discovers features from generated terrain."""
    
    def __init__(self, params: PlanetParameters, terrain_data: dict, biome_data: dict):
        self.p = params
        self.td = terrain_data
        self.bd = biome_data
        self.w = params.map_width
        self.h = params.map_height
        
        self.rng = np.random.RandomState(params.seed + 999)
        self._name_pool = self._init_names()
        self._islands_temp = []
    
    def _init_names(self):
        prefixes = ['Ar', 'Bel', 'Cor', 'Dar', 'El', 'Far', 'Gor', 'Hal',
                    'Is', 'Kal', 'Lor', 'Mar', 'Nor', 'Or', 'Par', 'Ral',
                    'Sel', 'Tor', 'Val', 'Zan', 'Ath', 'Bor', 'Cyr', 'Dun',
                    'Fen', 'Gil', 'Hyr', 'Ith', 'Kyr', 'Lun', 'Myr', 'Nex',
                    'Oph', 'Pyr', 'Qar', 'Rho', 'Syr', 'Thal', 'Ur', 'Vex']
        suffixes = ['ia', 'os', 'an', 'is', 'um', 'ar', 'en', 'on',
                    'ax', 'or', 'al', 'eth', 'ith', 'us', 'ica', 'nia',
                    'heim', 'gard', 'mark', 'land', 'dal', 'wen', 'mir']
        pool = [p + s for p in prefixes for s in suffixes]
        self.rng.shuffle(pool)
        return iter(pool)
    
    def _next_name(self):
        try:
            return next(self._name_pool)
        except StopIteration:
            return f"Region-{self.rng.randint(1000, 9999)}"
    
    def _latlon_str(self, y, x):
        lat = 90 - (y / self.h) * 180
        lon = (x / self.w) * 360 - 180
        ns, ew = ('N' if lat >= 0 else 'S'), ('E' if lon >= 0 else 'W')
        return f"{abs(lat):.1f}°{ns}, {abs(lon):.1f}°{ew}"
    
    def _area_frac(self, mask):
        lat = np.linspace(np.pi/2, -np.pi/2, self.h)
        w = np.abs(np.cos(lat))
        weights = np.tile(w[:, np.newaxis], (1, self.w))
        total = weights.sum()
        return (weights * mask).sum() / total if total > 0 else 0
    
    def analyze(self) -> dict:
        features = {}
        features['continents'] = self._find_continents()
        features['islands'] = self._islands_temp
        features['oceans'] = self._find_oceans()
        
        # Surface vs submarine distinction
        features['mountain_ranges'] = self._find_mountains()
        features['submarine_ridges'] = self._find_submarine_ridges()
        features['ocean_trenches'] = self._find_trenches()
        
        features['volcanic_regions'] = self._find_volcanoes()
        features['craters'] = self._find_craters()
        features['deserts'] = self._find_deserts()
        features['ice_caps'] = self._find_ice()
        features['forests'] = self._find_forests()
        features['grasslands'] = self._find_grasslands()
        
        adj = self._validate()
        summary = self._build_summary(features, adj)
        
        return {
            'features': features,
            'summary': summary,
            'adjustments': adj,
        }
    
    def _find_continents(self):
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        is_land = hmap > sl
        
        # If 100% water, no continents
        if not np.any(is_land):
            return []
        
        labeled, num = label(is_land)
        
        continents = []
        self._islands_temp = []
        
        for i in range(1, num + 1):
            mask = labeled == i
            area = self._area_frac(mask)
            if area < 0.0003:
                continue
            
            ys, xs = np.where(mask)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            elevs = self.td['elevation'][mask]
            
            name = self._next_name()
            lat = 90 - (cy / self.h) * 180
            lon = (cx / self.w) * 360 - 180
            
            if area > 0.10:
                cls = 'major continent'
            elif area > 0.04:
                cls = 'continent'
            elif area > 0.015:
                cls = 'subcontinent'
            elif area > 0.004:
                cls = 'large island'
            elif area > 0.001:
                cls = 'island'
            else:
                cls = 'small island'
            
            feature = {
                'name': name,
                'class': cls,
                'area_pct': float(area * 100),
                'center': self._latlon_str(cy, cx),
                'hemisphere': f"{'Northern' if lat > 0 else 'Southern'} {'Eastern' if lon > 0 else 'Western'}",
                'elev_min': float(elevs.min()),
                'elev_max': float(elevs.max()),
                'elev_mean': float(elevs.mean()),
            }
            
            if 'island' in cls:
                self._islands_temp.append(feature)
            else:
                continents.append(feature)
        
        continents.sort(key=lambda x: -x['area_pct'])
        self._islands_temp.sort(key=lambda x: -x['area_pct'])
        return continents
    
    def _find_oceans(self):
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        is_water = hmap <= sl
        
        if not np.any(is_water):
            return []
        
        labeled, num = label(is_water)
        oceans = []
        
        for i in range(1, num + 1):
            mask = labeled == i
            area = self._area_frac(mask)
            if area < 0.003:
                continue
            
            ys, xs = np.where(mask)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            depths = (sl - hmap[mask]) * self.p.terrain.elevation_range_m
            
            name = self._next_name()
            
            if area > 0.4:
                cls = 'global ocean'
            elif area > 0.15:
                cls = 'ocean'
            elif area > 0.05:
                cls = 'sea'
            elif area > 0.01:
                cls = 'gulf'
            else:
                cls = 'bay'
            
            oceans.append({
                'name': name,
                'class': cls,
                'area_pct': float(area * 100),
                'center': self._latlon_str(cy, cx),
                'depth_mean': float(depths.mean()),
                'depth_max': float(depths.max()),
            })
        
        oceans.sort(key=lambda x: -x['area_pct'])
        return oceans
    
    def _find_mountains(self):
        """Find SURFACE mountain ranges (above water)."""
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        elev = self.td['elevation']
        
        is_land = hmap > sl
        
        # No land = no surface mountains
        if not np.any(is_land):
            return []
        
        sea_elev = sl * self.p.terrain.elevation_range_m + self.p.terrain.min_elevation_m
        above = elev - sea_elev
        
        thresh = self.p.terrain.elevation_range_m * 0.4
        is_mtn = is_land & (above > thresh)
        
        if not np.any(is_mtn):
            return []
        
        labeled, num = label(is_mtn)
        ranges = []
        
        for i in range(1, num + 1):
            mask = labeled == i
            if mask.sum() < 40:
                continue
            
            ys, xs = np.where(mask)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            
            peak_idx = np.argmax(elev[mask])
            peak_y, peak_x = ys[peak_idx], xs[peak_idx]
            
            y_span = ys.max() - ys.min()
            x_span = xs.max() - xs.min()
            
            if x_span == 0 and y_span == 0:
                orient, length_km = 'peak', 0
            elif y_span > x_span * 1.5:
                orient = 'N-S'
                length_km = y_span / self.h * 180 * 111
            elif x_span > y_span * 1.5:
                orient = 'E-W'
                cos_lat = max(np.cos(np.radians(90 - cy / self.h * 180)), 0.1)
                length_km = x_span / self.w * 360 * 111 * cos_lat
            else:
                orient = 'complex'
                length_km = max(y_span, x_span) / self.h * 180 * 111
            
            name = self._next_name() + " Mountains"
            
            ranges.append({
                'name': name,
                'center': self._latlon_str(cy, cx),
                'peak_elev': float(elev[peak_y, peak_x]),
                'peak_loc': self._latlon_str(peak_y, peak_x),
                'mean_elev': float(elev[mask].mean()),
                'orientation': orient,
                'length_km': float(length_km),
            })
        
        ranges.sort(key=lambda x: -x['peak_elev'])
        return ranges
    
    def _find_submarine_ridges(self):
        """Find underwater mountain ridges (seamount chains, mid-ocean ridges)."""
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        elev = self.td['elevation']
        ridges = self.td.get('ocean_ridges', np.zeros_like(hmap))
        
        is_ocean = hmap <= sl
        
        if not np.any(is_ocean) or ridges.max() < 0.05:
            return []
        
        # High points underwater
        is_ridge = is_ocean & (ridges > 0.15)
        
        if not np.any(is_ridge):
            return []
        
        labeled, num = label(is_ridge)
        sub_ridges = []
        
        for i in range(1, num + 1):
            mask = labeled == i
            if mask.sum() < 30:
                continue
            
            ys, xs = np.where(mask)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            
            # Depth (negative elevation below sea level, so shallowest = highest ridge)
            depths = (sl - hmap[mask]) * self.p.terrain.elevation_range_m
            
            name = self._next_name() + " Ridge"
            
            sub_ridges.append({
                'name': name,
                'center': self._latlon_str(cy, cx),
                'min_depth': float(depths.min()),  # Shallowest point
                'mean_depth': float(depths.mean()),
                'type': 'submarine ridge',
            })
        
        sub_ridges.sort(key=lambda x: x['min_depth'])  # Shallowest first
        return sub_ridges
    
    def _find_trenches(self):
        """Find ocean trenches."""
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        trenches_data = self.td.get('trenches', np.zeros_like(hmap))
        
        is_ocean = hmap <= sl
        
        if not np.any(is_ocean):
            return []
        
        # Trenches are very deep areas
        # Look for the deepest 5% of ocean
        if not np.any(is_ocean):
            return []
        
        ocean_heights = hmap[is_ocean]
        if len(ocean_heights) < 100:
            return []
        
        deep_thresh = np.percentile(ocean_heights, 8)
        is_trench = is_ocean & (hmap < deep_thresh)
        
        if not np.any(is_trench):
            return []
        
        labeled, num = label(is_trench)
        trenches = []
        
        for i in range(1, num + 1):
            mask = labeled == i
            if mask.sum() < 50:
                continue
            
            ys, xs = np.where(mask)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            
            depths = (sl - hmap[mask]) * self.p.terrain.elevation_range_m
            
            name = self._next_name() + " Trench"
            
            trenches.append({
                'name': name,
                'center': self._latlon_str(cy, cx),
                'max_depth': float(depths.max()),
                'mean_depth': float(depths.mean()),
            })
        
        trenches.sort(key=lambda x: -x['max_depth'])
        return trenches
    
    def _find_volcanoes(self):
        vol = self.td['volcanic']
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        
        if vol.max() < 0.1:
            return []
        
        labeled, num = label(vol > 0.12)
        regions = []
        
        for i in range(1, num + 1):
            mask = labeled == i
            if mask.sum() < 20:
                continue
            
            ys, xs = np.where(mask)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            
            intensity = vol[mask].mean()
            activity = 'active' if intensity > 0.5 else 'dormant' if intensity > 0.3 else 'extinct'
            
            # Check if underwater
            underwater = (hmap[mask] <= sl).mean() > 0.5
            
            if underwater:
                name = self._next_name() + " Seamount"
                vtype = 'submarine volcano'
            else:
                name = "Mt. " + self._next_name()
                vtype = 'surface volcano'
            
            regions.append({
                'name': name,
                'center': self._latlon_str(cy, cx),
                'activity': activity,
                'intensity': float(intensity),
                'type': vtype,
            })
        
        regions.sort(key=lambda x: -x['intensity'])
        return regions
    
    def _find_craters(self):
        crat = self.td['craters']
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        
        if np.abs(crat).max() < 0.02:
            return []
        
        labeled, num = label(crat < -0.025)
        craters = []
        
        for i in range(1, num + 1):
            mask = labeled == i
            if mask.sum() < 15:
                continue
            
            ys, xs = np.where(mask)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            
            diam_px = np.sqrt(mask.sum() / np.pi) * 2
            km_per_px = (180 / self.h) * 111
            diam_km = diam_px * km_per_px
            
            # Underwater?
            underwater = (hmap[mask] <= sl).mean() > 0.5
            
            name = self._next_name() + (" Basin" if underwater else " Crater")
            
            craters.append({
                'name': name,
                'center': self._latlon_str(cy, cx),
                'diameter_km': float(diam_km),
                'depth': float(-crat[mask].min()),
                'type': 'submarine' if underwater else 'surface',
            })
        
        craters.sort(key=lambda x: -x['diameter_km'])
        return craters
    
    def _find_deserts(self):
        bm = self.bd['biome_map']
        mask = np.isin(bm, [Biome.DESERT_HOT, Biome.DESERT_COLD, Biome.DESERT_POLAR,
                            Biome.BADLANDS, Biome.SALT_FLAT])
        if not np.any(mask):
            return []
        
        labeled, num = label(mask)
        deserts = []
        
        for i in range(1, num + 1):
            m = labeled == i
            area = self._area_frac(m)
            if area < 0.003:
                continue
            
            ys, xs = np.where(m)
            cy = int(np.mean(ys))
            
            types = {b: (bm[m] == b).sum() for b in 
                    [Biome.DESERT_HOT, Biome.DESERT_COLD, Biome.DESERT_POLAR,
                     Biome.BADLANDS, Biome.SALT_FLAT]}
            dominant = BIOME_NAMES[max(types, key=types.get)]
            
            name = self._next_name() + " Desert"
            
            deserts.append({
                'name': name,
                'type': dominant,
                'area_pct': float(area * 100),
                'center': self._latlon_str(cy, int(np.mean(xs))),
            })
        
        deserts.sort(key=lambda x: -x['area_pct'])
        return deserts
    
    def _find_ice(self):
        bm = self.bd['biome_map']
        ice_mask = np.isin(bm, [Biome.ICE_SHEET, Biome.POLAR_ICE, Biome.GLACIER,
                                Biome.FROZEN_OCEAN])
        if not np.any(ice_mask):
            return []
        
        caps = []
        mid = self.h // 2
        
        for region, rows, pole in [('North', slice(0, mid), 'N'),
                                    ('South', slice(mid, None), 'S')]:
            rmask = np.zeros_like(ice_mask)
            rmask[rows, :] = ice_mask[rows, :]
            area = self._area_frac(rmask)
            
            if area < 0.003:
                continue
            
            row_has_ice = rmask.any(axis=1)
            ice_rows = np.where(row_has_ice)[0]
            if len(ice_rows) == 0:
                continue
            
            extent_row = ice_rows[-1] if pole == 'N' else ice_rows[0]
            extent_lat = 90 - (extent_row / self.h) * 180
            
            caps.append({
                'name': f"{region} Polar Ice Cap",
                'area_pct': float(area * 100),
                'extent_lat': float(extent_lat),
                'extent_str': f"Extends to {abs(extent_lat):.1f}°{pole}",
            })
        
        return caps
    
    def _find_forests(self):
        bm = self.bd['biome_map']
        ftypes = [Biome.TROPICAL_FOREST, Biome.TROPICAL_RAINFOREST,
                  Biome.TEMPERATE_FOREST, Biome.TEMPERATE_RAINFOREST,
                  Biome.BOREAL_FOREST]
        mask = np.isin(bm, ftypes)
        if not np.any(mask):
            return []
        
        labeled, num = label(mask)
        forests = []
        
        for i in range(1, num + 1):
            m = labeled == i
            area = self._area_frac(m)
            if area < 0.004:
                continue
            
            ys, xs = np.where(m)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            
            types = {b: (bm[m] == b).sum() for b in ftypes}
            dominant = BIOME_NAMES[max(types, key=types.get)]
            
            name = self._next_name() + " Forest"
            
            forests.append({
                'name': name,
                'type': dominant,
                'area_pct': float(area * 100),
                'center': self._latlon_str(cy, cx),
            })
        
        forests.sort(key=lambda x: -x['area_pct'])
        return forests
    
    def _find_grasslands(self):
        bm = self.bd['biome_map']
        gtypes = [Biome.TEMPERATE_GRASSLAND, Biome.TROPICAL_GRASSLAND,
                  Biome.SAVANNA, Biome.TUNDRA, Biome.SHRUBLAND]
        mask = np.isin(bm, gtypes)
        if not np.any(mask):
            return []
        
        labeled, num = label(mask)
        plains = []
        
        for i in range(1, num + 1):
            m = labeled == i
            area = self._area_frac(m)
            if area < 0.006:
                continue
            
            ys, xs = np.where(m)
            cy, cx = int(np.mean(ys)), int(np.mean(xs))
            
            types = {b: (bm[m] == b).sum() for b in gtypes}
            dominant = BIOME_NAMES[max(types, key=types.get)]
            
            name = self._next_name() + " Plains"
            
            plains.append({
                'name': name,
                'type': dominant,
                'area_pct': float(area * 100),
                'center': self._latlon_str(cy, cx),
            })
        
        plains.sort(key=lambda x: -x['area_pct'])
        return plains
    
    def _validate(self):
        adj = []
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        actual = self._area_frac(hmap <= sl)
        target = self.p.hydrosphere.ocean_coverage
        if abs(actual - target) > 0.05:
            adj.append(f"Ocean: target {target:.0%} vs actual {actual:.0%}")
        return adj
    
    def _build_summary(self, features, adjustments):
        p = self.p
        L = []
        
        L.append(f"{'═' * 50}")
        L.append(f"  {p.name}")
        L.append(f"{'═' * 50}")
        L.append(f"Type: {p.planet_type.replace('_', ' ').title()}")
        L.append(f"Seed: {p.seed}")
        L.append("")
        
        # Star & Orbit
        L.append("─── Star & Orbit ───")
        o = p.orbital
        sc = self._star_class(o.host_star_temp_k)
        L.append(f"Star: {sc} ({o.host_star_mass:.2f} M☉, {o.host_star_temp_k:,.0f} K)")
        L.append(f"Luminosity: {o.host_star_luminosity:.3f} L☉")
        L.append(f"Distance: {o.semi_major_axis_au:.3f} AU  (e = {o.eccentricity:.3f})")
        L.append(f"Year: {o.orbital_period_days:.1f} days")
        hz = "✓ IN HZ" if o.in_habitable_zone else "✗ Outside HZ"
        L.append(f"Habitable Zone: {o.habitable_zone_inner_au:.2f}–{o.habitable_zone_outer_au:.2f} AU  {hz}")
        L.append("")
        
        # Physical
        L.append("─── Physical ───")
        L.append(f"Mass: {p.planet_mass_earth:.3f} M⊕")
        L.append(f"Radius: {p.planet_radius_earth:.3f} R⊕ ({p.planet_radius_earth * 6371:.0f} km)")
        L.append(f"Gravity: {p.surface_gravity_g:.2f} g")
        L.append(f"Day: {p.rotation_period_hours:.1f} h  |  Tilt: {p.axial_tilt_deg:.1f}°")
        L.append(f"Age: {p.age_gyr:.2f} Gyr")
        L.append("")
        
        # Atmosphere
        L.append("─── Atmosphere ───")
        a = p.atmosphere
        if a.has_atmosphere and a.surface_pressure_atm > 0.001:
            L.append(f"Pressure: {a.surface_pressure_atm:.3f} atm")
            gases = [('N₂', a.composition_n2), ('O₂', a.composition_o2),
                    ('CO₂', a.composition_co2), ('H₂O', a.composition_h2o_vapor)]
            for gn, gf in sorted(gases, key=lambda x: -(x[1] or 0)):
                if gf and gf > 0.005:
                    L.append(f"  {gn}: {gf*100:.1f}%")
            L.append(f"Clouds: {a.cloud_coverage:.0%}")
        else:
            L.append("No significant atmosphere")
        L.append("")
        
        # Surface
        L.append("─── Surface ───")
        tc = p.mean_surface_temp_k - 273.15
        L.append(f"Temperature: {p.mean_surface_temp_k:.0f} K ({tc:.0f}°C)")
        L.append(f"Volcanism: {p.volcanism_level:.2f}  |  Tectonics: {p.terrain.tectonic_activity:.2f}")
        L.append(f"Relief: {p.terrain.elevation_range_m:,.0f} m")
        L.append("")
        
        # Hydrosphere
        L.append("─── Hydrosphere ───")
        h = p.hydrosphere
        if h.ocean_coverage > 0:
            L.append(f"Coverage: {h.ocean_coverage:.1%} ({h.liquid_type})")
            L.append(f"Depth: mean {h.mean_ocean_depth_m:,.0f} m, max {h.max_ocean_depth_m:,.0f} m")
        else:
            L.append("No surface liquids")
        L.append("")
        
        # Life
        if p.has_life:
            L.append("─── Life ───")
            L.append(f"{p.life_complexity.title()} life, {p.vegetation_coverage:.0%} vegetation")
            L.append("")
        
        # ========== GEOGRAPHY ==========
        L.append("═══════════════════════════════════════════════════")
        L.append("  GEOGRAPHIC SURVEY")
        L.append("═══════════════════════════════════════════════════")
        L.append("")
        
        # Continents
        conts = features['continents']
        if conts:
            L.append(f"─── Continents ({len(conts)}) ───")
            for c in conts:
                L.append(f"  {c['name']}  [{c['class']}]")
                L.append(f"    {c['center']}  ({c['hemisphere']})")
                L.append(f"    Area: {c['area_pct']:.2f}%  |  Elev: {c['elev_max']:+,.0f} m peak")
            L.append("")
        
        # Islands
        islands = features.get('islands', [])
        if islands:
            L.append(f"─── Islands ({len(islands)}) ───")
            for isl in islands[:20]:
                L.append(f"  {isl['name']}  [{isl['class']}]  {isl['center']}  ({isl['area_pct']:.3f}%)")
            if len(islands) > 20:
                L.append(f"  ... and {len(islands) - 20} more")
            L.append("")
        
        # Oceans
        oceans = features['oceans']
        if oceans:
            L.append(f"─── Oceans & Seas ({len(oceans)}) ───")
            for oc in oceans:
                L.append(f"  {oc['name']}  [{oc['class']}]")
                L.append(f"    {oc['center']}  |  {oc['area_pct']:.2f}%")
                L.append(f"    Depth: mean {oc['depth_mean']:,.0f} m, max {oc['depth_max']:,.0f} m")
            L.append("")
        
        # Surface Mountains
        mtns = features['mountain_ranges']
        if mtns:
            L.append(f"─── Mountain Ranges ({len(mtns)}) ───")
            for m in mtns:
                L.append(f"  {m['name']}")
                L.append(f"    {m['center']}  |  {m['orientation']}")
                L.append(f"    Peak: {m['peak_elev']:+,.0f} m at {m['peak_loc']}")
            L.append("")
        
        # Submarine Ridges
        sridges = features.get('submarine_ridges', [])
        if sridges:
            L.append(f"─── Submarine Ridges ({len(sridges)}) ───")
            for sr in sridges:
                L.append(f"  {sr['name']}  at {sr['center']}")
                L.append(f"    Crest depth: {sr['min_depth']:,.0f} m")
            L.append("")
        
        # Trenches
        trenches = features.get('ocean_trenches', [])
        if trenches:
            L.append(f"─── Ocean Trenches ({len(trenches)}) ───")
            for tr in trenches:
                L.append(f"  {tr['name']}  at {tr['center']}")
                L.append(f"    Max depth: {tr['max_depth']:,.0f} m")
            L.append("")
        
        # Volcanoes
        volcs = features['volcanic_regions']
        if volcs:
            L.append(f"─── Volcanic Regions ({len(volcs)}) ───")
            for v in volcs:
                loc = f"[{v['type']}]" if 'type' in v else ""
                L.append(f"  {v['name']}  {loc}  [{v['activity']}]  at {v['center']}")
            L.append("")
        
        # Craters
        craters = features['craters']
        if craters:
            L.append(f"─── Impact Craters ({len(craters)}) ───")
            for cr in craters:
                L.append(f"  {cr['name']}  at {cr['center']}  (~{cr['diameter_km']:.0f} km)")
            L.append("")
        
        # Deserts
        deserts = features['deserts']
        if deserts:
            L.append(f"─── Deserts ({len(deserts)}) ───")
            for d in deserts:
                L.append(f"  {d['name']}  [{d['type']}]  ({d['area_pct']:.2f}%)")
            L.append("")
        
        # Ice
        ice = features['ice_caps']
        if ice:
            L.append(f"─── Ice Caps ({len(ice)}) ───")
            for ic in ice:
                L.append(f"  {ic['name']}  ({ic['area_pct']:.2f}%)")
                L.append(f"    {ic['extent_str']}")
            L.append("")
        
        # Forests
        forests = features['forests']
        if forests:
            L.append(f"─── Forests ({len(forests)}) ───")
            for f in forests:
                L.append(f"  {f['name']}  [{f['type']}]  ({f['area_pct']:.2f}%)")
            L.append("")
        
        # Grasslands
        grass = features['grasslands']
        if grass:
            L.append(f"─── Grasslands ({len(grass)}) ───")
            for g in grass:
                L.append(f"  {g['name']}  [{g['type']}]  ({g['area_pct']:.2f}%)")
            L.append("")
        
        # ========== BIOME LEGEND ==========
        L.append("═══════════════════════════════════════════════════")
        L.append("  BIOME LEGEND")
        L.append("═══════════════════════════════════════════════════")
        L.append("")
        
        stats = self.bd['biome_stats']
        sorted_biomes = sorted(stats.items(), key=lambda x: -x[1]['fraction'])
        
        for b, data in sorted_biomes:
            color = data.get('color', BIOME_COLORS.get(b, (128, 128, 128)))
            # Create a color indicator using RGB values
            r, g, b_val = color
            # Approximate with block character and description
            bar_len = min(int(data['percent'] / 2.5), 30)
            bar = '█' * bar_len
            L.append(f"  RGB({r:3d},{g:3d},{b_val:3d})  {data['name']:<24s} {data['percent']:5.1f}%  {bar}")
        
        L.append("")
        L.append("  (See GUI legend panel for visual color reference)")
        L.append("")
        
        if adjustments:
            L.append("─── Notes ───")
            for a in adjustments:
                L.append(f"  ⚠ {a}")
        
        return "\n".join(L)
    
    def _star_class(self, t):
        if t > 30000: return "O-type (Blue)"
        if t > 10000: return "B-type (Blue-White)"
        if t > 7500: return "A-type (White)"
        if t > 6000: return "F-type (Yellow-White)"
        if t > 5200: return "G-type (Yellow)"
        if t > 3700: return "K-type (Orange)"
        return "M-type (Red Dwarf)"
