"""
Map projection export for Blender/3D use.
"""
import numpy as np
from PIL import Image


def equirect_to_cubemap(eq: np.ndarray, face_size: int = 512) -> dict:
    h, w = eq.shape[:2]
    has_c = len(eq.shape) == 3
    
    faces = {}
    for face in ['px', 'nx', 'py', 'ny', 'pz', 'nz']:
        shape = (face_size, face_size, eq.shape[2]) if has_c else (face_size, face_size)
        face_img = np.zeros(shape, dtype=eq.dtype)
        
        u = (np.arange(face_size) + 0.5) / face_size * 2 - 1
        v = (np.arange(face_size) + 0.5) / face_size * 2 - 1
        uu, vv = np.meshgrid(u, v)
        
        if face == 'px':   x, y, z = np.ones_like(uu), -vv, -uu
        elif face == 'nx': x, y, z = -np.ones_like(uu), -vv, uu
        elif face == 'py': x, y, z = uu, np.ones_like(uu), vv
        elif face == 'ny': x, y, z = uu, -np.ones_like(uu), -vv
        elif face == 'pz': x, y, z = uu, -vv, np.ones_like(uu)
        elif face == 'nz': x, y, z = -uu, -vv, -np.ones_like(uu)
        
        length = np.sqrt(x*x + y*y + z*z)
        x, y, z = x/length, y/length, z/length
        
        lat = np.arcsin(np.clip(y, -1, 1))
        lon = np.arctan2(z, x)
        
        eq_x = ((lon / np.pi + 1) / 2 * w).astype(np.int32) % w
        eq_y = np.clip(((0.5 - lat / np.pi) * h).astype(np.int32), 0, h - 1)
        
        face_img = eq[eq_y, eq_x]
        faces[face] = face_img
    
    return faces


def cubemap_cross(faces, face_size=None):
    if face_size is None:
        face_size = faces['px'].shape[0]
    has_c = len(faces['px'].shape) == 3
    shape = (face_size * 3, face_size * 4, faces['px'].shape[2]) if has_c else \
            (face_size * 3, face_size * 4)
    cross = np.zeros(shape, dtype=faces['px'].dtype)
    
    f = face_size
    cross[0:f, f:2*f] = faces['py']
    cross[f:2*f, 0:f] = faces['nx']
    cross[f:2*f, f:2*f] = faces['pz']
    cross[f:2*f, 2*f:3*f] = faces['px']
    cross[f:2*f, 3*f:4*f] = faces['nz']
    cross[2*f:3*f, f:2*f] = faces['ny']
    return cross


def cubemap_strip(faces):
    f = faces['px'].shape[0]
    has_c = len(faces['px'].shape) == 3
    shape = (f, f * 6, faces['px'].shape[2]) if has_c else (f, f * 6)
    strip = np.zeros(shape, dtype=faces['px'].dtype)
    for i, name in enumerate(['px', 'nx', 'py', 'ny', 'pz', 'nz']):
        strip[:, i*f:(i+1)*f] = faces[name]
    return strip


class ProjectionExporter:
    def __init__(self, map_image: Image.Image):
        self.eq = np.array(map_image)
    
    def export_equirectangular(self):
        return Image.fromarray(self.eq)
    
    def export_cubemap_faces(self, face_size=512):
        faces = equirect_to_cubemap(self.eq, face_size)
        return {n: Image.fromarray(f) for n, f in faces.items()}
    
    def export_cubemap_cross(self, face_size=512):
        return Image.fromarray(cubemap_cross(equirect_to_cubemap(self.eq, face_size), face_size))
    
    def export_cubemap_strip(self, face_size=512):
        return Image.fromarray(cubemap_strip(equirect_to_cubemap(self.eq, face_size)))
