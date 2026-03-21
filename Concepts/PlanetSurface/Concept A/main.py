#!/usr/bin/env python3
"""
Planetary Surface Generator
pip install numpy scipy Pillow
"""
import sys

def main():
    missing = []
    for pkg in ['numpy', 'scipy', 'PIL']:
        try:
            __import__(pkg)
        except ImportError:
            missing.append('Pillow' if pkg == 'PIL' else pkg)
    if missing:
        print(f"Install: pip install {' '.join(missing)}")
        sys.exit(1)
    
    from gui import App
    App().run()

if __name__ == '__main__':
    main()
