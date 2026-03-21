"""
Procedural terrain generation with realistic continent shapes,
tectonic features, erosion, and proper geographic structure.
"""
import math
import numpy as np
from scipy.ndimage import gaussian_filter, distance_transform_edt
from scipy.ndimage import binary_dilation, binary_erosion
from parameters import PlanetParameters


class SimplexNoise:
    """
    Simplex-like noise implementation for smoother terrain.
    Uses gradient noise with smooth interpolation.
    """
    
    def __init__(self, seed: int):
        self.rng = np.random.RandomState(seed)
        self.perm = np.arange(512, dtype=np.int32)
        self.rng.shuffle(self.perm[:256])
        self.perm[256:] = self.perm[:256]
        
        # Gradient vectors
        self.grad3 = np.array([
            [1,1,0], [-1,1,0], [1,-1,0], [-1,-1,0],
            [1,0,1], [-1,0,1], [1,0,-1], [-1,0,-1],
            [0,1,1], [0,-1,1], [0,1,-1], [0,-1,-1]
        ], dtype=np.float64)
    
    def _fade(self, t):
        return t * t * t * (t * (t * 6 - 15) + 10)
    
    def _lerp(self, a, b, t):
        return a + t * (b - a)
    
    def noise2d(self, x: np.ndarray, y: np.ndarray) -> np.ndarray:
        """2D Perlin-style noise."""
        xi = np.floor(x).astype(np.int32) & 255
        yi = np.floor(y).astype(np.int32) & 255
        xf = x - np.floor(x)
        yf = y - np.floor(y)
        
        u = self._fade(xf)
        v = self._fade(yf)
        
        aa = self.perm[self.perm[xi] + yi]
        ab = self.perm[self.perm[xi] + yi + 1]
        ba = self.perm[self.perm[xi + 1] + yi]
        bb = self.perm[self.perm[xi + 1] + yi + 1]
        
        g_aa = self.grad3[aa % 12]
        g_ab = self.grad3[ab % 12]
        g_ba = self.grad3[ba % 12]
        g_bb = self.grad3[bb % 12]
        
        n00 = g_aa[:, 0][..., np.newaxis, np.newaxis] if len(g_aa.shape) > 1 else \
              xf * g_aa[0] + yf * g_aa[1] if isinstance(aa, (int, np.integer)) else \
              np.sum([xf * self.grad3[a % 12, 0] + yf * self.grad3[a % 12, 1] 
                      for a in aa.flat], axis=0).reshape(aa.shape) if hasattr(aa, 'flat') else 0
        
        # Simplified: compute dot products
        n00 = xf * self.grad3[aa % 12, 0] + yf * self.grad3[aa % 12, 1]
        n10 = (xf - 1) * self.grad3[ba % 12, 0] + yf * self.grad3[ba % 12, 1]
        n01 = xf * self.grad3[ab % 12, 0] + (yf - 1) * self.grad3[ab % 12, 1]
        n11 = (xf - 1) * self.grad3[bb % 12, 0] + (yf - 1) * self.grad3[bb % 12, 1]
        
        nx0 = self._lerp(n00, n10, u)
        nx1 = self._lerp(n01, n11, u)
        return self._lerp(nx0, nx1, v)
    
    def fbm(self, x: np.ndarray, y: np.ndarray, octaves: int = 6,
            lacunarity: float = 2.0, persistence: float = 0.5) -> np.ndarray:
        """Fractal Brownian Motion."""
        result = np.zeros_like(x, dtype=np.float64)
        amplitude = 1.0
        frequency = 1.0
        max_val = 0.0
        
        for _ in range(octaves):
            result += amplitude * self.noise2d(x * frequency, y * frequency)
            max_val += amplitude
            amplitude *= persistence
            frequency *= lacunarity
        
        return result / max_val
    
    def ridged(self, x: np.ndarray, y: np.ndarray, octaves: int = 6,
               lacunarity: float = 2.0, persistence: float = 0.5) -> np.ndarray:
        """Ridged multifractal for mountains."""
        result = np.zeros_like(x, dtype=np.float64)
        amplitude = 1.0
        frequency = 1.0
        max_val = 0.0
        
        for _ in range(octaves):
            signal = self.noise2d(x * frequency, y * frequency)
            signal = 1.0 - np.abs(signal)
            signal = signal * signal
            result += amplitude * signal
            max_val += amplitude
            amplitude *= persistence
            frequency *= lacunarity
        
        return result / max_val
    
    def warped(self, x: np.ndarray, y: np.ndarray, octaves: int = 6,
               warp_strength: float = 0.5) -> np.ndarray:
        """Domain-warped noise for organic shapes."""
        # First pass - get warp offsets
        wx = self.fbm(x + 100, y + 100, octaves=3) * warp_strength
        wy = self.fbm(x + 200, y + 200, octaves=3) * warp_strength
        
        # Second pass - sample with warped coordinates
        return self.fbm(x + wx, y + wy, octaves=octaves)


class TectonicSimulator:
    """Generates tectonic plates and their boundaries."""
    
    def __init__(self, width: int, height: int, seed: int, num_plates: int = 8):
        self.width = width
        self.height = height
        self.rng = np.random.RandomState(seed)
        self.num_plates = num_plates
    
    def generate_plates(self) -> dict:
        """Generate tectonic plates using Voronoi-like regions."""
        # Place plate centers
        centers = []
        for _ in range(self.num_plates):
            cx = self.rng.randint(0, self.width)
            cy = self.rng.randint(0, self.height)
            centers.append((cx, cy))
        
        # Assign each pixel to nearest plate (with wrapping for longitude)
        y_coords, x_coords = np.mgrid[0:self.height, 0:self.width]
        
        plate_map = np.zeros((self.height, self.width), dtype=np.int32)
        min_dist = np.full((self.height, self.width), np.inf)
        
        for i, (cx, cy) in enumerate(centers):
            # Distance with longitude wrapping
            dx = np.minimum(np.abs(x_coords - cx), 
                           self.width - np.abs(x_coords - cx))
            dy = np.abs(y_coords - cy)
            dist = np.sqrt(dx**2 + dy**2)
            
            mask = dist < min_dist
            plate_map[mask] = i
            min_dist[mask] = dist[mask]
        
        # Generate plate velocities (for determining boundary types)
        velocities = []
        for _ in range(self.num_plates):
            vx = self.rng.uniform(-1, 1)
            vy = self.rng.uniform(-1, 1)
            velocities.append((vx, vy))
        
        # Find boundaries
        boundary_map = np.zeros((self.height, self.width), dtype=np.float64)
        
        # Check neighbors
        for dy in [-1, 0, 1]:
            for dx in [-1, 0, 1]:
                if dx == 0 and dy == 0:
                    continue
                shifted = np.roll(np.roll(plate_map, dy, axis=0), dx, axis=1)
                boundary_map += (plate_map != shifted).astype(np.float64)
        
        boundary_map = np.clip(boundary_map / 8.0, 0, 1)
        
        # Classify boundaries (convergent, divergent, transform)
        boundary_type = np.zeros((self.height, self.width), dtype=np.float64)
        
        # Smooth boundaries
        boundary_map = gaussian_filter(boundary_map, sigma=2)
        
        return {
            'plate_map': plate_map,
            'boundary_map': boundary_map,
            'centers': centers,
            'velocities': velocities,
        }


class TerrainBuilder:
    """Builds realistic terrain from planet parameters."""
    
    def __init__(self, params: PlanetParameters):
        self.p = params
        self.width = params.map_width
        self.height = params.map_height
        self.rng = np.random.RandomState(params.seed)
    
    def build(self) -> dict:
        """Generate complete terrain data."""
        # Create coordinate grids
        lon = np.linspace(-np.pi, np.pi, self.width, endpoint=False)
        lat = np.linspace(-np.pi/2, np.pi/2, self.height)
        lon_grid, lat_grid = np.meshgrid(lon, lat)
        
        # For seamless wrapping, use 3D coordinates on a sphere
        # Then project to 2D noise space with proper wrapping
        cos_lat = np.cos(lat_grid)
        sphere_x = cos_lat * np.cos(lon_grid)
        sphere_y = cos_lat * np.sin(lon_grid)
        sphere_z = np.sin(lat_grid)
        
        # Initialize noise generators with different seeds
        noise_continent = SimplexNoise(self.p.seed)
        noise_detail = SimplexNoise(self.p.seed + 1)
        noise_mountain = SimplexNoise(self.p.seed + 2)
        noise_warp = SimplexNoise(self.p.seed + 3)
        
        t = self.p.terrain
        
        # Step 1: Generate tectonic plates
        tectonic = TectonicSimulator(self.width, self.height, 
                                      self.p.seed + 10, 
                                      num_plates=max(4, t.num_continents + 2))
        plates = tectonic.generate_plates()
        
        # Step 2: Generate continental base using domain warping
        # This creates more organic, continent-like shapes
        scale = 2.0
        warp_strength = 0.8 + t.tectonic_activity * 0.5
        
        # Use toroidal coordinates for seamless wrapping
        torus_r = 2.0
        torus_R = 4.0
        tx = (torus_R + torus_r * np.cos(lat_grid)) * np.cos(lon_grid)
        ty = (torus_R + torus_r * np.cos(lat_grid)) * np.sin(lon_grid)
        tz = torus_r * np.sin(lat_grid)
        
        # Domain warp for continent shapes
        warp_x = noise_warp.fbm(tx * 0.5, ty * 0.5, octaves=3) * warp_strength
        warp_y = noise_warp.fbm(ty * 0.5 + 100, tz * 0.5, octaves=3) * warp_strength
        
        continents_raw = noise_continent.fbm(
            tx * scale + warp_x, 
            ty * scale + warp_y, 
            octaves=5, 
            persistence=0.55
        )
        
        # Step 3: Create continental shelf effect
        # Raise some areas to create distinct landmasses
        num_continents = t.num_continents
        continent_seeds = []
        
        for i in range(num_continents):
            # Random continent centers, avoiding poles
            c_lon = self.rng.uniform(-np.pi, np.pi)
            c_lat = self.rng.uniform(-np.pi/3, np.pi/3)
            size = self.rng.uniform(0.3, 1.0) * (1.0 - t.continent_size_variance * 0.5 + 
                                                   self.rng.random() * t.continent_size_variance)
            continent_seeds.append((c_lon, c_lat, size))
        
        continent_mask = np.zeros_like(continents_raw)
        
        for c_lon, c_lat, size in continent_seeds:
            # Great circle distance from continent center
            cos_dist = (np.sin(c_lat) * np.sin(lat_grid) + 
                       np.cos(c_lat) * np.cos(lat_grid) * np.cos(lon_grid - c_lon))
            dist = np.arccos(np.clip(cos_dist, -1, 1))
            
            # Continent influence with noisy edge
            radius = size * np.pi / 3  # Max ~60 degrees radius
            edge_noise = noise_detail.fbm(tx + i * 50, ty + i * 50, octaves=4) * 0.3
            influence = np.clip(1.0 - (dist / (radius + edge_noise)), 0, 1)
            influence = influence ** 1.5  # Sharper edges
            
            continent_mask = np.maximum(continent_mask, influence)
        
        # Combine noise with continent mask
        continents = continents_raw * 0.3 + continent_mask * 0.7
        
        # Step 4: Add tectonic boundary features
        boundary_elevation = plates['boundary_map'] * t.tectonic_activity
        
        # Convergent boundaries create mountains
        mountain_base = noise_mountain.ridged(tx * 3, ty * 3, octaves=5)
        mountains = mountain_base * boundary_elevation * t.mountain_frequency * 2.0
        
        # Some boundaries create trenches (ocean floor)
        trench_noise = noise_detail.fbm(tx * 2 + 300, ty * 2, octaves=3)
        trenches = np.where(
            (boundary_elevation > 0.3) & (trench_noise < -0.2),
            -boundary_elevation * 0.5,
            0.0
        )
        
        # Step 5: Add detail noise
        detail_scale = 6.0 + t.roughness * 4.0
        detail = noise_detail.fbm(tx * detail_scale, ty * detail_scale, 
                                   octaves=int(4 + t.roughness * 4),
                                   persistence=0.45)
        
        # Step 6: Generate volcanic features
        volcanic = np.zeros_like(continents)
        if self.p.volcanism_level > 0.05:
            num_volcanoes = int(self.p.volcanism_level * 50)
            for _ in range(num_volcanoes):
                v_lon = self.rng.uniform(-np.pi, np.pi)
                v_lat = self.rng.uniform(-np.pi/2, np.pi/2)
                v_size = self.rng.uniform(0.02, 0.08) * self.p.volcanism_level
                
                # Distance from volcano
                cos_dist = (np.sin(v_lat) * np.sin(lat_grid) + 
                           np.cos(v_lat) * np.cos(lat_grid) * np.cos(lon_grid - v_lon))
                dist = np.arccos(np.clip(cos_dist, -1, 1))
                
                # Cone shape
                v_influence = np.maximum(0, 1.0 - dist / v_size)
                v_influence = v_influence ** 0.7  # Volcano shape
                volcanic = np.maximum(volcanic, v_influence * self.p.volcanism_level)
        
        # Step 7: Generate craters
        craters = np.zeros_like(continents)
        if t.crater_density > 0.01:
            num_craters = int(t.crater_density * 150)
            for _ in range(num_craters):
                c_lon = self.rng.uniform(-np.pi, np.pi)
                c_lat = self.rng.uniform(-np.pi/2, np.pi/2)
                radius = self.rng.uniform(0.01, 0.1) * (0.5 + t.crater_density)
                depth = self.rng.uniform(0.3, 1.0) * radius * 3
                rim = depth * self.rng.uniform(0.1, 0.3)
                
                cos_dist = (np.sin(c_lat) * np.sin(lat_grid) + 
                           np.cos(c_lat) * np.cos(lat_grid) * np.cos(lon_grid - c_lon))
                dist = np.arccos(np.clip(cos_dist, -1, 1))
                
                r_norm = dist / radius
                crater_profile = np.where(
                    r_norm < 0.85,
                    -depth * (1 - (r_norm / 0.85) ** 2),
                    np.where(
                        r_norm < 1.3,
                        rim * np.exp(-((r_norm - 1.0) / 0.2) ** 2),
                        0.0
                    )
                )
                craters += crater_profile
        
        # Step 8: Combine all features
        heightmap = (
            continents * 0.5 +
            mountains * 0.25 +
            trenches * 0.1 +
            detail * 0.1 * t.roughness +
            volcanic * 0.15 +
            craters * t.crater_density * 0.5
        )
        
        # Step 9: Apply erosion
        if t.erosion_level > 0.1:
            # Thermal erosion simulation (simplified)
            sigma = t.erosion_level * 5.0
            heightmap_smooth = gaussian_filter(heightmap, sigma=sigma)
            heightmap = heightmap * (1 - t.erosion_level * 0.6) + \
                       heightmap_smooth * t.erosion_level * 0.6
            
            # River carving (simplified - just valleys in high moisture areas)
            # Will be handled more in biomes
        
        # Step 10: Normalize
        hmin, hmax = heightmap.min(), heightmap.max()
        if hmax > hmin:
            heightmap = (heightmap - hmin) / (hmax - hmin)
        else:
            heightmap = np.full_like(heightmap, 0.5)
        
        # Step 11: Compute sea level for target ocean coverage
        sea_level = self._compute_sea_level(heightmap, lat_grid)
        
        # Step 12: Convert to actual elevation
        elevation = heightmap * t.elevation_range_m + t.min_elevation_m
        
        # Latitude for temperature calculations
        abs_lat = np.abs(lat_grid) / (np.pi / 2)
        
        return {
            'heightmap': heightmap,
            'elevation': elevation,
            'sea_level': sea_level,
            'continents': continents,
            'mountains': mountains,
            'volcanic': volcanic,
            'craters': craters,
            'tectonic_boundaries': plates['boundary_map'],
            'plate_map': plates['plate_map'],
            'abs_latitude': abs_lat,
            'latitude': lat_grid,
            'longitude': lon_grid,
            'cos_latitude': np.cos(lat_grid),
        }
    
    def _compute_sea_level(self, heightmap: np.ndarray, lat_grid: np.ndarray) -> float:
        """Compute sea level to match target ocean coverage, with latitude weighting."""
        target = self.p.hydrosphere.ocean_coverage
        if target <= 0:
            return 0.0
        if target >= 1.0:
            return 1.0
        
        # Weight by cosine of latitude (equal area)
        weights = np.cos(lat_grid)
        weights = weights / weights.sum()
        
        # Sort heightmap with weights
        flat_h = heightmap.flatten()
        flat_w = weights.flatten()
        
        sorted_idx = np.argsort(flat_h)
        sorted_h = flat_h[sorted_idx]
        sorted_w = flat_w[sorted_idx]
        
        cumsum = np.cumsum(sorted_w)
        idx = np.searchsorted(cumsum, target)
        idx = min(idx, len(sorted_h) - 1)
        
        return sorted_h[idx]
