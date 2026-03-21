#!/usr/bin/env python3
"""
Planetary Terrain Generator - GUI Version
==========================================
A GUI wrapper around the terrain generation system.
"""

# ============================================================================
# SECTION 1: IMPORTS AND CONFIGURATION
# ============================================================================

import numpy as np
from numpy.typing import NDArray
from dataclasses import dataclass, field
from typing import Dict, List, Tuple, Optional, Any
from enum import Enum, auto
import json
from pathlib import Path
import warnings
import threading
import tkinter as tk
from tkinter import ttk, filedialog, messagebox, scrolledtext
import io
import time

# Optional imports with fallbacks
try:
    from PIL import Image, ImageTk
    HAS_PIL = True
except ImportError:
    HAS_PIL = False
    warnings.warn("PIL not found. Install: pip install Pillow")

try:
    from opensimplex import OpenSimplex
    HAS_OPENSIMPLEX = True
except ImportError:
    HAS_OPENSIMPLEX = False

# Type aliases
FloatArray = NDArray[np.float32]
IntArray = NDArray[np.int32]
UInt8Array = NDArray[np.uint8]


# ============================================================================
# SECTION 2: INPUT PARAMETERS
# ============================================================================

class BiomeType(Enum):
    OCEAN_ABYSSAL = auto()
    OCEAN_DEEP = auto()
    OCEAN_SHALLOW = auto()
    OCEAN_COASTAL = auto()
    OCEAN_FROZEN = auto()
    ICE_SHEET = auto()
    TUNDRA = auto()
    TAIGA = auto()
    BOREAL_FOREST = auto()
    TEMPERATE_DECIDUOUS = auto()
    TEMPERATE_CONIFEROUS = auto()
    TEMPERATE_GRASSLAND = auto()
    TEMPERATE_RAINFOREST = auto()
    MEDITERRANEAN = auto()
    DESERT_HOT = auto()
    DESERT_COLD = auto()
    SEMI_ARID = auto()
    SAVANNA = auto()
    TROPICAL_DRY = auto()
    TROPICAL_SEASONAL = auto()
    TROPICAL_RAINFOREST = auto()
    MANGROVE = auto()
    ALPINE_MEADOW = auto()
    MOUNTAIN = auto()
    MOUNTAIN_SNOW = auto()
    GLACIER = auto()
    WETLAND_TEMPERATE = auto()
    WETLAND_TROPICAL = auto()
    VOLCANIC = auto()
    BEACH = auto()


class TerrainFeatureType(Enum):
    MOUNTAIN_PEAK = auto()
    MOUNTAIN_RANGE = auto()
    VOLCANO = auto()
    PLATEAU = auto()
    VALLEY = auto()
    CANYON = auto()
    PLAIN = auto()
    BASIN = auto()
    OCEAN_TRENCH = auto()
    OCEAN_RIDGE = auto()
    CONTINENTAL_SHELF = auto()
    ISLAND = auto()
    ARCHIPELAGO = auto()
    PENINSULA = auto()
    LAKE = auto()


@dataclass
class PlanetParameters:
    seed: int = 42
    width: int = 512
    height: int = 256
    ocean_coverage: float = 0.65
    sea_level: float = 0.0
    ocean_depth_variation: float = 0.5
    mountain_frequency: float = 1.0
    mountain_height: float = 1.0
    tectonics_intensity: float = 0.5
    ridge_sharpness: float = 0.5
    continent_size: float = 1.0
    continent_count_hint: int = 5
    coastal_complexity: float = 0.5
    roughness: float = 0.5
    erosion_amount: float = 0.3
    erosion_iterations: int = 0  # Default 0 for GUI speed
    polar_ice_extent: float = 0.1
    moisture_level: float = 0.5
    temperature_variation: float = 0.5
    axial_tilt: float = 23.5
    num_octaves: int = 8
    lacunarity: float = 2.0
    persistence: float = 0.5

    def validate(self) -> List[str]:
        issues = []
        range_checks = [
            ('ocean_coverage', self.ocean_coverage, 0.0, 1.0),
            ('roughness', self.roughness, 0.0, 1.0),
            ('polar_ice_extent', self.polar_ice_extent, 0.0, 0.5),
            ('moisture_level', self.moisture_level, 0.0, 1.0),
            ('erosion_amount', self.erosion_amount, 0.0, 1.0),
            ('tectonics_intensity', self.tectonics_intensity, 0.0, 1.0),
            ('persistence', self.persistence, 0.1, 0.9),
        ]
        for name, value, min_val, max_val in range_checks:
            if not min_val <= value <= max_val:
                issues.append(f"{name} should be {min_val}-{max_val}, got {value}")
        if self.width < 128 or self.height < 64:
            issues.append(f"Resolution too low: {self.width}x{self.height}")
        if self.num_octaves < 1 or self.num_octaves > 12:
            issues.append(f"num_octaves should be 1-12, got {self.num_octaves}")
        return issues

    def to_dict(self) -> Dict[str, Any]:
        return {
            'seed': int(self.seed),
            'width': int(self.width),
            'height': int(self.height),
            'ocean_coverage': float(self.ocean_coverage),
            'sea_level': float(self.sea_level),
            'ocean_depth_variation': float(self.ocean_depth_variation),
            'mountain_frequency': float(self.mountain_frequency),
            'mountain_height': float(self.mountain_height),
            'tectonics_intensity': float(self.tectonics_intensity),
            'ridge_sharpness': float(self.ridge_sharpness),
            'continent_size': float(self.continent_size),
            'continent_count_hint': int(self.continent_count_hint),
            'coastal_complexity': float(self.coastal_complexity),
            'roughness': float(self.roughness),
            'erosion_amount': float(self.erosion_amount),
            'erosion_iterations': int(self.erosion_iterations),
            'polar_ice_extent': float(self.polar_ice_extent),
            'moisture_level': float(self.moisture_level),
            'temperature_variation': float(self.temperature_variation),
            'axial_tilt': float(self.axial_tilt),
            'num_octaves': int(self.num_octaves),
            'lacunarity': float(self.lacunarity),
            'persistence': float(self.persistence),
        }

    @classmethod
    def from_dict(cls, data: Dict[str, Any]) -> 'PlanetParameters':
        valid_keys = {f for f in [
            'seed', 'width', 'height', 'ocean_coverage', 'sea_level',
            'ocean_depth_variation', 'mountain_frequency', 'mountain_height',
            'tectonics_intensity', 'ridge_sharpness', 'continent_size',
            'continent_count_hint', 'coastal_complexity', 'roughness',
            'erosion_amount', 'erosion_iterations', 'polar_ice_extent',
            'moisture_level', 'temperature_variation', 'axial_tilt',
            'num_octaves', 'lacunarity', 'persistence'
        ]}
        return cls(**{k: v for k, v in data.items() if k in valid_keys})


# ============================================================================
# SECTION 3: TERRAIN GENERATION
# ============================================================================

class NoiseGenerator:
    def __init__(self, seed: int = 42):
        self.seed = seed
        self.rng = np.random.default_rng(seed)
        if HAS_OPENSIMPLEX:
            self._noise_instances: Dict[int, OpenSimplex] = {}
            self._get_noise_instance(seed)
        else:
            self._init_permutation_table()

    def _get_noise_instance(self, seed: int):
        if seed not in self._noise_instances:
            self._noise_instances[seed] = OpenSimplex(seed=seed)
        return self._noise_instances[seed]

    def _init_permutation_table(self):
        self.perm = np.arange(512, dtype=np.int32)
        self.rng.shuffle(self.perm[:256])
        self.perm[256:] = self.perm[:256]
        self.grad3 = np.array([
            [1,1,0],[-1,1,0],[1,-1,0],[-1,-1,0],
            [1,0,1],[-1,0,1],[1,0,-1],[-1,0,-1],
            [0,1,1],[0,-1,1],[0,1,-1],[0,-1,-1],
            [1,1,0],[-1,1,0],[0,-1,1],[0,-1,-1]
        ], dtype=np.float64)

    def _fade(self, t):
        return t * t * t * (t * (t * 6 - 15) + 10)

    def _lerp(self, a, b, t):
        return a + t * (b - a)

    def _grad3d(self, hash_val, x, y, z):
        g = self.grad3[hash_val % 12]
        return g[0] * x + g[1] * y + g[2] * z

    def _perlin_3d(self, x, y, z):
        X = int(np.floor(x)) & 255
        Y = int(np.floor(y)) & 255
        Z = int(np.floor(z)) & 255
        x -= np.floor(x)
        y -= np.floor(y)
        z -= np.floor(z)
        u = self._fade(np.array([x]))[0]
        v = self._fade(np.array([y]))[0]
        w = self._fade(np.array([z]))[0]
        p = self.perm
        A = p[X] + Y; AA = p[A] + Z; AB = p[A+1] + Z
        B = p[X+1] + Y; BA = p[B] + Z; BB = p[B+1] + Z
        return self._lerp(
            self._lerp(
                self._lerp(self._grad3d(p[AA],x,y,z), self._grad3d(p[BA],x-1,y,z), u),
                self._lerp(self._grad3d(p[AB],x,y-1,z), self._grad3d(p[BB],x-1,y-1,z), u), v),
            self._lerp(
                self._lerp(self._grad3d(p[AA+1],x,y,z-1), self._grad3d(p[BA+1],x-1,y,z-1), u),
                self._lerp(self._grad3d(p[AB+1],x,y-1,z-1), self._grad3d(p[BB+1],x-1,y-1,z-1), u), v), w)

    def noise_3d(self, x, y, z, seed_offset=0):
        if HAS_OPENSIMPLEX:
            return self._get_noise_instance(self.seed + seed_offset).noise3(x, y, z)
        return self._perlin_3d(x + seed_offset * 1000, y, z)

    def spherical_coords(self, u, v):
        lon = u * 2 * np.pi
        lat = (v - 0.5) * np.pi
        cos_lat = np.cos(lat)
        return cos_lat * np.cos(lon), cos_lat * np.sin(lon), np.sin(lat)

    def spherical_noise(self, u, v, scale=1.0, seed_offset=0):
        x, y, z = self.spherical_coords(u, v)
        return self.noise_3d(x * scale, y * scale, z * scale, seed_offset)

    def fbm_spherical(self, u, v, octaves=6, lacunarity=2.0, persistence=0.5,
                      base_scale=1.0, seed_offset=0):
        value = 0.0; amplitude = 1.0; frequency = base_scale; max_value = 0.0
        for i in range(octaves):
            value += amplitude * self.spherical_noise(u, v, frequency, seed_offset + i*100)
            max_value += amplitude
            amplitude *= persistence
            frequency *= lacunarity
        return value / max_value if max_value > 0 else 0

    def ridged_spherical(self, u, v, octaves=4, lacunarity=2.0, persistence=0.5,
                         base_scale=1.0, seed_offset=0, ridge_offset=1.0):
        value = 0.0; amplitude = 1.0; frequency = base_scale; weight = 1.0
        for i in range(octaves):
            signal = self.spherical_noise(u, v, frequency, seed_offset + i*100)
            signal = ridge_offset - abs(signal)
            signal *= signal * weight
            weight = np.clip(signal * 2, 0, 1)
            value += signal * amplitude
            amplitude *= persistence
            frequency *= lacunarity
        return value / octaves


class TerrainGenerator:
    def __init__(self, params: PlanetParameters):
        self.params = params
        self.noise = NoiseGenerator(params.seed)
        self.rng = np.random.default_rng(params.seed)
        self.heightmap = None
        self.moisture_map = None
        self.temperature_map = None
        self.land_mask = None

    def _generate_continental_base(self):
        h, w = self.params.height, self.params.width
        result = np.zeros((h, w), dtype=np.float32)
        continent_scale = 3.0 / self.params.continent_size
        for y in range(h):
            v = y / h
            for x in range(w):
                u = x / w
                continental = self.noise.fbm_spherical(u, v, octaves=4, lacunarity=2.0,
                    persistence=0.6, base_scale=continent_scale, seed_offset=0)
                warp_x = self.noise.spherical_noise(u, v, continent_scale*0.5, seed_offset=500)
                warp_y = self.noise.spherical_noise(u, v, continent_scale*0.5, seed_offset=600)
                warped_u = u + warp_x * 0.02 * self.params.coastal_complexity
                warped_v = v + warp_y * 0.02 * self.params.coastal_complexity
                continental_warped = self.noise.fbm_spherical(warped_u, warped_v, octaves=3,
                    lacunarity=2.2, persistence=0.55, base_scale=continent_scale*1.5, seed_offset=100)
                result[y, x] = continental * 0.6 + continental_warped * 0.4
        return result

    def _generate_tectonic_features(self):
        h, w = self.params.height, self.params.width
        result = np.zeros((h, w), dtype=np.float32)
        mountain_scale = 4.0 * self.params.mountain_frequency
        ridge_power = 1.0 + self.params.ridge_sharpness
        for y in range(h):
            v = y / h
            for x in range(w):
                u = x / w
                ridges = self.noise.ridged_spherical(u, v, octaves=5, lacunarity=2.2,
                    persistence=0.5, base_scale=mountain_scale, seed_offset=200)
                ridges = np.power(ridges, ridge_power)
                ridges2 = self.noise.ridged_spherical(u, v, octaves=4, lacunarity=2.5,
                    persistence=0.45, base_scale=mountain_scale*0.7, seed_offset=300)
                intensity_noise = self.noise.fbm_spherical(u, v, octaves=3,
                    base_scale=2.0, seed_offset=400)
                intensity = (intensity_noise*0.5+0.5) * self.params.tectonics_intensity
                result[y, x] = (ridges*0.7 + ridges2*0.3) * intensity * self.params.mountain_height
        return result

    def _generate_detail(self):
        h, w = self.params.height, self.params.width
        result = np.zeros((h, w), dtype=np.float32)
        for y in range(h):
            v = y / h
            for x in range(w):
                u = x / w
                detail = self.noise.fbm_spherical(u, v, octaves=self.params.num_octaves,
                    lacunarity=self.params.lacunarity,
                    persistence=self.params.persistence * self.params.roughness + 0.2,
                    base_scale=8.0, seed_offset=700)
                result[y, x] = detail
        return result

    def _adjust_sea_level(self, heightmap):
        sorted_heights = np.sort(heightmap.flatten())
        idx = int(np.clip(self.params.ocean_coverage * len(sorted_heights), 0, len(sorted_heights)-1))
        calculated_sea_level = sorted_heights[idx]
        return heightmap - calculated_sea_level + self.params.sea_level

    def _apply_thermal_erosion(self, heightmap):
        eroded = heightmap.copy()
        h, w = eroded.shape
        talus = 0.01 / (self.params.erosion_amount + 0.1)
        for _ in range(self.params.erosion_iterations):
            for y in range(1, h-1):
                for x in range(w):
                    center = eroded[y, x]
                    neighbors = [(y-1,x,eroded[y-1,x]),(y+1,x,eroded[y+1,x]),
                                 (y,(x-1)%w,eroded[y,(x-1)%w]),(y,(x+1)%w,eroded[y,(x+1)%w])]
                    max_diff = 0; target = None
                    for ny,nx,nval in neighbors:
                        diff = center - nval
                        if diff > max_diff:
                            max_diff = diff; target = (ny,nx)
                    if max_diff > talus and target:
                        transfer = (max_diff - talus) * 0.5 * self.params.erosion_amount
                        eroded[y,x] -= transfer
                        eroded[target[0],target[1]] += transfer
        return eroded

    def _generate_moisture(self, heightmap):
        h, w = self.params.height, self.params.width
        moisture = np.zeros((h, w), dtype=np.float32)
        sea_level = self.params.sea_level
        land_mask = heightmap > sea_level
        for y in range(h):
            v = y / h
            lat = (v - 0.5) * np.pi
            for x in range(w):
                u = x / w
                noise_moisture = self.noise.fbm_spherical(u, v, octaves=5, lacunarity=2.0,
                    persistence=0.5, base_scale=4.0, seed_offset=1000)
                lat_deg = abs(np.degrees(lat))
                if lat_deg < 15: lat_moisture = 0.9
                elif lat_deg < 35: lat_moisture = 0.3 + 0.4*(35-lat_deg)/20
                elif lat_deg < 60: lat_moisture = 0.5 + 0.3*(lat_deg-35)/25
                else: lat_moisture = 0.4*(90-lat_deg)/30
                elev_factor = max(0, 1-(heightmap[y,x]-sea_level)*1.5) if land_mask[y,x] else 1.0
                base = noise_moisture*0.5 + 0.5
                moisture[y,x] = np.clip(base*lat_moisture*elev_factor*self.params.moisture_level*2, 0, 1)
        return moisture

    def _generate_temperature(self, heightmap):
        h, w = self.params.height, self.params.width
        temperature = np.zeros((h, w), dtype=np.float32)
        sea_level = self.params.sea_level
        for y in range(h):
            v = y / h
            lat = (v - 0.5) * np.pi
            base_temp = np.cos(lat) ** 0.6
            for x in range(w):
                u = x / w
                temp_noise = self.noise.fbm_spherical(u, v, octaves=3, base_scale=3.0, seed_offset=1500)
                elev = heightmap[y, x]
                elevation_cooling = (elev - sea_level) * 0.8 if elev > sea_level else 0
                moderation = 0.1 if elev <= sea_level else 0.0
                temp = base_temp - elevation_cooling
                temp += temp_noise * 0.1 * self.params.temperature_variation
                temp = temp * (1 - moderation) + 0.5 * moderation
                temperature[y, x] = np.clip(temp, 0, 1)
        return temperature

    def _smooth_poles(self, data, smooth_bands=0):
        if smooth_bands <= 0:
            smooth_bands = max(1, self.params.height // 32)
        result = data.copy()
        h = data.shape[0]
        for band in range(smooth_bands):
            weight = band / smooth_bands
            row_mean = np.mean(data[band, :])
            result[band, :] = data[band,:]*weight + row_mean*(1-weight)
            bottom = h - 1 - band
            row_mean = np.mean(data[bottom, :])
            result[bottom, :] = data[bottom,:]*weight + row_mean*(1-weight)
        return result

    def generate(self, progress_callback=None):
        def progress(msg):
            if progress_callback:
                progress_callback(msg)

        progress("Generating continental base...")
        continental = self._generate_continental_base()
        progress("Generating tectonic features...")
        tectonic = self._generate_tectonic_features()
        progress("Generating surface detail...")
        detail = self._generate_detail()
        progress("Combining terrain layers...")
        self.heightmap = (continental*0.5 + tectonic*0.3 + detail*0.2)
        progress("Adjusting sea level...")
        self.heightmap = self._adjust_sea_level(self.heightmap)
        if self.params.erosion_iterations > 0:
            progress(f"Applying erosion ({self.params.erosion_iterations} iterations)...")
            self.heightmap = self._apply_thermal_erosion(self.heightmap)
        progress("Smoothing poles...")
        self.heightmap = self._smooth_poles(self.heightmap)
        progress("Generating moisture map...")
        self.moisture_map = self._generate_moisture(self.heightmap)
        progress("Generating temperature map...")
        self.temperature_map = self._generate_temperature(self.heightmap)
        self.land_mask = self.heightmap > self.params.sea_level
        return self.heightmap, self.moisture_map, self.temperature_map


# ============================================================================
# SECTION 4: TERRAIN ANALYSIS
# ============================================================================

@dataclass
class TerrainFeature:
    feature_type: TerrainFeatureType
    center_x: int; center_y: int
    longitude: float; latitude: float
    size_pixels: int; area_km2: float
    elevation: float; prominence: float
    properties: Dict[str, Any] = field(default_factory=dict)


@dataclass
class TerrainStatistics:
    total_land_fraction: float; total_ocean_fraction: float
    mean_elevation: float; max_elevation: float
    min_elevation: float; elevation_std: float
    mean_land_elevation: float; land_area_km2: float
    mean_ocean_depth: float; ocean_area_km2: float
    num_continents: int; num_major_islands: int; num_minor_islands: int
    total_coastline_km: float; coastline_complexity: float
    mountain_coverage: float; num_major_peaks: int
    highest_peak_elevation: float
    tropical_fraction: float; temperate_fraction: float; polar_fraction: float


class TerrainAnalyzer:
    DEFAULT_PLANET_RADIUS = 6371.0

    def __init__(self, params, heightmap, moisture_map, temperature_map, planet_radius=None):
        self.params = params
        self.heightmap = heightmap
        self.moisture_map = moisture_map
        self.temperature_map = temperature_map
        self.planet_radius = planet_radius or self.DEFAULT_PLANET_RADIUS
        self.features = []
        self.statistics = None
        self.land_mask = heightmap > params.sea_level
        self.ocean_mask = ~self.land_mask

    def _pixel_to_coords(self, x, y):
        return (x/self.params.width)*360-180, 90-(y/self.params.height)*180

    def _pixel_area_km2(self, y):
        lat = (0.5 - y/self.params.height) * np.pi
        d_lon = 2*np.pi/self.params.width
        d_lat = np.pi/self.params.height
        return (self.planet_radius**2)*abs(d_lon)*abs(np.sin(lat+d_lat/2)-np.sin(lat-d_lat/2))

    def _flood_fill(self, mask, start_x, start_y, visited):
        if visited[start_y, start_x] or not mask[start_y, start_x]:
            return []
        h, w = mask.shape
        pixels = []; stack = [(start_x, start_y)]
        while stack:
            x, y = stack.pop()
            if visited[y,x] or not mask[y,x]: continue
            visited[y,x] = True; pixels.append((x,y))
            for dx,dy in [(0,1),(0,-1),(1,0),(-1,0)]:
                nx=(x+dx)%w; ny=y+dy
                if 0<=ny<h and not visited[ny,nx] and mask[ny,nx]:
                    stack.append((nx,ny))
        return pixels

    def _find_landmasses(self):
        visited = np.zeros_like(self.land_mask)
        landmasses = []
        for y in range(self.params.height):
            for x in range(self.params.width):
                if self.land_mask[y,x] and not visited[y,x]:
                    pixels = self._flood_fill(self.land_mask, x, y, visited)
                    if pixels:
                        area = sum(self._pixel_area_km2(py) for px,py in pixels)
                        landmasses.append((pixels, area))
        landmasses.sort(key=lambda x: x[1], reverse=True)
        return landmasses

    def _find_local_extrema(self, data, find_maxima=True, threshold=0.0,
                             min_distance=20, mask=None):
        extrema = []
        h, w = data.shape
        search_data = data if find_maxima else -data
        search_threshold = threshold if find_maxima else -threshold
        for y in range(min_distance, h-min_distance):
            for x in range(w):
                if mask is not None and not mask[y,x]: continue
                val = search_data[y,x]
                if val < search_threshold: continue
                is_extremum = True
                for dy in range(-min_distance, min_distance+1):
                    if not is_extremum: break
                    for dx in range(-min_distance, min_distance+1):
                        if dy==0 and dx==0: continue
                        nx=(x+dx)%w; ny=y+dy
                        if 0<=ny<h and search_data[ny,nx]>val:
                            is_extremum=False; break
                if is_extremum:
                    extrema.append((x, y, data[y,x]))
        return extrema

    def _calculate_prominence(self, x, y, radius=30):
        h, w = self.heightmap.shape
        peak_height = self.heightmap[y,x]
        surrounding = []
        for dy in range(-radius, radius+1):
            for dx in range(-radius, radius+1):
                if dy==0 and dx==0: continue
                if np.sqrt(dx*dx+dy*dy) > radius: continue
                ny=y+dy; nx=(x+dx)%w
                if 0<=ny<h: surrounding.append(self.heightmap[ny,nx])
        return peak_height - np.mean(surrounding) if surrounding else 0.0

    def _measure_coastline(self):
        h, w = self.heightmap.shape
        coastline_pixels = 0
        for y in range(h):
            for x in range(w):
                if not self.land_mask[y,x]: continue
                for dx,dy in [(0,1),(0,-1),(1,0),(-1,0)]:
                    nx=(x+dx)%w; ny=y+dy
                    if 0<=ny<h and self.ocean_mask[ny,nx]:
                        coastline_pixels+=1; break
        pixel_width_km = (2*np.pi*self.planet_radius)/self.params.width
        coastline_km = coastline_pixels * pixel_width_km
        land_area = np.sum(self.land_mask)
        complexity = coastline_pixels/(np.sqrt(land_area)+1)
        return coastline_km, complexity

    def analyze_features(self):
        self.features = []
        sea_level = self.params.sea_level
        peaks = self._find_local_extrema(self.heightmap, find_maxima=True,
            threshold=sea_level+0.25, min_distance=15, mask=self.land_mask)
        for x,y,elevation in peaks:
            lon,lat = self._pixel_to_coords(x,y)
            prominence = self._calculate_prominence(x,y)
            ftype = TerrainFeatureType.MOUNTAIN_PEAK if elevation>sea_level+0.5 else TerrainFeatureType.PLATEAU
            self.features.append(TerrainFeature(ftype,x,y,lon,lat,1,self._pixel_area_km2(y),
                elevation,prominence,{'is_major':prominence>0.15}))
        trenches = self._find_local_extrema(self.heightmap, find_maxima=False,
            threshold=sea_level-0.3, min_distance=25, mask=self.ocean_mask)
        for x,y,elevation in trenches:
            lon,lat = self._pixel_to_coords(x,y)
            depth = sea_level - elevation
            self.features.append(TerrainFeature(TerrainFeatureType.OCEAN_TRENCH,x,y,lon,lat,1,
                self._pixel_area_km2(y),elevation,depth,{'depth':depth}))
        landmasses = self._find_landmasses()
        total_land_area = sum(a for _,a in landmasses)
        for pixels,area in landmasses:
            if not pixels: continue
            cx=int(np.mean([p[0] for p in pixels])); cy=int(np.mean([p[1] for p in pixels]))
            lon,lat = self._pixel_to_coords(cx,cy)
            rel = area/total_land_area if total_land_area>0 else 0
            ftype = (TerrainFeatureType.CONTINENTAL_SHELF if rel>0.1
                     else TerrainFeatureType.ISLAND if area>100000 else TerrainFeatureType.ARCHIPELAGO)
            mean_elev = float(np.mean([self.heightmap[py,px] for px,py in pixels]))
            self.features.append(TerrainFeature(ftype,cx,cy,lon,lat,len(pixels),area,mean_elev,0,
                {'relative_size':rel,'is_continent':rel>0.1}))
        return self.features

    def compute_statistics(self):
        sea_level = self.params.sea_level
        h, w = self.heightmap.shape
        land_pixels = int(np.sum(self.land_mask))
        ocean_pixels = int(np.sum(self.ocean_mask))
        total_pixels = h * w
        land_fraction = land_pixels / total_pixels
        ocean_fraction = ocean_pixels / total_pixels
        land_area = sum(self._pixel_area_km2(y) for y in range(h)
                        for x in range(w) if self.land_mask[y,x])
        ocean_area = sum(self._pixel_area_km2(y) for y in range(h)
                         for x in range(w) if self.ocean_mask[y,x])
        mean_elev = float(np.mean(self.heightmap))
        max_elev = float(np.max(self.heightmap))
        min_elev = float(np.min(self.heightmap))
        elev_std = float(np.std(self.heightmap))
        land_elevations = self.heightmap[self.land_mask]
        ocean_depths = self.heightmap[self.ocean_mask]
        mean_land_elev = float(np.mean(land_elevations)) if len(land_elevations)>0 else 0
        mean_ocean_depth = float(np.mean(ocean_depths)) if len(ocean_depths)>0 else 0
        landmasses = self._find_landmasses()
        continents = [lm for lm in landmasses if lm[1]>=1_000_000]
        major_islands = [lm for lm in landmasses if 10_000<=lm[1]<1_000_000]
        minor_islands = [lm for lm in landmasses if lm[1]<10_000]
        coastline_km, coastline_complexity = self._measure_coastline()
        mountain_mask = self.heightmap > (sea_level+0.3)
        mountain_coverage = float(np.sum(mountain_mask & self.land_mask) / max(1, land_pixels))
        major_peaks = [f for f in self.features
                       if f.feature_type==TerrainFeatureType.MOUNTAIN_PEAK and f.properties.get('is_major',False)]
        peak_elevations = [f.elevation for f in self.features if f.feature_type==TerrainFeatureType.MOUNTAIN_PEAK]
        highest_peak = float(max(peak_elevations)) if peak_elevations else max_elev
        tropical_rows = int(h*0.167); mid = h//2
        tropical_mask = np.zeros_like(self.land_mask)
        tropical_mask[mid-tropical_rows:mid+tropical_rows,:] = True
        temperate_mask = np.zeros_like(self.land_mask)
        temperate_mask[tropical_rows:mid-tropical_rows,:] = True
        temperate_mask[mid+tropical_rows:h-tropical_rows,:] = True
        polar_mask = np.zeros_like(self.land_mask)
        polar_mask[:tropical_rows,:] = True; polar_mask[h-tropical_rows:,:] = True
        self.statistics = TerrainStatistics(
            total_land_fraction=land_fraction, total_ocean_fraction=ocean_fraction,
            mean_elevation=mean_elev, max_elevation=max_elev, min_elevation=min_elev,
            elevation_std=elev_std, mean_land_elevation=mean_land_elev, land_area_km2=land_area,
            mean_ocean_depth=mean_ocean_depth, ocean_area_km2=ocean_area,
            num_continents=len(continents), num_major_islands=len(major_islands),
            num_minor_islands=len(minor_islands), total_coastline_km=coastline_km,
            coastline_complexity=coastline_complexity, mountain_coverage=mountain_coverage,
            num_major_peaks=len(major_peaks), highest_peak_elevation=highest_peak,
            tropical_fraction=float(np.sum(self.land_mask&tropical_mask)/max(1,land_pixels)),
            temperate_fraction=float(np.sum(self.land_mask&temperate_mask)/max(1,land_pixels)),
            polar_fraction=float(np.sum(self.land_mask&polar_mask)/max(1,land_pixels)),
        )
        return self.statistics


# ============================================================================
# SECTION 5: BIOME CLASSIFICATION
# ============================================================================

class BiomeClassifier:
    BIOME_COLORS: Dict[BiomeType, Tuple[int, int, int]] = {
        BiomeType.OCEAN_ABYSSAL: (10,15,50), BiomeType.OCEAN_DEEP: (20,35,90),
        BiomeType.OCEAN_SHALLOW: (50,80,140), BiomeType.OCEAN_COASTAL: (70,120,170),
        BiomeType.OCEAN_FROZEN: (180,200,220), BiomeType.ICE_SHEET: (245,250,255),
        BiomeType.TUNDRA: (170,185,180), BiomeType.TAIGA: (65,95,65),
        BiomeType.BOREAL_FOREST: (50,80,55), BiomeType.TEMPERATE_DECIDUOUS: (80,140,70),
        BiomeType.TEMPERATE_CONIFEROUS: (55,110,60), BiomeType.TEMPERATE_GRASSLAND: (160,190,110),
        BiomeType.TEMPERATE_RAINFOREST: (45,100,55), BiomeType.MEDITERRANEAN: (170,175,100),
        BiomeType.DESERT_HOT: (225,200,145), BiomeType.DESERT_COLD: (190,180,160),
        BiomeType.SEMI_ARID: (195,185,130), BiomeType.SAVANNA: (185,175,95),
        BiomeType.TROPICAL_DRY: (140,150,80), BiomeType.TROPICAL_SEASONAL: (95,145,65),
        BiomeType.TROPICAL_RAINFOREST: (35,85,40), BiomeType.MANGROVE: (60,95,70),
        BiomeType.ALPINE_MEADOW: (145,165,130), BiomeType.MOUNTAIN: (135,130,125),
        BiomeType.MOUNTAIN_SNOW: (230,235,240), BiomeType.GLACIER: (200,220,235),
        BiomeType.WETLAND_TEMPERATE: (85,115,90), BiomeType.WETLAND_TROPICAL: (70,100,75),
        BiomeType.VOLCANIC: (80,50,45), BiomeType.BEACH: (235,225,190),
    }

    def __init__(self, params):
        self.params = params

    def classify_pixel(self, elevation, temperature, moisture, sea_level, lat_fraction):
        if elevation <= sea_level:
            depth = sea_level - elevation
            if temperature < 0.1: return BiomeType.OCEAN_FROZEN
            if depth > 0.4: return BiomeType.OCEAN_ABYSSAL
            if depth > 0.25: return BiomeType.OCEAN_DEEP
            if depth > 0.08: return BiomeType.OCEAN_SHALLOW
            return BiomeType.OCEAN_COASTAL
        land_elevation = elevation - sea_level
        if land_elevation < 0.02 and moisture > 0.3: return BiomeType.BEACH
        if land_elevation > 0.45:
            if temperature < 0.2: return BiomeType.GLACIER
            if temperature < 0.35: return BiomeType.MOUNTAIN_SNOW
            return BiomeType.MOUNTAIN
        if land_elevation > 0.3:
            if temperature < 0.25: return BiomeType.MOUNTAIN_SNOW
            if temperature < 0.45: return BiomeType.ALPINE_MEADOW
            return BiomeType.MOUNTAIN
        if temperature < 0.12:
            return BiomeType.ICE_SHEET if moisture > 0.4 else BiomeType.TUNDRA
        if temperature < 0.28:
            if moisture > 0.55: return BiomeType.BOREAL_FOREST
            if moisture > 0.3: return BiomeType.TAIGA
            if moisture > 0.15: return BiomeType.TUNDRA
            return BiomeType.DESERT_COLD
        if temperature < 0.55:
            if moisture > 0.75: return BiomeType.TEMPERATE_RAINFOREST
            if moisture > 0.55: return BiomeType.TEMPERATE_DECIDUOUS
            if moisture > 0.4: return BiomeType.TEMPERATE_CONIFEROUS
            if moisture > 0.25: return BiomeType.TEMPERATE_GRASSLAND
            if moisture > 0.15: return BiomeType.MEDITERRANEAN
            if moisture > 0.08: return BiomeType.SEMI_ARID
            return BiomeType.DESERT_COLD
        if temperature < 0.72:
            if moisture > 0.7:
                return BiomeType.WETLAND_TROPICAL if land_elevation < 0.05 else BiomeType.TROPICAL_SEASONAL
            if moisture > 0.45: return BiomeType.TROPICAL_DRY
            if moisture > 0.25: return BiomeType.SAVANNA
            if moisture > 0.1: return BiomeType.SEMI_ARID
            return BiomeType.DESERT_HOT
        if moisture > 0.75:
            return BiomeType.MANGROVE if land_elevation < 0.03 else BiomeType.TROPICAL_RAINFOREST
        if moisture > 0.55: return BiomeType.TROPICAL_SEASONAL
        if moisture > 0.35: return BiomeType.TROPICAL_DRY
        if moisture > 0.2: return BiomeType.SAVANNA
        if moisture > 0.1: return BiomeType.SEMI_ARID
        return BiomeType.DESERT_HOT

    def classify_map(self, heightmap, temperature_map, moisture_map):
        height, width = heightmap.shape
        biome_map = np.empty((height, width), dtype=object)
        for y in range(height):
            lat_fraction = 0.5 - abs(y/height - 0.5)
            for x in range(width):
                biome_map[y,x] = self.classify_pixel(
                    heightmap[y,x], temperature_map[y,x], moisture_map[y,x],
                    self.params.sea_level, lat_fraction)
        return biome_map

    def get_biome_color(self, biome):
        return self.BIOME_COLORS.get(biome, (128,128,128))

    def create_biome_image(self, biome_map):
        h, w = biome_map.shape
        image = np.zeros((h, w, 3), dtype=np.uint8)
        for y in range(h):
            for x in range(w):
                image[y,x] = self.get_biome_color(biome_map[y,x])
        return image

    def create_elevation_colored_image(self, heightmap, biome_map):
        h, w = heightmap.shape
        image = np.zeros((h, w, 3), dtype=np.float32)
        h_min, h_max = np.min(heightmap), np.max(heightmap)
        h_norm = (heightmap - h_min) / (h_max - h_min + 1e-10)
        for y in range(h):
            for x in range(w):
                base_color = np.array(self.get_biome_color(biome_map[y,x]), dtype=np.float32)
                shade = 0.6 + 0.4 * h_norm[y,x]
                image[y,x] = base_color * shade
        return np.clip(image, 0, 255).astype(np.uint8)

    def get_biome_distribution(self, biome_map):
        total = biome_map.size
        distribution = {}
        for biome_type in BiomeType:
            count = int(np.sum(biome_map == biome_type))
            if count > 0:
                distribution[biome_type] = count / total
        return distribution

    def get_biome_summary(self, distribution):
        summary = {'ocean':0.0,'frozen':0.0,'forest':0.0,'grassland':0.0,
                   'desert':0.0,'tropical':0.0,'mountain':0.0,'wetland':0.0}
        for biome, fraction in distribution.items():
            name = biome.name.lower()
            if 'ocean' in name: summary['ocean'] += fraction
            elif any(k in name for k in ['ice','tundra','glacier','frozen']): summary['frozen'] += fraction
            elif any(k in name for k in ['forest','taiga','boreal']): summary['forest'] += fraction
            elif any(k in name for k in ['grass','savanna','meadow']): summary['grassland'] += fraction
            elif any(k in name for k in ['desert','arid']): summary['desert'] += fraction
            elif any(k in name for k in ['tropical','mangrove']): summary['tropical'] += fraction
            elif any(k in name for k in ['mountain','alpine']): summary['mountain'] += fraction
            elif 'wetland' in name: summary['wetland'] += fraction
        return summary


# ============================================================================
# SECTION 6: EXPORT
# ============================================================================

class TerrainExporter:
    def __init__(self, params):
        self.params = params

    def _normalize_array(self, data, target_min=0.0, target_max=1.0):
        d_min, d_max = np.min(data), np.max(data)
        if d_max - d_min < 1e-10:
            return np.full_like(data, (target_min+target_max)/2)
        normalized = (data - d_min) / (d_max - d_min)
        return normalized * (target_max - target_min) + target_min

    def _smooth_poles(self, data, smooth_rows=None):
        if smooth_rows is None:
            smooth_rows = max(2, self.params.height // 64)
        result = data.copy(); h = data.shape[0]
        for row in range(smooth_rows):
            weight = row / smooth_rows
            row_mean = np.mean(data[row,:]); result[row,:] = data[row,:]*weight + row_mean*(1-weight)
            bottom = h-1-row; row_mean = np.mean(data[bottom,:])
            result[bottom,:] = data[bottom,:]*weight + row_mean*(1-weight)
        return result

    def _ensure_seamless_horizontal(self, data, blend_width=8):
        result = data.copy(); h, w = data.shape
        for i in range(blend_width):
            t = i / blend_width
            for y in range(h):
                left = data[y,i]; right = data[y,w-1-i]
                avg = (left+right)/2
                result[y,i] = left*t + avg*(1-t)
                result[y,w-1-i] = right*t + avg*(1-t)
        return result

    def _compute_normal_map(self, heightmap, strength=1.0):
        h, w = heightmap.shape
        dx = np.zeros_like(heightmap)
        dx[:,1:-1] = (heightmap[:,2:] - heightmap[:,:-2]) / 2
        dx[:,0] = (heightmap[:,1] - heightmap[:,-1]) / 2
        dx[:,-1] = (heightmap[:,0] - heightmap[:,-2]) / 2
        dy = np.zeros_like(heightmap)
        dy[1:-1,:] = (heightmap[2:,:] - heightmap[:-2,:]) / 2
        dy[0,:] = heightmap[1,:] - heightmap[0,:]
        dy[-1,:] = heightmap[-1,:] - heightmap[-2,:]
        dx *= strength*2; dy *= strength*2
        normal_map = np.zeros((h, w, 3), dtype=np.float32)
        normal_map[:,:,0] = -dx; normal_map[:,:,1] = -dy; normal_map[:,:,2] = 1.0
        length = np.sqrt(np.sum(normal_map**2, axis=2, keepdims=True))
        normal_map = normal_map / (length + 1e-10)
        return ((normal_map+1)*0.5*255).astype(np.uint8)

    def save_heightmap_16bit(self, heightmap, filepath):
        if not HAS_PIL: return False
        data = self._smooth_poles(self._ensure_seamless_horizontal(heightmap))
        normalized = self._normalize_array(data, 0.0, 1.0)
        img_data = (normalized * 65535).astype(np.uint16)
        Image.fromarray(img_data, mode='I;16').save(filepath)
        return True

    def save_heightmap_8bit(self, heightmap, filepath):
        if not HAS_PIL: return False
        data = self._smooth_poles(self._ensure_seamless_horizontal(heightmap))
        normalized = self._normalize_array(data, 0.0, 1.0)
        Image.fromarray((normalized*255).astype(np.uint8), mode='L').save(filepath)
        return True

    def save_normal_map(self, heightmap, filepath, strength=2.0):
        if not HAS_PIL: return False
        data = self._smooth_poles(self._ensure_seamless_horizontal(heightmap))
        Image.fromarray(self._compute_normal_map(data, strength), mode='RGB').save(filepath)
        return True

    def save_color_map(self, color_data, filepath):
        if not HAS_PIL: return False
        Image.fromarray(color_data, mode='RGB').save(filepath)
        return True

    def save_grayscale_map(self, data, filepath):
        if not HAS_PIL: return False
        normalized = self._normalize_array(data, 0.0, 1.0)
        Image.fromarray((normalized*255).astype(np.uint8), mode='L').save(filepath)
        return True

    def save_all_maps(self, heightmap, moisture_map, temperature_map,
                      biome_image, biome_shaded, output_dir, prefix="planet"):
        output_path = Path(output_dir)
        output_path.mkdir(parents=True, exist_ok=True)
        exported = {}
        paths = {
            'heightmap_16bit': (f"{prefix}_height_16bit.png", lambda p: self.save_heightmap_16bit(heightmap, p)),
            'heightmap_8bit':  (f"{prefix}_height_8bit.png",  lambda p: self.save_heightmap_8bit(heightmap, p)),
            'normal':          (f"{prefix}_normal.png",        lambda p: self.save_normal_map(heightmap, p)),
            'biome':           (f"{prefix}_biome.png",         lambda p: self.save_color_map(biome_image, p)),
            'color':           (f"{prefix}_color.png",         lambda p: self.save_color_map(biome_shaded, p)),
            'moisture':        (f"{prefix}_moisture.png",      lambda p: self.save_grayscale_map(moisture_map, p)),
            'temperature':     (f"{prefix}_temperature.png",   lambda p: self.save_grayscale_map(temperature_map, p)),
        }
        for key, (filename, save_fn) in paths.items():
            p = str(output_path / filename)
            if save_fn(p): exported[key] = p
        return exported

    def save_report(self, params, statistics, features, biome_distribution,
                    biome_summary, exported_maps, filepath):
        features_data = []
        for f in features[:200]:
            features_data.append({
                'type': f.feature_type.name,
                'coordinates': {
                    'longitude': round(float(f.longitude), 2),
                    'latitude': round(float(f.latitude), 2),
                    'pixel_x': int(f.center_x),
                    'pixel_y': int(f.center_y),
                },
                'elevation': round(float(f.elevation), 4),
                'prominence': round(float(f.prominence), 4),
                'area_km2': round(float(f.area_km2), 1),
                'properties': {k: (float(v) if isinstance(v, (np.floating, np.float32, np.float64))
                                   else bool(v) if isinstance(v, (np.bool_,)) else v)
                               for k, v in f.properties.items()},
            })
        stats = statistics
        report = {
            'generator_info': {'version': '1.0', 'seed': int(params.seed),
                               'resolution': f"{params.width}x{params.height}"},
            'parameters': params.to_dict(),
            'statistics': {
                'coverage': {
                    'land_fraction': round(float(stats.total_land_fraction), 4),
                    'ocean_fraction': round(float(stats.total_ocean_fraction), 4),
                    'land_area_km2': round(float(stats.land_area_km2), 0),
                    'ocean_area_km2': round(float(stats.ocean_area_km2), 0),
                },
                'elevation': {
                    'mean': round(float(stats.mean_elevation), 4),
                    'max': round(float(stats.max_elevation), 4),
                    'min': round(float(stats.min_elevation), 4),
                    'std_dev': round(float(stats.elevation_std), 4),
                    'mean_land': round(float(stats.mean_land_elevation), 4),
                    'mean_ocean_depth': round(float(stats.mean_ocean_depth), 4),
                },
                'landmasses': {
                    'continents': int(stats.num_continents),
                    'major_islands': int(stats.num_major_islands),
                    'minor_islands': int(stats.num_minor_islands),
                    'coastline_km': round(float(stats.total_coastline_km), 0),
                    'coastline_complexity': round(float(stats.coastline_complexity), 3),
                },
                'mountains': {
                    'coverage_fraction': round(float(stats.mountain_coverage), 4),
                    'major_peaks': int(stats.num_major_peaks),
                    'highest_elevation': round(float(stats.highest_peak_elevation), 4),
                },
                'climate_zones': {
                    'tropical': round(float(stats.tropical_fraction), 4),
                    'temperate': round(float(stats.temperate_fraction), 4),
                    'polar': round(float(stats.polar_fraction), 4),
                },
            },
            'biomes': {
                'distribution': {biome.name: round(float(frac), 4)
                                 for biome, frac in sorted(biome_distribution.items(),
                                                           key=lambda x: x[1], reverse=True)
                                 if frac > 0.001},
                'summary': {k: round(float(v), 4) for k, v in biome_summary.items()},
            },
            'features': features_data,
            'exported_maps': exported_maps,
        }
        with open(filepath, 'w') as f:
            json.dump(report, f, indent=2)


# ============================================================================
# SECTION 7: GUI
# ============================================================================

class PlanetGeneratorGUI:
    """Main GUI application for the Planetary Terrain Generator."""

    # Preset definitions
    PRESETS = {
        "Earth-like": dict(seed=42, width=512, height=256, ocean_coverage=0.71,
            continent_size=1.0, mountain_frequency=1.0, mountain_height=1.0,
            roughness=0.5, moisture_level=0.55, polar_ice_extent=0.12,
            tectonics_intensity=0.5, erosion_iterations=0),
        "Desert World": dict(seed=123, width=512, height=256, ocean_coverage=0.15,
            continent_size=1.5, mountain_frequency=0.8, mountain_height=1.2,
            roughness=0.7, moisture_level=0.15, polar_ice_extent=0.02,
            tectonics_intensity=0.4, erosion_iterations=0),
        "Archipelago": dict(seed=456, width=512, height=256, ocean_coverage=0.85,
            continent_size=0.5, mountain_frequency=1.5, mountain_height=0.8,
            roughness=0.6, moisture_level=0.75, polar_ice_extent=0.08,
            tectonics_intensity=0.7, erosion_iterations=0),
        "Pangaea": dict(seed=789, width=512, height=256, ocean_coverage=0.60,
            continent_size=2.5, mountain_frequency=0.6, mountain_height=1.3,
            roughness=0.4, moisture_level=0.4, polar_ice_extent=0.15,
            tectonics_intensity=0.3, erosion_iterations=0),
        "Ice World": dict(seed=999, width=512, height=256, ocean_coverage=0.55,
            continent_size=0.8, mountain_frequency=0.7, mountain_height=0.9,
            roughness=0.4, moisture_level=0.6, polar_ice_extent=0.45,
            tectonics_intensity=0.3, erosion_iterations=0),
        "Volcanic": dict(seed=666, width=512, height=256, ocean_coverage=0.4,
            continent_size=0.7, mountain_frequency=2.0, mountain_height=1.8,
            roughness=0.9, moisture_level=0.3, polar_ice_extent=0.05,
            tectonics_intensity=0.9, erosion_iterations=0),
    }

    def __init__(self, root: tk.Tk):
        self.root = root
        self.root.title("Planetary Terrain Generator")
        self.root.geometry("1400x900")
        self.root.minsize(1100, 700)

        # State
        self.result: Optional[Dict[str, Any]] = None
        self.is_generating = False
        self.current_view = tk.StringVar(value="color")

        # Parameter variables (tk.Variables)
        self._init_param_vars()

        # Build UI
        self._build_ui()

        # Load default preset
        self._apply_preset("Earth-like")

    # ------------------------------------------------------------------
    # Parameter variable setup
    # ------------------------------------------------------------------

    def _init_param_vars(self):
        """Create tkinter variables for all parameters."""
        self.vars = {
            # Integers
            'seed':               tk.IntVar(value=42),
            'width':              tk.IntVar(value=512),
            'height':             tk.IntVar(value=256),
            'continent_count_hint': tk.IntVar(value=5),
            'erosion_iterations': tk.IntVar(value=0),
            'num_octaves':        tk.IntVar(value=8),
            # Floats (stored as DoubleVar)
            'ocean_coverage':      tk.DoubleVar(value=0.65),
            'sea_level':           tk.DoubleVar(value=0.0),
            'ocean_depth_variation': tk.DoubleVar(value=0.5),
            'mountain_frequency':  tk.DoubleVar(value=1.0),
            'mountain_height':     tk.DoubleVar(value=1.0),
            'tectonics_intensity': tk.DoubleVar(value=0.5),
            'ridge_sharpness':     tk.DoubleVar(value=0.5),
            'continent_size':      tk.DoubleVar(value=1.0),
            'coastal_complexity':  tk.DoubleVar(value=0.5),
            'roughness':           tk.DoubleVar(value=0.5),
            'erosion_amount':      tk.DoubleVar(value=0.3),
            'polar_ice_extent':    tk.DoubleVar(value=0.1),
            'moisture_level':      tk.DoubleVar(value=0.5),
            'temperature_variation': tk.DoubleVar(value=0.5),
            'axial_tilt':          tk.DoubleVar(value=23.5),
            'lacunarity':          tk.DoubleVar(value=2.0),
            'persistence':         tk.DoubleVar(value=0.5),
        }

    def _get_params(self) -> PlanetParameters:
        """Read current UI values into a PlanetParameters object."""
        return PlanetParameters(
            seed=self.vars['seed'].get(),
            width=self.vars['width'].get(),
            height=self.vars['height'].get(),
            ocean_coverage=self.vars['ocean_coverage'].get(),
            sea_level=self.vars['sea_level'].get(),
            ocean_depth_variation=self.vars['ocean_depth_variation'].get(),
            mountain_frequency=self.vars['mountain_frequency'].get(),
            mountain_height=self.vars['mountain_height'].get(),
            tectonics_intensity=self.vars['tectonics_intensity'].get(),
            ridge_sharpness=self.vars['ridge_sharpness'].get(),
            continent_size=self.vars['continent_size'].get(),
            continent_count_hint=self.vars['continent_count_hint'].get(),
            coastal_complexity=self.vars['coastal_complexity'].get(),
            roughness=self.vars['roughness'].get(),
            erosion_amount=self.vars['erosion_amount'].get(),
            erosion_iterations=self.vars['erosion_iterations'].get(),
            polar_ice_extent=self.vars['polar_ice_extent'].get(),
            moisture_level=self.vars['moisture_level'].get(),
            temperature_variation=self.vars['temperature_variation'].get(),
            axial_tilt=self.vars['axial_tilt'].get(),
            num_octaves=self.vars['num_octaves'].get(),
            lacunarity=self.vars['lacunarity'].get(),
            persistence=self.vars['persistence'].get(),
        )

    def _set_params(self, params: PlanetParameters):
        """Write a PlanetParameters object into UI variables."""
        d = params.to_dict()
        for key, var in self.vars.items():
            if key in d:
                var.set(d[key])

    # ------------------------------------------------------------------
    # UI Construction
    # ------------------------------------------------------------------

    def _build_ui(self):
        """Build the complete UI layout."""
        # Top toolbar
        self._build_toolbar()

        # Main paned window: left controls | right display
        paned = ttk.PanedWindow(self.root, orient=tk.HORIZONTAL)
        paned.pack(fill=tk.BOTH, expand=True, padx=4, pady=(0, 4))

        # Left panel - scrollable controls
        left_frame = ttk.Frame(paned, width=360)
        left_frame.pack_propagate(False)
        paned.add(left_frame, weight=0)
        self._build_controls(left_frame)

        # Right panel - tabbed display
        right_frame = ttk.Frame(paned)
        paned.add(right_frame, weight=1)
        self._build_display(right_frame)

        # Status bar
        self._build_statusbar()

    def _build_toolbar(self):
        """Top toolbar with Generate, Save, Presets."""
        toolbar = ttk.Frame(self.root, relief=tk.RIDGE)
        toolbar.pack(fill=tk.X, padx=4, pady=4)

        # Generate button
        self.btn_generate = ttk.Button(toolbar, text="▶  Generate Planet",
                                       command=self._on_generate, style="Accent.TButton")
        self.btn_generate.pack(side=tk.LEFT, padx=(4, 2), pady=2)

        # Save button (disabled until result available)
        self.btn_save = ttk.Button(toolbar, text="💾  Save Output",
                                   command=self._on_save, state=tk.DISABLED)
        self.btn_save.pack(side=tk.LEFT, padx=2, pady=2)

        ttk.Separator(toolbar, orient=tk.VERTICAL).pack(side=tk.LEFT, fill=tk.Y, padx=6, pady=2)

        # Preset selector
        ttk.Label(toolbar, text="Preset:").pack(side=tk.LEFT, padx=(0, 2))
        self.preset_var = tk.StringVar(value="Earth-like")
        preset_combo = ttk.Combobox(toolbar, textvariable=self.preset_var,
                                    values=list(self.PRESETS.keys()), width=14, state="readonly")
        preset_combo.pack(side=tk.LEFT, padx=2, pady=2)
        preset_combo.bind("<<ComboboxSelected>>", lambda e: self._apply_preset(self.preset_var.get()))

        ttk.Separator(toolbar, orient=tk.VERTICAL).pack(side=tk.LEFT, fill=tk.Y, padx=6, pady=2)

        # Import / Export params
        ttk.Button(toolbar, text="📂 Load Params",
                   command=self._on_load_params).pack(side=tk.LEFT, padx=2, pady=2)
        ttk.Button(toolbar, text="📤 Export Params",
                   command=self._on_export_params).pack(side=tk.LEFT, padx=2, pady=2)

        # Progress bar (right side)
        self.progress_var = tk.DoubleVar(value=0)
        self.progress_bar = ttk.Progressbar(toolbar, variable=self.progress_var,
                                             maximum=100, length=150, mode='indeterminate')
        self.progress_bar.pack(side=tk.RIGHT, padx=4, pady=2)

        self.status_label = ttk.Label(toolbar, text="Ready", width=28, anchor=tk.W)
        self.status_label.pack(side=tk.RIGHT, padx=4)

    def _build_controls(self, parent):
        """Scrollable left panel with all parameter controls."""
        # Canvas + scrollbar for scrollable area
        canvas = tk.Canvas(parent, highlightthickness=0)
        scrollbar = ttk.Scrollbar(parent, orient=tk.VERTICAL, command=canvas.yview)
        canvas.configure(yscrollcommand=scrollbar.set)
        scrollbar.pack(side=tk.RIGHT, fill=tk.Y)
        canvas.pack(side=tk.LEFT, fill=tk.BOTH, expand=True)

        scroll_frame = ttk.Frame(canvas)
        canvas_window = canvas.create_window((0, 0), window=scroll_frame, anchor=tk.NW)

        def on_configure(event):
            canvas.configure(scrollregion=canvas.bbox("all"))
            canvas.itemconfig(canvas_window, width=canvas.winfo_width())

        scroll_frame.bind("<Configure>", on_configure)
        canvas.bind("<Configure>", lambda e: canvas.itemconfig(canvas_window, width=e.width))

        # Mouse wheel
        def on_mousewheel(event):
            canvas.yview_scroll(int(-1*(event.delta/120)), "units")
        canvas.bind_all("<MouseWheel>", on_mousewheel)

        # Build parameter sections
        self._build_param_section(scroll_frame, "🌍 Core Settings", [
            ("Seed",        'seed',   'int',   0, 99999, 1),
            ("Width (px)",  'width',  'int',   128, 4096, 128),
            ("Height (px)", 'height', 'int',   64,  2048, 64),
        ])
        self._build_param_section(scroll_frame, "🌊 Hydrology", [
            ("Ocean Coverage",       'ocean_coverage',       'float', 0.0, 1.0,  0.01),
            ("Sea Level",            'sea_level',            'float',-0.5, 0.5,  0.01),
            ("Ocean Depth Variation",'ocean_depth_variation','float', 0.0, 1.0,  0.01),
        ])
        self._build_param_section(scroll_frame, "⛰ Tectonics & Mountains", [
            ("Mountain Frequency",  'mountain_frequency',  'float', 0.1, 3.0, 0.05),
            ("Mountain Height",     'mountain_height',     'float', 0.1, 3.0, 0.05),
            ("Tectonics Intensity", 'tectonics_intensity', 'float', 0.0, 1.0, 0.01),
            ("Ridge Sharpness",     'ridge_sharpness',     'float', 0.0, 1.0, 0.01),
        ])
        self._build_param_section(scroll_frame, "🗺 Continental Structure", [
            ("Continent Size",      'continent_size',       'float', 0.1, 3.0, 0.05),
            ("Continent Count Hint",'continent_count_hint', 'int',   1,   12,  1),
            ("Coastal Complexity",  'coastal_complexity',   'float', 0.0, 1.0, 0.01),
        ])
        self._build_param_section(scroll_frame, "🏔 Surface Detail", [
            ("Roughness",          'roughness',          'float', 0.0, 1.0,  0.01),
            ("Erosion Amount",     'erosion_amount',     'float', 0.0, 1.0,  0.01),
            ("Erosion Iterations", 'erosion_iterations', 'int',   0,   200,  5),
        ])
        self._build_param_section(scroll_frame, "🌡 Climate", [
            ("Polar Ice Extent",     'polar_ice_extent',     'float', 0.0,  0.5,   0.01),
            ("Moisture Level",       'moisture_level',       'float', 0.0,  1.0,   0.01),
            ("Temperature Variation",'temperature_variation','float', 0.0,  1.0,   0.01),
            ("Axial Tilt (°)",       'axial_tilt',           'float', 0.0,  45.0,  0.5),
        ])
        self._build_param_section(scroll_frame, "🔬 Generation Quality", [
            ("Octaves",    'num_octaves', 'int',   1,   12,  1),
            ("Lacunarity", 'lacunarity',  'float', 1.1, 4.0, 0.05),
            ("Persistence",'persistence', 'float', 0.1, 0.9, 0.01),
        ])

        # Validation label at the bottom
        self.validation_label = ttk.Label(scroll_frame, text="", foreground="orange",
                                          wraplength=320, justify=tk.LEFT)
        self.validation_label.pack(fill=tk.X, padx=8, pady=4)

    def _build_param_section(self, parent, title: str, params: list):
        """Build a collapsible section of parameter controls."""
        section = ttk.LabelFrame(parent, text=title, padding=6)
        section.pack(fill=tk.X, padx=6, pady=4, anchor=tk.N)

        for label, key, type_, min_val, max_val, step in params:
            row = ttk.Frame(section)
            row.pack(fill=tk.X, pady=1)

            lbl = ttk.Label(row, text=label, width=22, anchor=tk.W)
            lbl.pack(side=tk.LEFT)

            var = self.vars[key]

            if type_ == 'int':
                # Spinbox + slider
                entry = ttk.Spinbox(row, from_=min_val, to=max_val, increment=step,
                                    textvariable=var, width=7)
                entry.pack(side=tk.RIGHT, padx=(2, 0))
                slider = ttk.Scale(row, from_=min_val, to=max_val, variable=var,
                                   orient=tk.HORIZONTAL)
                slider.pack(side=tk.RIGHT, fill=tk.X, expand=True, padx=2)
                # Keep integer
                var.trace_add('write', lambda *a, v=var: self._clamp_int(v))
            else:
                # Spinbox + slider for float
                entry = ttk.Spinbox(row, from_=min_val, to=max_val, increment=step,
                                    textvariable=var, width=7, format="%.3f")
                entry.pack(side=tk.RIGHT, padx=(2, 0))
                slider = ttk.Scale(row, from_=min_val, to=max_val, variable=var,
                                   orient=tk.HORIZONTAL)
                slider.pack(side=tk.RIGHT, fill=tk.X, expand=True, padx=2)

    def _clamp_int(self, var: tk.IntVar):
        """Ensure IntVar stays integer on trace."""
        try:
            v = var.get()
            if not isinstance(v, int):
                var.set(int(v))
        except Exception:
            pass

    def _build_display(self, parent):
        """Right panel: notebook with map views and analysis."""
        notebook = ttk.Notebook(parent)
        notebook.pack(fill=tk.BOTH, expand=True)

        # --- Map View Tab ---
        map_frame = ttk.Frame(notebook)
        notebook.add(map_frame, text="🗺 Map View")
        self._build_map_tab(map_frame)

        # --- Statistics Tab ---
        stats_frame = ttk.Frame(notebook)
        notebook.add(stats_frame, text="📊 Statistics")
        self._build_stats_tab(stats_frame)

        # --- Biomes Tab ---
        biome_frame = ttk.Frame(notebook)
        notebook.add(biome_frame, text="🌿 Biomes")
        self._build_biome_tab(biome_frame)

        # --- Features Tab ---
        feature_frame = ttk.Frame(notebook)
        notebook.add(feature_frame, text="🏔 Features")
        self._build_feature_tab(feature_frame)

        # --- Log Tab ---
        log_frame = ttk.Frame(notebook)
        notebook.add(log_frame, text="📋 Log")
        self._build_log_tab(log_frame)

        self.notebook = notebook

    def _build_map_tab(self, parent):
        """Map display with view selector."""
        controls = ttk.Frame(parent)
        controls.pack(fill=tk.X, padx=4, pady=4)

        ttk.Label(controls, text="View:").pack(side=tk.LEFT, padx=4)

        views = [
            ("Color (Biome Shaded)", "color"),
            ("Biome (Flat Colors)", "biome"),
            ("Heightmap", "height"),
            ("Moisture", "moisture"),
            ("Temperature", "temperature"),
            ("Normal Map", "normal"),
        ]

        for text, val in views:
            rb = ttk.Radiobutton(controls, text=text, variable=self.current_view,
                                 value=val, command=self._refresh_map_display)
            rb.pack(side=tk.LEFT, padx=2)

        # Map canvas
        map_container = ttk.Frame(parent, relief=tk.SUNKEN)
        map_container.pack(fill=tk.BOTH, expand=True, padx=4, pady=4)

        self.map_canvas = tk.Canvas(map_container, bg="#1a1a2e", cursor="crosshair")
        self.map_canvas.pack(fill=tk.BOTH, expand=True)

        self.map_label = ttk.Label(map_container,
                                   text="Generate a planet to see the map",
                                   background="#1a1a2e", foreground="#888",
                                   font=("Helvetica", 14))
        self.map_label.place(relx=0.5, rely=0.5, anchor=tk.CENTER)

        # Coordinate display
        coord_bar = ttk.Frame(parent)
        coord_bar.pack(fill=tk.X, padx=4)
        self.coord_label = ttk.Label(coord_bar, text="Hover over map for coordinates")
        self.coord_label.pack(side=tk.LEFT, padx=4)
        self.map_canvas.bind("<Motion>", self._on_map_hover)
        self.map_canvas.bind("<Configure>", lambda e: self._refresh_map_display())

        self._map_images = {}  # Cache PIL images keyed by view name

    def _build_stats_tab(self, parent):
        """Statistics display."""
        self.stats_text = scrolledtext.ScrolledText(parent, wrap=tk.WORD,
                                                     font=("Courier", 10), state=tk.DISABLED)
        self.stats_text.pack(fill=tk.BOTH, expand=True, padx=4, pady=4)

    def _build_biome_tab(self, parent):
        """Biome distribution display."""
        # Top: summary bars
        summary_frame = ttk.LabelFrame(parent, text="Biome Summary", padding=6)
        summary_frame.pack(fill=tk.X, padx=4, pady=4)

        self.biome_bars: Dict[str, ttk.Progressbar] = {}
        self.biome_pct_labels: Dict[str, ttk.Label] = {}

        categories = ['ocean','frozen','forest','grassland','desert','tropical','mountain','wetland']
        colors = {'ocean':'#1a3a6e','frozen':'#c8d8e8','forest':'#2d5a2d',
                  'grassland':'#8a9a4a','desert':'#c8b87a','tropical':'#1a5a2a',
                  'mountain':'#7a7570','wetland':'#4a6a4a'}

        for cat in categories:
            row = ttk.Frame(summary_frame)
            row.pack(fill=tk.X, pady=1)
            ttk.Label(row, text=cat.capitalize(), width=12, anchor=tk.W).pack(side=tk.LEFT)
            bar = ttk.Progressbar(row, maximum=100, length=200)
            bar.pack(side=tk.LEFT, fill=tk.X, expand=True, padx=4)
            pct = ttk.Label(row, text="0.0%", width=6)
            pct.pack(side=tk.RIGHT)
            self.biome_bars[cat] = bar
            self.biome_pct_labels[cat] = pct

        # Bottom: detailed distribution table
        detail_frame = ttk.LabelFrame(parent, text="Detailed Distribution", padding=6)
        detail_frame.pack(fill=tk.BOTH, expand=True, padx=4, pady=4)

        cols = ('Biome', 'Percentage', 'Category')
        self.biome_tree = ttk.Treeview(detail_frame, columns=cols, show='headings', height=16)
        for col in cols:
            self.biome_tree.heading(col, text=col)
            self.biome_tree.column(col, width=160 if col=='Biome' else 100)
        biome_scroll = ttk.Scrollbar(detail_frame, orient=tk.VERTICAL,
                                      command=self.biome_tree.yview)
        self.biome_tree.configure(yscrollcommand=biome_scroll.set)
        biome_scroll.pack(side=tk.RIGHT, fill=tk.Y)
        self.biome_tree.pack(fill=tk.BOTH, expand=True)

    def _build_feature_tab(self, parent):
        """Terrain features table."""
        filter_frame = ttk.Frame(parent)
        filter_frame.pack(fill=tk.X, padx=4, pady=4)
        ttk.Label(filter_frame, text="Filter type:").pack(side=tk.LEFT, padx=4)
        self.feature_filter_var = tk.StringVar(value="ALL")
        all_types = ["ALL"] + [ft.name for ft in TerrainFeatureType]
        filter_combo = ttk.Combobox(filter_frame, textvariable=self.feature_filter_var,
                                    values=all_types, width=22, state="readonly")
        filter_combo.pack(side=tk.LEFT, padx=2)
        filter_combo.bind("<<ComboboxSelected>>", lambda e: self._refresh_feature_table())

        self.feature_count_label = ttk.Label(filter_frame, text="No features")
        self.feature_count_label.pack(side=tk.RIGHT, padx=8)

        cols = ('Type', 'Lat', 'Lon', 'Elevation', 'Prominence', 'Area km²', 'Notes')
        self.feature_tree = ttk.Treeview(parent, columns=cols, show='headings')
        widths = [160, 60, 60, 80, 80, 90, 200]
        for col, w in zip(cols, widths):
            self.feature_tree.heading(col, text=col,
                command=lambda c=col: self._sort_feature_table(c))
            self.feature_tree.column(col, width=w)
        feat_scroll_y = ttk.Scrollbar(parent, orient=tk.VERTICAL, command=self.feature_tree.yview)
        feat_scroll_x = ttk.Scrollbar(parent, orient=tk.HORIZONTAL, command=self.feature_tree.xview)
        self.feature_tree.configure(yscrollcommand=feat_scroll_y.set,
                                     xscrollcommand=feat_scroll_x.set)
        feat_scroll_y.pack(side=tk.RIGHT, fill=tk.Y)
        feat_scroll_x.pack(side=tk.BOTTOM, fill=tk.X)
        self.feature_tree.pack(fill=tk.BOTH, expand=True, padx=4, pady=4)

    def _build_log_tab(self, parent):
        """Generation log."""
        self.log_text = scrolledtext.ScrolledText(parent, wrap=tk.WORD,
                                                   font=("Courier", 9), state=tk.DISABLED,
                                                   bg="#0d1117", fg="#c9d1d9")
        self.log_text.pack(fill=tk.BOTH, expand=True, padx=4, pady=4)

        btn_frame = ttk.Frame(parent)
        btn_frame.pack(fill=tk.X, padx=4, pady=(0, 4))
        ttk.Button(btn_frame, text="Clear Log", command=self._clear_log).pack(side=tk.RIGHT)

    def _build_statusbar(self):
        """Bottom status bar."""
        status_bar = ttk.Frame(self.root, relief=tk.SUNKEN)
        status_bar.pack(fill=tk.X, side=tk.BOTTOM, padx=2, pady=1)
        self.bottom_status = ttk.Label(status_bar, text="Ready  |  No planet generated",
                                        anchor=tk.W, padding=(4, 1))
        self.bottom_status.pack(side=tk.LEFT, fill=tk.X, expand=True)

        self.time_label = ttk.Label(status_bar, text="", padding=(4, 1))
        self.time_label.pack(side=tk.RIGHT)

    # ------------------------------------------------------------------
    # Preset and param I/O
    # ------------------------------------------------------------------

    def _apply_preset(self, name: str):
        """Apply a named preset to all parameter variables."""
        if name not in self.PRESETS:
            return
        preset = self.PRESETS[name]
        params = PlanetParameters(**preset)
        self._set_params(params)
        self._log(f"Preset applied: {name}")

    def _on_load_params(self):
        """Load parameters from JSON file."""
        filepath = filedialog.askopenfilename(
            title="Load Parameters", filetypes=[("JSON files", "*.json"), ("All files", "*.*")])
        if not filepath:
            return
        try:
            with open(filepath) as f:
                data = json.load(f)
            # Accept either raw params or a report file
            if 'parameters' in data:
                data = data['parameters']
            params = PlanetParameters.from_dict(data)
            self._set_params(params)
            self._log(f"Parameters loaded from {filepath}")
        except Exception as e:
            messagebox.showerror("Load Error", f"Failed to load parameters:\n{e}")

    def _on_export_params(self):
        """Export current parameters to JSON file."""
        filepath = filedialog.asksaveasfilename(
            title="Export Parameters", defaultextension=".json",
            filetypes=[("JSON files", "*.json")])
        if not filepath:
            return
        try:
            params = self._get_params()
            with open(filepath, 'w') as f:
                json.dump(params.to_dict(), f, indent=2)
            self._log(f"Parameters exported to {filepath}")
            messagebox.showinfo("Exported", f"Parameters saved to:\n{filepath}")
        except Exception as e:
            messagebox.showerror("Export Error", f"Failed to export:\n{e}")

    # ------------------------------------------------------------------
    # Generation
    # ------------------------------------------------------------------

    def _on_generate(self):
        """Start planet generation in background thread."""
        if self.is_generating:
            return

        params = self._get_params()
        issues = params.validate()
        if issues:
            self.validation_label.config(text="⚠ " + "\n⚠ ".join(issues))
        else:
            self.validation_label.config(text="")

        self.is_generating = True
        self.btn_generate.config(state=tk.DISABLED)
        self.btn_save.config(state=tk.DISABLED)
        self.progress_bar.start(10)
        self._update_status("Generating...")

        # Switch to log tab
        self.notebook.select(4)

        thread = threading.Thread(target=self._generate_thread, args=(params,), daemon=True)
        thread.start()

    def _generate_thread(self, params: PlanetParameters):
        """Background generation thread."""
        start_time = time.time()
        try:
            self._log("=" * 60)
            self._log(f"Starting generation — seed={params.seed}  "
                      f"res={params.width}x{params.height}")
            self._log("=" * 60)

            # Generation
            self._update_status("Generating terrain...")
            generator = TerrainGenerator(params)
            heightmap, moisture_map, temperature_map = generator.generate(
                progress_callback=self._log)

            # Analysis
            self._log("Running terrain analysis...")
            self._update_status("Analyzing terrain...")
            analyzer = TerrainAnalyzer(params, heightmap, moisture_map, temperature_map)
            features = analyzer.analyze_features()
            self._log(f"  Found {len(features)} features")
            statistics = analyzer.compute_statistics()
            self._log(f"  Land: {statistics.total_land_fraction*100:.1f}%  "
                      f"Ocean: {statistics.total_ocean_fraction*100:.1f}%")

            # Biomes
            self._log("Classifying biomes...")
            self._update_status("Classifying biomes...")
            classifier = BiomeClassifier(params)
            biome_map = classifier.classify_map(heightmap, temperature_map, moisture_map)
            biome_image = classifier.create_biome_image(biome_map)
            biome_shaded = classifier.create_elevation_colored_image(heightmap, biome_map)
            biome_distribution = classifier.get_biome_distribution(biome_map)
            biome_summary = classifier.get_biome_summary(biome_distribution)

            elapsed = time.time() - start_time
            self._log(f"Generation complete in {elapsed:.1f}s")

            # Build normal map for display
            exporter = TerrainExporter(params)
            normal_data = exporter._compute_normal_map(
                exporter._smooth_poles(heightmap))

            # Greyscale arrays for display
            def to_grey(arr):
                mn, mx = arr.min(), arr.max()
                return (((arr - mn) / (mx - mn + 1e-10)) * 255).astype(np.uint8)

            result = {
                'params': params,
                'heightmap': heightmap,
                'moisture_map': moisture_map,
                'temperature_map': temperature_map,
                'biome_map': biome_map,
                'biome_image': biome_image,
                'biome_shaded': biome_shaded,
                'normal_map': normal_data,
                'features': features,
                'statistics': statistics,
                'biome_distribution': biome_distribution,
                'biome_summary': biome_summary,
                'display': {
                    'color':       biome_shaded,
                    'biome':       biome_image,
                    'height':      np.stack([to_grey(heightmap)]*3, axis=-1),
                    'moisture':    np.stack([to_grey(moisture_map)]*3, axis=-1),
                    'temperature': np.stack([to_grey(temperature_map)]*3, axis=-1),
                    'normal':      normal_data,
                }
            }

            # Post back to main thread
            self.root.after(0, lambda: self._on_generation_complete(result, elapsed))

        except Exception as e:
            import traceback
            tb = traceback.format_exc()
            self._log(f"ERROR: {e}\n{tb}")
            self.root.after(0, lambda: self._on_generation_error(str(e)))

    def _on_generation_complete(self, result: Dict, elapsed: float):
        """Called in main thread when generation finishes."""
        self.result = result
        self.is_generating = False
        self.btn_generate.config(state=tk.NORMAL)
        self.btn_save.config(state=tk.NORMAL)
        self.progress_bar.stop()
        self.progress_var.set(100)

        self._update_status(f"Done in {elapsed:.1f}s")
        self.bottom_status.config(
            text=f"Planet generated  |  seed={result['params'].seed}  |  "
                 f"{result['params'].width}×{result['params'].height}  |  "
                 f"Land: {result['statistics'].total_land_fraction*100:.1f}%  "
                 f"Ocean: {result['statistics'].total_ocean_fraction*100:.1f}%")
        self.time_label.config(text=f"⏱ {elapsed:.1f}s")

        # Cache PIL images for display
        self._map_images = {}
        for name, arr in result['display'].items():
            self._map_images[name] = Image.fromarray(arr, 'RGB')

        self.map_label.place_forget()
        self._refresh_map_display()
        self._refresh_stats_display()
        self._refresh_biome_display()
        self._refresh_feature_table()

        # Switch to map
        self.notebook.select(0)

    def _on_generation_error(self, error: str):
        """Called in main thread on generation error."""
        self.is_generating = False
        self.btn_generate.config(state=tk.NORMAL)
        self.progress_bar.stop()
        self._update_status("Error!")
        messagebox.showerror("Generation Error", f"An error occurred:\n{error}")

    # ------------------------------------------------------------------
    # Save
    # ------------------------------------------------------------------

    def _on_save(self):
        """Save all outputs to a user-selected directory."""
        if self.result is None:
            messagebox.showwarning("Nothing to Save", "Generate a planet first.")
            return

        output_dir = filedialog.askdirectory(title="Select Output Directory")
        if not output_dir:
            return

        try:
            result = self.result
            params = result['params']
            exporter = TerrainExporter(params)

            self._update_status("Saving...")

            # Save maps
            exported = exporter.save_all_maps(
                result['heightmap'], result['moisture_map'], result['temperature_map'],
                result['biome_image'], result['biome_shaded'],
                output_dir, prefix="planet"
            )

            # Save report
            report_path = str(Path(output_dir) / "analysis_report.json")
            exporter.save_report(
                params, result['statistics'], result['features'],
                result['biome_distribution'], result['biome_summary'],
                exported, report_path
            )
            exported['report'] = report_path

            self._update_status("Saved!")
            self._log(f"Saved {len(exported)} files to: {output_dir}")

            msg = f"Saved {len(exported)} files to:\n{output_dir}\n\nFiles:\n"
            msg += "\n".join(f"  • {Path(p).name}" for p in exported.values())
            messagebox.showinfo("Save Complete", msg)

        except Exception as e:
            import traceback
            self._log(f"Save error: {traceback.format_exc()}")
            messagebox.showerror("Save Error", f"Failed to save:\n{e}")

    # ------------------------------------------------------------------
    # Display refresh
    # ------------------------------------------------------------------

    def _refresh_map_display(self):
        """Redraw the map canvas with the current view selection."""
        if not self._map_images:
            return
        view = self.current_view.get()
        if view not in self._map_images:
            return

        # Get canvas size
        cw = self.map_canvas.winfo_width()
        ch = self.map_canvas.winfo_height()
        if cw < 2 or ch < 2:
            return

        pil_img = self._map_images[view]
        # Fit to canvas maintaining aspect ratio
        img_w, img_h = pil_img.size
        scale = min(cw / img_w, ch / img_h)
        new_w = max(1, int(img_w * scale))
        new_h = max(1, int(img_h * scale))

        resized = pil_img.resize((new_w, new_h), Image.LANCZOS if hasattr(Image, 'LANCZOS') else Image.ANTIALIAS)
        tk_img = ImageTk.PhotoImage(resized)

        self.map_canvas.delete("all")
        x0 = (cw - new_w) // 2
        y0 = (ch - new_h) // 2
        self.map_canvas.create_image(x0, y0, anchor=tk.NW, image=tk_img)
        self.map_canvas._tk_img = tk_img  # Prevent GC
        self.map_canvas._display_rect = (x0, y0, new_w, new_h, img_w, img_h)

    def _on_map_hover(self, event):
        """Show lat/lon and value under cursor."""
        if self.result is None:
            return
        dr = getattr(self.map_canvas, '_display_rect', None)
        if dr is None:
            return
        x0, y0, dw, dh, iw, ih = dr
        px = event.x - x0
        py = event.y - y0
        if 0 <= px < dw and 0 <= py < dh:
            # Map display pixel to data pixel
            ix = int(px / dw * iw)
            iy = int(py / dh * ih)
            ix = min(ix, iw-1); iy = min(iy, ih-1)
            lon = (ix / iw) * 360 - 180
            lat = 90 - (iy / ih) * 180
            # Get elevation value
            hm = self.result['heightmap']
            if 0 <= iy < hm.shape[0] and 0 <= ix < hm.shape[1]:
                elev = float(hm[iy, ix])
                biome = self.result['biome_map'][iy, ix]
                self.coord_label.config(
                    text=f"Lat: {lat:.1f}°  Lon: {lon:.1f}°  "
                         f"Elevation: {elev:.3f}  Biome: {biome.name}")

    def _refresh_stats_display(self):
        """Update the statistics text tab."""
        if self.result is None:
            return
        stats = self.result['statistics']
        params = self.result['params']
        lines = []
        lines.append("=" * 50)
        lines.append("  PLANET STATISTICS")
        lines.append("=" * 50)
        lines.append(f"\n  Seed:       {params.seed}")
        lines.append(f"  Resolution: {params.width} × {params.height}")
        lines.append("")
        lines.append("── Coverage ────────────────────────────")
        lines.append(f"  Land:       {stats.total_land_fraction*100:.2f}%")
        lines.append(f"  Ocean:      {stats.total_ocean_fraction*100:.2f}%")
        lines.append(f"  Land Area:  {stats.land_area_km2:,.0f} km²")
        lines.append(f"  Ocean Area: {stats.ocean_area_km2:,.0f} km²")
        lines.append("")
        lines.append("── Elevation ───────────────────────────")
        lines.append(f"  Mean:        {stats.mean_elevation:.4f}")
        lines.append(f"  Max:         {stats.max_elevation:.4f}")
        lines.append(f"  Min:         {stats.min_elevation:.4f}")
        lines.append(f"  Std Dev:     {stats.elevation_std:.4f}")
        lines.append(f"  Mean Land:   {stats.mean_land_elevation:.4f}")
        lines.append(f"  Mean Ocean:  {stats.mean_ocean_depth:.4f}")
        lines.append("")
        lines.append("── Landmasses ──────────────────────────")
        lines.append(f"  Continents:    {stats.num_continents}")
        lines.append(f"  Major Islands: {stats.num_major_islands}")
        lines.append(f"  Minor Islands: {stats.num_minor_islands}")
        lines.append(f"  Coastline:     {stats.total_coastline_km:,.0f} km")
        lines.append(f"  Complexity:    {stats.coastline_complexity:.3f}")
        lines.append("")
        lines.append("── Mountains ───────────────────────────")
        lines.append(f"  Coverage:      {stats.mountain_coverage*100:.2f}%")
        lines.append(f"  Major Peaks:   {stats.num_major_peaks}")
        lines.append(f"  Highest:       {stats.highest_peak_elevation:.4f}")
        lines.append("")
        lines.append("── Climate Zones (of land) ─────────────")
        lines.append(f"  Tropical:   {stats.tropical_fraction*100:.2f}%")
        lines.append(f"  Temperate:  {stats.temperate_fraction*100:.2f}%")
        lines.append(f"  Polar:      {stats.polar_fraction*100:.2f}%")

        self.stats_text.config(state=tk.NORMAL)
        self.stats_text.delete(1.0, tk.END)
        self.stats_text.insert(tk.END, "\n".join(lines))
        self.stats_text.config(state=tk.DISABLED)

    def _refresh_biome_display(self):
        """Update biome tab."""
        if self.result is None:
            return
        summary = self.result['biome_summary']
        distribution = self.result['biome_distribution']

        # Update summary bars
        for cat, bar in self.biome_bars.items():
            pct = summary.get(cat, 0) * 100
            bar['value'] = pct
            self.biome_pct_labels[cat].config(text=f"{pct:.1f}%")

        # Update detail tree
        for row in self.biome_tree.get_children():
            self.biome_tree.delete(row)

        def get_category(biome):
            name = biome.name.lower()
            if 'ocean' in name: return 'ocean'
            if any(k in name for k in ['ice','tundra','glacier','frozen']): return 'frozen'
            if any(k in name for k in ['forest','taiga','boreal']): return 'forest'
            if any(k in name for k in ['grass','savanna','meadow']): return 'grassland'
            if any(k in name for k in ['desert','arid']): return 'desert'
            if any(k in name for k in ['tropical','mangrove']): return 'tropical'
            if any(k in name for k in ['mountain','alpine']): return 'mountain'
            if 'wetland' in name: return 'wetland'
            return 'other'

        for biome, frac in sorted(distribution.items(), key=lambda x: x[1], reverse=True):
            if frac > 0.0001:
                self.biome_tree.insert('', tk.END, values=(
                    biome.name.replace('_', ' ').title(),
                    f"{frac*100:.2f}%",
                    get_category(biome).capitalize()
                ))

    def _refresh_feature_table(self):
        """Update features table."""
        if self.result is None:
            return
        features = self.result['features']
        filter_type = self.feature_filter_var.get()

        for row in self.feature_tree.get_children():
            self.feature_tree.delete(row)

        count = 0
        for f in features:
            if filter_type != "ALL" and f.feature_type.name != filter_type:
                continue
            notes = ""
            if f.properties.get('is_major'): notes += "Major peak  "
            if f.properties.get('is_continent'): notes += "Continent  "
            rel = f.properties.get('relative_size', 0)
            if rel > 0: notes += f"({rel*100:.1f}% of land)"

            self.feature_tree.insert('', tk.END, values=(
                f.feature_type.name.replace('_', ' ').title(),
                f"{f.latitude:.1f}°",
                f"{f.longitude:.1f}°",
                f"{f.elevation:.4f}",
                f"{f.prominence:.4f}",
                f"{f.area_km2:,.0f}",
                notes.strip()
            ))
            count += 1

        self.feature_count_label.config(text=f"{count} features")

    def _sort_feature_table(self, col: str):
        """Sort feature table by column."""
        rows = [(self.feature_tree.set(item, col), item)
                for item in self.feature_tree.get_children('')]
        try:
            rows.sort(key=lambda x: float(x[0].replace('%','').replace(',','').replace('°','')))
        except ValueError:
            rows.sort()
        for idx, (_, item) in enumerate(rows):
            self.feature_tree.move(item, '', idx)

    # ------------------------------------------------------------------
    # Helpers
    # ------------------------------------------------------------------

    def _log(self, msg: str):
        """Append a message to the log tab (thread-safe)."""
        def _append():
            self.log_text.config(state=tk.NORMAL)
            self.log_text.insert(tk.END, msg + "\n")
            self.log_text.see(tk.END)
            self.log_text.config(state=tk.DISABLED)
        self.root.after(0, _append)

    def _clear_log(self):
        self.log_text.config(state=tk.NORMAL)
        self.log_text.delete(1.0, tk.END)
        self.log_text.config(state=tk.DISABLED)

    def _update_status(self, msg: str):
        """Update toolbar status label (thread-safe)."""
        self.root.after(0, lambda: self.status_label.config(text=msg))

    def _on_map_hover(self, event):
        """Show lat/lon under cursor on map."""
        if self.result is None:
            return
        dr = getattr(self.map_canvas, '_display_rect', None)
        if dr is None:
            return
        x0, y0, dw, dh, iw, ih = dr
        px, py = event.x - x0, event.y - y0
        if 0 <= px < dw and 0 <= py < dh:
            ix = int(px / dw * iw)
            iy = int(py / dh * ih)
            ix = min(ix, iw-1); iy = min(iy, ih-1)
            lon = (ix / iw) * 360 - 180
            lat = 90 - (iy / ih) * 180
            hm = self.result['heightmap']
            if 0 <= iy < hm.shape[0] and 0 <= ix < hm.shape[1]:
                elev = float(hm[iy, ix])
                biome = self.result['biome_map'][iy, ix]
                self.coord_label.config(
                    text=f"Lat: {lat:.1f}°  Lon: {lon:.1f}°  "
                         f"Elev: {elev:.3f}  Biome: {biome.name}")


# ============================================================================
# SECTION 8: ENTRY POINT
# ============================================================================

def main():
    if not HAS_PIL:
        print("ERROR: Pillow is required for the GUI.")
        print("Install with: pip install Pillow")
        return

    root = tk.Tk()

    # Try to set a modern theme
    style = ttk.Style()
    available = style.theme_names()
    for theme in ('clam', 'alt', 'default'):
        if theme in available:
            style.theme_use(theme)
            break

    app = PlanetGeneratorGUI(root)
    root.mainloop()


if __name__ == "__main__":
    main()
