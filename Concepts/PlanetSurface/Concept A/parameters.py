"""
Planet parameter definitions.

INPUT parameters: things that define what kind of planet we want.
OUTPUT parameters: things we discover by examining the generated world.

Design principle: if a parameter is better determined by examining
the generated terrain, it's an output, not an input.
"""
import dataclasses
from dataclasses import dataclass, field
from typing import Optional, List, Tuple


@dataclass
class OrbitalParameters:
    """INPUT: Star and orbital configuration."""
    semi_major_axis_au: Optional[float] = None
    eccentricity: Optional[float] = None
    inclination_deg: Optional[float] = None
    orbital_period_days: Optional[float] = None
    host_star_luminosity: Optional[float] = None
    host_star_mass: Optional[float] = None
    host_star_temp_k: Optional[float] = None
    num_host_stars: Optional[int] = None
    habitable_zone_inner_au: Optional[float] = None
    habitable_zone_outer_au: Optional[float] = None
    in_habitable_zone: Optional[bool] = None


@dataclass
class TerrainParameters:
    """
    INPUT: Controls for terrain generation.
    
    Note: num_continents is NOT here. It's discovered after generation.
    We control the *character* of terrain, not its specific layout.
    """
    elevation_range_m: Optional[float] = None
    min_elevation_m: Optional[float] = None
    max_elevation_m: Optional[float] = None
    roughness: Optional[float] = None             # Fine detail level 0..1
    crater_density: Optional[float] = None        # Impact cratering 0..1
    tectonic_activity: Optional[float] = None     # Plate tectonics 0..1
    erosion_level: Optional[float] = None         # Smoothing/weathering 0..1
    
    # These control the CHARACTER of landmasses, not their count
    continent_fragmentation: Optional[float] = None  # 0=pangaea, 1=archipelago
    oceanic_ridge_prominence: Optional[float] = None  # Mid-ocean ridge visibility


@dataclass
class AtmosphereParameters:
    surface_pressure_atm: Optional[float] = None
    composition_n2: Optional[float] = None
    composition_o2: Optional[float] = None
    composition_co2: Optional[float] = None
    composition_ch4: Optional[float] = None
    composition_h2: Optional[float] = None
    composition_he: Optional[float] = None
    composition_ar: Optional[float] = None
    composition_h2o_vapor: Optional[float] = None
    composition_so2: Optional[float] = None
    composition_other: Optional[float] = None
    cloud_coverage: Optional[float] = None
    greenhouse_factor: Optional[float] = None
    has_atmosphere: Optional[bool] = None
    wind_speed_mean_ms: Optional[float] = None


@dataclass
class CryosphereParameters:
    polar_ice_coverage: Optional[float] = None
    glaciation_level: Optional[float] = None
    permafrost_coverage: Optional[float] = None
    ice_sheet_thickness_m: Optional[float] = None
    has_cryosphere: Optional[bool] = None


@dataclass
class HydrosphereParameters:
    ocean_coverage: Optional[float] = None
    mean_ocean_depth_m: Optional[float] = None
    max_ocean_depth_m: Optional[float] = None
    ice_coverage: Optional[float] = None
    salinity_ppt: Optional[float] = None
    has_liquid_water: Optional[bool] = None
    lake_coverage: Optional[float] = None
    river_density: Optional[float] = None
    liquid_type: Optional[str] = None


@dataclass
class PlanetParameters:
    # Generation seed
    seed: Optional[int] = None
    name: Optional[str] = None
    
    # INPUT: Physical properties that drive generation
    planet_type: Optional[str] = None
    planet_mass_earth: Optional[float] = None
    planet_radius_earth: Optional[float] = None
    surface_gravity_g: Optional[float] = None
    rotation_period_hours: Optional[float] = None
    axial_tilt_deg: Optional[float] = None
    magnetic_field_strength: Optional[float] = None
    mean_surface_temp_k: Optional[float] = None
    temp_variation_k: Optional[float] = None
    mean_albedo: Optional[float] = None
    volcanism_level: Optional[float] = None
    age_gyr: Optional[float] = None
    
    # Surface composition
    surface_rock_fraction: Optional[float] = None
    surface_ice_fraction: Optional[float] = None
    surface_sand_fraction: Optional[float] = None
    surface_organic_fraction: Optional[float] = None
    surface_metal_fraction: Optional[float] = None
    surface_volcanic_fraction: Optional[float] = None
    
    # Sub-parameter groups
    orbital: OrbitalParameters = field(default_factory=OrbitalParameters)
    terrain: TerrainParameters = field(default_factory=TerrainParameters)
    atmosphere: AtmosphereParameters = field(default_factory=AtmosphereParameters)
    cryosphere: CryosphereParameters = field(default_factory=CryosphereParameters)
    hydrosphere: HydrosphereParameters = field(default_factory=HydrosphereParameters)
    
    # Life
    has_life: Optional[bool] = None
    life_complexity: Optional[str] = None
    vegetation_coverage: Optional[float] = None
    
    # Map resolution
    map_width: int = 1024
    map_height: int = 512


PARAM_RANGES = {
    'semi_major_axis_au': (0.01, 100.0),
    'eccentricity': (0.0, 0.95),
    'inclination_deg': (0.0, 180.0),
    'host_star_luminosity': (0.001, 1000.0),
    'host_star_mass': (0.08, 50.0),
    'host_star_temp_k': (2000, 40000),
    'planet_mass_earth': (0.01, 15.0),
    'planet_radius_earth': (0.1, 4.0),
    'surface_gravity_g': (0.01, 5.0),
    'rotation_period_hours': (2.0, 10000.0),
    'axial_tilt_deg': (0.0, 90.0),
    'magnetic_field_strength': (0.0, 1.0),
    'mean_surface_temp_k': (20.0, 1500.0),
    'temp_variation_k': (0.0, 300.0),
    'mean_albedo': (0.02, 0.98),
    'volcanism_level': (0.0, 1.0),
    'age_gyr': (0.1, 12.0),
    'surface_pressure_atm': (0.0, 200.0),
    'cloud_coverage': (0.0, 1.0),
    'greenhouse_factor': (1.0, 100.0),
    'wind_speed_mean_ms': (0.0, 500.0),
    'elevation_range_m': (10.0, 100000.0),
    'roughness': (0.0, 1.0),
    'crater_density': (0.0, 1.0),
    'tectonic_activity': (0.0, 1.0),
    'erosion_level': (0.0, 1.0),
    'continent_fragmentation': (0.0, 1.0),
    'ocean_coverage': (0.0, 1.0),
    'mean_ocean_depth_m': (0.0, 50000.0),
    'salinity_ppt': (0.0, 400.0),
    'lake_coverage': (0.0, 1.0),
    'river_density': (0.0, 1.0),
    'polar_ice_coverage': (0.0, 1.0),
    'glaciation_level': (0.0, 1.0),
    'permafrost_coverage': (0.0, 1.0),
    'ice_sheet_thickness_m': (0.0, 10000.0),
    'vegetation_coverage': (0.0, 1.0),
}


def validate_param(name: str, value) -> Tuple[bool, str]:
    if value is None:
        return True, ""
    if name in PARAM_RANGES:
        lo, hi = PARAM_RANGES[name]
        if value < lo or value > hi:
            return False, f"{name}={value} out of range [{lo}, {hi}]"
    return True, ""


def validate_all(params: PlanetParameters) -> List[str]:
    errors = []
    def check_obj(obj, prefix=""):
        for f in dataclasses.fields(obj):
            val = getattr(obj, f.name)
            if dataclasses.is_dataclass(val):
                check_obj(val, prefix + f.name + ".")
            else:
                ok, msg = validate_param(f.name, val)
                if not ok:
                    errors.append(prefix + msg)
    check_obj(params)
    return errors
