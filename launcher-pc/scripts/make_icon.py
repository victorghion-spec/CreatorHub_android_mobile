from PIL import Image
import sys
import os

# Paths
root = os.path.abspath(os.path.join(os.path.dirname(__file__), '..'))
src = os.path.join(root, '..', 'Logo_Creator_Hub.png')
if not os.path.exists(src):
    src = os.path.join(root, 'Logo_Creator_Hub.png')
if not os.path.exists(src):
    print('Source PNG not found. Place your PNG at project root as Logo_Creator_Hub.png or pass a path as argument.')
    sys.exit(1)

dst = os.path.join(root, 'icon.ico')

try:
    img = Image.open(src).convert('RGBA')
    sizes = [(256,256),(128,128),(64,64),(48,48),(32,32),(16,16)]
    img.save(dst, format='ICO', sizes=sizes)
    print('OK: icon created at', dst)
except Exception as e:
    print('ERROR:', e)
    sys.exit(1)
