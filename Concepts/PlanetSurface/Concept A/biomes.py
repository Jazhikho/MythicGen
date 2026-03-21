"""
Biome classification with proper coverage (no barren rock gaps),
irregular polar boundaries, no equatorial artifacts.
"""
import numpy as np
from scipy.ndimage import gaussian_filter, distance_transform_edt
from parameters import PlanetParameters
from enum import IntEnum


class Biome(IntEnum):
    ABYSSAL_OCEAN = 0
    DEEP_OCEAN = 1
    OCEAN = 2
    SHALLOW_OCEAN = 3
    COASTAL_WATER = 4
    FROZEN_OCEAN = 5
    ICE_SHEET = 6
    POLAR_ICE = 7
    GLACIER = 8
    PERMAFROST = 9
    TUNDRA = 10
    BOREAL_FOREST = 11
    ALPINE = 12
    MOUNTAIN_SNOW = 13
    TEMPERATE_FOREST = 14
    TEMPERATE_RAINFOREST = 15
    TEMPERATE_GRASSLAND = 16
    SHRUBLAND = 17
    TROPICAL_FOREST = 18
    TROPICAL_RAINFOREST = 19
    SAVANNA = 20
    TROPICAL_GRASSLAND = 21
    DESERT_HOT = 22
    DESERT_COLD = 23
    DESERT_POLAR = 24
    BADLANDS = 25
    SALT_FLAT = 26
    MOUNTAIN = 27
    VOLCANIC = 28
    LAVA_FIELD = 29
    CRATER_FLOOR = 30
    WETLAND = 31
    BEACH = 32
    BARREN_ROCK = 33
    METHANE_SEA = 34
    AMMONIA_SEA = 35


BIOME_COLORS = {
    Biome.ABYSSAL_OCEAN:        (8, 12, 45),
    Biome.DEEP_OCEAN:           (15, 30, 85),
    Biome.OCEAN:                (30, 60, 135),
    Biome.SHALLOW_OCEAN:        (50, 100, 165),
    Biome.COASTAL_WATER:        (70, 130, 185),
    Biome.FROZEN_OCEAN:         (165, 195, 215),
    Biome.ICE_SHEET:            (235, 245, 255),
    Biome.POLAR_ICE:            (220, 235, 250),
    Biome.GLACIER:              (195, 215, 235),
    Biome.PERMAFROST:           (165, 175, 170),
    Biome.TUNDRA:               (145, 160, 135),
    Biome.BOREAL_FOREST:        (35, 70, 48),
    Biome.ALPINE:               (95, 105, 95),
    Biome.MOUNTAIN_SNOW:        (195, 205, 215),
    Biome.TEMPERATE_FOREST:     (40, 95, 50),
    Biome.TEMPERATE_RAINFOREST: (30, 85, 42),
    Biome.TEMPERATE_GRASSLAND:  (125, 155, 68),
    Biome.SHRUBLAND:            (135, 145, 85),
    Biome.TROPICAL_FOREST:      (25, 105, 35),
    Biome.TROPICAL_RAINFOREST:  (18, 90, 28),
    Biome.SAVANNA:              (170, 160, 78),
    Biome.TROPICAL_GRASSLAND:   (145, 165, 58),
    Biome.DESERT_HOT:           (215, 190, 135),
    Biome.DESERT_COLD:          (180, 170, 150),
    Biome.DESERT_POLAR:         (190, 190, 185),
    Biome.BADLANDS:             (165, 115, 85),
    Biome.SALT_FLAT:            (230, 225, 210),
    Biome.MOUNTAIN:             (125, 115, 105),
    Biome.VOLCANIC:             (48, 32, 28),
    Biome.LAVA_FIELD:           (195, 55, 28),
    Biome.CRATER_FLOOR:         (88, 82, 78),
    Biome.WETLAND:              (52, 92, 62),
    Biome.BEACH:                (215, 205, 165),
    Biome.BARREN_ROCK:          (115, 110, 105),
    Biome.METHANE_SEA:          (85, 65, 38),
    Biome.AMMONIA_SEA:          (105, 95, 125),
}

BIOME_NAMES = {b: b.name.replace('_', ' ').title() for b in Biome}

BIOME_DESCRIPTIONS = {
    Biome.ABYSSAL_OCEAN: "Deepest ocean >4000m",
    Biome.DEEP_OCEAN: "Deep ocean 2000-4000m",
    Biome.OCEAN: "Open ocean 200-2000m",
    Biome.SHALLOW_OCEAN: "Continental shelf 0-200m",
    Biome.COASTAL_WATER: "Near-shore waters",
    Biome.FROZEN_OCEAN: "Ice-covered ocean",
    Biome.ICE_SHEET: "Permanent thick ice",
    Biome.POLAR_ICE: "Polar ice cap",
    Biome.GLACIER: "Glacial ice",
    Biome.PERMAFROST: "Frozen tundra ground",
    Biome.TUNDRA: "Treeless cold region",
    Biome.BOREAL_FOREST: "Taiga / coniferous",
    Biome.ALPINE: "Mountain meadow",
    Biome.MOUNTAIN_SNOW: "Snow peaks",
    Biome.TEMPERATE_FOREST: "Deciduous forest",
    Biome.TEMPERATE_RAINFOREST: "Wet temperate forest",
    Biome.TEMPERATE_GRASSLAND: "Prairie / steppe",
    Biome.SHRUBLAND: "Scrub / chaparral",
    Biome.TROPICAL_FOREST: "Seasonal tropical forest",
    Biome.TROPICAL_RAINFOREST: "Equatorial rainforest",
    Biome.SAVANNA: "Grassland with trees",
    Biome.TROPICAL_GRASSLAND: "Tropical grassland",
    Biome.DESERT_HOT: "Hot arid desert",
    Biome.DESERT_COLD: "Cold arid desert",
    Biome.DESERT_POLAR: "Polar desert",
    Biome.BADLANDS: "Eroded arid terrain",
    Biome.SALT_FLAT: "Evaporite basin",
    Biome.MOUNTAIN: "High elevation",
    Biome.VOLCANIC: "Volcanic terrain",
    Biome.LAVA_FIELD: "Active lava",
    Biome.CRATER_FLOOR: "Impact crater",
    Biome.WETLAND: "Swamp / marsh",
    Biome.BEACH: "Shoreline",
    Biome.BARREN_ROCK: "Bare rock",
    Biome.METHANE_SEA: "Methane ocean",
    Biome.AMMONIA_SEA: "Ammonia ocean",
}


def _gwrap(data, sigma):
    """Gaussian filter wrapping on horizontal axis."""
    return gaussian_filter(data, sigma=sigma, mode=('nearest', 'wrap'))


class BiomeClassifier:
    def __init__(self, params: PlanetParameters, terrain_data: dict):
        self.p = params
        self.td = terrain_data
        self.h = params.map_height
        self.w = params.map_width
    
    def classify(self) -> dict:
        hmap = self.td['heightmap']
        elev = self.td['elevation']
        sea_level = self.td['sea_level']
        abs_lat = self.td['abs_latitude']
        volcanic = self.td['volcanic']
        craters = self.td['craters']
        polar_noise = self.td.get('polar_noise', np.zeros_like(hmap))
        
        p = self.p
        T_mean = p.mean_surface_temp_k
        T_var = p.temp_variation_k
        
        # Base temperature from latitude
        temp_base = T_mean - abs_lat * T_var
        
        # Altitude lapse rate
        sea_elev = sea_level * p.terrain.elevation_range_m + p.terrain.min_elevation_m
        above_sea = np.maximum(elev - sea_elev, 0)
        temp = temp_base - above_sea * 0.0065
        
        # Noisy temperature for ice boundaries (irregular edges)
        temp_noisy = temp + polar_noise
        
        # Moisture computation (fixed ITCZ width)
        moisture = self._moisture(hmap, sea_level, abs_lat)
        
        biomes = np.full((self.h, self.w), Biome.BARREN_ROCK, dtype=np.int32)
        
        is_ocean = hmap <= sea_level
        is_land = ~is_ocean
        
        # ========== OCEAN ==========
        if np.any(is_ocean) and sea_level > 0:
            depth = np.where(is_ocean,
                np.clip((sea_level - hmap) / max(sea_level, 1e-6), 0, 1), 0)
            liq = p.hydrosphere.liquid_type
            
            if liq == 'water':
                biomes = np.where(is_ocean & (depth > 0.7), Biome.ABYSSAL_OCEAN, biomes)
                biomes = np.where(is_ocean & (depth > 0.4) & (depth <= 0.7), Biome.DEEP_OCEAN, biomes)
                biomes = np.where(is_ocean & (depth > 0.15) & (depth <= 0.4), Biome.OCEAN, biomes)
                biomes = np.where(is_ocean & (depth > 0.05) & (depth <= 0.15), Biome.SHALLOW_OCEAN, biomes)
                biomes = np.where(is_ocean & (depth <= 0.05), Biome.COASTAL_WATER, biomes)
                freeze_t = 271 - p.hydrosphere.salinity_ppt * 0.054
                biomes = np.where(is_ocean & (temp_noisy < freeze_t), Biome.FROZEN_OCEAN, biomes)
            elif liq == 'methane':
                biomes = np.where(is_ocean, Biome.METHANE_SEA, biomes)
            elif liq == 'ammonia':
                biomes = np.where(is_ocean, Biome.AMMONIA_SEA, biomes)
        
        # ========== LAND ==========
        # Coast distance using wrapping (pad, transform, crop)
        coast_dist = self._coast_dist_wrap(is_land)
        
        # Beach
        biomes = np.where(is_land & (coast_dist <= 2) & (temp > 273) & (above_sea < 80),
                         Biome.BEACH, biomes)
        
        # Volcanic
        if p.volcanism_level > 0.05:
            biomes = np.where(is_land & (volcanic > 0.4) & (temp > 500), Biome.LAVA_FIELD, biomes)
            biomes = np.where(is_land & (volcanic > 0.15) & (biomes == Biome.BARREN_ROCK),
                             Biome.VOLCANIC, biomes)
        
        # Craters
        biomes = np.where(is_land & (craters < -0.04) & (biomes == Biome.BARREN_ROCK),
                         Biome.CRATER_FLOOR, biomes)
        
        # Mountains (high elevation)
        elev_thresh = p.terrain.elevation_range_m * 0.50
        high = above_sea > elev_thresh
        biomes = np.where(is_land & high & (temp_noisy < 265), Biome.MOUNTAIN_SNOW, biomes)
        biomes = np.where(is_land & high & (temp >= 265) & (temp < 280) & (moisture > 0.15) &
                         (biomes == Biome.BARREN_ROCK), Biome.ALPINE, biomes)
        biomes = np.where(is_land & high & (biomes == Biome.BARREN_ROCK), Biome.MOUNTAIN, biomes)
        
        # ========== ICE & POLAR (noisy temp for irregular boundaries) ==========
        biomes = np.where(is_land & (temp_noisy < 215) & (abs_lat > 0.6) &
                         (biomes == Biome.BARREN_ROCK), Biome.POLAR_ICE, biomes)
        biomes = np.where(is_land & (temp_noisy < 225) & (moisture > 0.2) &
                         (biomes == Biome.BARREN_ROCK), Biome.ICE_SHEET, biomes)
        biomes = np.where(is_land & (temp_noisy < 238) & (moisture > 0.25) &
                         (biomes == Biome.BARREN_ROCK), Biome.GLACIER, biomes)
        biomes = np.where(is_land & (temp_noisy < 252) & (abs_lat > 0.38) &
                         (biomes == Biome.BARREN_ROCK), Biome.PERMAFROST, biomes)
        biomes = np.where(is_land & (temp_noisy < 255) & (moisture < 0.1) & (abs_lat > 0.5) &
                         (biomes == Biome.BARREN_ROCK), Biome.DESERT_POLAR, biomes)
        
        # ========== CLIMATE BIOMES ==========
        # These use OVERLAPPING ranges to ensure no gaps fall through to barren rock.
        # Order matters: more specific first, then broader catch-alls.
        
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        veg = p.has_life and p.vegetation_coverage and p.vegetation_coverage > 0
        
        if veg:
            # COLD: Tundra (wider range)
            biomes = np.where(rem & (temp >= 235) & (temp < 270),
                             Biome.TUNDRA, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # COLD-TEMPERATE: Boreal
            biomes = np.where(rem & (temp >= 255) & (temp < 283) & (moisture > 0.2),
                             Biome.BOREAL_FOREST, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # TEMPERATE WET: Rainforest
            biomes = np.where(rem & (temp >= 273) & (temp < 298) & (moisture > 0.50),
                             Biome.TEMPERATE_RAINFOREST, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # TEMPERATE: Forest
            biomes = np.where(rem & (temp >= 270) & (temp < 298) & (moisture > 0.28),
                             Biome.TEMPERATE_FOREST, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # TEMPERATE DRY: Grassland
            biomes = np.where(rem & (temp >= 265) & (temp < 300) & (moisture > 0.12),
                             Biome.TEMPERATE_GRASSLAND, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # WARM DRY: Shrubland
            biomes = np.where(rem & (temp >= 275) & (temp < 305) & (moisture > 0.06),
                             Biome.SHRUBLAND, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # TROPICAL WET: Rainforest
            biomes = np.where(rem & (temp >= 293) & (moisture > 0.50),
                             Biome.TROPICAL_RAINFOREST, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # TROPICAL: Forest
            biomes = np.where(rem & (temp >= 288) & (moisture > 0.30),
                             Biome.TROPICAL_FOREST, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # TROPICAL SEMI-DRY: Savanna
            biomes = np.where(rem & (temp >= 285) & (moisture > 0.12),
                             Biome.SAVANNA, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # TROPICAL DRY: Grassland
            biomes = np.where(rem & (temp >= 290) & (moisture > 0.06),
                             Biome.TROPICAL_GRASSLAND, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # WET LOW: Wetland
            biomes = np.where(rem & (moisture > 0.6) & (temp > 273) & (above_sea < 250),
                             Biome.WETLAND, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        # ========== ARID BIOMES (no life requirement) ==========
        biomes = np.where(rem & (temp >= 295) & (moisture < 0.12),
                         Biome.DESERT_HOT, biomes)
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        biomes = np.where(rem & (temp >= 265) & (moisture < 0.08),
                         Biome.DESERT_COLD, biomes)
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        biomes = np.where(rem & (moisture < 0.06) & (p.terrain.erosion_level > 0.2),
                         Biome.BADLANDS, biomes)
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        biomes = np.where(rem & (moisture < 0.03) & (above_sea < 100),
                         Biome.SALT_FLAT, biomes)
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        # ========== CATCH-ALL for remaining land ==========
        # These should be rare. Assign based on dominant condition.
        if veg:
            # Warm + some moisture -> default to shrubland
            biomes = np.where(rem & (temp >= 270) & (moisture > 0.03),
                             Biome.SHRUBLAND, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
            
            # Cool + some moisture -> tundra
            biomes = np.where(rem & (temp >= 230) & (moisture > 0.03),
                             Biome.TUNDRA, biomes)
            rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        # Very dry -> desert
        biomes = np.where(rem & (temp >= 280),
                         Biome.DESERT_HOT, biomes)
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        biomes = np.where(rem & (temp >= 250),
                         Biome.DESERT_COLD, biomes)
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        # Very cold remaining -> permafrost or ice
        biomes = np.where(rem & (temp < 250),
                         Biome.PERMAFROST, biomes)
        rem = is_land & (biomes == Biome.BARREN_ROCK)
        
        # Truly leftover (shouldn't happen much): barren rock is OK for lifeless worlds
        # or extreme conditions
        
        cos_lat = self.td['cos_latitude']
        stats = self._stats(biomes, cos_lat)
        
        return {
            'biome_map': biomes,
            'temperature_map': temp,
            'moisture_map': moisture,
            'biome_stats': stats,
        }
    
    def _moisture(self, hmap, sea_level, abs_lat):
        """
        Compute moisture. ITCZ and Hadley cell effects use broad Gaussians
        (not razor-thin spikes that create artificial equator lines).
        """
        is_ocean = hmap <= sea_level
        src = is_ocean.astype(np.float64)
        
        atmo = self.p.atmosphere.surface_pressure_atm
        wind = self.p.atmosphere.wind_speed_mean_ms
        transport = max(1.5, (atmo * wind) ** 0.5 * 5)
        
        # Moisture transport from ocean (wraps horizontally)
        m = _gwrap(src, sigma=transport)
        
        # Hadley cell: dry subtropical band around ±30°
        # sigma=0.05 makes this a BROAD band, not a thin line
        subtropical_dry = np.exp(-((abs_lat - 0.33) ** 2) / 0.05) * 0.5
        m *= (1 - subtropical_dry)
        
        # ITCZ: wetter near equator
        # sigma=0.04 makes a BROAD wet band, NOT a single-pixel stripe
        itcz_wet = np.exp(-(abs_lat ** 2) / 0.04) * 0.2
        m += itcz_wet
        
        # Polar drying
        polar_dry = np.clip((abs_lat - 0.7) / 0.3, 0, 1) * 0.3
        m -= polar_dry
        
        # Rain shadow (wraps)
        mountains = self.td.get('mountains', np.zeros_like(hmap))
        shadow = _gwrap(mountains, sigma=8)
        m -= np.roll(shadow, int(self.w * 0.03), axis=1) * 0.35
        
        return np.clip(m, 0, 1)
    
    def _coast_dist_wrap(self, is_land):
        """
        Distance transform that wraps horizontally.
        Pad the array, compute distance, crop back.
        """
        land_int = is_land.astype(np.int32)
        pad = min(self.w // 4, 100)
        # Pad by wrapping columns
        padded = np.concatenate([land_int[:, -pad:], land_int, land_int[:, :pad]], axis=1)
        dist = distance_transform_edt(padded)
        # Crop back
        return dist[:, pad:pad + self.w]
    
    def _stats(self, biomes, cos_lat):
        w = np.abs(cos_lat)
        total = w.sum()
        stats = {}
        for b in Biome:
            mask = biomes == b
            frac = (w * mask).sum() / total if total > 0 else 0
            if frac > 0.0001:
                stats[b] = {
                    'name': BIOME_NAMES[b],
                    'fraction': float(frac),
                    'percent': float(frac * 100),
                    'description': BIOME_DESCRIPTIONS.get(b, ''),
                    'color': BIOME_COLORS[b],
                }
        return stats
