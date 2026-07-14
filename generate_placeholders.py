from PIL import Image
import os

# Define images with colors
images = {
    'Assets/Ingredients/bread.png': (139, 69, 19),      # Brown
    'Assets/Ingredients/jam.png': (220, 20, 60),        # Red
    'Assets/Ingredients/butter.png': (255, 215, 0),     # Gold
    'Assets/CookingMethods/cutting_board.png': (210, 180, 140), # Tan
    'Assets/CookingMethods/oven.png': (128, 128, 128),  # Gray
    'Assets/CookingMethods/pan.png': (64, 64, 64),      # Dark gray
    'Assets/CookingMethods/pot.png': (192, 192, 192),   # Silver
    'Assets/Recipes/jam_bread.png': (205, 133, 63),     # Peru
    'Assets/Recipes/jam_bread_deluxe.png': (218, 165, 32), # Goldenrod
}

# Create 128x128 colored squares
size = (128, 128)

for path, color in images.items():
    img = Image.new('RGB', size, color)
    img.save(path)
    print(f'Created: {path}')

print('\nAll placeholder images created!')
