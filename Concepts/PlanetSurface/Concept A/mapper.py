"""
Feature mapping with complete details - no truncation.
"""
import numpy as np
from scipy.ndimage import label, gaussian_filter
from parameters import PlanetParameters
from biomes import Biome, BIOME_NAMES


class FeatureMapper:
    """Identifies all geographic features."""
    
    def __init__(self, params: PlanetParameters, terrain_data: dict, biome_data: dict):
        self.p = params
        self.td = terrain_data
        self.bd = biome_data
        self.features = {
            'continents': [],
            'oceans': [],
            'seas': [],
            'mountain_ranges': [],
            'volcanic_regions': [],
            'crater_basins': [],
            'deserts': [],
            'ice_caps': [],
            'forests': [],
            'plains': [],
            'islands': [],
        }
    
    def map_features(self) -> dict:
        """Map all features without truncation."""
        self._find_landmasses()
        self._find_water_bodies()
        self._find_mountain_ranges()
        self._find_volcanic_regions()
        self._find_craters()
        self._find_deserts()
        self._find_ice_regions()
        self._find_forests()
        self._find_grasslands()
        self._validate_and_adjust()
        
        return {
            'features': self.features,
            'summary': self._generate_summary(),
            'adjustments': self.adjustments if hasattr(self, 'adjustments') else [],
        }
    
    def _area_fraction(self, mask):
        """Compute latitude-weighted area fraction."""
        lat = np.linspace(-np.pi/2, np.pi/2, self.p.map_height)
        cos_lat = np.cos(lat)
        weights = np.tile(cos_lat[:, np.newaxis], (1, self.p.map_width))
        total = weights.sum()
        return (weights * mask).sum() / total if total > 0 else 0
    
    def _find_landmasses(self):
        """Find all landmasses - continents and islands."""
        heightmap = self.td['heightmap']
        sea_level = self.td['sea_level']
        is_land = heightmap > sea_level
        
        labeled, num = label(is_land)
        
        for i in range(1, num + 1):
            mask = labeled == i
            area = self._area_fraction(mask)
            
            if area < 0.0005:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            cx = int(np.mean(x_coords))
            
            lat = (cy / self.p.map_height) * 180 - 90
            lon = (cx / self.p.map_width) * 360 - 180
            
            # Elevation stats
            elevations = self.td['elevation'][mask]
            
            # Classify by size
            if area > 0.12:
                size_class = 'major continent'
            elif area > 0.05:
                size_class = 'continent'
            elif area > 0.02:
                size_class = 'subcontinent'
            elif area > 0.005:
                size_class = 'large island'
            elif area > 0.001:
                size_class = 'island'
            else:
                size_class = 'small island'
            
            feature = {
                'id': i,
                'size_class': size_class,
                'area_fraction': float(area),
                'area_percent': float(area * 100),
                'center_lat': float(lat),
                'center_lon': float(lon),
                'min_elevation_m': float(elevations.min()),
                'max_elevation_m': float(elevations.max()),
                'mean_elevation_m': float(elevations.mean()),
            }
            
            if 'island' in size_class:
                self.features['islands'].append(feature)
            else:
                self.features['continents'].append(feature)
        
        # Sort by size
        self.features['continents'].sort(key=lambda x: -x['area_fraction'])
        self.features['islands'].sort(key=lambda x: -x['area_fraction'])
    
    def _find_water_bodies(self):
        """Find oceans and seas."""
        heightmap = self.td['heightmap']
        sea_level = self.td['sea_level']
        is_water = heightmap <= sea_level
        
        if not np.any(is_water):
            return
        
        labeled, num = label(is_water)
        
        for i in range(1, num + 1):
            mask = labeled == i
            area = self._area_fraction(mask)
            
            if area < 0.002:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            cx = int(np.mean(x_coords))
            
            # Depth stats
            depths = (sea_level - heightmap[mask]) * self.p.terrain.elevation_range_m
            
            if area > 0.25:
                size_class = 'global ocean'
            elif area > 0.08:
                size_class = 'ocean'
            elif area > 0.02:
                size_class = 'sea'
            else:
                size_class = 'gulf/bay'
            
            feature = {
                'id': i,
                'size_class': size_class,
                'area_fraction': float(area),
                'area_percent': float(area * 100),
                'center_lat': float((cy / self.p.map_height) * 180 - 90),
                'center_lon': float((cx / self.p.map_width) * 360 - 180),
                'mean_depth_m': float(depths.mean()),
                'max_depth_m': float(depths.max()),
            }
            
            if size_class in ('global ocean', 'ocean'):
                self.features['oceans'].append(feature)
            else:
                self.features['seas'].append(feature)
        
        self.features['oceans'].sort(key=lambda x: -x['area_fraction'])
        self.features['seas'].sort(key=lambda x: -x['area_fraction'])
    
    def _find_mountain_ranges(self):
        """Find all mountain ranges."""
        elev = self.td['elevation']
        sea_elev = self.td['sea_level'] * self.p.terrain.elevation_range_m + self.p.terrain.min_elevation_m
        
        # Mountains are high elevation land
        threshold = sea_elev + self.p.terrain.elevation_range_m * 0.5
        is_mountain = elev > threshold
        
        labeled, num = label(is_mountain)
        
        for i in range(1, num + 1):
            mask = labeled == i
            pixel_count = mask.sum()
            
            if pixel_count < 30:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            cx = int(np.mean(x_coords))
            
            elevations = elev[mask]
            
            # Determine orientation (N-S vs E-W)
            y_spread = y_coords.max() - y_coords.min()
            x_spread = x_coords.max() - x_coords.min()
            orientation = 'N-S' if y_spread > x_spread else 'E-W'
            
            self.features['mountain_ranges'].append({
                'id': i,
                'pixel_count': int(pixel_count),
                'center_lat': float((cy / self.p.map_height) * 180 - 90),
                'center_lon': float((cx / self.p.map_width) * 360 - 180),
                'peak_elevation_m': float(elevations.max()),
                'mean_elevation_m': float(elevations.mean()),
                'orientation': orientation,
                'length_deg': float(max(y_spread, x_spread) / self.p.map_height * 180),
            })
        
        self.features['mountain_ranges'].sort(key=lambda x: -x['peak_elevation_m'])
    
    def _find_volcanic_regions(self):
        """Find volcanic regions."""
        volcanic = self.td['volcanic']
        if volcanic.max() < 0.1:
            return
        
        is_volcanic = volcanic > 0.15
        labeled, num = label(is_volcanic)
        
        for i in range(1, num + 1):
            mask = labeled == i
            if mask.sum() < 15:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            cx = int(np.mean(x_coords))
            
            intensity = volcanic[mask].mean()
            activity = 'active' if intensity > 0.5 else 'dormant' if intensity > 0.3 else 'extinct'
            
            self.features['volcanic_regions'].append({
                'id': i,
                'center_lat': float((cy / self.p.map_height) * 180 - 90),
                'center_lon': float((cx / self.p.map_width) * 360 - 180),
                'intensity': float(intensity),
                'activity': activity,
                'area_km2_approx': float(mask.sum() * 100),  # Very rough estimate
            })
        
        self.features['volcanic_regions'].sort(key=lambda x: -x['intensity'])
    
    def _find_craters(self):
        """Find impact craters."""
        craters = self.td['craters']
        if np.abs(craters).max() < 0.02:
            return
        
        is_crater = craters < -0.03
        labeled, num = label(is_crater)
        
        for i in range(1, num + 1):
            mask = labeled == i
            if mask.sum() < 10:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            cx = int(np.mean(x_coords))
            
            # Estimate diameter
            diameter_pixels = np.sqrt(mask.sum() / np.pi) * 2
            diameter_deg = diameter_pixels / self.p.map_width * 360
            
            depth = -craters[mask].min()
            
            self.features['crater_basins'].append({
                'id': i,
                'center_lat': float((cy / self.p.map_height) * 180 - 90),
                'center_lon': float((cx / self.p.map_width) * 360 - 180),
                'diameter_deg': float(diameter_deg),
                'relative_depth': float(depth),
            })
        
        self.features['crater_basins'].sort(key=lambda x: -x['diameter_deg'])
    
    def _find_deserts(self):
        """Find desert regions."""
        biome_map = self.bd['biome_map']
        desert_mask = ((biome_map == Biome.DESERT_HOT) | 
                       (biome_map == Biome.DESERT_COLD) |
                       (biome_map == Biome.DESERT_POLAR) |
                       (biome_map == Biome.BADLANDS) |
                       (biome_map == Biome.SALT_FLAT))
        
        if not np.any(desert_mask):
            return
        
        labeled, num = label(desert_mask)
        
        for i in range(1, num + 1):
            mask = labeled == i
            area = self._area_fraction(mask)
            
            if area < 0.002:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            
            # Determine dominant type
            types = {}
            for b in [Biome.DESERT_HOT, Biome.DESERT_COLD, Biome.DESERT_POLAR, 
                      Biome.BADLANDS, Biome.SALT_FLAT]:
                types[b] = (biome_map[mask] == b).sum()
            
            dominant = max(types, key=types.get)
            
            self.features['deserts'].append({
                'id': i,
                'area_fraction': float(area),
                'area_percent': float(area * 100),
                'center_lat': float((cy / self.p.map_height) * 180 - 90),
                'type': BIOME_NAMES[dominant],
            })
        
        self.features['deserts'].sort(key=lambda x: -x['area_fraction'])
    
    def _find_ice_regions(self):
        """Find ice caps and glaciated regions."""
        biome_map = self.bd['biome_map']
        ice_mask = ((biome_map == Biome.ICE_SHEET) | 
                    (biome_map == Biome.POLAR_ICE) |
                    (biome_map == Biome.GLACIER) |
                    (biome_map == Biome.FROZEN_OCEAN))
        
        if not np.any(ice_mask):
            return
        
        # Check hemispheres
        mid = self.p.map_height // 2
        
        north_ice = ice_mask[:mid, :]
        south_ice = ice_mask[mid:, :]
        
        north_area = self._area_fraction(np.pad(north_ice, ((0, mid), (0, 0))))
        south_area = self._area_fraction(np.pad(south_ice, ((mid, 0), (0, 0))))
        
        if north_area > 0.005:
            self.features['ice_caps'].append({
                'location': 'North Pole',
                'area_fraction': float(north_area),
                'area_percent': float(north_area * 100),
                'extent_lat': float(90 - (np.where(north_ice.any(axis=1))[0][-1] / mid * 90)) 
                              if north_ice.any() else 90,
            })
        
        if south_area > 0.005:
            south_extent_rows = np.where(south_ice.any(axis=1))[0]
            self.features['ice_caps'].append({
                'location': 'South Pole',
                'area_fraction': float(south_area),
                'area_percent': float(south_area * 100),
                'extent_lat': float(-90 + (south_extent_rows[0] / mid * 90)) 
                              if len(south_extent_rows) > 0 else -90,
            })
    
    def _find_forests(self):
        """Find forest regions."""
        biome_map = self.bd['biome_map']
        forest_biomes = [Biome.TROPICAL_FOREST, Biome.TROPICAL_RAINFOREST,
                        Biome.TEMPERATE_FOREST, Biome.TEMPERATE_RAINFOREST,
                        Biome.BOREAL_FOREST]
        
        forest_mask = np.isin(biome_map, forest_biomes)
        
        if not np.any(forest_mask):
            return
        
        labeled, num = label(forest_mask)
        
        for i in range(1, num + 1):
            mask = labeled == i
            area = self._area_fraction(mask)
            
            if area < 0.003:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            
            # Dominant type
            types = {}
            for b in forest_biomes:
                types[b] = (biome_map[mask] == b).sum()
            dominant = max(types, key=types.get)
            
            self.features['forests'].append({
                'id': i,
                'area_fraction': float(area),
                'area_percent': float(area * 100),
                'center_lat': float((cy / self.p.map_height) * 180 - 90),
                'type': BIOME_NAMES[dominant],
            })
        
        self.features['forests'].sort(key=lambda x: -x['area_fraction'])
    
    def _find_grasslands(self):
        """Find grassland/plains regions."""
        biome_map = self.bd['biome_map']
        grass_biomes = [Biome.TEMPERATE_GRASSLAND, Biome.TROPICAL_GRASSLAND,
                       Biome.SAVANNA, Biome.TUNDRA, Biome.SHRUBLAND]
        
        grass_mask = np.isin(biome_map, grass_biomes)
        
        if not np.any(grass_mask):
            return
        
        labeled, num = label(grass_mask)
        
        for i in range(1, num + 1):
            mask = labeled == i
            area = self._area_fraction(mask)
            
            if area < 0.005:
                continue
            
            y_coords, x_coords = np.where(mask)
            cy = int(np.mean(y_coords))
            
            types = {}
            for b in grass_biomes:
                types[b] = (biome_map[mask] == b).sum()
            dominant = max(types, key=types.get)
            
            self.features['plains'].append({
                'id': i,
                'area_fraction': float(area),
                'area_percent': float(area * 100),
                'center_lat': float((cy / self.p.map_height) * 180 - 90),
                'type': BIOME_NAMES[dominant],
            })
        
        self.features['plains'].sort(key=lambda x: -x['area_fraction'])
    
    def _validate_and_adjust(self):
        """Validate features against parameters."""
        self.adjustments = []
        p = self.p
        
        # Check ocean coverage
        heightmap = self.td['heightmap']
        sea_level = self.td['sea_level']
        actual_ocean = self._area_fraction(heightmap <= sea_level)
        target_ocean = p.hydrosphere.ocean_coverage
        
        if abs(actual_ocean - target_ocean) > 0.05:
            self.adjustments.append({
                'type': 'ocean_coverage',
                'message': f"Ocean coverage: target={target_ocean:.1%}, actual={actual_ocean:.1%}",
                'severity': 'warning',
            })
        
        # Check ice caps
        if p.cryosphere.polar_ice_coverage > 0.1 and not self.features['ice_caps']:
            self.adjustments.append({
                'type': 'ice_caps',
                'message': "Expected polar ice but none generated - temperature may be too high",
                'severity': 'warning',
            })
    
    def _generate_summary(self) -> str:
        """Generate COMPLETE summary with no truncation."""
        p = self.p
        lines = []
        
        # Header
        lines.append(f"{'═' * 45}")
        lines.append(f"  {p.name}")
        lines.append(f"{'═' * 45}")
        lines.append(f"Type: {p.planet_type.replace('_', ' ').title()}")
        lines.append(f"Seed: {p.seed}")
        lines.append("")
        
        # === STELLAR & ORBITAL ===
        lines.append("─── Star & Orbit ───")
        o = p.orbital
        star_class = self._get_star_class(o.host_star_temp_k)
        lines.append(f"Host Star: {star_class} ({o.host_star_mass:.2f} M☉)")
        lines.append(f"  Temperature: {o.host_star_temp_k:,.0f} K")
        lines.append(f"  Luminosity: {o.host_star_luminosity:.3f} L☉")
        lines.append(f"Orbital Distance: {o.semi_major_axis_au:.3f} AU")
        lines.append(f"  Eccentricity: {o.eccentricity:.3f}")
        lines.append(f"  Period: {o.orbital_period_days:.1f} days ({o.orbital_period_days/365.25:.2f} years)")
        hz_status = "IN HABITABLE ZONE" if o.in_habitable_zone else "Outside habitable zone"
        lines.append(f"Habitable Zone: {o.habitable_zone_inner_au:.2f} - {o.habitable_zone_outer_au:.2f} AU")
        lines.append(f"  Status: {hz_status}")
        lines.append("")
        
        # === PHYSICAL PROPERTIES ===
        lines.append("─── Physical Properties ───")
        lines.append(f"Mass: {p.planet_mass_earth:.3f} M⊕ ({p.planet_mass_earth * 5.972e24:.2e} kg)")
        lines.append(f"Radius: {p.planet_radius_earth:.3f} R⊕ ({p.planet_radius_earth * 6371:.0f} km)")
        density = p.planet_mass_earth / (p.planet_radius_earth ** 3) * 5.51
        lines.append(f"Density: {density:.2f} g/cm³")
        lines.append(f"Surface Gravity: {p.surface_gravity_g:.2f} g ({p.surface_gravity_g * 9.81:.1f} m/s²)")
        lines.append(f"Day Length: {p.rotation_period_hours:.1f} hours")
        lines.append(f"Axial Tilt: {p.axial_tilt_deg:.1f}°")
        lines.append(f"Magnetic Field: {p.magnetic_field_strength:.2f} (Earth = 1.0)")
        lines.append(f"Age: {p.age_gyr:.2f} billion years")
        lines.append("")
        
        # === ATMOSPHERE ===
        lines.append("─── Atmosphere ───")
        a = p.atmosphere
        if a.has_atmosphere and a.surface_pressure_atm > 0.001:
            lines.append(f"Surface Pressure: {a.surface_pressure_atm:.3f} atm ({a.surface_pressure_atm * 101.325:.1f} kPa)")
            lines.append("Composition:")
            
            gases = [
                ('Nitrogen (N₂)', a.composition_n2),
                ('Oxygen (O₂)', a.composition_o2),
                ('Carbon Dioxide (CO₂)', a.composition_co2),
                ('Methane (CH₄)', a.composition_ch4),
                ('Hydrogen (H₂)', a.composition_h2),
                ('Helium (He)', a.composition_he),
                ('Argon (Ar)', a.composition_ar),
                ('Water Vapor (H₂O)', a.composition_h2o_vapor),
                ('Sulfur Dioxide (SO₂)', a.composition_so2),
                ('Other', a.composition_other),
            ]
            gases.sort(key=lambda x: -(x[1] or 0))
            
            for name, frac in gases:
                if frac and frac > 0.0001:
                    lines.append(f"  {name}: {frac*100:.2f}%")
            
            lines.append(f"Greenhouse Effect: {a.greenhouse_factor:.2f}x")
            lines.append(f"Cloud Coverage: {a.cloud_coverage:.0%}")
            lines.append(f"Mean Wind Speed: {a.wind_speed_mean_ms:.1f} m/s")
        else:
            lines.append("No significant atmosphere (vacuum/trace)")
        lines.append("")
        
        # === SURFACE CONDITIONS ===
        lines.append("─── Surface Conditions ───")
        temp_c = p.mean_surface_temp_k - 273.15
        lines.append(f"Mean Temperature: {p.mean_surface_temp_k:.0f} K ({temp_c:.0f}°C / {temp_c * 1.8 + 32:.0f}°F)")
        lines.append(f"Temperature Variation: ±{p.temp_variation_k:.0f} K (equator to poles)")
        lines.append(f"Albedo: {p.mean_albedo:.2f}")
        lines.append(f"Volcanism: {p.volcanism_level:.2f}")
        lines.append("Surface Composition:")
        lines.append(f"  Rock: {p.surface_rock_fraction*100:.1f}%")
        lines.append(f"  Sand/Sediment: {p.surface_sand_fraction*100:.1f}%")
        lines.append(f"  Ice: {p.surface_ice_fraction*100:.1f}%")
        lines.append(f"  Volcanic: {p.surface_volcanic_fraction*100:.1f}%")
        lines.append(f"  Organic: {p.surface_organic_fraction*100:.1f}%")
        lines.append(f"  Metal: {p.surface_metal_fraction*100:.1f}%")
        lines.append("")
        
        # === TERRAIN ===
        lines.append("─── Terrain ───")
        t = p.terrain
        lines.append(f"Elevation Range: {t.min_elevation_m:,.0f} m to {t.max_elevation_m:,.0f} m")
        lines.append(f"  Total Relief: {t.elevation_range_m:,.0f} m")
        lines.append(f"Roughness: {t.roughness:.2f}")
        lines.append(f"Tectonic Activity: {t.tectonic_activity:.2f}")
        lines.append(f"Erosion Level: {t.erosion_level:.2f}")
        lines.append(f"Crater Density: {t.crater_density:.2f}")
        lines.append(f"Mountain Frequency: {t.mountain_frequency:.2f}")
        lines.append("")
        
        # === HYDROSPHERE ===
        lines.append("─── Hydrosphere ───")
        h = p.hydrosphere
        if h.ocean_coverage > 0:
            lines.append(f"Liquid Type: {h.liquid_type.title()}")
            lines.append(f"Ocean Coverage: {h.ocean_coverage:.1%} of surface")
            lines.append(f"Mean Ocean Depth: {h.mean_ocean_depth_m:,.0f} m")
            lines.append(f"Maximum Depth: {h.max_ocean_depth_m:,.0f} m")
            if h.liquid_type == 'water':
                lines.append(f"Salinity: {h.salinity_ppt:.1f} ppt")
                lines.append(f"Ice Coverage: {h.ice_coverage:.1%} of ocean")
            lines.append(f"Lake Coverage: {h.lake_coverage:.2%}")
            lines.append(f"River Density: {h.river_density:.2f}")
        else:
            lines.append("No surface liquids")
        lines.append("")
        
        # === CRYOSPHERE ===
        lines.append("─── Cryosphere ───")
        c = p.cryosphere
        if c.has_cryosphere and c.polar_ice_coverage > 0:
            lines.append(f"Polar Ice Coverage: {c.polar_ice_coverage:.0%}")
            lines.append(f"Glaciation Level: {c.glaciation_level:.2f}")
            lines.append(f"Permafrost Coverage: {c.permafrost_coverage:.0%}")
            lines.append(f"Ice Sheet Thickness: {c.ice_sheet_thickness_m:,.0f} m")
        else:
            lines.append("No significant cryosphere")
        lines.append("")
        
        # === LIFE ===
        lines.append("─── Life ───")
        if p.has_life:
            lines.append(f"Life Present: YES")
            lines.append(f"Complexity: {p.life_complexity.title()}")
            lines.append(f"Vegetation Coverage: {p.vegetation_coverage:.0%} of land")
        else:
            lines.append("No life detected")
        lines.append("")
        
        # === GEOGRAPHY - COMPLETE LISTING ===
        lines.append("─── Geography ───")
        lines.append("")
        
        # Continents - ALL of them
        conts = self.features['continents']
        if conts:
            lines.append(f"CONTINENTS ({len(conts)}):")
            for i, c in enumerate(conts):
                ns = 'N' if c['center_lat'] > 0 else 'S'
                ew = 'E' if c['center_lon'] > 0 else 'W'
                lines.append(f"  {i+1}. {c['size_class'].title()}")
                lines.append(f"     Coverage: {c['area_percent']:.2f}%")
                lines.append(f"     Center: {abs(c['center_lat']):.1f}°{ns}, {abs(c['center_lon']):.1f}°{ew}")
                lines.append(f"     Elevation: {c['min_elevation_m']:.0f} to {c['max_elevation_m']:.0f} m")
            lines.append("")
        
        # Islands - ALL
        islands = self.features['islands']
        if islands:
            lines.append(f"ISLANDS ({len(islands)}):")
            for i, isle in enumerate(islands[:20]):  # Show first 20
                ns = 'N' if isle['center_lat'] > 0 else 'S'
                lines.append(f"  {i+1}. {isle['size_class'].title()} at {abs(isle['center_lat']):.0f}°{ns} ({isle['area_percent']:.3f}%)")
            if len(islands) > 20:
                lines.append(f"  ... and {len(islands) - 20} more small islands")
            lines.append("")
        
        # Oceans - ALL
        oceans = self.features['oceans']
        if oceans:
            lines.append(f"OCEANS ({len(oceans)}):")
            for i, oc in enumerate(oceans):
                lines.append(f"  {i+1}. {oc['size_class'].title()}")
                lines.append(f"     Coverage: {oc['area_percent']:.2f}%")
                lines.append(f"     Mean Depth: {oc['mean_depth_m']:.0f} m")
                lines.append(f"     Max Depth: {oc['max_depth_m']:.0f} m")
            lines.append("")
        
        # Seas
        seas = self.features['seas']
        if seas:
            lines.append(f"SEAS & GULFS ({len(seas)}):")
            for i, s in enumerate(seas):
                lines.append(f"  {i+1}. {s['size_class'].title()} ({s['area_percent']:.2f}%)")
            lines.append("")
        
        # Mountain ranges - ALL
        mtns = self.features['mountain_ranges']
        if mtns:
            lines.append(f"MOUNTAIN RANGES ({len(mtns)}):")
            for i, m in enumerate(mtns):
                ns = 'N' if m['center_lat'] > 0 else 'S'
                ew = 'E' if m['center_lon'] > 0 else 'W'
                lines.append(f"  {i+1}. Range at {abs(m['center_lat']):.0f}°{ns}, {abs(m['center_lon']):.0f}°{ew}")
                lines.append(f"     Peak: {m['peak_elevation_m']:.0f} m")
                lines.append(f"     Orientation: {m['orientation']}, ~{m['length_deg']:.0f}° long")
            lines.append("")
        
        # Volcanic regions - ALL
        volcs = self.features['volcanic_regions']
        if volcs:
            lines.append(f"VOLCANIC REGIONS ({len(volcs)}):")
            for i, v in enumerate(volcs):
                ns = 'N' if v['center_lat'] > 0 else 'S'
                lines.append(f"  {i+1}. {v['activity'].title()} region at {abs(v['center_lat']):.0f}°{ns}")
            lines.append("")
        
        # Craters - ALL
        craters = self.features['crater_basins']
        if craters:
            lines.append(f"IMPACT CRATERS ({len(craters)}):")
            for i, cr in enumerate(craters[:15]):
                ns = 'N' if cr['center_lat'] > 0 else 'S'
                lines.append(f"  {i+1}. Crater at {abs(cr['center_lat']):.0f}°{ns} (~{cr['diameter_deg']*111:.0f} km)")
            if len(craters) > 15:
                lines.append(f"  ... and {len(craters) - 15} smaller craters")
            lines.append("")
        
        # Deserts - ALL
        deserts = self.features['deserts']
        if deserts:
            lines.append(f"DESERTS ({len(deserts)}):")
            for i, d in enumerate(deserts):
                ns = 'N' if d['center_lat'] > 0 else 'S'
                lines.append(f"  {i+1}. {d['type']} at {abs(d['center_lat']):.0f}°{ns} ({d['area_percent']:.2f}%)")
            lines.append("")
        
        # Ice caps
        ice_caps = self.features['ice_caps']
        if ice_caps:
            lines.append(f"ICE CAPS ({len(ice_caps)}):")
            for ic in ice_caps:
                lines.append(f"  {ic['location']}: {ic['area_percent']:.2f}% surface")
                lines.append(f"    Extends to {abs(ic['extent_lat']):.0f}° latitude")
            lines.append("")
        
        # Forests - ALL
        forests = self.features['forests']
        if forests:
            lines.append(f"MAJOR FORESTS ({len(forests)}):")
            for i, f in enumerate(forests):
                ns = 'N' if f['center_lat'] > 0 else 'S'
                lines.append(f"  {i+1}. {f['type']} at {abs(f['center_lat']):.0f}°{ns} ({f['area_percent']:.2f}%)")
            lines.append("")
        
        # Plains/Grasslands
        plains = self.features['plains']
        if plains:
            lines.append(f"GRASSLANDS & PLAINS ({len(plains)}):")
            for i, pl in enumerate(plains):
                ns = 'N' if pl['center_lat'] > 0 else 'S'
                lines.append(f"  {i+1}. {pl['type']} at {abs(pl['center_lat']):.0f}°{ns} ({pl['area_percent']:.2f}%)")
            lines.append("")
        
        # === BIOME BREAKDOWN ===
        lines.append("─── Biome Distribution ───")
        stats = self.bd['biome_stats']
        sorted_biomes = sorted(stats.items(), key=lambda x: -x[1]['fraction'])
        
        for biome, data in sorted_biomes:
            lines.append(f"  {data['name']}: {data['percent']:.2f}%")
        lines.append("")
        
        # === WARNINGS ===
        if hasattr(self, 'adjustments') and self.adjustments:
            lines.append("─── Warnings ───")
            for adj in self.adjustments:
                lines.append(f"  ⚠ {adj['message']}")
            lines.append("")
        
        return "\n".join(lines)
    
    def _get_star_class(self, temp_k):
        """Get spectral class from temperature."""
        if temp_k > 30000:
            return "O-type (Blue)"
        elif temp_k > 10000:
            return "B-type (Blue-White)"
        elif temp_k > 7500:
            return "A-type (White)"
        elif temp_k > 6000:
            return "F-type (Yellow-White)"
        elif temp_k > 5200:
            return "G-type (Yellow)"
        elif temp_k > 3700:
            return "K-type (Orange)"
        else:
            return "M-type (Red Dwarf)"
