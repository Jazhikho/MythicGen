"""
Map rendering with properly seamless hillshade.
"""
import numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy.ndimage import binary_dilation
from parameters import PlanetParameters
from biomes import Biome, BIOME_COLORS, BIOME_NAMES


class MapRenderer:
    def __init__(self, params, terrain_data, biome_data, feature_data):
        self.p = params
        self.td = terrain_data
        self.bd = biome_data
        self.fd = feature_data
        self.w = params.map_width
        self.h = params.map_height
    
    def render(self, mode='biome') -> Image.Image:
        dispatch = {
            'biome': self._biome, 'elevation': self._elevation,
            'temperature': self._temperature, 'moisture': self._moisture,
            'satellite': self._satellite,
        }
        return dispatch.get(mode, self._biome)()
    
    def _hillshade(self, hmap, azimuth=315, altitude=35):
        """
        Hillshade that wraps horizontally for seamless east-west.
        Pad → gradient → crop to avoid seam artifacts.
        """
        pad = 3
        # Wrap-pad the heightmap horizontally
        padded = np.concatenate([hmap[:, -pad:], hmap, hmap[:, :pad]], axis=1)
        
        dy = np.gradient(padded, axis=0)
        dx = np.gradient(padded, axis=1)
        
        # Crop back to original
        dy = dy[:, pad:-pad]
        dx = dx[:, pad:-pad]
        
        az = np.radians(azimuth)
        alt = np.radians(altitude)
        slope = np.arctan(np.sqrt(dx**2 + dy**2) * 8)
        aspect = np.arctan2(-dy, dx)
        shade = (np.cos(alt) * np.cos(slope) +
                np.sin(alt) * np.sin(slope) * np.cos(az - aspect))
        return np.clip(shade, 0, 1)
    
    def _coastlines(self, img, hmap, sl):
        """Coastlines with horizontal wrapping."""
        land = hmap > sl
        # Wrap-pad for dilation
        pad = 2
        padded = np.concatenate([land[:, -pad:], land, land[:, :pad]], axis=1)
        dilated = binary_dilation(padded, iterations=1)
        dilated = dilated[:, pad:-pad]
        coast = dilated & ~land
        darker = np.clip(img[coast].astype(int) - 35, 0, 255).astype(np.uint8)
        img[coast] = darker
        return img
    
    def _grid(self, img):
        for lat in range(-60, 90, 30):
            y = int((90 - lat) / 180 * self.h)
            if 0 <= y < self.h:
                img[y, ::4] = np.clip(img[y, ::4].astype(int) + 30, 0, 255).astype(np.uint8)
        for lon in range(-150, 180, 30):
            x = int((lon + 180) / 360 * self.w)
            if 0 <= x < self.w:
                img[::4, x] = np.clip(img[::4, x].astype(int) + 30, 0, 255).astype(np.uint8)
        return img
    
    def _biome(self):
        bm = self.bd['biome_map']
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        
        img = np.zeros((self.h, self.w, 3), dtype=np.uint8)
        for b in Biome:
            mask = bm == b
            c = BIOME_COLORS.get(b, (128, 128, 128))
            for ch in range(3):
                img[:, :, ch] = np.where(mask, c[ch], img[:, :, ch])
        
        shade = self._hillshade(hmap)
        img_f = img.astype(np.float64) / 255 * (0.4 + 0.6 * shade[:, :, np.newaxis])
        
        is_ocean = hmap <= sl
        if np.any(is_ocean) and sl > 0:
            depth = np.where(is_ocean, np.clip((sl - hmap) / max(sl, 1e-6), 0, 1), 0)
            img_f *= np.where(is_ocean, 0.65 + 0.35 * (1 - depth), 1)[:, :, np.newaxis]
        
        img = np.clip(img_f * 255, 0, 255).astype(np.uint8)
        img = self._coastlines(img, hmap, sl)
        img = self._grid(img)
        return Image.fromarray(img, 'RGB')
    
    def _satellite(self):
        hmap = self.td['heightmap']
        sl = self.td['sea_level']
        temp = self.bd['temperature_map']
        moist = self.bd['moisture_map']
        
        img = np.zeros((self.h, self.w, 3), dtype=np.float64)
        is_ocean = hmap <= sl
        is_land = ~is_ocean
        
        if np.any(is_ocean):
            d = np.where(is_ocean, np.clip((sl - hmap) / max(sl, 1e-6), 0, 1), 0)
            img[:,:,0] = np.where(is_ocean, 8 + (1-d) * 35, 0)
            img[:,:,1] = np.where(is_ocean, 25 + (1-d) * 70, 0)
            img[:,:,2] = np.where(is_ocean, 70 + (1-d) * 90, 0)
            freeze = temp < 271
            img[:,:,0] = np.where(is_ocean & freeze, 190, img[:,:,0])
            img[:,:,1] = np.where(is_ocean & freeze, 210, img[:,:,1])
            img[:,:,2] = np.where(is_ocean & freeze, 230, img[:,:,2])
        
        if np.any(is_land):
            t = np.clip((temp - 220) / 100, 0, 1)
            m = np.clip(moist, 0, 1)
            r = np.where(t < 0.3, 190 + m * 40, np.where(m < 0.25, 190 + t * 30, 60 - m * 20))
            g = np.where(t < 0.3, 190 + m * 40, np.where(m < 0.25, 160, 90 + m * 90))
            b = np.where(t < 0.3, 200 + m * 40, np.where(m < 0.25, 110, 35))
            img[:,:,0] = np.where(is_land, r, img[:,:,0])
            img[:,:,1] = np.where(is_land, g, img[:,:,1])
            img[:,:,2] = np.where(is_land, b, img[:,:,2])
        
        shade = self._hillshade(hmap)
        img *= (0.45 + 0.55 * shade[:, :, np.newaxis])
        img = np.clip(img, 0, 255).astype(np.uint8)
        img = self._coastlines(img, hmap, sl)
        img = self._grid(img)
        return Image.fromarray(img, 'RGB')
    
    def _elevation(self):
        hmap = self.td['heightmap']
        elev = self.td['elevation']
        sl = self.td['sea_level']
        is_ocean = hmap <= sl
        is_land = ~is_ocean
        img = np.zeros((self.h, self.w, 3), dtype=np.float64)
        
        if np.any(is_ocean) and sl > 0:
            d = np.clip((sl - hmap) / max(sl, 1e-6), 0, 1)
            img[:,:,0] = np.where(is_ocean, 10 + (1-d) * 50, 0)
            img[:,:,1] = np.where(is_ocean, 20 + (1-d) * 90, 0)
            img[:,:,2] = np.where(is_ocean, 60 + (1-d) * 130, 0)
        
        if np.any(is_land):
            lmin = elev[is_land].min()
            lmax = elev[is_land].max()
            if lmax <= lmin: lmax = lmin + 1
            n = np.clip((elev - lmin) / (lmax - lmin), 0, 1)
            r = np.where(n < 0.3, 50 + n/0.3 * 140,
                np.where(n < 0.65, 190, 190 + (n-0.65)/0.35 * 65))
            g = np.where(n < 0.3, 110 + n/0.3 * 90,
                np.where(n < 0.65, 200 - (n-0.3)/0.35 * 80, 120 + (n-0.65)/0.35 * 135))
            b = np.where(n < 0.3, 50,
                np.where(n < 0.65, 50 + (n-0.3)/0.35 * 30, 80 + (n-0.65)/0.35 * 175))
            img[:,:,0] = np.where(is_land, r, img[:,:,0])
            img[:,:,1] = np.where(is_land, g, img[:,:,1])
            img[:,:,2] = np.where(is_land, b, img[:,:,2])
        
        shade = self._hillshade(hmap)
        img *= (0.5 + 0.5 * shade[:, :, np.newaxis])
        img = np.clip(img, 0, 255).astype(np.uint8)
        img = self._coastlines(img, hmap, sl)
        img = self._grid(img)
        return Image.fromarray(img, 'RGB')
    
    def _temperature(self):
        temp = self.bd['temperature_map']
        tmin = max(temp.min(), 100)
        tmax = min(temp.max(), 500)
        if tmax <= tmin: tmax = tmin + 1
        n = np.clip((temp - tmin) / (tmax - tmin), 0, 1)
        img = np.zeros((self.h, self.w, 3), dtype=np.uint8)
        img[:,:,0] = np.clip(np.where(n < 0.5, 0, (n - 0.5) * 2 * 255), 0, 255).astype(np.uint8)
        img[:,:,1] = np.clip(np.where(n < 0.25, n * 4 * 255,
                      np.where(n < 0.75, 255, (1 - n) * 4 * 255)), 0, 255).astype(np.uint8)
        img[:,:,2] = np.clip(np.where(n < 0.5, (1 - n * 2) * 255, 0), 0, 255).astype(np.uint8)
        img = self._grid(img)
        return Image.fromarray(img, 'RGB')
    
    def _moisture(self):
        m = np.clip(self.bd['moisture_map'], 0, 1)
        img = np.zeros((self.h, self.w, 3), dtype=np.uint8)
        img[:,:,0] = np.clip(180 - m * 170, 0, 255).astype(np.uint8)
        img[:,:,1] = np.clip(120 + m * 80, 0, 255).astype(np.uint8)
        img[:,:,2] = np.clip(60 + m * 195, 0, 255).astype(np.uint8)
        img = self._grid(img)
        return Image.fromarray(img, 'RGB')
    
    def render_legend(self, stats, max_items=30) -> Image.Image:
        sorted_b = sorted(stats.items(), key=lambda x: -x[1]['fraction'])[:max_items]
        row_h = 18
        pad = 8
        width = 220
        height = len(sorted_b) * row_h + pad * 2 + 28
        
        img = Image.new('RGB', (width, height), (30, 30, 40))
        draw = ImageDraw.Draw(img)
        
        try:
            font = ImageFont.truetype("DejaVuSans.ttf", 10)
            font_b = ImageFont.truetype("DejaVuSans-Bold.ttf", 11)
        except (OSError, IOError):
            try:
                font = ImageFont.truetype("/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", 10)
                font_b = font
            except (OSError, IOError):
                font = ImageFont.load_default()
                font_b = font
        
        draw.text((pad, pad), "BIOME LEGEND", fill=(255, 255, 255), font=font_b)
        y = pad + 22
        for b, data in sorted_b:
            c = data.get('color', BIOME_COLORS.get(b, (128, 128, 128)))
            draw.rectangle([pad, y, pad + 12, y + 12], fill=c, outline=(60, 60, 60))
            draw.text((pad + 18, y - 1),
                     f"{data['name']} ({data['percent']:.1f}%)",
                     fill=(200, 200, 200), font=font)
            y += row_h
        
        return img
