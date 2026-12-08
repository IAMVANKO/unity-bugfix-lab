import csv
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

data = {
    "Movement": ("01-movement", "Скорость при разном FPS", "Одна секунда движения: 30 и 120 кадров/с.", "Разница дистанций", "Умножаем скорость на время кадра."),
    "JumpBuffer": ("02-jump-buffer", "Прыжок перед приземлением", "Кнопку нажали за 80 мс. Буфер ввода: 120 мс.", "Прыжок сработал", "Храним время нажатия до приземления."),
    "Camera": ("03-camera", "Камера перелетает цель", "Камера в 0.9, цель в 1.0. Проверяем один шаг.", "Позиция камеры", "Ограничиваем шаг оставшейся дистанцией."),
    "Damage": ("04-health", "Здоровье меньше нуля", "У персонажа 10 HP. Он получает 24 урона.", "Здоровье, HP", "Не даём здоровью уйти ниже нуля."),
    "Pickup": ("05-pickup", "Двойной подбор предмета", "Один предмет вызвал два события подбора.", "Предметов начислено", "Повторное событие не выдаёт второй предмет."),
}
font_dir = Path("/usr/share/fonts/truetype/dejavu")
def font(size, bold=False):
    return ImageFont.truetype(str(font_dir / ("DejaVuSans-Bold.ttf" if bold else "DejaVuSans.ttf")), size)
def draw_card(key, before, after, expected):
    code, title, desc, metric, fix = data[key]
    im = Image.new("RGB", (1200, 800), "#0e1726")
    d = ImageDraw.Draw(im)
    def put(x,y,t,sz,c="#e8edf6",b=False):
        d.text((x,y),t,font=font(sz,b),fill=c)
    put(65,53,"BUGFIX LAB / C#",26,"#83d8c8",True)
    put(1020,53,code[:2]+" / 05",25,"#b9c7de",True)
    put(62,119,title,49,"#ffffff",True)
    put(65,205,desc,29,"#b9c7de")
    put(65,278,metric.upper(),25,"#b9c7de",True)
    for x, label, n, tone in [(65,"ДО",before,"#ffc5aa"),(620,"ПОСЛЕ",after,"#8ce9c8")]:
        d.rounded_rectangle((x,327,x+515,542), radius=18, fill="#19283d")
        put(x+28,350,label,25,tone,True)
        put(x+28,394,n,79,tone,True)
        put(x+310,454,"цель: "+expected,22,"#b9c7de")
    put(65,594,fix,30,"#ffffff",True)
    d.line((65,690,1135,690),fill="#314358",width=2)
    put(65,720,"Демонстрационный проект. Измерения теста C#, не скриншот Unity.",21,"#b9c7de")
    im.save(Path("Portfolio") / (code+".jpg"),quality=94)
seen = set()
with open(sys.argv[1]) as f:
    for row in csv.reader(f):
        if len(row) == 5 and row[0] in data:
            draw_card(row[0], *(("0" if x == "-0" else x) for x in row[1:4]))
            seen.add(row[0])
if seen != set(data):
    raise SystemExit("Expected results for all five tests")
