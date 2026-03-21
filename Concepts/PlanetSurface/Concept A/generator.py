"""
Generates coherent physically-plausible planet parameters.
Improved: temperature ranges, ice cap generation, habitable conditions.
"""
import math
import random
from parameters import PlanetParameters


def clamp(v, lo, hi):
    return max(lo, min(hi, v))


def gen_or(val, func):
    return val if val is not None else func()


class PlanetGenerator:
    def __init__(self, params: PlanetParameters):
        self.p = params
        self.rng = random.Random()
        # Track which params the USER set vs which we generated
        self._user_set_temp = params.mean_surface_temp_k is not None

    def generate(self) -> PlanetParameters:
        p = self.p
        if p.seed is None:
            p.seed = random.randint(0, 2**31 - 1)
        self.rng.seed(p.seed)

        self._gen_star()
        self._gen_orbital()
        self._gen_core()
        self._gen_atmosphere()
        self._derive_temp()
        self._gen_surface()
        self._gen_terrain()
        self._gen_hydro()
        self._gen_cryo()
        self._gen_type()
        self._gen_life()
        self._gen_name()
        self._coherence()
        return p

    def _gen_star(self):
        o = self.p.orbital
        o.num_host_stars = gen_or(o.num_host_stars,
            lambda: 1 if self.rng.random() < 0.7 else 2)
        o.host_star_mass = gen_or(o.host_star_mass,
            lambda: clamp(self.rng.lognormvariate(0.0, 0.4), 0.08, 50.0))
        if o.host_star_luminosity is None:
            M = o.host_star_mass
            o.host_star_luminosity = (0.23 * M**2.3 if M < 0.43
                                      else M**4 if M < 2 else 1.4 * M**3.5)
        if o.host_star_temp_k is None:
            L, M = o.host_star_luminosity, o.host_star_mass
            R = M ** 0.8
            o.host_star_temp_k = clamp(5778.0 * ((L / (R*R))**0.25), 2000, 40000)
        L = o.host_star_luminosity
        o.habitable_zone_inner_au = gen_or(o.habitable_zone_inner_au, lambda: 0.95 * math.sqrt(L))
        o.habitable_zone_outer_au = gen_or(o.habitable_zone_outer_au, lambda: 1.37 * math.sqrt(L))

    def _gen_orbital(self):
        o = self.p.orbital
        if o.semi_major_axis_au is None:
            hz_mid = (o.habitable_zone_inner_au + o.habitable_zone_outer_au) / 2
            o.semi_major_axis_au = clamp(
                self.rng.lognormvariate(math.log(hz_mid), 0.6), 0.01, 100)
        o.eccentricity = gen_or(o.eccentricity,
            lambda: clamp(abs(self.rng.gauss(0.05, 0.1)), 0, 0.6))
        o.inclination_deg = gen_or(o.inclination_deg, lambda: abs(self.rng.gauss(0, 5)))
        if o.orbital_period_days is None:
            o.orbital_period_days = math.sqrt(o.semi_major_axis_au**3 / o.host_star_mass) * 365.25
        o.in_habitable_zone = (o.habitable_zone_inner_au <= o.semi_major_axis_au
                               <= o.habitable_zone_outer_au)

    def _gen_core(self):
        p = self.p
        p.planet_mass_earth = gen_or(p.planet_mass_earth,
            lambda: clamp(self.rng.lognormvariate(0, 0.8), 0.01, 15))
        if p.planet_radius_earth is None:
            M = p.planet_mass_earth
            base = M**0.27 if M < 2 else (2**0.27) * ((M/2)**0.55)
            p.planet_radius_earth = clamp(base * self.rng.gauss(1, 0.05), 0.1, 4)
        if p.surface_gravity_g is None:
            p.surface_gravity_g = clamp(p.planet_mass_earth / p.planet_radius_earth**2, 0.01, 5)
        p.rotation_period_hours = gen_or(p.rotation_period_hours,
            lambda: clamp(self.rng.lognormvariate(math.log(24), 0.8), 2, 10000))
        p.axial_tilt_deg = gen_or(p.axial_tilt_deg,
            lambda: clamp(abs(self.rng.gauss(23, 15)), 0, 90))
        p.magnetic_field_strength = gen_or(p.magnetic_field_strength,
            lambda: clamp(self.rng.gauss(0.5, 0.3), 0, 1))
        p.age_gyr = gen_or(p.age_gyr,
            lambda: clamp(self.rng.gauss(4.5, 2), 0.1, 12))

    def _gen_atmosphere(self):
        p = self.p
        a = p.atmosphere
        if a.has_atmosphere is None:
            if p.planet_mass_earth < 0.05:
                a.has_atmosphere = self.rng.random() < 0.1
            else:
                a.has_atmosphere = self.rng.random() < 0.9
        if not a.has_atmosphere:
            a.surface_pressure_atm = gen_or(a.surface_pressure_atm, lambda: 0.0)
            a.greenhouse_factor = 1.0
            a.cloud_coverage = 0.0
            a.wind_speed_mean_ms = 0.0
            for attr in ['composition_n2', 'composition_o2', 'composition_co2',
                         'composition_ch4', 'composition_h2', 'composition_he',
                         'composition_ar', 'composition_h2o_vapor', 'composition_so2',
                         'composition_other']:
                if getattr(a, attr) is None:
                    setattr(a, attr, 0.0)
            return

        if a.surface_pressure_atm is None:
            a.surface_pressure_atm = clamp(
                p.planet_mass_earth * self.rng.lognormvariate(0, 0.8), 0.001, 200)
        self._gen_atmo_comp(a, p)
        if a.greenhouse_factor is None:
            a.greenhouse_factor = clamp(
                1 + a.composition_co2 * 30 + a.composition_ch4 * 50 +
                a.composition_h2o_vapor * 20 + math.log1p(a.surface_pressure_atm) * 0.3,
                1, 100)
        a.cloud_coverage = gen_or(a.cloud_coverage,
            lambda: clamp(a.composition_h2o_vapor * 5 + self.rng.gauss(0.3, 0.2), 0, 1))
        a.wind_speed_mean_ms = gen_or(a.wind_speed_mean_ms,
            lambda: clamp(a.surface_pressure_atm * 10 *
                         (24 / max(p.rotation_period_hours, 1)) *
                         self.rng.gauss(1, 0.3), 0.1, 500))

    def _derive_temp(self):
        p = self.p
        o = p.orbital
        a = p.atmosphere
        
        # Equilibrium temperature
        T_eq = 278.5 * (o.host_star_luminosity**0.25) / math.sqrt(o.semi_major_axis_au)
        
        # Compute albedo from atmosphere if not set
        if p.mean_albedo is None:
            cloud_contrib = (a.cloud_coverage if a.cloud_coverage else 0.3) * 0.4
            p.mean_albedo = clamp(0.15 + cloud_contrib, 0.02, 0.98)
        
        # Greenhouse-adjusted temperature
        gh = a.greenhouse_factor if a.greenhouse_factor else 1.0
        T_surface = T_eq * ((1 - p.mean_albedo)**0.25) * (gh**0.25)
        
        if not self._user_set_temp:
            p.mean_surface_temp_k = T_surface
        
        # Temperature variation: depends on axial tilt, rotation, atmosphere
        # Thicker atmosphere = more uniform temperature
        if p.temp_variation_k is None:
            base_var = p.mean_surface_temp_k * 0.25
            tilt_factor = 1 + p.axial_tilt_deg / 60
            # Thick atmosphere reduces variation
            atmo_damping = 1 / (1 + (a.surface_pressure_atm or 0) * 0.5)
            # Slow rotation increases variation
            rotation_factor = 1 + clamp((p.rotation_period_hours - 24) / 100, 0, 2) * 0.3
            p.temp_variation_k = clamp(
                base_var * tilt_factor * atmo_damping * rotation_factor,
                5, 300)

    def _gen_atmo_comp(self, a, p):
        T = p.mean_surface_temp_k or 280
        gas_attrs = ['composition_n2', 'composition_o2', 'composition_co2',
                     'composition_ch4', 'composition_h2', 'composition_he',
                     'composition_ar', 'composition_h2o_vapor', 'composition_so2',
                     'composition_other']
        remaining = 1.0
        for attr in gas_attrs:
            val = getattr(a, attr)
            if val is not None:
                remaining -= val
        remaining = max(remaining, 0)
        unspecified = [x for x in gas_attrs if getattr(a, x) is None]
        if not unspecified: return

        volcanism = p.volcanism_level or 0.3
        weights = {}
        for attr in unspecified:
            if attr == 'composition_n2': weights[attr] = 3 if T < 500 else 1
            elif attr == 'composition_o2': weights[attr] = 0.01 if p.age_gyr < 2 else 0.5
            elif attr == 'composition_co2': weights[attr] = (1 + volcanism * 3) * (2 if T > 400 else 1)
            elif attr == 'composition_ch4': weights[attr] = 0.05 if T < 350 else 0.001
            elif attr == 'composition_h2': weights[attr] = 0.1 if p.planet_mass_earth > 3 else 0.01
            elif attr == 'composition_he': weights[attr] = 0.05 if p.planet_mass_earth > 3 else 0.005
            elif attr == 'composition_ar': weights[attr] = 0.1
            elif attr == 'composition_h2o_vapor': weights[attr] = 0.5 if 250 < T < 400 else 0.05
            elif attr == 'composition_so2': weights[attr] = volcanism * 0.3
            else: weights[attr] = 0.05

        tw = sum(weights.values())
        if tw > 0:
            for attr in unspecified:
                setattr(a, attr, max(0, remaining * weights[attr] / tw * self.rng.gauss(1, 0.2)))
        total = sum(getattr(a, x) for x in gas_attrs)
        if total > 0:
            for x in gas_attrs:
                setattr(a, x, getattr(a, x) / total)

    def _gen_surface(self):
        p = self.p
        T = p.mean_surface_temp_k
        p.volcanism_level = gen_or(p.volcanism_level,
            lambda: clamp(self.rng.gauss(0.3, 0.2) *
                         (1 + (5 - min(p.age_gyr, 5)) / 5) *
                         p.planet_mass_earth**0.3, 0, 1))
        v = p.volcanism_level
        if p.surface_rock_fraction is None: p.surface_rock_fraction = self.rng.gauss(0.5, 0.15)
        if p.surface_volcanic_fraction is None: p.surface_volcanic_fraction = v * self.rng.gauss(0.3, 0.1)
        if p.surface_ice_fraction is None:
            p.surface_ice_fraction = (self.rng.gauss(0.5, 0.2) if T < 200 else
                                      self.rng.gauss(0.2, 0.1) if T < 273 else
                                      self.rng.gauss(0.02, 0.02))
        if p.surface_sand_fraction is None:
            p.surface_sand_fraction = self.rng.gauss(0.3 if T > 300 else 0.1, 0.1)
        if p.surface_metal_fraction is None: p.surface_metal_fraction = self.rng.gauss(0.05, 0.03)
        if p.surface_organic_fraction is None: p.surface_organic_fraction = 0

        names = ['rock', 'volcanic', 'ice', 'sand', 'metal', 'organic']
        fracs = [max(0, getattr(p, f'surface_{n}_fraction')) for n in names]
        total = sum(fracs)
        if total > 0:
            for i, n in enumerate(names):
                setattr(p, f'surface_{n}_fraction', fracs[i] / total)

    def _gen_terrain(self):
        p = self.p
        t = p.terrain
        t.tectonic_activity = gen_or(t.tectonic_activity,
            lambda: clamp(p.volcanism_level * self.rng.gauss(1, 0.3) + self.rng.gauss(0, 0.1), 0, 1))
        if t.elevation_range_m is None:
            grav = 1 / max(p.surface_gravity_g, 0.1)
            tect = 0.3 + t.tectonic_activity * 1.5
            t.elevation_range_m = clamp(20000 * grav * tect * self.rng.gauss(1, 0.2), 10, 100000)
        if t.min_elevation_m is None:
            t.min_elevation_m = -t.elevation_range_m * self.rng.uniform(0.3, 0.6)
        if t.max_elevation_m is None:
            t.max_elevation_m = t.min_elevation_m + t.elevation_range_m
        t.roughness = gen_or(t.roughness,
            lambda: clamp(t.tectonic_activity * 0.5 + self.rng.gauss(0.3, 0.15), 0, 1))
        t.crater_density = gen_or(t.crater_density,
            lambda: clamp((1 - t.tectonic_activity) * (p.age_gyr / 10) *
                         (1 if not p.atmosphere.has_atmosphere else 0.3) *
                         self.rng.gauss(1, 0.3), 0, 1))
        t.erosion_level = gen_or(t.erosion_level,
            lambda: clamp((p.atmosphere.surface_pressure_atm or 0) * 0.3 +
                         (p.hydrosphere.ocean_coverage or 0) * 0.3 +
                         p.age_gyr * 0.05, 0, 1))
        t.continent_fragmentation = gen_or(t.continent_fragmentation,
            lambda: clamp(t.tectonic_activity * 0.7 + self.rng.gauss(0.1, 0.15), 0, 1))
        t.oceanic_ridge_prominence = gen_or(t.oceanic_ridge_prominence,
            lambda: clamp(t.tectonic_activity * self.rng.gauss(0.6, 0.2), 0, 1))

    def _gen_hydro(self):
        p = self.p
        h = p.hydrosphere
        T = p.mean_surface_temp_k
        if h.liquid_type is None:
            if 273 < T < 373 and p.atmosphere.surface_pressure_atm > 0.006:
                h.liquid_type = 'water'
            elif 90 < T < 183: h.liquid_type = 'methane'
            elif 195 < T < 240: h.liquid_type = 'ammonia'
            else: h.liquid_type = 'none'
        if h.has_liquid_water is None: h.has_liquid_water = h.liquid_type == 'water'
        if h.ocean_coverage is None:
            if h.liquid_type == 'none': h.ocean_coverage = 0
            elif h.liquid_type == 'water':
                h.ocean_coverage = clamp(
                    self.rng.gauss(0.55 if p.orbital.in_habitable_zone else 0.15, 0.25), 0, 0.95)
            else: h.ocean_coverage = clamp(self.rng.gauss(0.1, 0.1), 0, 0.4)
        h.mean_ocean_depth_m = gen_or(h.mean_ocean_depth_m,
            lambda: clamp(h.ocean_coverage * 5000 * self.rng.gauss(1, 0.3), 0, 50000)
                    if h.ocean_coverage > 0 else 0)
        h.max_ocean_depth_m = gen_or(h.max_ocean_depth_m,
            lambda: h.mean_ocean_depth_m * self.rng.uniform(2, 4) if h.mean_ocean_depth_m > 0 else 0)
        h.ice_coverage = gen_or(h.ice_coverage,
            lambda: clamp(max(0, (273 - T) / 100) * h.ocean_coverage * self.rng.gauss(1, 0.2),
                         0, h.ocean_coverage))
        h.salinity_ppt = gen_or(h.salinity_ppt,
            lambda: clamp(self.rng.gauss(35, 15), 0, 400) if h.ocean_coverage > 0 else 0)
        h.lake_coverage = gen_or(h.lake_coverage,
            lambda: clamp(h.ocean_coverage * 0.1 * self.rng.gauss(1, 0.5), 0, 0.2)
                    if h.liquid_type != 'none' else 0)
        h.river_density = gen_or(h.river_density,
            lambda: clamp(h.ocean_coverage * 0.5 * p.atmosphere.surface_pressure_atm *
                         self.rng.gauss(0.5, 0.2), 0, 1) if h.liquid_type != 'none' else 0)

    def _gen_cryo(self):
        p = self.p
        c = p.cryosphere
        T = p.mean_surface_temp_k
        T_var = p.temp_variation_k
        
        # Polar temperature: T_mean - T_variation
        T_pole = T - T_var
        
        if c.has_cryosphere is None:
            # If the poles are below freezing, there's ice
            c.has_cryosphere = T_pole < 273
        
        if not c.has_cryosphere:
            for attr in ['polar_ice_coverage', 'glaciation_level',
                        'permafrost_coverage', 'ice_sheet_thickness_m']:
                if getattr(c, attr) is None:
                    setattr(c, attr, 0.0)
            return
        
        if c.polar_ice_coverage is None:
            # How much of the planet is below freezing?
            # If T_pole is well below 273, lots of ice
            # T_pole at 273 = just barely freezing poles
            # T_pole at 200 = massive ice caps
            freeze_fraction = clamp((273 - T_pole) / max(T_var, 10), 0, 1)
            c.polar_ice_coverage = clamp(
                freeze_fraction * self.rng.gauss(0.8, 0.2), 0, 1)
        
        c.glaciation_level = gen_or(c.glaciation_level,
            lambda: clamp(c.polar_ice_coverage * 0.6 * self.rng.gauss(1, 0.3), 0, 1))
        c.permafrost_coverage = gen_or(c.permafrost_coverage,
            lambda: clamp(c.polar_ice_coverage * 1.3 * self.rng.gauss(1, 0.2), 0, 1))
        c.ice_sheet_thickness_m = gen_or(c.ice_sheet_thickness_m,
            lambda: clamp(c.glaciation_level * 3000 * self.rng.gauss(1, 0.3), 0, 10000))

    def _gen_type(self):
        p = self.p
        if p.planet_type is not None: return
        T = p.mean_surface_temp_k
        oc = p.hydrosphere.ocean_coverage
        ice = p.cryosphere.glaciation_level
        vol = p.volcanism_level
        if T > 700 or (vol > 0.8 and T > 500): p.planet_type = 'lava'
        elif oc > 0.85: p.planet_type = 'ocean'
        elif ice > 0.6 and T < 220: p.planet_type = 'ice'
        elif oc < 0.05 and p.atmosphere.surface_pressure_atm < 0.1: p.planet_type = 'barren'
        elif oc < 0.1 and T > 280: p.planet_type = 'desert'
        elif p.planet_mass_earth > 8: p.planet_type = 'gas_dwarf'
        else: p.planet_type = 'terrestrial'

    def _gen_life(self):
        p = self.p
        T = p.mean_surface_temp_k
        if p.has_life is None:
            prob = 0
            if p.hydrosphere.has_liquid_water and 220 < T < 370:
                prob = 0.4
                if p.orbital.in_habitable_zone: prob += 0.2
                if p.atmosphere.has_atmosphere: prob += 0.1
                if p.magnetic_field_strength > 0.3: prob += 0.1
                if p.age_gyr > 2: prob += 0.1
            p.has_life = self.rng.random() < prob
        if p.has_life:
            if p.life_complexity is None:
                r = self.rng.random() * min(p.age_gyr / 4, 1)
                p.life_complexity = ('microbial' if r < 0.3 else 'simple' if r < 0.6
                                     else 'complex' if r < 0.85 else 'intelligent')
            if p.vegetation_coverage is None:
                if p.life_complexity in ('simple', 'complex', 'intelligent'):
                    land = 1 - p.hydrosphere.ocean_coverage
                    p.vegetation_coverage = clamp(
                        land * self.rng.gauss(0.5, 0.2) *
                        min(p.hydrosphere.ocean_coverage * 2, 1), 0, 0.8)
                else: p.vegetation_coverage = 0
            if p.vegetation_coverage > 0:
                p.surface_organic_fraction = p.vegetation_coverage * 0.5
                names = ['rock', 'volcanic', 'ice', 'sand', 'metal', 'organic']
                total = sum(max(0, getattr(p, f'surface_{n}_fraction')) for n in names)
                if total > 0:
                    for n in names:
                        a = f'surface_{n}_fraction'
                        setattr(p, a, getattr(p, a) / total)
            if p.life_complexity in ('simple', 'complex', 'intelligent'):
                if p.atmosphere.composition_o2 < 0.05:
                    factor = {'simple': 0.05, 'complex': 0.15, 'intelligent': 0.21}
                    p.atmosphere.composition_o2 = factor[p.life_complexity]
                    gas_attrs = ['composition_n2', 'composition_o2', 'composition_co2',
                                'composition_ch4', 'composition_h2', 'composition_he',
                                'composition_ar', 'composition_h2o_vapor',
                                'composition_so2', 'composition_other']
                    total = sum(getattr(p.atmosphere, a) for a in gas_attrs)
                    if total > 0:
                        for a in gas_attrs:
                            setattr(p.atmosphere, a, getattr(p.atmosphere, a) / total)
        else:
            p.life_complexity = gen_or(p.life_complexity, lambda: 'none')
            p.vegetation_coverage = gen_or(p.vegetation_coverage, lambda: 0)

    def _gen_name(self):
        if self.p.name is not None: return
        prefixes = ['Kep', 'Gls', 'HD', 'Trp', 'Prx', 'Ros', 'Tau', 'Wolf',
                    'Lac', 'Sig', 'Eri', 'Alt', 'Cor', 'Aur', 'Lyr']
        self.p.name = f"{self.rng.choice(prefixes)}-{self.rng.randint(10, 9999)}{self.rng.choice('abcdefg')}"

    def _coherence(self):
        p = self.p
        # Hot worlds: no ice
        if p.mean_surface_temp_k > 373:
            p.cryosphere.polar_ice_coverage = 0
            p.cryosphere.glaciation_level = 0
            p.cryosphere.permafrost_coverage = 0
            p.hydrosphere.ice_coverage = 0
            if p.hydrosphere.liquid_type == 'water' and p.mean_surface_temp_k > 500:
                p.hydrosphere.ocean_coverage = 0
                p.hydrosphere.has_liquid_water = False
        
        # No atmosphere: limited erosion, no rivers
        if not p.atmosphere.has_atmosphere:
            p.terrain.erosion_level = min(p.terrain.erosion_level, 0.1)
            p.hydrosphere.river_density = 0
            if p.hydrosphere.liquid_type == 'water':
                p.hydrosphere.ocean_coverage = 0
        
        # Hot: no surface ice
        if p.mean_surface_temp_k > 320:
            p.surface_ice_fraction = max(0, p.surface_ice_fraction * 0.1)
        
        # Recompute albedo from actual surface
        a = p.atmosphere
        computed = (p.surface_ice_fraction * 0.7 + p.surface_rock_fraction * 0.15 +
                   p.surface_sand_fraction * 0.35 + p.surface_volcanic_fraction * 0.05 +
                   p.surface_organic_fraction * 0.2 + p.surface_metal_fraction * 0.25 +
                   p.hydrosphere.ocean_coverage * 0.06 +
                   (a.cloud_coverage if a.cloud_coverage else 0) * 0.2)
        p.mean_albedo = clamp(computed, 0.02, 0.98)
        
        # Ensure temp_variation isn't absurdly large relative to mean
        p.temp_variation_k = min(p.temp_variation_k, p.mean_surface_temp_k * 0.8)
