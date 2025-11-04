from PIL import Image, ImageDraw, ImageFont
import os

def create_icon():
    sizes = [16, 32, 48, 64, 128, 256]
    images = []

    for size in sizes:
        img = Image.new('RGBA', (size, size), (0, 0, 0, 0))
        draw = ImageDraw.Draw(img)

        bg_color = (33, 150, 243)
        padding = max(2, size // 16)
        draw.ellipse([padding, padding, size - padding, size - padding], fill=bg_color)

        note_color = (255, 255, 255)
        line_width = max(2, size // 16)

        center_x = size // 2
        center_y = size // 2

        note_head_size = size // 4
        note_x = center_x - note_head_size // 2
        note_y = center_y + note_head_size // 4

        draw.ellipse([note_x, note_y, note_x + note_head_size, note_y + note_head_size], fill=note_color)

        stem_x = note_x + note_head_size
        stem_y_start = note_y + note_head_size // 2
        stem_y_end = note_y - size // 3
        draw.line([(stem_x, stem_y_start), (stem_x, stem_y_end)], fill=note_color, width=line_width)

        flag_points = [
            (stem_x, stem_y_end),
            (stem_x + size // 6, stem_y_end + size // 8),
            (stem_x, stem_y_end + size // 6)
        ]
        draw.polygon(flag_points, fill=note_color)

        images.append(img)

    icon_path = os.path.join(os.path.dirname(__file__), 'app_icon.ico')
    images[0].save(icon_path, format='ICO', sizes=[(img.width, img.height) for img in images], append_images=images[1:])
    print(f"Icon created: {icon_path}")

if __name__ == "__main__":
    create_icon()
