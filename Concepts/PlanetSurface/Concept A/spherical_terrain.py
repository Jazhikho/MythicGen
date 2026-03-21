"""
Terrain generation on a 3D sphere.
All noise sampled in 3D at sphere surface points.
All 2D operations use wrapping for seamless east-west boundary.
"""
import numpy as np
from scipy.ndimage import gaussian_filter, uniform_filter
from parameters import PlanetParameters


class Noise3D:
    """3D gradient noise for seamless sphere sampling."""
    
    def __init__(self, seed: int):
        rng = np.random.RandomState(seed)
        self.perm = np.zeros(512, dtype=np.int32)
        self.perm[:256] = rng.permutation(256)
        self.perm[256:] = self.perm[:256]
        
        theta = rng.uniform(0, 2 * np.pi, 256)
        phi = np.arccos(rng.uniform(-1, 1, 256))
        self.grads = np.stack([
            np.sin(phi) * np.cos(theta),
            np.sin(phi) * np.sin(theta),
            np.cos(phi)
        ], axis=-1).astype(np.float64)
    
    def _fade(self, t):
        return t * t * t * (t * (t * 6 - 15) + 10)
    
    def noise(self, x, y, z):
        xi = np.floor(x).astype(np.int32)
        yi = np.floor(y).astype(np.int32)
        zi = np.floor(z).astype(np.int32)
        xf, yf, zf = x - xi, y - yi, z - zi
        u, v, w = self._fade(xf), self._fade(yf), self._fade(zf)
        xi, yi, zi = xi & 255, yi & 255, zi & 255
        p = self.perm
        
        def gd(ix, iy, iz, fx, fy, fz):
            h = p[p[p[ix & 255] + (iy & 255)] + (iz & 255)] % 256
            g = self.grads[h]
            return fx * g[..., 0] + fy * g[..., 1] + fz * g[..., 2]
        
        n000 = gd(xi, yi, zi, xf, yf, zf)
        n100 = gd(xi+1, yi, zi, xf-1, yf, zf)
        n010 = gd(xi, yi+1, zi, xf, yf-1, zf)
        n110 = gd(xi+1, yi+1, zi, xf-1, yf-1, zf)
        n001 = gd(xi, yi, zi+1, xf, yf, zf-1)
        n101 = gd(xi+1, yi, zi+1, xf-1, yf, zf-1)
        n011 = gd(xi, yi+1, zi+1, xf, yf-1, zf-1)
        n111 = gd(xi+1, yi+1, zi+1, xf-1, yf-1, zf-1)
        
        nx00 = n000 + u * (n100 - n000)
        nx10 = n010 + u * (n110 - n010)
        nx01 = n001 + u * (n101 - n001)
        nx11 = n011 + u * (n111 - n011)
        nxy0 = nx00 + v * (nx10 - nx00)
        nxy1 = nx01 + v * (nx11 - nx01)
        return nxy0 + w * (nxy1 - nxy0)
    
    def fbm(self, x, y, z, octaves=6, lacunarity=2.0, persistence=0.5):
        result = np.zeros_like(x)
        amp, freq, ma = 1.0, 1.0, 0.0
        for _ in range(octaves):
            result += amp * self.noise(x * freq, y * freq, z * freq)
            ma += amp; amp *= persistence; freq *= lacunarity
        return result / ma
    
    def ridged(self, x, y, z, octaves=6, lacunarity=2.0, persistence=0.5):
        result = np.zeros_like(x)
        amp, freq, ma = 1.0, 1.0, 0.0
        for _ in range(octaves):
            s = self.noise(x * freq, y * freq, z * freq)
            s = 1.0 - np.abs(s); s = s * s
            result += amp * s; ma += amp; amp *= persistence; freq *= lacunarity
        return result / ma
    
    def warped(self, x, y, z, octaves=6, warp_octaves=3, warp_strength=0.4):
        wx = self.fbm(x + 5.2, y + 1.3, z + 8.7, octaves=warp_octaves) * warp_strength
        wy = self.fbm(x + 9.1, y + 4.8, z + 2.6, octaves=warp_octaves) * warp_strength
        wz = self.fbm(x + 3.7, y + 7.4, z + 6.1, octaves=warp_octaves) * warp_strength
        return self.fbm(x + wx, y + wy, z + wz, octaves=octaves)


def sphere_points(width, height):
    """3D sphere points for equirectangular. endpoint=False for seamless wrap."""
    lon = np.linspace(-np.pi, np.pi, width, endpoint=False)
    lat = np.linspace(np.pi / 2, -np.pi / 2, height)
    lon_grid, lat_grid = np.meshgrid(lon, lat)
    cos_lat = np.cos(lat_grid)
    sx = cos_lat * np.cos(lon_grid)
    sy = cos_lat * np.sin(lon_grid)
    sz = np.sin(lat_grid)
    return sx, sy, sz, lat_grid, lon_grid


def gaussian_wrap(data, sigma, **kw):
    """Gaussian filter that wraps horizontally (longitude) but not vertically."""
    # mode=('nearest', 'wrap') means axis 0 = nearest (poles), axis 1 = wrap (longitude)
    return gaussian_filter(data, sigma=sigma, mode=('nearest', 'wrap'), **kw)


class SphericalTerrain:
    def __init__(self, params: PlanetParameters):
        self.p = params
        self.w = params.map_width
        self.h = params.map_height
        self.rng = np.random.RandomState(params.seed)
    
    def build(self) -> dict:
        sx, sy, sz, lat_grid, lon_grid = sphere_points(self.w, self.h)
        t = self.p.terrain
        base_scale = 2.5 + t.continent_fragmentation * 2.5
        
        noise_main = Noise3D(self.p.seed)
        noise_detail = Noise3D(self.p.seed + 1)
        noise_mountain = Noise3D(self.p.seed + 2)
        noise_warp = Noise3D(self.p.seed + 3)
        noise_extra = Noise3D(self.p.seed + 4)
        noise_polar = Noise3D(self.p.seed + 5)
        noise_interior = Noise3D(self.p.seed + 6)
        
        # 1. CONTINENTAL BASE
        warp_strength = 0.35 + t.continent_fragmentation * 0.35
        continents = noise_main.warped(
            sx * base_scale, sy * base_scale, sz * base_scale,
            octaves=5, warp_octaves=3, warp_strength=warp_strength)
        continents2 = noise_warp.warped(
            sx * base_scale * 0.6, sy * base_scale * 0.6, sz * base_scale * 0.6,
            octaves=4, warp_octaves=2, warp_strength=warp_strength * 0.6)
        continents = continents * 0.6 + continents2 * 0.4
        
        # 2. TECTONIC PLATES
        plate_bounds, plate_map = self._gen_plates(sx, sy, sz)
        
        # 3. MOUNTAIN RANGES at plate boundaries
        ridge_scale = base_scale * 1.8
        mountain_noise = noise_mountain.ridged(
            sx * ridge_scale, sy * ridge_scale, sz * ridge_scale,
            octaves=5, persistence=0.55)
        mountains = mountain_noise * plate_bounds * t.tectonic_activity * 1.8
        
        # 4. OCEAN TRENCHES
        trench_noise = noise_extra.fbm(
            sx * base_scale * 1.2, sy * base_scale * 1.2, sz * base_scale * 1.2, octaves=3)
        trench_mask = plate_bounds * (trench_noise < -0.1).astype(np.float64)
        trenches = -trench_mask * t.tectonic_activity * 0.4
        
        # 5. MID-OCEAN RIDGES
        ridge_noise = noise_extra.ridged(
            sx * base_scale * 0.8, sy * base_scale * 0.8, sz * base_scale * 0.8, octaves=4)
        ridge_mask = plate_bounds * (trench_noise > 0.1).astype(np.float64)
        ocean_ridges = ridge_mask * ridge_noise * t.oceanic_ridge_prominence * 0.3
        
        # 6. CONTINENTAL SHELF
        land_indicator = (continents > 0).astype(np.float64)
        land_prox = gaussian_wrap(land_indicator, sigma=8)
        shelf = land_prox * (1 - land_prox) * 4 * 0.15
        
        # 7. ABYSSAL SMOOTHING
        ocean_indicator = (continents < -0.1).astype(np.float64)
        deep_ocean = gaussian_wrap(ocean_indicator, sigma=12)
        abyssal_smoothing = deep_ocean * 0.6
        
        # 8. INTERIOR TERRAIN (not just at plate boundaries)
        int_scale = base_scale * 3
        interior = noise_interior.fbm(
            sx * int_scale, sy * int_scale, sz * int_scale,
            octaves=5, persistence=0.5)
        # Hills, basins, plateaus on land, away from major mountains
        interior_mask = np.clip(continents + 0.2, 0, 1) * np.clip(1 - plate_bounds * 2, 0, 1)
        interior_terrain = interior * interior_mask * 0.18
        
        # 9. FINE DETAIL
        det_scale = base_scale * (5 + t.roughness * 5)
        det_oct = int(3 + t.roughness * 4)
        detail = noise_detail.fbm(
            sx * det_scale, sy * det_scale, sz * det_scale,
            octaves=det_oct, persistence=0.45)
        detail = detail * (1 - abyssal_smoothing * 0.7)
        
        # 10. HOTSPOT VOLCANOES
        hotspot_noise = noise_extra.fbm(
            sx * base_scale * 2.5, sy * base_scale * 2.5, sz * base_scale * 2.5, octaves=3)
        hotspots = np.where(hotspot_noise > 0.45, (hotspot_noise - 0.45) * 4, 0.0)
        hotspots *= np.clip(1 - plate_bounds, 0, 1)
        
        # 11. CRATERS
        craters = self._gen_craters(sx, sy, sz)
        
        # 12. VOLCANOES
        volcanic = self._gen_volcanoes(sx, sy, sz)
        
        # 13. POLAR NOISE (for ice boundary irregularity)
        # Moderate amplitude: ±12K is enough for irregular edges
        polar_noise = noise_polar.fbm(sx * 4, sy * 4, sz * 4, octaves=4) * 12.0
        
        # COMBINE
        heightmap = (
            continents * 0.42 +
            mountains * 0.18 +
            ocean_ridges * 0.06 +
            trenches +
            shelf * 0.08 +
            interior_terrain +
            hotspots * 0.07 +
            detail * (0.06 + t.roughness * 0.05) +
            craters +
            volcanic * 0.08
        )
        
        # EROSION
        if t.erosion_level > 0.05:
            sigma = t.erosion_level * 4.0
            smooth = gaussian_wrap(heightmap, sigma=sigma)
            blend = t.erosion_level * 0.5
            heightmap = heightmap * (1 - blend) + smooth * blend
        
        # NORMALIZE
        hmin, hmax = heightmap.min(), heightmap.max()
        if hmax > hmin:
            heightmap = (heightmap - hmin) / (hmax - hmin)
        else:
            heightmap = np.full_like(heightmap, 0.5)
        
        heightmap = self._hypsometric(heightmap, t.tectonic_activity)
        
        sea_level = self._sea_level(heightmap, lat_grid)
        elevation = heightmap * t.elevation_range_m + t.min_elevation_m
        abs_lat = np.abs(lat_grid) / (np.pi / 2)
        
        return {
            'heightmap': heightmap,
            'elevation': elevation,
            'sea_level': sea_level,
            'continents': continents,
            'mountains': mountains,
            'volcanic': volcanic,
            'craters': craters,
            'plate_boundaries': plate_bounds,
            'plate_map': plate_map,
            'ocean_ridges': ocean_ridges,
            'trenches': trenches,
            'hotspots': hotspots,
            'polar_noise': polar_noise,
            'abs_latitude': abs_lat,
            'latitude': lat_grid,
            'longitude': lon_grid,
            'cos_latitude': np.cos(lat_grid),
            'sphere_x': sx, 'sphere_y': sy, 'sphere_z': sz,
        }
    
    def _gen_plates(self, sx, sy, sz):
        num = 6 + int(self.p.terrain.tectonic_activity * 10)
        centers = []
        for _ in range(num):
            z = self.rng.uniform(-1, 1)
            th = self.rng.uniform(0, 2 * np.pi)
            r = np.sqrt(1 - z * z)
            centers.append((r * np.cos(th), r * np.sin(th), z))
        
        plate_map = np.zeros((self.h, self.w), dtype=np.int32)
        min_dist = np.full((self.h, self.w), np.inf)
        for i, (cx, cy, cz) in enumerate(centers):
            cos_d = np.clip(sx * cx + sy * cy + sz * cz, -1, 1)
            dist = np.arccos(cos_d)
            closer = dist < min_dist
            plate_map[closer] = i
            min_dist[closer] = dist[closer]
        
        boundary = np.zeros((self.h, self.w), dtype=np.float64)
        for dy, dx in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
            shifted = np.roll(np.roll(plate_map, dy, axis=0), dx, axis=1)
            boundary += (plate_map != shifted).astype(np.float64)
        boundary = np.clip(boundary / 4.0, 0, 1)
        boundary = gaussian_wrap(boundary, sigma=3)
        bmax = boundary.max()
        if bmax > 0:
            boundary /= bmax
        return boundary, plate_map
    
    def _gen_craters(self, sx, sy, sz):
        craters = np.zeros((self.h, self.w))
        d = self.p.terrain.crater_density
        if d < 0.01: return craters
        for _ in range(int(d * 100)):
            z = self.rng.uniform(-1, 1)
            th = self.rng.uniform(0, 2 * np.pi)
            r = np.sqrt(1 - z * z)
            cx, cy, cz = r * np.cos(th), r * np.sin(th), z
            ar = self.rng.uniform(0.005, 0.02 + d * 0.1)
            dep = self.rng.uniform(0.25, 0.75) * ar * 8
            rim = dep * self.rng.uniform(0.1, 0.3)
            cos_d = np.clip(sx * cx + sy * cy + sz * cz, -1, 1)
            dist = np.arccos(cos_d)
            rn = dist / ar
            prof = np.where(rn < 0.85, -dep * (1 - (rn / 0.85)**2),
                   np.where(rn < 1.25, rim * np.exp(-((rn - 1) / 0.18)**2), 0.0))
            craters += prof
        return craters * d * 0.4
    
    def _gen_volcanoes(self, sx, sy, sz):
        volcanic = np.zeros((self.h, self.w))
        lv = self.p.volcanism_level
        if lv < 0.03: return volcanic
        for _ in range(int(lv * 35)):
            z = self.rng.uniform(-1, 1)
            th = self.rng.uniform(0, 2 * np.pi)
            r = np.sqrt(1 - z * z)
            cx, cy, cz = r * np.cos(th), r * np.sin(th), z
            ar = self.rng.uniform(0.01, 0.05) * lv
            ht = self.rng.uniform(0.3, 1.0) * lv
            cos_d = np.clip(sx * cx + sy * cy + sz * cz, -1, 1)
            dist = np.arccos(cos_d)
            volcanic = np.maximum(volcanic, np.maximum(0, 1 - dist / ar)**0.7 * ht)
        return volcanic
    
    def _hypsometric(self, h, tectonic):
        steep = 2.0 + tectonic * 2.5
        curved = 1.0 / (1.0 + np.exp(-steep * (h - 0.5)))
        cmin, cmax = curved.min(), curved.max()
        if cmax > cmin: curved = (curved - cmin) / (cmax - cmin)
        return h * 0.35 + curved * 0.65
    
    def _sea_level(self, hmap, lat_grid):
        target = self.p.hydrosphere.ocean_coverage
        if target <= 0: return -0.01
        if target >= 1: return 1.01
        weights = np.abs(np.cos(lat_grid)).flatten()
        flat_h = hmap.flatten()
        idx = np.argsort(flat_h)
        cumsum = np.cumsum(weights[idx])
        i = np.searchsorted(cumsum, target * cumsum[-1])
        return flat_h[idx[min(i, len(flat_h) - 1)]]
